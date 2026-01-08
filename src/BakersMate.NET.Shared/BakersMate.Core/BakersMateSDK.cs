using System;
using BakersMate.Core.Interfaces;
using BakersMate.Core.Network;
using BakersMate.Core.Services;

namespace BakersMate.Core;

/// <summary>
/// Main SDK class providing unified access to all BakersMate services
/// </summary>
public class BakersMateSDK : IDisposable
{
    private readonly ApiClient _apiClient;
    private bool _disposed;

    /// <summary>
    /// Authentication service for user registration, login, and password management
    /// </summary>
    public AuthService Auth { get; }

    /// <summary>
    /// Order service for managing orders with CRUD operations and status management
    /// </summary>
    public OrderService Orders { get; }

    /// <summary>
    /// Product service for managing products with CRUD operations and filtering
    /// </summary>
    public ProductService Products { get; }

    /// <summary>
    /// Capacity service for managing user capacity settings
    /// </summary>
    public CapacityService Capacity { get; }

    /// <summary>
    /// Initialize BakersMateSDK with API base URL and secure storage
    /// </summary>
    /// <param name="baseUrl">Base URL of the BakersMate API</param>
    /// <param name="secureStorage">Platform-specific secure storage implementation</param>
    public BakersMateSDK(string baseUrl, ISecureStorage secureStorage)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new ArgumentException("Base URL cannot be null or empty", nameof(baseUrl));
        }

        if (secureStorage == null)
        {
            throw new ArgumentNullException(nameof(secureStorage));
        }

        // Create token provider adapter that wraps the secure storage
        var tokenProvider = new StorageTokenProvider(secureStorage);

        // Create API client with token provider
        _apiClient = new ApiClient(baseUrl, tokenProvider: tokenProvider);

        // Initialize all services
        Auth = new AuthService(_apiClient, secureStorage);
        Orders = new OrderService(_apiClient);
        Products = new ProductService(_apiClient);
        Capacity = new CapacityService(_apiClient);
    }

    /// <summary>
    /// Initialize BakersMateSDK with custom HttpClient, API base URL, and secure storage
    /// </summary>
    /// <param name="baseUrl">Base URL of the BakersMate API</param>
    /// <param name="httpClient">Custom HttpClient instance</param>
    /// <param name="secureStorage">Platform-specific secure storage implementation</param>
    public BakersMateSDK(string baseUrl, System.Net.Http.HttpClient httpClient, ISecureStorage secureStorage)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new ArgumentException("Base URL cannot be null or empty", nameof(baseUrl));
        }

        if (httpClient == null)
        {
            throw new ArgumentNullException(nameof(httpClient));
        }

        if (secureStorage == null)
        {
            throw new ArgumentNullException(nameof(secureStorage));
        }

        // Create token provider adapter that wraps the secure storage
        var tokenProvider = new StorageTokenProvider(secureStorage);

        // Create API client with custom HttpClient and token provider
        _apiClient = new ApiClient(baseUrl, httpClient, tokenProvider);

        // Initialize all services
        Auth = new AuthService(_apiClient, secureStorage);
        Orders = new OrderService(_apiClient);
        Products = new ProductService(_apiClient);
        Capacity = new CapacityService(_apiClient);
    }

    /// <summary>
    /// Dispose of resources
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Protected dispose method
    /// </summary>
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _apiClient?.Dispose();
            }
            _disposed = true;
        }
    }

    /// <summary>
    /// Token provider adapter that wraps ISecureStorage to implement ITokenProvider
    /// </summary>
    private class StorageTokenProvider : ITokenProvider
    {
        private readonly ISecureStorage _storage;

        public StorageTokenProvider(ISecureStorage storage)
        {
            _storage = storage;
        }

        public async System.Threading.Tasks.Task<string?> GetTokenAsync()
        {
            return await _storage.GetTokenAsync();
        }
    }
}
