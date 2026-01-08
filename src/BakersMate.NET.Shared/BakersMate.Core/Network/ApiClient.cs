using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using BakersMate.Core.Interfaces;
using BakersMate.Core.Models.Common;

namespace BakersMate.Core.Network;

/// <summary>
/// HTTP client wrapper for making API requests
/// </summary>
public class ApiClient : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly ITokenProvider? _tokenProvider;
    private readonly JsonSerializerOptions _jsonOptions;
    private bool _disposed;

    /// <summary>
    /// Initialize ApiClient with base URL and optional token provider
    /// </summary>
    /// <param name="baseUrl">Base URL of the API</param>
    /// <param name="httpClient">HttpClient instance (optional, will create if not provided)</param>
    /// <param name="tokenProvider">Token provider for authentication (optional)</param>
    public ApiClient(string baseUrl, HttpClient? httpClient = null, ITokenProvider? tokenProvider = null)
    {
        _httpClient = httpClient ?? new HttpClient();
        _httpClient.BaseAddress = new Uri(baseUrl);
        _tokenProvider = tokenProvider;

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    /// <summary>
    /// Perform GET request
    /// </summary>
    /// <typeparam name="T">Response data type</typeparam>
    /// <param name="endpoint">API endpoint</param>
    /// <param name="queryParams">Optional query parameters</param>
    /// <returns>API response</returns>
    public async Task<ApiResponse<T>> GetAsync<T>(string endpoint, Dictionary<string, string>? queryParams = null)
    {
        try
        {
            var url = BuildUrl(endpoint, queryParams);
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            await AddAuthorizationHeaderAsync(request);

            var response = await _httpClient.SendAsync(request);
            return await ProcessResponseAsync<T>(response);
        }
        catch (Exception ex)
        {
            return CreateErrorResponse<T>(ex);
        }
    }

    /// <summary>
    /// Perform POST request
    /// </summary>
    /// <typeparam name="T">Response data type</typeparam>
    /// <param name="endpoint">API endpoint</param>
    /// <param name="body">Request body</param>
    /// <returns>API response</returns>
    public async Task<ApiResponse<T>> PostAsync<T>(string endpoint, object? body = null)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            await AddAuthorizationHeaderAsync(request);

            if (body != null)
            {
                var json = JsonSerializer.Serialize(body, _jsonOptions);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            var response = await _httpClient.SendAsync(request);
            return await ProcessResponseAsync<T>(response);
        }
        catch (Exception ex)
        {
            return CreateErrorResponse<T>(ex);
        }
    }

    /// <summary>
    /// Perform PUT request
    /// </summary>
    /// <typeparam name="T">Response data type</typeparam>
    /// <param name="endpoint">API endpoint</param>
    /// <param name="body">Request body</param>
    /// <returns>API response</returns>
    public async Task<ApiResponse<T>> PutAsync<T>(string endpoint, object body)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Put, endpoint);
            await AddAuthorizationHeaderAsync(request);

            var json = JsonSerializer.Serialize(body, _jsonOptions);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);
            return await ProcessResponseAsync<T>(response);
        }
        catch (Exception ex)
        {
            return CreateErrorResponse<T>(ex);
        }
    }

    /// <summary>
    /// Perform PATCH request
    /// </summary>
    /// <typeparam name="T">Response data type</typeparam>
    /// <param name="endpoint">API endpoint</param>
    /// <param name="body">Request body (optional)</param>
    /// <returns>API response</returns>
    public async Task<ApiResponse<T>> PatchAsync<T>(string endpoint, object? body = null)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Patch, endpoint);
            await AddAuthorizationHeaderAsync(request);

            if (body != null)
            {
                var json = JsonSerializer.Serialize(body, _jsonOptions);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            var response = await _httpClient.SendAsync(request);
            return await ProcessResponseAsync<T>(response);
        }
        catch (Exception ex)
        {
            return CreateErrorResponse<T>(ex);
        }
    }

    /// <summary>
    /// Perform DELETE request
    /// </summary>
    /// <typeparam name="T">Response data type</typeparam>
    /// <param name="endpoint">API endpoint</param>
    /// <returns>API response</returns>
    public async Task<ApiResponse<T>> DeleteAsync<T>(string endpoint)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, endpoint);
            await AddAuthorizationHeaderAsync(request);

            var response = await _httpClient.SendAsync(request);
            return await ProcessResponseAsync<T>(response);
        }
        catch (Exception ex)
        {
            return CreateErrorResponse<T>(ex);
        }
    }

    /// <summary>
    /// Add Authorization header if token is available
    /// </summary>
    private async Task AddAuthorizationHeaderAsync(HttpRequestMessage request)
    {
        if (_tokenProvider != null)
        {
            var token = await _tokenProvider.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }
    }

    /// <summary>
    /// Build URL with query parameters
    /// </summary>
    private string BuildUrl(string endpoint, Dictionary<string, string>? queryParams)
    {
        if (queryParams == null || queryParams.Count == 0)
        {
            return endpoint;
        }

        var queryString = new StringBuilder(endpoint);
        queryString.Append('?');

        var first = true;
        foreach (var param in queryParams)
        {
            if (!first)
            {
                queryString.Append('&');
            }
            queryString.Append($"{Uri.EscapeDataString(param.Key)}={Uri.EscapeDataString(param.Value)}");
            first = false;
        }

        return queryString.ToString();
    }

    /// <summary>
    /// Process HTTP response and deserialize to ApiResponse
    /// </summary>
    private async Task<ApiResponse<T>> ProcessResponseAsync<T>(HttpResponseMessage response)
    {
        var statusCode = (int)response.StatusCode;

        if (response.IsSuccessStatusCode)
        {
            try
            {
                var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(_jsonOptions);
                if (apiResponse != null)
                {
                    apiResponse.StatusCode = statusCode;
                    return apiResponse;
                }
            }
            catch (JsonException)
            {
                // If response isn't in ApiResponse format, try to deserialize directly
                var data = await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
                return new ApiResponse<T>
                {
                    Success = true,
                    Data = data,
                    StatusCode = statusCode
                };
            }
        }

        // Handle error response
        var errorContent = await response.Content.ReadAsStringAsync();
        var errors = new List<string> { $"HTTP {statusCode}: {response.ReasonPhrase}" };

        try
        {
            var errorResponse = JsonSerializer.Deserialize<ApiResponse<T>>(errorContent, _jsonOptions);
            if (errorResponse?.Errors != null && errorResponse.Errors.Count > 0)
            {
                errors = errorResponse.Errors;
            }
        }
        catch
        {
            // If error isn't in expected format, use the raw content
            if (!string.IsNullOrEmpty(errorContent))
            {
                errors.Add(errorContent);
            }
        }

        return new ApiResponse<T>
        {
            Success = false,
            Data = default,
            Errors = errors,
            StatusCode = statusCode
        };
    }

    /// <summary>
    /// Create error response from exception
    /// </summary>
    private ApiResponse<T> CreateErrorResponse<T>(Exception ex)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Data = default,
            Errors = new List<string> { ex.Message },
            StatusCode = 0
        };
    }

    /// <summary>
    /// Dispose of HttpClient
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
                _httpClient?.Dispose();
            }
            _disposed = true;
        }
    }
}
