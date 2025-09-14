using System.Security.Claims;
using System.Text.Json;
using Ecommerce_Test.Helpers;
using Ecommerce_Test.Mocks;
using EcommerceAPI.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit.Abstractions;

namespace Ecommerce_Test.Controllers
{
    public class AdminProductControllerTests
    {
        private readonly Mock<IProductService> _mockProductService;
        private readonly AdminProductController _controller;
        private readonly ITestOutputHelper _output;

        public AdminProductControllerTests(ITestOutputHelper output)
        {
            _output = output;
            _mockProductService = new Mock<IProductService>();
            _controller = new AdminProductController(_mockProductService.Object);
        }

        // GetProducts Tests
        [Fact]
        public async Task GetProducts_WithValidParameters_ReturnsOkResult()
        {
            // Arrange
            var expectedProducts = ProductMockData.GetProductList();

            _mockProductService.Setup(s => s.GetProducts(
                It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<decimal?>(),
                It.IsAny<decimal?>(), It.IsAny<int?>()))
                .ReturnsAsync(new OkObjectResult(expectedProducts));

            // Act
            var result = await _controller.GetProducts();

            // Debug result
            _output.WriteLine($"✅ Result Type: {result.GetType().Name}");
            if (result.Result is OkObjectResult okResult)
            {
                _output.WriteLine($"✅ OkResult Value Type: {okResult.Value?.GetType().Name}");
                if (okResult.Value is IEnumerable<Product> actualProducts)
                {
                    _output.WriteLine($"✅ Actual Products Count: {actualProducts.Count()}");
                    _output.WriteLine("✅ Actual Products:");
                    foreach (var product in actualProducts)
                    {
                        _output.WriteLine($"   - ID: {product.Id}, Name: '{product.Name}', Price: ${product.Price}");
                    }
                }
            }
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

             // Assert
            ControllerTestHelper.AssertOkResult(result, expectedProducts);
        }

        [Fact]
        public async Task GetProducts_WithPagination_CallsServiceWithCorrectParameters()
        {
            // Arrange
            var pageNumber = 2;
            var pageSize = 5;
            var searchQuery = "test";

            _mockProductService.Setup(s => s.GetProducts(
                pageNumber, pageSize, searchQuery, "", "", null, null, null))
                .ReturnsAsync(new OkObjectResult(new List<Product>()));

            // Act
            await _controller.GetProducts(pageNumber, pageSize, searchQuery);

            // Assert
            _mockProductService.Verify(s => s.GetProducts(
                pageNumber, pageSize, searchQuery, "", "", null, null, null),
                Times.Once);
        }

        // GetProduct Tests
        [Fact]
        public async Task GetProduct_WithValidId_ReturnsProduct()
        {
            // Arrange
            var productId = 1;
            var expectedProduct = ProductMockData.GetValidProduct();

            _mockProductService.Setup(s => s.GetProduct(productId))
                .ReturnsAsync(new OkObjectResult(expectedProduct));

            // Act
            var result = await _controller.GetProduct(productId);

            // Debug result
            if (result.Result is OkObjectResult okResult && okResult.Value is Product actualProduct)
            {
                _output.WriteLine($"✅ Retrieved Product: ID={actualProduct.Id}, Name='{actualProduct.Name}', Price=${actualProduct.Price}");
            }
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertOkResult(result, expectedProduct);
        }

        [Fact]
        public async Task GetProduct_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var productId = 999;

            _mockProductService.Setup(s => s.GetProduct(productId))
                .ReturnsAsync(new NotFoundResult());

            // Act
            var result = await _controller.GetProduct(productId);

            // Debug result
            if (result.Result is OkObjectResult okResult && okResult.Value is Product actualProduct)
            {
                _output.WriteLine($"✅ Retrieved Product: ID={actualProduct.Id}, Name='{actualProduct.Name}', Price=${actualProduct.Price}");
            }
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertNotFound(result.Result!);
        }

