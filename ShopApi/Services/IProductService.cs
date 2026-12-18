using System;
using ShopApi.Models;

namespace ShopApi.Services;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(CreateProductDto dto);
    decimal CalculateBulkPrice(decimal unitPrice, int quantity);
    Task<decimal> PurchaseAsync(int productId, int quantity);
}