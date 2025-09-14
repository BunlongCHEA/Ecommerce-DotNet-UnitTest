namespace Ecommerce_Test.Mocks
{
    public static class ProductMockData
    {
        public static Product GetValidProduct()
        {
            return new Product
            {
                Id = 1,
                Name = "Test Product",
                Price = 99.99m,
                Description = "Test Description",
                ImageUrl = "https://example.com/image.jpg",
                CategoryId = 1,
                SubCategoryId = 1,
                CouponId = null,
                StoreId = 1,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };
        }

        public static List<Product> GetProductList()
        {
            return new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Product 1",
                    Price = 99.99m,
                    Description = "Description 1",
                    ImageUrl = "https://example.com/image1.jpg",
                    CategoryId = 1,
                    SubCategoryId = 1,
                    CouponId = null,
                    StoreId = 1
                },
                new Product
                {
                    Id = 2,
                    Name = "Product 2",
                    Price = 149.99m,
                    Description = "Description 2",
                    ImageUrl = "https://example.com/image2.jpg",
                    CategoryId = 2,
                    SubCategoryId = 2,
                    CouponId = null,
                    StoreId = 1
                }
            };
        }
    }
}