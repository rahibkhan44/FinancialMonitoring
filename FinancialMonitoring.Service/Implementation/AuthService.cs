using FinancialMonitoring.Core.DTOs;
using FinancialMonitoring.Core.Models;
using FinancialMonitoring.Data.DB;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialMonitoring.Service.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private User? _currentUser;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public User? CurrentUser => _currentUser;

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                await EnsureAdminUserExists();

                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower() || 
                                             u.Username.ToLower() == request.Email.ToLower());

                if (user == null)
                {
                    System.Diagnostics.Debug.WriteLine($"[LOGIN] User not found for email: {request.Email}");
                    System.Diagnostics.Debug.WriteLine($"[LOGIN] Total users in DB: {await _context.Users.CountAsync()}");
                    return new LoginResponse
                    {
                        Success = false,
                        Message = $"User not found for email: {request.Email}"
                    };
                }

                if (!user.IsActive)
                {
                    System.Diagnostics.Debug.WriteLine($"[LOGIN] User {user.Email} is not active");
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "User account is not active"
                    };
                }

                if (string.IsNullOrEmpty(user.PasswordHash))
                {
                    System.Diagnostics.Debug.WriteLine($"[LOGIN] User {user.Email} has no password hash");
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "User account has no password set"
                    };
                }

                Console.WriteLine($"[LOGIN] Verifying password for user: {user.Email}");
                Console.WriteLine($"[LOGIN] Password hash from DB: {user.PasswordHash}");
                Console.WriteLine($"[LOGIN] Password to verify: '{request.Password}'");
                Console.WriteLine($"[LOGIN] Password length: {request.Password?.Length ?? 0}");
                
                System.Diagnostics.Debug.WriteLine($"[LOGIN] Verifying password for user: {user.Email}");
                System.Diagnostics.Debug.WriteLine($"[LOGIN] Password hash from DB: {user.PasswordHash}");
                System.Diagnostics.Debug.WriteLine($"[LOGIN] Password to verify: '{request.Password}'");
                System.Diagnostics.Debug.WriteLine($"[LOGIN] Password length: {request.Password?.Length ?? 0}");
                
                bool passwordValid = false;
                try
                {
                    passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
                    Console.WriteLine($"[LOGIN] Password verification result: {passwordValid}");
                    System.Diagnostics.Debug.WriteLine($"[LOGIN] Password verification result: {passwordValid}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[LOGIN] BCrypt verification error: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"[LOGIN] BCrypt verification error: {ex.Message}");
                    return new LoginResponse
                    {
                        Success = false,
                        Message = $"Password verification error: {ex.Message}"
                    };
                }

                if (!passwordValid)
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "Invalid password - verification failed"
                    };
                }

                // Update last login
                user.LastLoginAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _currentUser = user;

                return new LoginResponse
                {
                    Success = true,
                    Message = "Login successful",
                    User = new UserDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Role = user.Role
                    },
                    Token = GenerateToken(user) // Simple token for now
                };
            }
            catch (Exception ex)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                };
            }
        }

        public async Task<LoginResponse> RegisterAsync(RegisterRequest request)
        {
            try
            {
                // Check if user already exists
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

                if (existingUser != null)
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "User with this email already exists"
                    };
                }

                // Create new user
                var user = new User
                {
                    Email = request.Email,
                    Username = request.Email.Split('@')[0],
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    Role = UserRole.Viewer, // Default role
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                _currentUser = user;

                return new LoginResponse
                {
                    Success = true,
                    Message = "Registration successful",
                    User = new UserDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Role = user.Role
                    },
                    Token = GenerateToken(user)
                };
            }
            catch (Exception ex)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                };
            }
        }

        public Task<bool> ValidateTokenAsync(string token)
        {
            // Simple validation for now
            return Task.FromResult(!string.IsNullOrEmpty(token));
        }

        public Task LogoutAsync()
        {
            _currentUser = null;
            return Task.CompletedTask;
        }

        private string GenerateToken(User user)
        {
            return Convert.ToBase64String(
                System.Text.Encoding.UTF8.GetBytes($"{user.Id}:{user.Email}:{DateTime.UtcNow}")
            );
        }

        private async Task EnsureAdminUserExists()
        {
            var adminExists = await _context.Users.AnyAsync(u => u.Email == "admin@noras.com");
            System.Diagnostics.Debug.WriteLine($"[SEED] Admin user exists check: {adminExists}");
            
            if (!adminExists)
            {
                System.Diagnostics.Debug.WriteLine("[SEED] Creating admin user...");
                
                string adminPassword = "admin123";
                string adminPasswordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword);
                System.Diagnostics.Debug.WriteLine($"[SEED] Generated password hash: {adminPasswordHash}");
                
                var adminUser = new User
                {
                    Email = "admin@noras.com",
                    Username = "admin",
                    FirstName = "Admin",
                    LastName = "User",
                    PasswordHash = adminPasswordHash,
                    Role = UserRole.Admin,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(adminUser);
                await _context.SaveChangesAsync();
                
                bool testVerify = BCrypt.Net.BCrypt.Verify(adminPassword, adminPasswordHash);
                System.Diagnostics.Debug.WriteLine($"[SEED] Password verification test: {testVerify}");
                System.Diagnostics.Debug.WriteLine("[SEED] Admin user created successfully");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[SEED] Admin user already exists");
            }
        }
    }
}
