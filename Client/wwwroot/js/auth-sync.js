// Đồng bộ phiên đăng nhập giữa ITSM và InternalPortal (cùng localStorage["authToken"]).
(function () {
    var handler = null;

    function readValidToken() {
        try {
            var raw = localStorage.getItem('authToken');
            if (!raw) return null;
            var token = raw.trim();
            if (token.length >= 2 && token.charAt(0) === '"' && token.charAt(token.length - 1) === '"') {
                token = token.substring(1, token.length - 1);
            }
            var parts = token.split('.');
            if (parts.length !== 3) return null;
            var payload = JSON.parse(atob(parts[1].replace(/-/g, '+').replace(/_/g, '/')));
            if (payload.exp && payload.exp * 1000 <= Date.now()) return null;
            return token;
        } catch (e) {
            return null;
        }
    }

    // Đang đứng ở trang /login của ITSM mà bên Portal vừa đăng nhập -> tự vào hệ thống (giữ returnUrl nếu có).
    function redirectIfLoggedInOnLoginPage() {
        var path = (window.location.pathname || '').toLowerCase().replace(/\/+$/, '');
        if (path.endsWith('/login') && readValidToken()) {
            var targetUrl = document.baseURI;
            try {
                var params = new URLSearchParams(window.location.search);
                var rawReturn = (params.get('returnUrl') || '').trim().replace(/^\/+/, '');
                if (rawReturn &&
                    !/^(https?:)?\/\//i.test(rawReturn) &&
                    !rawReturn.toLowerCase().startsWith('login')) {
                    targetUrl = document.baseURI + rawReturn;
                }
            } catch (e) { }
            window.location.replace(targetUrl);
        }
    }

    window.addEventListener('storage', function (e) {
        if (e.key === 'authToken') redirectIfLoggedInOnLoginPage();
    });
    window.addEventListener('focus', redirectIfLoggedInOnLoginPage);

    window.authSync = {
        register: function (dotNetRef) {
            window.authSync.unregister();
            handler = function (e) {
                if (!e || e.type === 'focus' || e.key === 'authToken') {
                    try {
                        dotNetRef.invokeMethodAsync('OnBrowserAuthChanged').catch(function () { });
                    } catch (err) { }
                }
            };
            window.addEventListener('storage', handler);
            window.addEventListener('focus', handler);
        },
        unregister: function () {
            if (handler) {
                window.removeEventListener('storage', handler);
                window.removeEventListener('focus', handler);
                handler = null;
            }
        }
    };
})();
