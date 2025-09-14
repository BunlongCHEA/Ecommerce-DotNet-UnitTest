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
    public class AdminOrderControllerTests
    {
        private readonly Mock<IOrderService> _mockOrderService;
        private readonly AdminOrderController _controller;
        private readonly ITestOutputHelper _output;

        public AdminOrderControllerTests(ITestOutputHelper output)
        {
            _output = output;
            _mockOrderService = new Mock<IOrderService>();
            _controller = new AdminOrderController(_mockOrderService.Object);
        }

        // GetOrders Tests
        [Fact]
        public async Task GetOrders_WithValidUser_ReturnsOkResult()
        {
            // Arrange
            var expectedOrders = OrderMockData.GetOrderList();
            var userId = "123";
            ControllerTestHelper.SetupAdminUser(_controller, userId);

            _mockOrderService.Setup(s => s.GetOrders(userId))
                .ReturnsAsync(new OkObjectResult(expectedOrders));

            // Act
            var result = await _controller.GetOrders();

            // Debug result
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertOkResult(result, expectedOrders);
        }

        [Fact]
        public async Task GetOrders_WithoutAuthenticatedUser_ReturnsUnauthorized()
        {
            // Arrange
            ControllerTestHelper.SetupUnauthenticatedUser(_controller);

            // Act
            var result = await _controller.GetOrders();
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertUnauthorized(result.Result!, "User not authenticated or valid.");
        }

        [Fact]
        public async Task GetOrders_WithEmptyUserId_ReturnsUnauthorized()
        {
            // Arrange
            var userWithEmptyId = ControllerTestHelper.GetUserWithEmptyId("Admin");
            ControllerTestHelper.SetupControllerUser(_controller, userWithEmptyId);

            // Act
            var result = await _controller.GetOrders();
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertUnauthorized(result.Result!, "User not authenticated or valid.");
        }

        // GetOrder Tests
        [Fact]
        public async Task GetOrder_WithValidId_ReturnsOrder()
        {
            // Arrange
            var orderId = 1;
            var userId = "123";
            var userRole = "Admin";
            var expectedOrder = OrderMockData.GetValidOrder();

            ControllerTestHelper.SetupAdminUser(_controller, userId);

            _mockOrderService.Setup(s => s.GetOrder(orderId, userId, userRole))
                .ReturnsAsync(new OkObjectResult(expectedOrder));

            // Act
            var result = await _controller.GetOrder(orderId);
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertOkResult(result, expectedOrder);
        }

        [Fact]
        public async Task GetOrder_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var orderId = 999;
            var userId = "123";
            var userRole = "Admin";

            ControllerTestHelper.SetupAdminUser(_controller, userId);

            _mockOrderService.Setup(s => s.GetOrder(orderId, userId, userRole))
                .ReturnsAsync(new NotFoundResult());

            // Act
            var result = await _controller.GetOrder(orderId);
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertNotFound(result.Result!);
        }

        [Fact]
        public async Task GetOrder_WithoutAuthenticatedUser_ReturnsUnauthorized()
        {
            // Arrange
            var orderId = 1;
            ControllerTestHelper.SetupUnauthenticatedUser(_controller);

            // Act
            var result = await _controller.GetOrder(orderId);
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertUnauthorized(result.Result!, "User not authenticated or valid.");
        }

        // CreateOrder Tests
        [Fact]
        public async Task CreateOrder_WithValidOrder_ReturnsCreatedOrder()
        {
            // Arrange
            var order = OrderMockData.GetValidOrder();
            var userId = "123";
            ControllerTestHelper.SetupAdminUser(_controller, userId);

            _mockOrderService.Setup(s => s.CreateOrder(order, userId))
                .ReturnsAsync(new CreatedAtActionResult("GetOrder", "AdminOrder",
                    new { id = order.Id }, order));

            // Act
            var result = await _controller.CreateOrder(order);
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertCreated(result, order);
        }

        [Fact]
        public async Task CreateOrder_WithoutAuthenticatedUser_ReturnsUnauthorized()
        {
            // Arrange
            var order = OrderMockData.GetValidOrder();
            ControllerTestHelper.SetupUnauthenticatedUser(_controller);

            // Act
            var result = await _controller.CreateOrder(order);
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertUnauthorized(result.Result!, "User not authenticated or valid.");
        }

        [Fact]
        public async Task CreateOrder_WithEmptyUserId_ReturnsUnauthorized()
        {
            // Arrange
            var order = OrderMockData.GetValidOrder();
            var userWithEmptyId = ControllerTestHelper.GetUserWithEmptyId("Admin");
            ControllerTestHelper.SetupControllerUser(_controller, userWithEmptyId);

            // Act
            var result = await _controller.CreateOrder(order);
            _output.WriteLine($"Result: {result?.Result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertUnauthorized(result.Result!, "User not authenticated or valid.");
        }

        // UpdateOrder Tests
        [Fact]
        public async Task UpdateOrder_WithValidData_ReturnsNoContent()
        {
            // Arrange
            var orderId = 1;
            var order = OrderMockData.GetValidOrder();
            var userId = "123";
            ControllerTestHelper.SetupAdminUser(_controller, userId);

            _mockOrderService.Setup(s => s.UpdateOrder(orderId, order, userId))
                .ReturnsAsync(new NoContentResult());

            // Act
            var result = await _controller.UpdateOrder(orderId, order);
            _output.WriteLine($"Result: {result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertNoContent(result);
        }

        [Fact]
        public async Task UpdateOrder_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var orderId = 999;
            var order = OrderMockData.GetValidOrder();
            var userId = "123";
            ControllerTestHelper.SetupAdminUser(_controller, userId);

            _mockOrderService.Setup(s => s.UpdateOrder(orderId, order, userId))
                .ReturnsAsync(new NotFoundResult());

            // Act
            var result = await _controller.UpdateOrder(orderId, order);
            _output.WriteLine($"Result: {result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertNotFound(result);
        }

        [Fact]
        public async Task UpdateOrder_WithoutAuthenticatedUser_ReturnsUnauthorized()
        {
            // Arrange
            var orderId = 1;
            var order = OrderMockData.GetValidOrder();
            ControllerTestHelper.SetupUnauthenticatedUser(_controller);

            // Act
            var result = await _controller.UpdateOrder(orderId, order);
            _output.WriteLine($"Result: {result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertUnauthorized(result, "User not authenticated or valid.");
        }

        [Fact]
        public async Task UpdateOrder_WithEmptyUserId_ReturnsUnauthorized()
        {
            // Arrange
            var orderId = 1;
            var order = OrderMockData.GetValidOrder();
            var userWithEmptyId = ControllerTestHelper.GetUserWithEmptyId("Admin");
            ControllerTestHelper.SetupControllerUser(_controller, userWithEmptyId);

            // Act
            var result = await _controller.UpdateOrder(orderId, order);
            _output.WriteLine($"Result: {result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertUnauthorized(result, "User not authenticated or valid.");
        }

        // DeleteOrder Tests
        [Fact]
        public async Task DeleteOrder_WithValidId_ReturnsNoContent()
        {
            // Arrange
            var orderId = 1;
            var userId = "123";
            ControllerTestHelper.SetupAdminUser(_controller, userId);

            _mockOrderService.Setup(s => s.DeleteOrder(orderId, userId))
                .ReturnsAsync(new NoContentResult());

            // Act
            var result = await _controller.DeleteOrder(orderId);
            _output.WriteLine($"Result: {result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertNoContent(result);
        }

        [Fact]
        public async Task DeleteOrder_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var orderId = 999;
            var userId = "123";
            ControllerTestHelper.SetupAdminUser(_controller, userId);

            _mockOrderService.Setup(s => s.DeleteOrder(orderId, userId))
                .ReturnsAsync(new NotFoundResult());

            // Act
            var result = await _controller.DeleteOrder(orderId);
            _output.WriteLine($"Result: {result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertNotFound(result);
        }

        [Fact]
        public async Task DeleteOrder_WithoutAuthenticatedUser_ReturnsUnauthorized()
        {
            // Arrange
            var orderId = 1;
            ControllerTestHelper.SetupUnauthenticatedUser(_controller);

            // Act
            var result = await _controller.DeleteOrder(orderId);
            _output.WriteLine($"Result: {result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertUnauthorized(result, "User not authenticated or valid.");
        }

        [Fact]
        public async Task DeleteOrder_WithEmptyUserId_ReturnsUnauthorized()
        {
            // Arrange
            var orderId = 1;
            var userWithEmptyId = ControllerTestHelper.GetUserWithEmptyId("Admin");
            ControllerTestHelper.SetupControllerUser(_controller, userWithEmptyId);

            // Act
            var result = await _controller.DeleteOrder(orderId);
            _output.WriteLine($"Result: {result?.GetType().Name ?? "null"}");

            // Assert
            ControllerTestHelper.AssertUnauthorized(result, "User not authenticated or valid.");
        }

        // User Verification Tests
        [Fact]
        public void VerifyMockUserCreation_AdminUser_HasCorrectClaims()
        {
            // Arrange & Act
            var userId = "123";
            var role = "Admin";
            var adminUser = ControllerTestHelper.GetMockUser(userId, role);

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

            // Assert
            ControllerTestHelper.VerifyUserAuthenticated(regularUser);
            ControllerTestHelper.VerifyUserId(regularUser, userId);
            ControllerTestHelper.VerifyUserRole(regularUser, expectedRole);
        }
    }
}