using FinancialMonitoring.Core.DTOs;
using FinancialMonitoring.Core.Models;

namespace FinancialMonitoring.Service.Implementation
{
    public class MockAuthService : IAuthService
    {
        private readonly Dictionary<string, (string firstName, string lastName, string password)> _users;
        
        public MockAuthService()
        {
            _users = new Dictionary<string, (string, string, string)>
            {
                { "test@example.com", ("John", "Doe", "password123") }
            };
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            await Task.Delay(500);
            
            if (_users.TryGetValue(request.Email.ToLower(), out var userData))
            {
                if (userData.password == request.Password)
                {
                    return new LoginResponse
                    {
                        Success = true,
                        Message = "Login successful",
                        User = new UserDto
                        {
                            Id = 1,
                            Email = request.Email,
                            FirstName = userData.firstName,
                            LastName = userData.lastName,
                            Role = UserRole.Viewer
                        },
                        Token = $"mock-token-{Guid.NewGuid()}"
                    };
                }
            }
            
            return new LoginResponse
            {
                Success = false,
                Message = "Invalid email or password"
            };
        }

        public async Task<LoginResponse> RegisterAsync(RegisterRequest request)
        {
            await Task.Delay(500);
            
            if (_users.ContainsKey(request.Email.ToLower()))
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "User with this email already exists"
                };
            }
            
            _users[request.Email.ToLower()] = (request.FirstName, request.LastName, request.Password);
            
            return new LoginResponse
            {
                Success = true,
                Message = "Registration successful! You can now sign in.",
                User = new UserDto
                {
                    Id = _users.Count,
                    Email = request.Email,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Role = UserRole.Viewer
                },
                Token = $"mock-token-{Guid.NewGuid()}"
            };
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            await Task.CompletedTask;
            return !string.IsNullOrEmpty(token) && token.StartsWith("mock-token-");
        }

        public async Task LogoutAsync()
        {
            await Task.CompletedTask;
        }
    }
}