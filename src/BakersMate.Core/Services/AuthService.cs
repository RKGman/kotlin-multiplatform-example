using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BakersMate.Data;
using BakersMate.Domain.DTOs;
using BakersMate.Domain.Entities;
using BakersMate.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace BakersMate.Core.Services;

public class AuthService : IAuthService
{
    private readonly BakersMateDbContext _context;
    private readonly string _jwtSecret;
    private readonly string _jwtIssuer;
    private readonly string _jwtAudience;
    private readonly int _jwtExpiryHours;

    public AuthService(
        BakersMateDbContext context,
        string jwtSecret,
        string jwtIssuer,
        string jwtAudience,
        int jwtExpiryHours = 24)
    {
        _context = context;
        _jwtSecret = jwtSecret;
        _jwtIssuer = jwtIssuer;
        _jwtAudience = jwtAudience;
        _jwtExpiryHours = jwtExpiryHours;
    }

    public async Task<ApiResponse<RegisterResponse>> RegisterAsync(RegisterRequest request)
    {
        try
        {
            // Check if email already exists
            if (await EmailExistsAsync(request.Email))
            {
                return ApiResponse<RegisterResponse>.ErrorResponse(
                    "Email address is already registered",
                    new List<string> { "An account with this email already exists" }
                );
            }

            // Hash the password
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // Create new user
            var user = new User
            {
                UserId = Guid.NewGuid(),
                Email = request.Email.ToLower().Trim(),
                PasswordHash = passwordHash,
                CreatedDate = DateTime.UtcNow,
                IsActive = true,
                IsEmailConfirmed = false,
                FailedLoginAttempts = 0
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Generate JWT token
            var token = GenerateJwtToken(user.UserId, user.Email, _jwtExpiryHours);

            var response = new RegisterResponse
            {
                UserId = user.UserId,
                Email = user.Email,
                Token = token,
                Message = "Registration successful"
            };

            return ApiResponse<RegisterResponse>.SuccessResponse(response, "User registered successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<RegisterResponse>.ErrorResponse(
                "An error occurred during registration",
                new List<string> { ex.Message }
            );
        }
    }

    public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
    {
        try
        {
            // Find user by email
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower().Trim());

            if (user == null)
            {
                return ApiResponse<LoginResponse>.ErrorResponse(
                    "Invalid email or password",
                    new List<string> { "The email or password you entered is incorrect" }
                );
            }

            // Check if account is inactive
            if (!user.IsActive)
            {
                return ApiResponse<LoginResponse>.ErrorResponse(
                    "Account is inactive",
                    new List<string> { "Your account has been deactivated. Please contact support." }
                );
            }

            // Check if account is locked out
            if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTime.UtcNow)
            {
                var remainingMinutes = (int)(user.LockoutEnd.Value - DateTime.UtcNow).TotalMinutes;
                return ApiResponse<LoginResponse>.ErrorResponse(
                    "Account is locked",
                    new List<string> { $"Your account is locked due to multiple failed login attempts. Please try again in {remainingMinutes} minutes." }
                );
            }

            // Verify password
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

            if (!isPasswordValid)
            {
                // Increment failed login attempts
                user.FailedLoginAttempts++;

                // Lock account if 5 or more failed attempts
                if (user.FailedLoginAttempts >= 5)
                {
                    user.LockoutEnd = DateTime.UtcNow.AddMinutes(15);
                    await _context.SaveChangesAsync();

                    return ApiResponse<LoginResponse>.ErrorResponse(
                        "Account locked",
                        new List<string> { "Your account has been locked for 15 minutes due to multiple failed login attempts." }
                    );
                }

                await _context.SaveChangesAsync();

                return ApiResponse<LoginResponse>.ErrorResponse(
                    "Invalid email or password",
                    new List<string> { "The email or password you entered is incorrect" }
                );
            }

            // Successful login - reset failed attempts and lockout
            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;
            user.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Generate JWT token with appropriate expiry
            // Remember Me: 30 days, otherwise: default hours from config
            int expiryHours = request.RememberMe ? 720 : _jwtExpiryHours; // 720 hours = 30 days
            var token = GenerateJwtToken(user.UserId, user.Email, expiryHours);

            var response = new LoginResponse
            {
                UserId = user.UserId,
                Email = user.Email,
                Token = token,
                ExpiresInHours = expiryHours,
                Message = "Login successful"
            };

            return ApiResponse<LoginResponse>.SuccessResponse(response, "User logged in successfully");
        }
        catch (Exception ex)
        {
            return ApiResponse<LoginResponse>.ErrorResponse(
                "An error occurred during login",
                new List<string> { ex.Message }
            );
        }
    }

    public async Task<ApiResponse<ForgotPasswordResponse>> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        try
        {
            // Find user by email
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower().Trim());

            // For security, always return success message even if email doesn't exist
            // This prevents user enumeration attacks
            if (user == null)
            {
                return ApiResponse<ForgotPasswordResponse>.SuccessResponse(
                    new ForgotPasswordResponse
                    {
                        Message = "If an account with that email exists, a password reset link has been sent."
                    },
                    "Password reset initiated"
                );
            }

            // Check if account is active
            if (!user.IsActive)
            {
                return ApiResponse<ForgotPasswordResponse>.SuccessResponse(
                    new ForgotPasswordResponse
                    {
                        Message = "If an account with that email exists, a password reset link has been sent."
                    },
                    "Password reset initiated"
                );
            }

            // Generate secure reset token (GUID)
            var resetToken = Guid.NewGuid().ToString();

            // Store token and expiry (1 hour from now)
            user.PasswordResetToken = resetToken;
            user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(1);
            user.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // NOTE: In production, the reset token should be sent via email only
            // For testing without email infrastructure, we return it in the response
            var response = new ForgotPasswordResponse
            {
                Message = "If an account with that email exists, a password reset link has been sent.",
                ResetToken = resetToken, // Remove this in production
                TokenExpiry = user.PasswordResetTokenExpiry // Remove this in production
            };

            return ApiResponse<ForgotPasswordResponse>.SuccessResponse(
                response,
                "Password reset initiated"
            );
        }
        catch (Exception ex)
        {
            return ApiResponse<ForgotPasswordResponse>.ErrorResponse(
                "An error occurred while processing your request",
                new List<string> { ex.Message }
            );
        }
    }

    public async Task<ApiResponse<ResetPasswordResponse>> ResetPasswordAsync(ResetPasswordRequest request)
    {
        try
        {
            // Find user by reset token
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.PasswordResetToken == request.Token);

            if (user == null)
            {
                return ApiResponse<ResetPasswordResponse>.ErrorResponse(
                    "Invalid reset token",
                    new List<string> { "The password reset link is invalid or has already been used." }
                );
            }

            // Check if token has expired
            if (!user.PasswordResetTokenExpiry.HasValue || user.PasswordResetTokenExpiry.Value < DateTime.UtcNow)
            {
                return ApiResponse<ResetPasswordResponse>.ErrorResponse(
                    "Reset token expired",
                    new List<string> { "The password reset link has expired. Please request a new one." }
                );
            }

            // Check if account is active
            if (!user.IsActive)
            {
                return ApiResponse<ResetPasswordResponse>.ErrorResponse(
                    "Account is inactive",
                    new List<string> { "Your account has been deactivated. Please contact support." }
                );
            }

            // Hash the new password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

            // Invalidate the reset token
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpiry = null;

            // Reset failed login attempts and lockout (in case account was locked)
            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;

            // Update timestamp
            user.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Automatically log user in by generating JWT token
            var token = GenerateJwtToken(user.UserId, user.Email, _jwtExpiryHours);

            var response = new ResetPasswordResponse
            {
                UserId = user.UserId,
                Email = user.Email,
                Token = token,
                ExpiresInHours = _jwtExpiryHours,
                Message = "Password reset successful"
            };

            return ApiResponse<ResetPasswordResponse>.SuccessResponse(
                response,
                "Password has been reset successfully"
            );
        }
        catch (Exception ex)
        {
            return ApiResponse<ResetPasswordResponse>.ErrorResponse(
                "An error occurred while resetting your password",
                new List<string> { ex.Message }
            );
        }
    }

    public async Task<ApiResponse<LogoutResponse>> LogoutAsync(string token)
    {
        try
        {
            // Validate and parse the JWT token
            var tokenHandler = new JwtSecurityTokenHandler();

            if (!tokenHandler.CanReadToken(token))
            {
                return ApiResponse<LogoutResponse>.ErrorResponse(
                    "Invalid token",
                    new List<string> { "The provided token is not a valid JWT token" }
                );
            }

            var jwtToken = tokenHandler.ReadJwtToken(token);

            // Extract the JTI (JWT ID) claim
            var jtiClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti);
            if (jtiClaim == null)
            {
                return ApiResponse<LogoutResponse>.ErrorResponse(
                    "Invalid token",
                    new List<string> { "Token does not contain a valid JTI claim" }
                );
            }

            // Extract the user ID claim
            // Try multiple claim types as JWT tokens may use different formats
            var userIdClaim = jwtToken.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.NameIdentifier ||
                c.Type == "nameid" ||
                c.Type == JwtRegisteredClaimNames.Sub ||
                c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");

            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return ApiResponse<LogoutResponse>.ErrorResponse(
                    "Invalid token",
                    new List<string> { "Token does not contain a valid user ID" }
                );
            }

            // Get the token expiration time
            var expiresAt = jwtToken.ValidTo;

            // Check if token is already expired
            if (expiresAt < DateTime.UtcNow)
            {
                // Token is already expired, no need to blacklist
                return ApiResponse<LogoutResponse>.SuccessResponse(
                    new LogoutResponse { Message = "Logout successful" },
                    "User logged out successfully"
                );
            }

            // Check if token is already blacklisted
            var existingBlacklistedToken = await _context.BlacklistedTokens
                .FirstOrDefaultAsync(bt => bt.TokenJti == jtiClaim.Value);

            if (existingBlacklistedToken != null)
            {
                // Token is already blacklisted (user already logged out)
                return ApiResponse<LogoutResponse>.SuccessResponse(
                    new LogoutResponse { Message = "Logout successful" },
                    "User logged out successfully"
                );
            }

            // Add token to blacklist
            var blacklistedToken = new BlacklistedToken
            {
                Id = Guid.NewGuid(),
                TokenJti = jtiClaim.Value,
                UserId = userId,
                BlacklistedAt = DateTime.UtcNow,
                ExpiresAt = expiresAt
            };

            _context.BlacklistedTokens.Add(blacklistedToken);
            await _context.SaveChangesAsync();

            var response = new LogoutResponse
            {
                Message = "Logout successful"
            };

            return ApiResponse<LogoutResponse>.SuccessResponse(
                response,
                "User logged out successfully"
            );
        }
        catch (Exception ex)
        {
            return ApiResponse<LogoutResponse>.ErrorResponse(
                "An error occurred during logout",
                new List<string> { ex.Message }
            );
        }
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Users
            .AnyAsync(u => u.Email.ToLower() == email.ToLower().Trim());
    }

    public string GenerateJwtToken(Guid userId, string email, int expiryHours)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_jwtSecret);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            }),
            Expires = DateTime.UtcNow.AddHours(expiryHours),
            Issuer = _jwtIssuer,
            Audience = _jwtAudience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
