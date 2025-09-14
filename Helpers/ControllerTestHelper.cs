using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce_Test.Helpers
{
    public static class ControllerTestHelper
    {
        // Creates a mock user with specified userId and role
        public static ClaimsPrincipal GetMockUser(string userId = "123", string role = "Admin")
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Role, role),
                new Claim(ClaimTypes.Name, "TestUser"),
                new Claim(ClaimTypes.Email, "testuser@example.com")
            };

            var identity = new ClaimsIdentity(claims, "Test");
            return new ClaimsPrincipal(identity);
        }

        // Creates an empty claims principal (unauthenticated user)
        public static ClaimsPrincipal GetEmptyUser()
        {
            return new ClaimsPrincipal();
        }

        // Creates a user with no NameIdentifier claim (authenticated but missing userId)
        public static ClaimsPrincipal GetUserWithoutId(string role = "Admin")
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Role, role),
                new Claim(ClaimTypes.Name, "TestUser")
                // Note: No NameIdentifier claim
            };

            var identity = new ClaimsIdentity(claims, "Test");
            return new ClaimsPrincipal(identity);
        }

        // Creates a user with empty NameIdentifier claim
        public static ClaimsPrincipal GetUserWithEmptyId(string role = "Admin")
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, ""), // Empty user ID
                new Claim(ClaimTypes.Role, role),
                new Claim(ClaimTypes.Name, "TestUser")
            };

            var identity = new ClaimsIdentity(claims, "Test");
            return new ClaimsPrincipal(identity);
        }

        // Creates a regular user (non-admin)
        public static ClaimsPrincipal GetRegularUser(string userId = "456")
        {
            return GetMockUser(userId, "User");
        }


        // Sets up controller with authenticated user context
        public static void SetupControllerUser(ControllerBase controller, ClaimsPrincipal user)
        {
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = user
                }
            };
        }

        // Sets up controller with unauthenticated user context
        public static void SetupUnauthenticatedUser(ControllerBase controller)
        {
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = GetEmptyUser()
                }
            };
        }

        // Sets up controller with no HttpContext (null context)
        public static void SetupNullContext(ControllerBase controller)
        {
            controller.ControllerContext = null;
        }

        // Sets up controller with no HttpContext (null context)
        public static void SetupAdminUser(ControllerBase controller, string userId = "123")
        {
            var adminUser = GetMockUser(userId, "Admin");
            SetupControllerUser(controller, adminUser);
        }

        // Sets up controller with regular user
        public static void SetupRegularUser(ControllerBase controller, string userId = "456")
        {
            var regularUser = GetRegularUser(userId);
            SetupControllerUser(controller, regularUser);
        }


        // Assertion Methods
        public static void AssertBadRequest(IActionResult result, string expectedMessage = null)
        {
            result.Should().BeOfType<BadRequestObjectResult>();
            if (!string.IsNullOrEmpty(expectedMessage))
            {
                var badRequestResult = result as BadRequestObjectResult;
                badRequestResult?.Value.Should().Be(expectedMessage);
            }
        }

        public static void AssertUnauthorized(IActionResult result, string expectedMessage = null)
        {
            result.Should().BeOfType<UnauthorizedObjectResult>();
            if (!string.IsNullOrEmpty(expectedMessage))
            {
                var unauthorizedResult = result as UnauthorizedObjectResult;
                unauthorizedResult?.Value.Should().Be(expectedMessage);
            }
        }

        public static void AssertOkResult<T>(ActionResult<T> result, T expectedValue = default(T))
        {
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = result.Result as OkObjectResult;
            if (expectedValue != null)
            {
                okResult?.Value.Should().BeEquivalentTo(expectedValue);
            }
        }

        public static void AssertNotFound(IActionResult result)
        {
            result.Should().BeOfType<NotFoundResult>();
        }

        public static void AssertNoContent(IActionResult result)
        {
            result.Should().BeOfType<NoContentResult>();
        }

        public static void AssertCreated<T>(ActionResult<T> result, T expectedValue = default(T))
        {
            result.Result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = result.Result as CreatedAtActionResult;
            if (expectedValue != null)
            {
                createdResult?.Value.Should().BeEquivalentTo(expectedValue);
            }
        }

        public static void AssertForbidden(IActionResult result, string expectedMessage = null)
        {
            result.Should().BeOfType<ForbidResult>();
            if (!string.IsNullOrEmpty(expectedMessage))
            {
                var forbidResult = result as ForbidResult;
                // Note: ForbidResult doesn't have a Value property like other results
                // If you need to check the message, you might need to use a different approach
            }
        }


        // Verification Methods
        // Verifies that a user has the expected role
        public static void VerifyUserRole(ClaimsPrincipal user, string expectedRole)
        {
            var roleClaim = user.FindFirst(ClaimTypes.Role);
            roleClaim.Should().NotBeNull();
            roleClaim?.Value.Should().Be(expectedRole);
        }

        // Verifies that a user has the expected ID
        public static void VerifyUserId(ClaimsPrincipal user, string expectedUserId)
        {
            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier);
            userIdClaim.Should().NotBeNull();
            userIdClaim?.Value.Should().Be(expectedUserId);
        }

        // Verifies that a user is authenticated
        public static void VerifyUserAuthenticated(ClaimsPrincipal user)
        {
            user.Identity?.IsAuthenticated.Should().BeTrue();
        }
    }
}