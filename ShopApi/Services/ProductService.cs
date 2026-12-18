using System;
using ShopApi.Models;
using ShopApi.Repositories;

namespace ShopApi.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public decimal CalculateBulkPrice(decimal unitPrice, int quantity)
    {
        if (unitPrice <= 0 || quantity <= 0)
            throw new ArgumentException("Price and quantity must be gt 0");

        decimal total = unitPrice * quantity;

        if (quantity >= 50) return total * 0.8m;
        if (quantity >= 10) return total * 0.9m;

        return total;
    }

    public async Task<Product> CreateAsync(CreateProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Product name is required");

        if (dto.Price <= 0)
            throw new ArgumentException("Price must be gt zero");

        if (dto.Stock < 0)
            throw new ArgumentException("Stock cannot be negative");

        if (await _repository.ExistsByNameAsync(dto.Name))
            throw new InvalidOperationException($"Product with name {dto.Name} already exist");

        var product = new Product
        {
            Name = dto.Name.Trim(),
            Price = dto.Price,
            Stock = dto.Stock
        };

        return await _repository.AddAsync(product);
    }

    public Task<List<Product>> GetAllAsync()
    {
        return _repository.GetAllAsync();
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        return _repository.GetByIdAsync(id);
    }

    public async Task<decimal> PurchaseAsync(int productId, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be gt zero");

        var product = await _repository.GetByIdAsync(productId);
        if (product == null)
            throw new InvalidOperationException($"Product with id {productId} not found");

        if (product.Stock < quantity)
            throw new InvalidOperationException("Not enough stock");

        decimal total = CalculateBulkPrice(product.Price, quantity);

        product.Stock -= quantity;
        await _repository.UpdateAsync(product);

        return total;
    }
}