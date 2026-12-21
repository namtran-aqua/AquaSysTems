using AquaSolution.Client.Common;
using AquaSolution.Client.Services;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.Menus;
using AquaSolution.Shared.UserManagements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.JSInterop;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Claims;

namespace AquaSolution.Client.Shared
{
    public partial class MainLayout : IDisposable
    {
        private ClaimsPrincipal user;
        private UserDto? userDto { get; set; }
        [Inject] private HttpClient Http { get; set; } = default!;
        [Inject] private PermissionService PermissionService { get; set; } = default!;
        [Inject] private ItsmRealtimeClientService Realtime { get; set; } = default!;
        [Inject] private IJSRuntime JS { get; set; } = default!;
        [Inject] NavigationManager NavigationManager { get; set; }
        private IDisposable? _menuRealtimeSub;
        private CurrentUserInfo? CurrentUser;
        [CascadingParameter] private Task<AuthenticationState> authenticationStateTask { get; set; }
        List<MenuDto>? menu = new();
        private System.Timers.Timer? _timer;
        private bool _isSidebarCollapsed = false;
        private DotNetObjectReference<MainLayout>? _authSyncDotNetRef;
        private string? _activeToken;
        private bool _isSyncingAuth = false;

        private void ToggleSidebar() => _isSidebarCollapsed = !_isSidebarCollapsed;

        protected override async Task OnInitializedAsync()
        {
            _timer = new System.Timers.Timer(60000); // chạy mỗi 1 phút
            _timer.Elapsed += async (_, _) => await CheckTokenExpired();
            _timer.Start();

            _menuRealtimeSub = Realtime.Subscribe(async () =>
            {
                var token = await GetCurrentStoredTokenAsync();
                if (!string.IsNullOrEmpty(token))
                {
                    PermissionService.InvalidateCache();
                    await LoadAuthenticationState();
                    await InvokeAsync(StateHasChanged);
                }
            }, ItsmRealtimeTopics.Menus);
            await LoadAuthenticationState();
            Auth.AuthenticationStateChanged += OnAuthenticationStateChanged;
            NavigationManager.LocationChanged += OnLocationChanged;
        }

        private async void OnLocationChanged(object? sender, LocationChangedEventArgs e)
        {
            try
            {
                if (CurrentUser == null || CurrentUser.UserId == Guid.Empty) return;

                var rel = NavigationManager.ToBaseRelativePath(e.Location);
                var cleanRel = rel.Split('?', '#')[0].Trim('/');
                var path = "/" + cleanRel.ToLowerInvariant();

                if (path == "/" || path.StartsWith("/login") || path.StartsWith("/logout")) return;

                var storageKey = $"itsm_home_usage_{CurrentUser.UserId}";
                var usage = await _localStorage.GetItemAsync<Dictionary<string, int>>(storageKey)
                    ?? new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                usage[path] = usage.TryGetValue(path, out var count) ? count + 1 : 1;
                await _localStorage.SetItemAsync(storageKey, usage);
            }
            catch { }
        }

        private async Task CheckTokenExpired()
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");
            if (string.IsNullOrEmpty(token))
            {
                token = await _sessionStorage.GetItemAsync<string>("authToken");
            }
            if (string.IsNullOrEmpty(token)) return;

            JwtSecurityToken jwt;
            try
            {
                jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
            }
            catch
            {
                await LogoutUser();
                return;
            }

            if (DateTime.UtcNow >= jwt.ValidTo)
            {
                await LogoutUser();
            }
        }