        // CreateProduct Tests
        [Fact]
        public async Task CreateProduct_WithValidProductAndUser_ReturnsCreatedProduct()
        {
            // Arrange
            var product = ProductMockData.GetValidProduct();
            ControllerTestHelper.SetupAdminUser(_controller, "123");

            _mockProductService.Setup(s => s.CreateProduct(product, "123"))
                .ReturnsAsync(new CreatedAtActionResult("GetProduct", "AdminProduct",
                    new { id = product.Id }, product));

            // Act
            var result = await _controller.CreateProduct(product);

            // Debug result
            _output.WriteLine($"CreateProduct Result: {result.Result?.GetType().Name}");
            if (result.Result is CreatedAtActionResult createdResult)
            {
                _output.WriteLine($"Created Product: {((Product)createdResult.Value!).Name}");
            }
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertCreated(result, product);
        }

        [Fact]
        public async Task CreateProduct_WithoutAuthenticatedUser_ReturnsUnauthorized()
        {
            // Arrange
            var product = ProductMockData.GetValidProduct();

            // Simulate no authentication
            // Set up controller with no user context (simulating unauthenticated request)
            ControllerTestHelper.SetupUnauthenticatedUser(_controller);

            // Act
            var result = await _controller.CreateProduct(product);

            // Debug result
            if (result.Result is UnauthorizedObjectResult unauthorizedResult)
            {
                _output.WriteLine($"🔒 Unauthorized Response: {unauthorizedResult.Value}");
            }
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertUnauthorized(result.Result!, "User not authenticated or valid.");
        }

        [Fact]
        public async Task CreateProduct_WithEmptyUserId_ReturnsUnauthorized()
        {
            // Arrange
            var product = ProductMockData.GetValidProduct();
            var userWithEmptyId = ControllerTestHelper.GetUserWithEmptyId("Admin");
            ControllerTestHelper.SetupControllerUser(_controller, userWithEmptyId);

            // Act
            var result = await _controller.CreateProduct(product);

            // Debug result
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertUnauthorized(result.Result!, "User not authenticated or valid.");
        }

