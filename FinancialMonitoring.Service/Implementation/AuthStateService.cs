using FinancialMonitoring.Core.DTOs;

namespace FinancialMonitoring.Service.Implementation
{
    public class AuthStateService
    {
        private UserDto? _currentUser;
        private string? _token;

        public event Action? AuthStateChanged;

        public bool IsAuthenticated => _currentUser != null && !string.IsNullOrEmpty(_token);
        public UserDto? CurrentUser => _currentUser;
        public string? Token => _token;

        public void SetAuthState(UserDto user, string token)
        {
            _currentUser = user;
            _token = token;
            AuthStateChanged?.Invoke();
        }

        public void ClearAuthState()
        {
            _currentUser = null;
            _token = null;
            AuthStateChanged?.Invoke();
        }
    }
}