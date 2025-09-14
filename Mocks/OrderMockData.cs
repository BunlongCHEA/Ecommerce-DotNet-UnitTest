namespace Ecommerce_Test.Mocks
{
    public static class OrderMockData
    {
        public static Order GetValidOrder()
        {
            return new Order
            {
                Id = 1,
                OrderNumber = "ORD-001-2025",
                OrderDate = DateTimeOffset.UtcNow,
                Status = "Pending",
                TotalFinalAmount = 89.99m,
                TotalQuantity = 3,
                TotalAmount = 99.99m,
                CancelledDate = null,
                CompletedDate = null,
                PackedDate = null,
                ShipmentId = 1,
                PaymentId = 1,
                CouponUserListId = null,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem
                    {
                        Id = 1,
                        Quantity = 2,
                        Price = 49.99m,
                        TotalPrice = 99.98m, // 2 * 49.99
                        ProductId = 1,
                        OrderId = 1
                    },
                    new OrderItem
                    {
                        Id = 2,
                        Quantity = 1,
                        Price = 29.99m,
                        TotalPrice = 29.99m, // 1 * 29.99
                        ProductId = 2,
                        OrderId = 1
                    }
                }
            };
        }

        public static Order GetCompletedOrder()
        {
            return new Order
            {
                Id = 2,
                OrderNumber = "ORD-002-2025",
                OrderDate = DateTimeOffset.UtcNow.AddDays(-5),
                Status = "Completed",
                TotalFinalAmount = 129.99m,
                TotalQuantity = 2,
                TotalAmount = 149.99m,
                CancelledDate = null,
                CompletedDate = DateTimeOffset.UtcNow.AddDays(-1),
                PackedDate = DateTimeOffset.UtcNow.AddDays(-2),
                ShipmentId = 2,
                PaymentId = 2,
                CouponUserListId = 1,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem
                    {
                        Id = 3,
                        Quantity = 1,
                        Price = 79.99m,
                        TotalPrice = 79.99m, // 1 * 79.99
                        ProductId = 3,
                        OrderId = 2
                    },
                    new OrderItem
                    {
                        Id = 4,
                        Quantity = 1,
                        Price = 69.99m,
                        TotalPrice = 69.99m, // 1 * 69.99
                        ProductId = 4,
                        OrderId = 2
                    }
                }
            };
        }

        public static Order GetCancelledOrder()
        {
            return new Order
            {
                Id = 3,
                OrderNumber = "ORD-003-2025",
                OrderDate = DateTimeOffset.UtcNow.AddDays(-3),
                Status = "Cancelled",
                TotalFinalAmount = 45.50m,
                TotalQuantity = 1,
                TotalAmount = 45.50m,
                CancelledDate = DateTimeOffset.UtcNow.AddDays(-2),
                CompletedDate = null,
                PackedDate = null,
                ShipmentId = 3,
                PaymentId = 3,
                CouponUserListId = null,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem
                    {
                        Id = 5,
                        Quantity = 1,
                        Price = 45.50m,
                        TotalPrice = 45.50m, // 1 * 45.50
                        ProductId = 5,
                        OrderId = 3
                    }
                }
            };
        }

        public static Order GetPackedOrder()
        {
            return new Order
            {
                Id = 4,
                OrderNumber = "ORD-004-2025",
                OrderDate = DateTimeOffset.UtcNow.AddDays(-2),
                Status = "Packed",
                TotalFinalAmount = 199.99m,
                TotalQuantity = 4,
                TotalAmount = 219.99m,
                CancelledDate = null,
                CompletedDate = null,
                PackedDate = DateTimeOffset.UtcNow.AddDays(-1),
                ShipmentId = 4,
                PaymentId = 4,
                CouponUserListId = 2,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem
                    {
                        Id = 6,
                        Quantity = 2,
                        Price = 89.99m,
                        TotalPrice = 179.98m, // 2 * 89.99
                        ProductId = 6,
                        OrderId = 4
                    },
                    new OrderItem
                    {
                        Id = 7,
                        Quantity = 2,
                        Price = 19.99m,
                        TotalPrice = 39.98m, // 2 * 19.99
                        ProductId = 7,
                        OrderId = 4
                    }
                }
            };
        }

        public static List<Order> GetOrderList()
        {
            return new List<Order>
            {
                new Order
                {
                    Id = 1,
                    OrderNumber = "ORD-001-2025",
                    OrderDate = DateTimeOffset.UtcNow,
                    Status = "Pending",
                    TotalFinalAmount = 89.99m,
                    TotalQuantity = 3,
                    TotalAmount = 99.99m,
                    ShipmentId = 1,
                    PaymentId = 1,
                    CouponUserListId = null
                },
                new Order
                {
                    Id = 2,
                    OrderNumber = "ORD-002-2025",
                    OrderDate = DateTimeOffset.UtcNow.AddDays(-5),
                    Status = "Completed",
                    TotalFinalAmount = 129.99m,
                    TotalQuantity = 2,
                    TotalAmount = 149.99m,
                    CompletedDate = DateTimeOffset.UtcNow.AddDays(-1),
                    PackedDate = DateTimeOffset.UtcNow.AddDays(-2),
                    ShipmentId = 2,
                    PaymentId = 2,
                    CouponUserListId = 1
                },
                new Order
                {
                    Id = 3,
                    OrderNumber = "ORD-003-2025",
                    OrderDate = DateTimeOffset.UtcNow.AddDays(-3),
                    Status = "Cancelled",
                    TotalFinalAmount = 45.50m,
                    TotalQuantity = 1,
                    TotalAmount = 45.50m,
                    CancelledDate = DateTimeOffset.UtcNow.AddDays(-2),
                    ShipmentId = 3,
                    PaymentId = 3,
                    CouponUserListId = null
                },
                new Order
                {
                    Id = 4,
                    OrderNumber = "ORD-004-2025",
                    OrderDate = DateTimeOffset.UtcNow.AddDays(-2),
                    Status = "Packed",
                    TotalFinalAmount = 199.99m,
                    TotalQuantity = 4,
                    TotalAmount = 219.99m,
                    PackedDate = DateTimeOffset.UtcNow.AddDays(-1),
                    ShipmentId = 4,
                    PaymentId = 4,
                    CouponUserListId = 2
                },
                new Order
                {
                    Id = 5,
                    OrderNumber = "ORD-005-2025",
                    OrderDate = DateTimeOffset.UtcNow.AddDays(-1),
                    Status = "Processing",
                    TotalFinalAmount = 75.50m,
                    TotalQuantity = 2,
                    TotalAmount = 85.50m,
                    ShipmentId = 5,
                    PaymentId = 5,
                    CouponUserListId = 3
                }
            };
        }

        public static Order GetOrderWithCoupon()
        {
            return new Order
            {
                Id = 6,
                OrderNumber = "ORD-006-2025",
                OrderDate = DateTimeOffset.UtcNow.AddHours(-2),
                Status = "Pending",
                TotalFinalAmount = 67.49m, // After 25% discount
                TotalQuantity = 1,
                TotalAmount = 89.99m,
                ShipmentId = 6,
                PaymentId = 6,
                CouponUserListId = 4,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem
                    {
                        Id = 8,
                        Quantity = 1,
                        Price = 89.99m,
                        TotalPrice = 89.99m, // 1 * 89.99
                        ProductId = 8,
                        OrderId = 6
                    }
                }
            };
        }

        public static Order GetEmptyOrder()
        {
            return new Order
            {
                Id = 0,
                OrderNumber = "",
                OrderDate = DateTimeOffset.UtcNow,
                Status = "Pending",
                TotalFinalAmount = 0m,
                TotalQuantity = 0,
                TotalAmount = 0m,
                ShipmentId = 0,
                PaymentId = 0,
                OrderItems = new List<OrderItem>()
            };
        }

        public static List<Order> GetEmptyOrderList()
        {
            return new List<Order>();
        }

        // Additional helper method for testing OrderItems specifically
        public static OrderItem GetValidOrderItem()
        {
            return new OrderItem
            {
                Id = 1,
                Quantity = 3,
                Price = 25.99m,
                TotalPrice = 77.97m, // 3 * 25.99
                ProductId = 1,
                OrderId = 1
            };
        }

        public static List<OrderItem> GetOrderItemList()
        {
            return new List<OrderItem>
            {
                new OrderItem
                {
                    Id = 1,
                    Quantity = 2,
                    Price = 49.99m,
                    TotalPrice = 99.98m, // 2 * 49.99
                    ProductId = 1,
                    OrderId = 1
                },
                new OrderItem
                {
                    Id = 2,
                    Quantity = 1,
                    Price = 29.99m,
                    TotalPrice = 29.99m, // 1 * 29.99
                    ProductId = 2,
                    OrderId = 1
                },
                new OrderItem
                {
                    Id = 3,
                    Quantity = 5,
                    Price = 15.50m,
                    TotalPrice = 77.50m, // 5 * 15.50
                    ProductId = 3,
                    OrderId = 2
                }
            };
        }
    }
}