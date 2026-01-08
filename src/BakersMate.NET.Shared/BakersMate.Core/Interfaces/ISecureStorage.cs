using System.Threading.Tasks;
using BakersMate.Core.Models.Authentication;

namespace BakersMate.Core.Interfaces;

/// <summary>
/// Platform-agnostic interface for secure storage of sensitive data
/// </summary>
public interface ISecureStorage
{
    /// <summary>
    /// Save authentication token
    /// </summary>
    /// <param name="token">Authentication token</param>
    Task SaveTokenAsync(string token);

    /// <summary>
    /// Retrieve authentication token
    /// </summary>
    /// <returns>Token string, or null if not found</returns>
    Task<string?> GetTokenAsync();

    /// <summary>
    /// Save user data
    /// </summary>
    /// <param name="user">User object to save</param>
    Task SaveUserAsync(User user);

    /// <summary>
    /// Retrieve user data
    /// </summary>
    /// <returns>User object, or null if not found</returns>
    Task<User?> GetUserAsync();

    /// <summary>
    /// Clear all stored data (logout)
    /// </summary>
    Task ClearAsync();
}
