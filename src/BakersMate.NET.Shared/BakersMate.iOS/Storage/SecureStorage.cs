using System.Text.Json;
using System.Threading.Tasks;
using Foundation;
using BakersMate.Core.Interfaces;
using BakersMate.Core.Models.Authentication;

namespace BakersMate.iOS.Storage;

/// <summary>
/// iOS implementation of secure storage using NSUserDefaults
/// </summary>
public class SecureStorage : ISecureStorage
{
    private const string KeyToken = "auth_token";
    private const string KeyUser = "user_data";

    private readonly NSUserDefaults _defaults;
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>
    /// Initialize SecureStorage with NSUserDefaults
    /// </summary>
    public SecureStorage()
    {
        _defaults = NSUserDefaults.StandardUserDefaults;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = false
        };
    }

    /// <summary>
    /// Save authentication token
    /// </summary>
    public Task SaveTokenAsync(string token)
    {
        _defaults.SetString(token, KeyToken);
        _defaults.Synchronize();
        return Task.CompletedTask;
    }

    /// <summary>
    /// Retrieve authentication token
    /// </summary>
    public Task<string?> GetTokenAsync()
    {
        var token = _defaults.StringForKey(KeyToken);
        return Task.FromResult(string.IsNullOrEmpty(token) ? null : token);
    }

    /// <summary>
    /// Save user data as JSON
    /// </summary>
    public Task SaveUserAsync(User user)
    {
        var json = JsonSerializer.Serialize(user, _jsonOptions);
        _defaults.SetString(json, KeyUser);
        _defaults.Synchronize();
        return Task.CompletedTask;
    }

    /// <summary>
    /// Retrieve user data from JSON
    /// </summary>
    public Task<User?> GetUserAsync()
    {
        var json = _defaults.StringForKey(KeyUser);
        if (string.IsNullOrEmpty(json))
        {
            return Task.FromResult<User?>(null);
        }

        try
        {
            var user = JsonSerializer.Deserialize<User>(json, _jsonOptions);
            return Task.FromResult(user);
        }
        catch (JsonException)
        {
            return Task.FromResult<User?>(null);
        }
    }

    /// <summary>
    /// Clear all stored data
    /// </summary>
    public Task ClearAsync()
    {
        _defaults.RemoveObject(KeyToken);
        _defaults.RemoveObject(KeyUser);
        _defaults.Synchronize();
        return Task.CompletedTask;
    }
}
