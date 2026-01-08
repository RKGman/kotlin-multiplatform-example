using BakersMate.Domain.DTOs;

namespace BakersMate.Domain.Interfaces;

public interface IProductService
{
    Task<ApiResponse<List<ProductResponse>>> GetAllProductsAsync(Guid userId, string? search = null, string? category = null, bool? isActive = null);
    Task<ApiResponse<ProductDetailResponse>> GetProductByIdAsync(Guid productId, Guid userId);
    Task<ApiResponse<ProductDetailResponse>> CreateProductAsync(CreateProductRequest request, Guid userId);
    Task<ApiResponse<ProductDetailResponse>> UpdateProductAsync(Guid productId, UpdateProductRequest request, Guid userId);
    Task<ApiResponse<ProductDetailResponse>> DuplicateProductAsync(Guid productId, Guid userId);
    Task<ApiResponse<object>> DeleteProductAsync(Guid productId, Guid userId);
    Task<ApiResponse<ProductResponse>> UpdateProductStatusAsync(Guid productId, Guid userId, bool isActive);
}
