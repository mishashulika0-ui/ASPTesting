using Moq;
using ShopApi.Models;
using ShopApi.Repositories;
using ShopApi.Services;

namespace ShopApi.UnitTests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repoMock;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _repoMock = new Mock<IProductRepository>();
        _service = new ProductService(_repoMock.Object);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_ThrowsArgumentException_WhenNameIsEmptyOrWhitespace(string invalidName)
    {
        var dto = new CreateProductDto { Name = invalidName, Price = 100m, Stock = 1 };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));

        _repoMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100.50)]
    public async Task CreateAsync_ThrowsArgumentException_WhenPriceIsZeroOrNegative(decimal invalidPrice)
    {
        var dto = new CreateProductDto { Name = "Valid Name", Price = invalidPrice, Stock = 1 };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));

        _repoMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-10)]
    public async Task CreateAsync_ThrowsArgumentException_WhenStockIsNegative(int invalidStock)
    {
        var dto = new CreateProductDto { Name = "Valid Name", Price = 100m, Stock = invalidStock };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));

        _repoMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Theory]
    [InlineData(100, 5, 500)]
    [InlineData(100, 9, 900)]
    [InlineData(100, 10, 900)]
    [InlineData(100, 49, 4410)]
    [InlineData(100, 50, 4000)]
    public void CalculateBulkPrice_AppliesCorrectDiscount_BasedOnQuantity(decimal price, int quantity, decimal expectedTotal)
    {
        var result = _service.CalculateBulkPrice(price, quantity);
        Assert.Equal(expectedTotal, result);
    }

    [Fact]
    public async Task PurchaseAsync_CalculatesTotal_DecreasesStock_AndCallsUpdateOnce()
    {
        var product = new Product { Id = 1, Name = "Product1", Price = 100m, Stock = 20 };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);

        var total = await _service.PurchaseAsync(1, 10);

        Assert.Equal(900m, total);
        Assert.Equal(10, product.Stock);
        _repoMock.Verify(r => r.UpdateAsync(product), Times.Once);
    }
}