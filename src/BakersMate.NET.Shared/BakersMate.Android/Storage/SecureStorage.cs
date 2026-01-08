using System.Text.Json;
using System.Threading.Tasks;
using Android.Content;
using BakersMate.Core.Interfaces;
using BakersMate.Core.Models.Authentication;

namespace BakersMate.Android.Storage;

/// <summary>
/// Android implementation of secure storage using SharedPreferences
/// </summary>
public class SecureStorage : ISecureStorage
{
    private const string PrefsName = "bakersmate_secure_storage";
    private const string KeyToken = "auth_token";
    private const string KeyUser = "user_data";

    private readonly ISharedPreferences _prefs;
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>
    /// Initialize SecureStorage with Android Context
    /// </summary>
    /// <param name="context">Android application context</param>
    public SecureStorage(Context context)
    {
        _prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private)
            ?? throw new System.InvalidOperationException("Failed to create SharedPreferences");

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
        var editor = _prefs.Edit();
        if (editor != null)
        {
            editor.PutString(KeyToken, token);
            editor.Apply();
        }
        return Task.CompletedTask;
    }

    /// <summary>
    /// Retrieve authentication token
    /// </summary>
    public Task<string?> GetTokenAsync()
    {
        var token = _prefs.GetString(KeyToken, null);
        return Task.FromResult(token);
    }

    /// <summary>
    /// Save user data as JSON
    /// </summary>
    public Task SaveUserAsync(User user)
    {
        var json = JsonSerializer.Serialize(user, _jsonOptions);
        var editor = _prefs.Edit();
        if (editor != null)
        {
            editor.PutString(KeyUser, json);
            editor.Apply();
        }
        return Task.CompletedTask;
    }

    /// <summary>
    /// Retrieve user data from JSON
    /// </summary>
    public Task<User?> GetUserAsync()
    {
        var json = _prefs.GetString(KeyUser, null);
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
        var editor = _prefs.Edit();
        if (editor != null)
        {
            editor.Clear();
            editor.Apply();
        }
        return Task.CompletedTask;
    }
}