        // UpdateProduct Tests
        [Fact]
        public async Task UpdateProduct_WithValidData_ReturnsNoContent()
        {
            // Arrange
            var productId = 1;
            var product = ProductMockData.GetValidProduct();
            ControllerTestHelper.SetupAdminUser(_controller, "123");

            _mockProductService.Setup(s => s.UpdateProduct(productId, product, "123"))
                .ReturnsAsync(new NoContentResult());

            // Act
            var result = await _controller.UpdateProduct(productId, product);

            // Debug result
            _output.WriteLine($"Result: {result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertNoContent(result);
        }

        [Fact]
        public async Task UpdateProduct_WithoutAuthenticatedUser_ReturnsUnauthorized()
        {
            // Arrange
            var productId = 1;
            var product = ProductMockData.GetValidProduct();
            ControllerTestHelper.SetupUnauthenticatedUser(_controller);

            // Act
            var result = await _controller.UpdateProduct(productId, product);

            // Debug result
            _output.WriteLine($"Result: {result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertUnauthorized(result, "User not authenticated or valid.");
        }

        // DeleteProduct Tests
        [Fact]
        public async Task DeleteProduct_WithValidId_ReturnsNoContent()
        {
            // Arrange
            var productId = 1;
            ControllerTestHelper.SetupAdminUser(_controller, "123");

            _mockProductService.Setup(s => s.DeleteProduct(productId, "123"))
                .ReturnsAsync(new NoContentResult());

            // Act
            var result = await _controller.DeleteProduct(productId);

            // Debug result
            _output.WriteLine($"Result: {result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertNoContent(result);
        }

        [Fact]
        public async Task DeleteProduct_WithoutAuthenticatedUser_ReturnsUnauthorized()
        {
            // Arrange
            var productId = 1;
            ControllerTestHelper.SetupUnauthenticatedUser(_controller);

            // Act
            var result = await _controller.DeleteProduct(productId);

            // Debug result
            _output.WriteLine($"Result: {result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertUnauthorized(result, "User not authenticated or valid.");
        }

        // CreateBatchProducts Tests
        [Fact]
        public async Task CreateBatchProducts_WithValidProducts_ReturnsOkResult()
        {
            // Arrange
            var products = ProductMockData.GetProductList();
            var userId = "123";
            ControllerTestHelper.SetupAdminUser(_controller, userId);

            // Mock the service to return ActionResult<IEnumerable<Product>> instead of just IEnumerable<Product>
            var serviceActionResult = new ActionResult<IEnumerable<Product>>(products);
            _mockProductService.Setup(s => s.CreateBatchProducts(products, userId))
                .ReturnsAsync(serviceActionResult);

            // Act
            var result = await _controller.CreateBatchProducts(products);

            // Debug result
            _output.WriteLine($"✅ Result Type: {result.GetType().Name}");
            if (result.Result is OkObjectResult okResult)
            {
                _output.WriteLine($"✅ OkResult Value Type: {okResult.Value?.GetType().Name}");
                var actionResultValue = (ActionResult<IEnumerable<Product>>)okResult.Value!;
                if (actionResultValue.Value != null)
                {
                    _output.WriteLine($"✅ Created Products Count: {actionResultValue.Value.Count()}");
                    foreach (var product in actionResultValue.Value)
                    {
                        _output.WriteLine($"   ✅ Created: ID={product.Id}, Name='{product.Name}'");
                    }
                }
            }
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResultFinal = (OkObjectResult)result.Result!;
            var actionResultValueFinal = (ActionResult<IEnumerable<Product>>)okResultFinal.Value!;
            actionResultValueFinal.Value.Should().BeEquivalentTo(products);
            
            _mockProductService.Verify(s => s.CreateBatchProducts(products, userId), Times.Once);
        }

        [Fact]
        public async Task CreateBatchProducts_WithoutAuthenticatedUser_ReturnsUnauthorized()
        {
            // Arrange
            var products = ProductMockData.GetProductList();
            ControllerTestHelper.SetupUnauthenticatedUser(_controller);

            // Act
            var result = await _controller.CreateBatchProducts(products);

            // Debug result
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertUnauthorized(result.Result, 
                "User not authenticated or valid.");
        }

        [Fact]
        public async Task CreateBatchProducts_WithEmptyList_CallsServiceCorrectly()
        {
            // Arrange
            var emptyProducts = new List<Product>();
            ControllerTestHelper.SetupAdminUser(_controller, "123");

            _mockProductService.Setup(s => s.CreateBatchProducts(emptyProducts, "123"))
                .ReturnsAsync(emptyProducts);

            // Act
            var result = await _controller.CreateBatchProducts(emptyProducts);

            // Debug result
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            _mockProductService.Verify(s => s.CreateBatchProducts(emptyProducts, "123"), Times.Once);
        }

        // User Verification Tests
        [Fact]
        public void VerifyMockUserCreation_AdminUser_HasCorrectClaims()
        {
            // Arrange & Act
            var userId = "123";
            var role = "Admin";
            var adminUser = ControllerTestHelper.GetMockUser(userId, role);

            // Debug user claims
            _output.WriteLine("🔍 User Claims:");
            foreach (var claim in adminUser.Claims)
            {
                _output.WriteLine($"   - {claim.Type}: {claim.Value}");
            }

            // Assert
            ControllerTestHelper.VerifyUserAuthenticated(adminUser);
            ControllerTestHelper.VerifyUserId(adminUser, userId);
            ControllerTestHelper.VerifyUserRole(adminUser, role);
        }

        [Fact]
        public void VerifyMockUserCreation_RegularUser_HasCorrectClaims()
        {
            // Arrange & Act
            var userId = "456";
            var expectedRole = "User";
            var regularUser = ControllerTestHelper.GetRegularUser(userId);

            // Debug user claims
            _output.WriteLine("🔍 User Claims:");
            foreach (var claim in regularUser.Claims)
            {
                _output.WriteLine($"   - {claim.Type}: {claim.Value}");
            }

            // Assert
            ControllerTestHelper.VerifyUserAuthenticated(regularUser);
            ControllerTestHelper.VerifyUserId(regularUser, userId);
            ControllerTestHelper.VerifyUserRole(regularUser, expectedRole);
        }
    }
}