using Microsoft.EntityFrameworkCore;
using ContosoInventory.Server.Data;
using ContosoInventory.Server.Models;

namespace ContosoInventory.Server.Repositories;

/// <summary>
/// Provides Entity Framework persistence operations for products.
/// </summary>
public sealed class ProductRepository : IProductRepository
{
    private readonly InventoryContext _context;
    private readonly ILogger<ProductRepository> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductRepository"/> class.
    /// </summary>
    public ProductRepository(InventoryContext context, ILogger<ProductRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<List<Product>> GetAllAsync(int? categoryId, CancellationToken cancellationToken)
    {
        try
        {
            var products = _context.Products.AsNoTracking();
            if (categoryId.HasValue)
            {
                products = products.Where(product => product.CategoryId == categoryId.Value);
            }

            return await products.OrderBy(product => product.Name).ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving products for category {CategoryId}.", categoryId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            return await _context.Products
                .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving product with ID {ProductId}.", id);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<bool> CategoryExistsAsync(int categoryId, CancellationToken cancellationToken)
    {
        try
        {
            return await _context.Categories.AnyAsync(category => category.Id == categoryId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking category with ID {CategoryId}.", categoryId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<bool> SkuExistsAsync(
        string sku,
        int? excludedProductId,
        CancellationToken cancellationToken)
    {
        try
        {
            return await _context.Products.AnyAsync(
                product => product.Sku == sku &&
                    (!excludedProductId.HasValue || product.Id != excludedProductId.Value),
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking SKU {ProductSku}.", sku);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        try
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding product with SKU {ProductSku}.", product.Sku);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving product changes.");
            throw;
        }
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Product product, CancellationToken cancellationToken)
    {
        try
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting product with ID {ProductId}.", product.Id);
            throw;
        }
    }
}
