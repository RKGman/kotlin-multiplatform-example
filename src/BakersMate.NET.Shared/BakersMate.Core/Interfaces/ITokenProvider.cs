using System.Threading.Tasks;

namespace BakersMate.Core.Interfaces;

/// <summary>
/// Interface for providing authentication tokens
/// </summary>
public interface ITokenProvider
{
    /// <summary>
    /// Get the current authentication token
    /// </summary>
    /// <returns>The token string, or null if not authenticated</returns>
    Task<string?> GetTokenAsync();
}
