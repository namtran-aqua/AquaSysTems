param(
    [Parameter(Mandatory = $true)]
    [string]$PublishDir,

    [Parameter(Mandatory = $true)]
    [string]$SitePath,

    [Parameter(Mandatory = $true)]
    [string]$AppPoolName,

    [Parameter(Mandatory = $true)]
    [string]$BackupDir,

    [Parameter(Mandatory = $true)]
    [string]$HealthCheckUrl,

    [int]$KeepBackups = 5
)

$ErrorActionPreference = "Stop"

function Wait-AppPoolState {
    param(
        [string]$Name,
        [string]$DesiredState,
        [int]$TimeoutSeconds = 30
    )

    $elapsed = 0
    while ($elapsed -lt $TimeoutSeconds) {
        $state = (Get-WebAppPoolState -Name $Name).Value
        if ($state -eq $DesiredState) {
            return $true
        }
        Start-Sleep -Seconds 1
        $elapsed++
    }
    return $false
}

Write-Host "=== [1/6] Pre-flight validation & inject appsettings.json ==="
if (-not (Test-Path (Join-Path $PublishDir "AquaSolution.Server.dll"))) {
    throw "Publish output invalid: AquaSolution.Server.dll not found in '$PublishDir'."
}

$appSettingsJson = $env:APPSETTINGS_JSON
if ([string]::IsNullOrWhiteSpace($appSettingsJson)) {
    throw "Environment variable APPSETTINGS_JSON is empty. Check GitHub Secret."
}
if (-not $appSettingsJson.TrimStart().StartsWith("{")) {
    throw "APPSETTINGS_JSON does not appear to be valid JSON (must start with '{')."
}

$utf8NoBom = New-Object System.Text.UTF8Encoding($false)
[System.IO.File]::WriteAllText((Join-Path $PublishDir "appsettings.json"), $appSettingsJson, $utf8NoBom)

# Remove other environment appsettings from publish output so appsettings.json from secret is the single source of truth
foreach ($extraConfig in @("appsettings.Development.json", "appsettings.Staging.json", "appsettings.Production.json")) {
    $extraPath = Join-Path $PublishDir $extraConfig
    if (Test-Path $extraPath) {
        Remove-Item -Path $extraPath -Force
    }
}
Write-Host "Injected appsettings.json into '$PublishDir'."

Write-Host "=== [2/6] Stop IIS Application Pool '$AppPoolName' ==="
Import-Module WebAdministration -ErrorAction Stop

if (-not (Test-Path "IIS:\AppPools\$AppPoolName")) {
    throw "IIS Application Pool '$AppPoolName' does not exist on this server."
}

$currentState = (Get-WebAppPoolState -Name $AppPoolName).Value
if ($currentState -ne "Stopped") {
    Write-Host "Stopping App Pool '$AppPoolName' (current state: $currentState)..."
    Stop-WebAppPool -Name $AppPoolName
    if (-not (Wait-AppPoolState -Name $AppPoolName -DesiredState "Stopped" -TimeoutSeconds 30)) {
        throw "Timed out waiting for App Pool '$AppPoolName' to stop."
    }
    # Grace delay so w3wp.exe releases all DLL file handles
    Start-Sleep -Seconds 2
}
Write-Host "App Pool '$AppPoolName' is Stopped."

$backupCreated = $false
$backupPath = ""
$deployStarted = $false

