using AquaSolution.Shared.AuthModels;
using AquaSolution.Shared.Enum;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Json;
using System.Security.Claims;

namespace AquaSolution.Client.Common
{
    public class PermissionService : IDisposable
    {
        private readonly AuthenticationStateProvider _authStateProvider;
        private readonly HttpClient _http;

        private Guid? _cachedUserId;
        private bool _cachedIsAdmin;
        private HashSet<string>? _cachedPermissions;
        private Guid? _loadingUserId;
        private Task<UserPermissionSummaryDto?>? _loadingTask;

        public PermissionService(AuthenticationStateProvider authStateProvider, HttpClient http)
        {
            _authStateProvider = authStateProvider;
            _http = http;
            _authStateProvider.AuthenticationStateChanged += OnAuthenticationStateChanged;
        }

        private void OnAuthenticationStateChanged(Task<AuthenticationState> task)
        {
            InvalidateCache();
        }

        public void InvalidateCache()
        {
            _cachedUserId = null;
            _cachedIsAdmin = false;
            _cachedPermissions = null;
            _loadingUserId = null;
            _loadingTask = null;
        }

        private static Guid ExtractUserId(ClaimsPrincipal user)
        {
            var raw = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                      ?? user.FindFirst("nameid")?.Value
                      ?? user.FindFirst("sub")?.Value;
            return Guid.TryParse(raw, out var userId) ? userId : Guid.Empty;
        }

        private async Task<UserPermissionSummaryDto?> FetchPermissionsAsync(Guid userId)
        {
            try
            {
                return await _http.GetFromJsonAsync<UserPermissionSummaryDto>($"api/auth/permissions/{userId}");
            }
            catch
            {
                return null;
            }
        }

        private async Task<bool> EnsureLoadedAsync(Guid userId)
        {
            if (_cachedUserId == userId && _cachedPermissions != null)
                return true;

            if (_loadingTask == null || _loadingUserId != userId)
            {
                _loadingUserId = userId;
                _loadingTask = FetchPermissionsAsync(userId);
            }

            var currentTask = _loadingTask;
            var summary = await currentTask;

            if (summary != null)
            {
                _cachedUserId = userId;
                _cachedIsAdmin = summary.IsAdmin
                    || summary.Roles.Any(r => string.Equals(r, "Admin", StringComparison.OrdinalIgnoreCase));
                _cachedPermissions = new HashSet<string>(summary.Permissions, StringComparer.OrdinalIgnoreCase);

                if (ReferenceEquals(_loadingTask, currentTask))
                {
                    _loadingTask = null;
                    _loadingUserId = null;
                }
                return true;
            }

            if (ReferenceEquals(_loadingTask, currentTask))
            {
                _loadingTask = null;
                _loadingUserId = null;
            }
            return false;
        }

        public async Task<bool> HasPermissionAsync(Guid pageId, PermissionActionType action)
        {
            var authState = await _authStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            if (user.Identity?.IsAuthenticated != true)
                return false;

            var userId = ExtractUserId(user);
            if (userId != Guid.Empty && await EnsureLoadedAsync(userId))
            {
                if (_cachedIsAdmin)
                    return true;

                if (pageId == Guid.Empty)
                    return false;

                return _cachedPermissions!.Contains($"{pageId}:{action}");
            }

            if (user.IsInRole("Admin"))
                return true;

            if (pageId == Guid.Empty)
                return false;

            return user.Claims.Any(c =>
                c.Type == "permission" &&
                (string.Equals(c.Value, $"{pageId}:{action}", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(c.Value, $"{pageId}:{(int)action}", StringComparison.OrdinalIgnoreCase)));
        }

        public void Dispose()
        {
            _authStateProvider.AuthenticationStateChanged -= OnAuthenticationStateChanged;
        }
    }
}
