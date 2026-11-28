using ContosoInventory.Server.Models;

namespace ContosoInventory.Server.Repositories;

/// <summary>
/// Defines persistence operations for products and their categories.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Retrieves products, optionally filtered by category.
    /// </summary>
    Task<List<Product>> GetAllAsync(int? categoryId, CancellationToken cancellationToken);

    /// <summary>
    /// Retrieves a product by its identifier.
    /// </summary>
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>
    /// Determines whether the specified category exists.
    /// </summary>
    Task<bool> CategoryExistsAsync(int categoryId, CancellationToken cancellationToken);

    /// <summary>
    /// Determines whether a SKU is already assigned to a different product.
    /// </summary>
    Task<bool> SkuExistsAsync(string sku, int? excludedProductId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds and persists a product.
    /// </summary>
    Task AddAsync(Product product, CancellationToken cancellationToken);

    /// <summary>
    /// Persists pending changes.
    /// </summary>
    Task SaveChangesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Removes and persists a product.
    /// </summary>
    Task DeleteAsync(Product product, CancellationToken cancellationToken);
}
