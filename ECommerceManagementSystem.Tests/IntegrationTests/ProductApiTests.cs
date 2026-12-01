using Azure;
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
        /*private readonly HttpClient _client;
        
        public ProductApiTests(ApiFactory factory)
        {
            _client = factory.CreateClient();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "dlfjsjfosifjlsdfj");
        }

        [Fact]
        public async Task PostAndGetProduct_PersistInSqlServer()
        {
            // Arrange
            var newProductDto = new AddProductRequestDto("Superman For Tomorrow", 1, 1, "Comic collection", "s008", 155m, "Available");

            // Act - Create via POST
            var postResponse = await _client.PostAsJsonAsync("/api/product", newProductDto);

            if (!postResponse.IsSuccessStatusCode)
            {
                var errorBody = await postResponse.Content.ReadAsStringAsync();
                throw new Exception($"API failed with {postResponse.StatusCode}: {errorBody}");
            }

            postResponse.EnsureSuccessStatusCode();
            var createdProduct = await postResponse.Content.ReadFromJsonAsync<Product>();

            // Act - Retrieve via GET
            var getResponse = await _client.GetAsync($"/api/{createdProduct!.Product_Id}");
            getResponse.EnsureSuccessStatusCode();
            var fetchedProduct = await getResponse.Content.ReadFromJsonAsync<Product>();

            // Assert
            Assert.NotNull(fetchedProduct);
            //Assert.Equal("Mechanical Keyboard", fetchedProduct.Name);
            //Assert.Equal(150m, fetchedProduct.Price);
        }*/
    }
}
