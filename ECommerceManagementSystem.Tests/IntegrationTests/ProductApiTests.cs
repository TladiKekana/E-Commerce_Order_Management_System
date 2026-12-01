using Azure;
using Docker.DotNet.Models;
using ECommerceManagementSystem.Application.DTOs;
using ECommerceManagementSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Xunit;

namespace ECommerceManagementSystem.Tests.IntegrationTests
{
    public class ProductApiTests : IClassFixture<ApiFactory>
    {
        private readonly HttpClient _client;

        private readonly string token;
        
        public ProductApiTests(ApiFactory factory)
        {
            _client = factory.CreateClient();
            //_client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("TestScheme", "dlfjsjfosifjlsdfj");
        }

        [Fact]
        public async Task PostAndGetProduct_PersistInSqlServer()
        {
            // Arrange
            var token = TestJwtGenerator.GenerateToken(
                secretKey: ApiFactory.TestSecretKey,
                issuer: ApiFactory.TestIssuer,
                audience: ApiFactory.TestAudience,
                userId: "user-42",
                role: "Admin"
                );

            var newCategory = new AddCategoryRequestDto("Comics", "DC, Marverl and Image.");
            var newSupplier = new AddSupplierRequestDto("DC", "Mariam", "mariam@dccomics.com", 66644, "123 Maple", "Available");
            var newProductDto = new AddProductRequestDto("Batman Hush", 1, 1, "Comic collection", "s008", 155m, "Available");

            // Act - Create via POST
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var postCategoryResponse = await _client.PostAsJsonAsync("/api/category", newCategory);
            postCategoryResponse.EnsureSuccessStatusCode();

            var postSupplierResponse = await _client.PostAsJsonAsync("/api/supplier", newSupplier);
            postSupplierResponse.EnsureSuccessStatusCode();

            var postProductResponse = await _client.PostAsJsonAsync("/api/product", newProductDto);

            if (!postProductResponse.IsSuccessStatusCode)
            {
                var errorBody = await postProductResponse.Content.ReadAsStringAsync();
                throw new Exception($"API failed with {postProductResponse.StatusCode}: {errorBody}");
            }

            postProductResponse.EnsureSuccessStatusCode();
            var createdProduct = await postProductResponse.Content.ReadFromJsonAsync<ProductResponseDto>();

            // Act - Retrieve via GET
            var getResponse = await _client.GetAsync($"/api/product/{createdProduct!.Product_Id}");
            getResponse.EnsureSuccessStatusCode();
            var fetchedProduct = await getResponse.Content.ReadFromJsonAsync<ProductResponseDto>();

            // Assert
            Assert.NotNull(fetchedProduct);
            Assert.Equal("Batman Hush", fetchedProduct.Name);
            Assert.Equal(155m, fetchedProduct.Price);
        }
    }
}
