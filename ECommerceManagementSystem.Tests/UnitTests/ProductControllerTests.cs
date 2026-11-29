using ECommerceManagementSystem.API.Controllers;
using ECommerceManagementSystem.Application.DTOs;
using ECommerceManagementSystem.Domain.Entities;
using ECommerceManagementSystem.Infrastructure.Data;
using ECommerceManagementSystem.Infrastructure.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace ECommerceManagementSystem.Tests.UnitTests
{
    public class ProductControllerTests
    {
        private readonly Mock<IProductService> _mockService;
        private readonly IValidator<AddProductRequestDto> _addProductValidator;
        private readonly IValidator<UpdateProductRequestDto> _updateProductValidator;
        private readonly DataContext _context;
        private readonly ProductController _controller;

        public ProductControllerTests()
        {
            _mockService = new Mock<IProductService>();
            //_mockContext = new Mock<DataContext>();
            //_mockAddProductValidator = new Mock<IValidator<AddProductRequestDto>>();
            //_mockUpdateProductValidator = new Mock<IValidator<UpdateProductRequestDto>>();

            _controller = new ProductController(_mockService.Object, _context,
                _addProductValidator, _updateProductValidator);
        }

        [Fact]
        public async Task Get_ExistingId_ReturnsOkWithProductDto()
        {
            // Arrange
            var expectedProduct = new Product 
            {
                Product_Id = 1,
                Category_Id = 1,
                Supplier_Id = 1,
                Name = "Watchmen",
                Description = "Comic collection",
                Price = 105m,
                Status = "Available"
            };

            _mockService.Setup(s => s.GetProductAsync(1)).ReturnsAsync(expectedProduct);

            // Act
            var result = await _controller.GetProduct(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var actualProduct = Assert.IsType<ProductResponseDto>(okResult.Value);
            Assert.Equal("Watchmen", actualProduct.Name);
        }

        [Fact]
        public async Task Get_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            _mockService.Setup(s => s.GetProductAsync(66)).ReturnsAsync((Product?)null);

            // Act
            var result = await _controller.GetProduct(66);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
