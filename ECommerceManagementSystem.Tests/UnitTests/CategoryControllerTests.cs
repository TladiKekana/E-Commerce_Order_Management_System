using ECommerceManagementSystem.API.Controllers;
using ECommerceManagementSystem.Application.DTOs;
using ECommerceManagementSystem.Application.Validators;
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
    public class CategoryControllerTests
    {
        private readonly Mock<ICategoryService> _mockService;
        private readonly IValidator<AddCategoryRequestDto> _addCategoryValidator;
        private readonly IValidator<UpdateCategoryRequestDto> _updateCategoryValidator;
        private readonly DataContext _context;
        private readonly CategoryController _controller;

        public CategoryControllerTests()
        {
            _mockService = new Mock<ICategoryService>();
            _controller = new CategoryController(_mockService.Object, _addCategoryValidator, _updateCategoryValidator);
        }

        [Fact]
        public async Task Get_ExistingId_ReturnsOkWithCategoryDto()
        {
            // Arrange
            var expectedCategory = new Category
            {
                Category_Id = 1,
                Name = "Furniture",
                Description = "Kithen, Dining room, and bedroom."
            };

            _mockService.Setup(s => s.GetCategoryAsync(1)).ReturnsAsync(expectedCategory);

            // Act
            var result = await _controller.GetCategory(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var actualCategory = Assert.IsType<CategoryResponseDto>(okResult.Value);
            Assert.Equal("Furniture", actualCategory.Name);
        }
    }
}