try {
    Write-Host "=== [3/6] Backup current site (keep latest $KeepBackups backups) ==="
    if (-not (Test-Path $BackupDir)) {
        New-Item -ItemType Directory -Path $BackupDir -Force | Out-Null
    }

    $timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
    $backupPath = Join-Path $BackupDir "ITSM_$timestamp"

    if ((Test-Path $SitePath) -and ((Get-ChildItem -Path $SitePath -Force | Measure-Object).Count -gt 0)) {
        New-Item -ItemType Directory -Path $backupPath -Force | Out-Null
        $backupArgs = @(
            $SitePath,
            $backupPath,
            "/MIR",
            "/R:2",
            "/W:2",
            "/NFL",
            "/NDL",
            "/NP",
            "/XD",
            (Join-Path $SitePath "wwwroot\uploads"),
            (Join-Path $SitePath "logs")
        )
        & robocopy @backupArgs
        if ($LASTEXITCODE -ge 8) {
            throw "Backup failed (robocopy exit code: $LASTEXITCODE)."
        }
        $global:LASTEXITCODE = 0
        $backupCreated = $true
        Write-Host "Backup created at '$backupPath'."

        $oldBackups = Get-ChildItem -Path $BackupDir -Directory -Filter "ITSM_*" |
            Sort-Object Name -Descending |
            Select-Object -Skip $KeepBackups
        foreach ($old in $oldBackups) {
            Write-Host "Pruning old backup: $($old.FullName)"
            Remove-Item -Path $old.FullName -Recurse -Force -ErrorAction SilentlyContinue
        }
    }
    else {
        Write-Host "Site directory '$SitePath' is empty or does not exist yet. Skipping backup."
    }

    Write-Host "=== [4/6] Deploy files to '$SitePath' ==="
    if (-not (Test-Path $SitePath)) {
        New-Item -ItemType Directory -Path $SitePath -Force | Out-Null
    }

    $deployStarted = $true
    $srcUploads = Join-Path $PublishDir "wwwroot\uploads"
    $destUploads = Join-Path $SitePath "wwwroot\uploads"
    $destLogs = Join-Path $SitePath "logs"

    $roboArgs = @(
        $PublishDir,
        $SitePath,
        "/MIR",
        "/R:3",
        "/W:3",
        "/NFL",
        "/NDL",
        "/NP",
        "/XD",
        $srcUploads,
        $destUploads,
        $destLogs
    )

    # Preserve existing server web.config if already customized on IIS
    if (Test-Path (Join-Path $SitePath "web.config")) {
        $roboArgs += @("/XF", "web.config")
    }

    & robocopy @roboArgs
    if ($LASTEXITCODE -ge 8) {
        throw "Robocopy deploy failed with exit code $LASTEXITCODE."
    }
    $global:LASTEXITCODE = 0

    # On first-ever deploy to an empty server, initialize wwwroot\uploads (templates & default avatar)
    if (-not (Test-Path $destUploads) -and (Test-Path $srcUploads)) {
        Write-Host "Initializing wwwroot\uploads on first deploy..."
        & robocopy $srcUploads $destUploads /E /R:2 /W:2 /NFL /NDL /NP
        if ($LASTEXITCODE -ge 8) {
            throw "Failed to initialize wwwroot\uploads (robocopy exit code: $LASTEXITCODE)."
        }
        $global:LASTEXITCODE = 0
    }

    Write-Host "Files synced successfully to '$SitePath'."
}
catch {
    Write-Warning "Deploy failed: $($_.Exception.Message)"
    if ($deployStarted -and $backupCreated -and (Test-Path $backupPath)) {
        Write-Warning "Rolling back from '$backupPath'..."
        $rollbackArgs = @(
            $backupPath,
            $SitePath,
            "/MIR",
            "/R:2",
            "/W:2",
            "/NFL",
            "/NDL",
            "/NP",
            "/XD",
            (Join-Path $SitePath "wwwroot\uploads"),
            (Join-Path $SitePath "logs")
        )
        & robocopy @rollbackArgs | Out-Null
        $global:LASTEXITCODE = 0
        Write-Warning "Rollback completed."
    }
    throw
}
finally {
    Write-Host "=== [5/6] Start IIS Application Pool '$AppPoolName' ==="
    Start-WebAppPool -Name $AppPoolName
    if (-not (Wait-AppPoolState -Name $AppPoolName -DesiredState "Started" -TimeoutSeconds 20)) {
        Write-Warning "App Pool '$AppPoolName' did not reach 'Started' state within 20s."
    }
    else {
        Write-Host "App Pool '$AppPoolName' is Started."
    }
}

Write-Host "=== [6/6] Health check '$HealthCheckUrl' ==="
Start-Sleep -Seconds 3
$maxAttempts = 10
$healthy = $false
$lastError = ""

for ($i = 1; $i -le $maxAttempts; $i++) {
    try {
        $resp = Invoke-WebRequest -Uri $HealthCheckUrl -UseBasicParsing -TimeoutSec 15 -MaximumRedirection 5
        if ($resp.StatusCode -eq 200) {
            $baseMatch = [regex]::Match($resp.Content, '<base\s+href="[^"]*"\s*/?>', [System.Text.RegularExpressions.RegexOptions]::IgnoreCase)
            $baseInfo = if ($baseMatch.Success) { $baseMatch.Value } else { "(no <base> tag detected)" }
            Write-Host "Health check PASSED on attempt $i/$maxAttempts (HTTP 200) - $baseInfo"
            $healthy = $true
            break
        }
        $lastError = "Unexpected HTTP status: $($resp.StatusCode)"
    }
    catch {
        $lastError = $_.Exception.Message
    }

    Write-Host "Attempt $i/$maxAttempts failed ($lastError). Retrying in 5s..."
    Start-Sleep -Seconds 5
}

if (-not $healthy) {
    throw "Health check FAILED after $maxAttempts attempts for '$HealthCheckUrl'. Last error: $lastError"
}

Write-Host "=== Deployment completed successfully! ==="
exit 0
