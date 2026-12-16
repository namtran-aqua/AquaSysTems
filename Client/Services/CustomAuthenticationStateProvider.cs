using Blazored.LocalStorage;
using Blazored.SessionStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

public class CustomAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly ISessionStorageService _sessionStorage;
    private readonly ILocalStorageService _localStorage;
    private readonly NavigationManager _navigation;

    public CustomAuthenticationStateProvider(
        ISessionStorageService sessionStorage,
        ILocalStorageService localStorage,
        NavigationManager navigation)
    {
        _sessionStorage = sessionStorage;
        _localStorage = localStorage;
        _navigation = navigation;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _localStorage.GetItemAsync<string>("authToken");
        if (string.IsNullOrWhiteSpace(token))
        {
            token = await _sessionStorage.GetItemAsync<string>("authToken");
        }

        var currentUri = _navigation.Uri;

        bool isPublicPage = currentUri.Contains("/login", StringComparison.OrdinalIgnoreCase) ||
                            currentUri.Contains("feedback-form", StringComparison.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(token) || token.Count(c => c == '.') != 2)
        {
            if (!isPublicPage)
            {
                _navigation.NavigateTo(BuildLoginUrl(currentUri), forceLoad: false);
            }
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            if (jwt.ValidTo < DateTime.UtcNow)
            {
                await _localStorage.RemoveItemAsync("authToken");
                await _sessionStorage.RemoveItemAsync("authToken");
                if (!isPublicPage)
                {
                    _navigation.NavigateTo(BuildLoginUrl(currentUri), forceLoad: false);
                }
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            var identity = new ClaimsIdentity(jwt.Claims, "jwt");
            var user = new ClaimsPrincipal(identity);

            return new AuthenticationState(user);
        }
        catch
        {
            await _localStorage.RemoveItemAsync("authToken");
            await _sessionStorage.RemoveItemAsync("authToken");
            if (!isPublicPage)
            {
                _navigation.NavigateTo(BuildLoginUrl(currentUri), forceLoad: false);
            }
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }
    }

    private string BuildLoginUrl(string currentUri)
    {
        var relativePath = _navigation.ToBaseRelativePath(currentUri).TrimStart('/');
        var loginBase = $"{_navigation.BaseUri}login";
        if (string.IsNullOrWhiteSpace(relativePath) ||
            relativePath.StartsWith("login", StringComparison.OrdinalIgnoreCase))
        {
            return loginBase;
        }
        return $"{loginBase}?returnUrl={Uri.EscapeDataString(relativePath)}";
    }

    public void MarkUserAsAuthenticated(string username, List<Claim> claims)
    {
        var identity = new ClaimsIdentity(claims, "apiauth");
        var user = new ClaimsPrincipal(identity);

        var authState = new AuthenticationState(user);
        NotifyAuthenticationStateChanged(Task.FromResult(authState));
    }

    public void MarkUserAsLoggedOut()
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
    }
}
