using ContosoInventory.Shared.DTOs;

namespace ContosoInventory.Server.Services;

/// <summary>
/// Defines operations for managing inventory products.
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Retrieves all products, optionally filtered by category.
    /// </summary>
    Task<List<ProductResponseDto>> GetAllProductsAsync(int? categoryId, CancellationToken cancellationToken);

    /// <summary>
    /// Retrieves a product by its identifier.
    /// </summary>
    Task<ProductResponseDto?> GetProductByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a product.
    /// </summary>
    Task<ProductResponseDto> CreateProductAsync(CreateProductDto dto, CancellationToken cancellationToken);

    /// <summary>
    /// Updates a product.
    /// </summary>
    Task<ProductResponseDto?> UpdateProductAsync(
        int id,
        UpdateProductDto dto,
        CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a product.
    /// </summary>
    Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Adds stock to a product.
    /// </summary>
    Task<ProductResponseDto?> RestockProductAsync(
        int id,
        RestockProductDto dto,
        CancellationToken cancellationToken);
}