        private async Task LogoutUser()
        {
            _activeToken = null;
            PermissionService.InvalidateCache();
            _ = Realtime.StopAsync();
            await _localStorage.RemoveItemAsync("authToken");
            await _sessionStorage.RemoveItemAsync("authToken");
            if (Auth is CustomAuthenticationStateProvider customAuth)
            {
                customAuth.MarkUserAsLoggedOut();
            }
            NavigationManager.NavigateTo($"{NavigationManager.BaseUri}login");
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                try
                {
                    _authSyncDotNetRef = DotNetObjectReference.Create(this);
                    await JS.InvokeVoidAsync("authSync.register", _authSyncDotNetRef);
                }
                catch { }
            }
        }

        private async Task<string?> GetCurrentStoredTokenAsync()
        {
            string? token = null;
            try
            {
                token = await _localStorage.GetItemAsync<string>("authToken");
            }
            catch
            {
                try
                {
                    var raw = await JS.InvokeAsync<string?>("localStorage.getItem", "authToken");
                    token = string.IsNullOrWhiteSpace(raw) ? null : raw.Trim().Trim('"');
                }
                catch { }
            }

            if (!string.IsNullOrWhiteSpace(token))
            {
                try { await _sessionStorage.SetItemAsync("authToken", token); } catch { }
                return token;
            }

            try { return await _sessionStorage.GetItemAsync<string>("authToken"); }
            catch { return null; }
        }

        [JSInvokable]
        public async Task OnBrowserAuthChanged()
        {
            if (_isSyncingAuth) return;
            _isSyncingAuth = true;
            try
            {
                var token = await GetCurrentStoredTokenAsync();
                if (string.Equals(token, _activeToken, StringComparison.Ordinal))
                    return;

                var currentUri = NavigationManager.Uri;
                bool isPublicPage = currentUri.Contains("/login", StringComparison.OrdinalIgnoreCase) ||
                                    currentUri.Contains("feedback-form", StringComparison.OrdinalIgnoreCase);

                if (string.IsNullOrWhiteSpace(token) || token.Count(c => c == '.') != 2)
                {
                    if (CurrentUser != null || !string.IsNullOrWhiteSpace(_activeToken))
                    {
                        _activeToken = null;
                        CurrentUser = null;
                        userDto = null;
                        menu = new();
                        PermissionService.InvalidateCache();
                        try { await _sessionStorage.RemoveItemAsync("authToken"); } catch { }
                        if (Auth is CustomAuthenticationStateProvider customAuthOut)
                        {
                            customAuthOut.MarkUserAsLoggedOut();
                        }
                        if (!isPublicPage)
                        {
                            NavigationManager.NavigateTo($"{NavigationManager.BaseUri}login");
                        }
                        await InvokeAsync(StateHasChanged);
                    }
                    return;
                }

                JwtSecurityToken jwt;
                try
                {
                    jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
                }
                catch
                {
                    return;
                }

                if (jwt.ValidTo < DateTime.UtcNow)
                {
                    await LogoutUser();
                    return;
                }

                var previousUserId = CurrentUser?.UserId ?? Guid.Empty;
                var newUserIdStr = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                Guid.TryParse(newUserIdStr, out var newUserId);

                PermissionService.InvalidateCache();

                if (previousUserId != Guid.Empty && newUserId != Guid.Empty && previousUserId != newUserId)
                {
                    NavigationManager.NavigateTo(NavigationManager.Uri, forceLoad: true);
                    return;
                }

                _activeToken = token;
                if (Auth is CustomAuthenticationStateProvider customAuthIn)
                {
                    var name = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value ?? string.Empty;
                    customAuthIn.MarkUserAsAuthenticated(name, jwt.Claims.ToList());
                }

                // MarkUserAsAuthenticated kích hoạt OnAuthenticationStateChanged -> tự nạp lại user/menu,
                // không gọi LoadAuthenticationState() thủ công để tránh gọi API hai lần.
                await InvokeAsync(StateHasChanged);
            }
            catch { }
            finally
            {
                _isSyncingAuth = false;
            }
        }

        private void Home()
        {
            var baseUri = NavigationManager.BaseUri.TrimEnd('/');
            NavigationManager.NavigateTo($"{baseUri}/");
            //NavigationManager.NavigateTo(" ");
        }

        private async void OnAuthenticationStateChanged(Task<AuthenticationState> task)
        {
            await LoadAuthenticationState();
            StateHasChanged();
        }

        private async Task LoadAuthenticationState()
        {
            _activeToken = await GetCurrentStoredTokenAsync();
            var authState = await Auth.GetAuthenticationStateAsync();
            user = authState.User;

            if (user.Identity?.IsAuthenticated == true)
            {
                var userIdStr = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                Guid.TryParse(userIdStr, out var userId);

                CurrentUser = new CurrentUserInfo
                {
                    UserId = userId,
                    FullName = user.FindFirst(ClaimTypes.Name)?.Value ?? "",
                    Email = user.FindFirst(ClaimTypes.Email)?.Value ?? "",
                    Roles = user.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList(),
                    Permissions = user.FindAll("permission").Select(p => p.Value).ToList()
                };

                try
                {
                    userDto = await Http.GetFromJsonAsync<UserDto>($"api/user/get-curernUser/{CurrentUser.UserId}");
                    var isAdmin = (userDto?.Roles?.Any(r => string.Equals(r.Name, "Admin", StringComparison.OrdinalIgnoreCase)) ?? false)
                        || CurrentUser.Roles.Any(r => string.Equals(r, "Admin", StringComparison.OrdinalIgnoreCase));
                    if (isAdmin)
                        menu = await Http.GetFromJsonAsync<List<MenuDto>>($"api/Menu/GetAllMenu?includeInactive=false");
                    else
                        menu = await Http.GetFromJsonAsync<List<MenuDto>>($"api/Menu/GetMenu/{userId}");

                    await Realtime.EnsureStartedAsync();
                }
                catch { }
            }
            else
            {
                CurrentUser = null;
            }
        }
        public void Dispose()
        {
            _menuRealtimeSub?.Dispose();
            Auth.AuthenticationStateChanged -= OnAuthenticationStateChanged;
            NavigationManager.LocationChanged -= OnLocationChanged;
            _timer?.Stop();
            _timer?.Dispose();
            try
            {
                _ = JS.InvokeVoidAsync("authSync.unregister");
            }
            catch { }
            _authSyncDotNetRef?.Dispose();
        }

        private string GetLink(string url)
        {
            var basePath = NavigationManager.BaseUri.TrimEnd('/');
            return $"{basePath}{url}";
        }
        //private string[] openKeys = Array.Empty<string>();

        //private void OnOpenChange(string[] keys)
        //{
        //    if (keys.Length == 0)
        //    {
        //        openKeys = Array.Empty<string>();
        //        return;
        //    }

        //    // Nếu menu mới mở khác với menu hiện tại thì chỉ mở menu mới
        //    var newlyOpened = keys.Except(openKeys).LastOrDefault();

        //    if (newlyOpened != null)
        //        openKeys = new[] { newlyOpened };
        //}

    }
}

