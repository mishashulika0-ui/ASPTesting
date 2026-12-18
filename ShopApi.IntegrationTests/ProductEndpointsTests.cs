using System;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using ShopApi.Models;

namespace ShopApi.IntegrationTests;

public class ProductEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private HttpClient _client;

    public ProductEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_ReturnsOkAndInitialProudct()
    {
        var response = await _client.GetAsync("/api/products");

        // Console.WriteLine("Products {0}", await response.Content.ReadFromJsonAsync<List<Product>>());
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var products = await response.Content.ReadFromJsonAsync<List<Product>>();
        Assert.NotNull(products);
        Assert.True(products.Count >= 2);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenProductDoesNotExits()
    {
        var response = await _client.GetAsync("/api/products/9999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_CreatesProduct_AndReturnsCreatedWithLocation()
    {
        var newProduct = new CreateProductDto
        {
            Name = " Xiaomi 17 Pro Max ",
            Price = 2400m,
            Stock = 7
        };

        var response = await _client.PostAsJsonAsync("/api/products", newProduct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        System.Console.WriteLine("Location: {0}", response.Headers.Location);
        Assert.NotNull(response.Headers.Location);
        
        var created = await response.Content.ReadFromJsonAsync<Product>();

        System.Console.WriteLine("Name: {0}", created?.Name);
        System.Console.WriteLine("Price: {0}", created?.Price);
        System.Console.WriteLine("Stock: {0}", created?.Stock);

        Assert.NotNull(created);
        Assert.Equal(newProduct.Name.Trim(), created.Name);

        var getResponse = await _client.GetAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var fetched = await getResponse.Content.ReadFromJsonAsync<Product>();
        Assert.NotNull(fetched);
        Assert.Equal(newProduct.Name.Trim(), fetched.Name);
        Assert.Equal(newProduct.Price, fetched.Price);
        Assert.Equal(newProduct.Stock, fetched.Stock);
    }
}