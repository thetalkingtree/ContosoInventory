using ContosoInventory.Server.Models;
using ContosoInventory.Server.Repositories;
using ContosoInventory.Shared.DTOs;

namespace ContosoInventory.Server.Services;

/// <summary>
/// Provides business operations for inventory products.
/// </summary>
public sealed class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<ProductService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductService"/> class.
    /// </summary>
    public ProductService(IProductRepository productRepository, ILogger<ProductService> logger)
    {
        _productRepository = productRepository;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<List<ProductResponseDto>> GetAllProductsAsync(
        int? categoryId,
        CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllAsync(categoryId, cancellationToken);
        return products.Select(MapToDto).ToList();
    }

    /// <inheritdoc />
    public async Task<ProductResponseDto?> GetProductByIdAsync(int id, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        return product is null ? null : MapToDto(product);
    }

    /// <inheritdoc />
    public async Task<ProductResponseDto> CreateProductAsync(
        CreateProductDto dto,
        CancellationToken cancellationToken)
    {
        if (!await _productRepository.CategoryExistsAsync(dto.CategoryId, cancellationToken))
        {
            throw new ArgumentException($"Category with ID {dto.CategoryId} does not exist.", nameof(dto.CategoryId));
        }

        if (await _productRepository.SkuExistsAsync(dto.Sku, null, cancellationToken))
        {
            throw new InvalidOperationException($"A product with SKU '{dto.Sku}' already exists.");
        }

        var now = DateTime.UtcNow;
        var product = new Product
        {
            Name = dto.Name,
            Sku = dto.Sku,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CategoryId = dto.CategoryId,
            CreatedDate = now,
            LastUpdatedDate = now
        };

        await _productRepository.AddAsync(product, cancellationToken);
        _logger.LogInformation("Product created: {ProductName} (ID: {ProductId}).", product.Name, product.Id);
        return MapToDto(product);
    }

    /// <inheritdoc />
    public async Task<ProductResponseDto?> UpdateProductAsync(
        int id,
        UpdateProductDto dto,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return null;
        }

        if (!await _productRepository.CategoryExistsAsync(dto.CategoryId, cancellationToken))
        {
            throw new ArgumentException($"Category with ID {dto.CategoryId} does not exist.", nameof(dto.CategoryId));
        }

        if (await _productRepository.SkuExistsAsync(dto.Sku, id, cancellationToken))
        {
            throw new InvalidOperationException($"A product with SKU '{dto.Sku}' already exists.");
        }

        product.Name = dto.Name;
        product.Sku = dto.Sku;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.CategoryId = dto.CategoryId;
        product.LastUpdatedDate = DateTime.UtcNow;

        await _productRepository.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Product updated: {ProductName} (ID: {ProductId}).", product.Name, product.Id);
        return MapToDto(product);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return false;
        }

        await _productRepository.DeleteAsync(product, cancellationToken);
        _logger.LogInformation("Product deleted: {ProductName} (ID: {ProductId}).", product.Name, product.Id);
        return true;
    }

    /// <inheritdoc />
    public async Task<ProductResponseDto?> RestockProductAsync(
        int id,
        RestockProductDto dto,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return null;
        }

        if (dto.QuantityToAdd > int.MaxValue - product.StockQuantity)
        {
            throw new ArgumentOutOfRangeException(
                nameof(dto.QuantityToAdd),
                "The requested restock would exceed the maximum stock quantity.");
        }

        product.StockQuantity += dto.QuantityToAdd;
        product.LastUpdatedDate = DateTime.UtcNow;

        await _productRepository.SaveChangesAsync(cancellationToken);
        _logger.LogInformation(
            "Product restocked: {ProductId} by {QuantityAdded}; new stock is {StockQuantity}.",
            product.Id,
            dto.QuantityToAdd,
            product.StockQuantity);

        return MapToDto(product);
    }

    private static ProductResponseDto MapToDto(Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Sku = product.Sku,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            CategoryId = product.CategoryId,
            CreatedDate = product.CreatedDate,
            LastUpdatedDate = product.LastUpdatedDate
        };
    }
}
