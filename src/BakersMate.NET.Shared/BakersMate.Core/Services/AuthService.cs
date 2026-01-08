using System;
using System.Threading.Tasks;
using BakersMate.Core.Interfaces;
using BakersMate.Core.Models.Authentication;
using BakersMate.Core.Models.Common;
using BakersMate.Core.Network;

namespace BakersMate.Core.Services;

/// <summary>
/// Authentication service for user registration, login, and password management
/// </summary>
public class AuthService
{
    private readonly ApiClient _apiClient;
    private readonly ISecureStorage _storage;
    private User? _currentUser;

    /// <summary>
    /// Event fired when the current user changes (login, logout, etc.)
    /// </summary>
    public event EventHandler<User?>? CurrentUserChanged;

    /// <summary>
    /// Gets the current authenticated user
    /// </summary>
    public User? CurrentUser => _currentUser;

    /// <summary>
    /// Gets whether a user is currently authenticated
    /// </summary>
    public bool IsAuthenticated => _currentUser != null && !string.IsNullOrEmpty(_currentUser.Token);

    /// <summary>
    /// Initialize AuthService with dependencies
    /// </summary>
    /// <param name="apiClient">API client for HTTP requests</param>
    /// <param name="storage">Secure storage for tokens and user data</param>
    public AuthService(ApiClient apiClient, ISecureStorage storage)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));

        // Load user from storage on initialization
        _ = InitializeAsync();
    }

    /// <summary>
    /// Initialize by loading user from storage
    /// </summary>
    private async Task InitializeAsync()
    {
        try
        {
            _currentUser = await _storage.GetUserAsync();
            OnCurrentUserChanged(_currentUser);
        }
        catch
        {
            // Ignore errors during initialization
            _currentUser = null;
        }
    }

    /// <summary>
    /// Register a new user account
    /// </summary>
    /// <param name="request">Registration request with email and password</param>
    /// <returns>API response with registration result</returns>
    public async Task<ApiResponse<RegisterResponse>> RegisterAsync(RegisterRequest request)
    {
        var response = await _apiClient.PostAsync<RegisterResponse>("/api/auth/register", request);

        if (response.Success && response.Data != null)
        {
            // Create user object from response
            var user = new User
            {
                UserId = response.Data.UserId,
                Email = response.Data.Email,
                Token = response.Data.Token
            };

            // Save authentication data
            await SaveAuthDataAsync(response.Data.Token, user);
        }

        return response;
    }

    /// <summary>
    /// Login with email and password
    /// </summary>
    /// <param name="request">Login request with credentials</param>
    /// <returns>API response with login result</returns>
    public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
    {
        var response = await _apiClient.PostAsync<LoginResponse>("/api/auth/login", request);

        if (response.Success && response.Data != null)
        {
            // Create user object from response
            var user = new User
            {
                UserId = response.Data.UserId,
                Email = response.Data.Email,
                Token = response.Data.Token
            };

            // Save authentication data
            await SaveAuthDataAsync(response.Data.Token, user);
        }

        return response;
    }

    /// <summary>
    /// Logout the current user
    /// </summary>
    /// <returns>API response with logout result</returns>
    public async Task<ApiResponse<LogoutResponse>> LogoutAsync()
    {
        // Call logout endpoint
        var response = await _apiClient.PostAsync<LogoutResponse>("/api/auth/logout", null);

        // Clear local data regardless of server response
        await ClearAuthDataAsync();

        return response;
    }

    /// <summary>
    /// Request password reset email
    /// </summary>
    /// <param name="request">Forgot password request with email</param>
    /// <returns>API response with forgot password result</returns>
    public async Task<ApiResponse<ForgotPasswordResponse>> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        return await _apiClient.PostAsync<ForgotPasswordResponse>("/api/auth/forgot-password", request);
    }

    /// <summary>
    /// Reset password with token from email
    /// </summary>
    /// <param name="request">Reset password request with token and new password</param>
    /// <returns>API response with reset password result</returns>
    public async Task<ApiResponse<ResetPasswordResponse>> ResetPasswordAsync(ResetPasswordRequest request)
    {
        return await _apiClient.PostAsync<ResetPasswordResponse>("/api/auth/reset-password", request);
    }

    /// <summary>
    /// Get the current authentication token
    /// </summary>
    /// <returns>Token string, or null if not authenticated</returns>
    public async Task<string?> GetCurrentTokenAsync()
    {
        return await _storage.GetTokenAsync();
    }

    /// <summary>
    /// Get the current user from storage
    /// </summary>
    /// <returns>User object, or null if not authenticated</returns>
    public async Task<User?> GetCurrentUserAsync()
    {
        return await _storage.GetUserAsync();
    }

    /// <summary>
    /// Refresh the current user from storage (useful after app restart)
    /// </summary>
    public async Task RefreshUserAsync()
    {
        _currentUser = await _storage.GetUserAsync();
        OnCurrentUserChanged(_currentUser);
    }

    /// <summary>
    /// Save authentication data to storage
    /// </summary>
    private async Task SaveAuthDataAsync(string token, User user)
    {
        await _storage.SaveTokenAsync(token);
        await _storage.SaveUserAsync(user);

        _currentUser = user;
        OnCurrentUserChanged(_currentUser);
    }

    /// <summary>
    /// Clear all authentication data
    /// </summary>
    private async Task ClearAuthDataAsync()
    {
        await _storage.ClearAsync();

        _currentUser = null;
        OnCurrentUserChanged(null);
    }

    /// <summary>
    /// Raise the CurrentUserChanged event
    /// </summary>
    private void OnCurrentUserChanged(User? user)
    {
        CurrentUserChanged?.Invoke(this, user);
    }
}
