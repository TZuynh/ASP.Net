using PhoneStoreMvc.Models;

namespace PhoneStoreMvc.Services;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var productRepository = scope.ServiceProvider.GetRequiredService<IProductRepository>();
        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var brandRepository = scope.ServiceProvider.GetRequiredService<IBrandRepository>();
        var categoryRepository = scope.ServiceProvider.GetRequiredService<ICategoryRepository>();
        var orderRepository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await SeedUsersAsync(userRepository, passwordHasher);
        await SeedBrandsAsync(brandRepository);
        await SeedCategoriesAsync(categoryRepository);
        await SeedProductsAsync(productRepository);
        await SeedOrdersAsync(orderRepository, productRepository);
    }

    private static async Task SeedUsersAsync(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        var users = await userRepository.GetAllAsync();
        if (!users.Any())
        {
            await userRepository.AddAsync(new User
            {
                FullName = "Quản trị viên",
                Email = "admin@phonehub.local",
                PasswordHash = passwordHasher.Hash("Admin@123"),
                Role = "Admin"
            });
        }

        users = await userRepository.GetAllAsync();
        if (!users.Any(user => user.Email == "khachhang@phonehub.local"))
        {
            await userRepository.AddAsync(new User
            {
                FullName = "Khách hàng mẫu",
                Email = "khachhang@phonehub.local",
                PasswordHash = passwordHasher.Hash("User@123"),
                Role = "Customer"
            });
        }
    }

    private static async Task SeedBrandsAsync(IBrandRepository brandRepository)
    {
        if ((await brandRepository.GetAllAsync()).Any())
        {
            return;
        }

        var brands = new[]
        {
            new Brand { Name = "Apple", Country = "Mỹ", Description = "iPhone, iPad, MacBook và phụ kiện hệ sinh thái Apple." },
            new Brand { Name = "Samsung", Country = "Hàn Quốc", Description = "Điện thoại, tablet, đồng hồ và thiết bị gia dụng thông minh." },
            new Brand { Name = "Xiaomi", Country = "Trung Quốc", Description = "Smartphone cấu hình cao, phụ kiện và thiết bị thông minh." },
            new Brand { Name = "OPPO", Country = "Trung Quốc", Description = "Điện thoại thiết kế trẻ, camera chân dung và sạc nhanh." },
            new Brand { Name = "ASUS", Country = "Đài Loan", Description = "Laptop văn phòng, gaming và linh kiện máy tính." },
            new Brand { Name = "Sony", Country = "Nhật Bản", Description = "Thiết bị âm thanh, tai nghe chống ồn và camera." },
            new Brand { Name = "LG", Country = "Hàn Quốc", Description = "Màn hình máy tính, TV và thiết bị hiển thị." }
        };

        foreach (var brand in brands)
        {
            await brandRepository.AddAsync(brand);
        }
    }

    private static async Task SeedCategoriesAsync(ICategoryRepository categoryRepository)
    {
        if ((await categoryRepository.GetAllAsync()).Any())
        {
            return;
        }

        var categories = new[]
        {
            new Category { Name = "Điện thoại", Icon = "phone", DisplayOrder = 1, Description = "Smartphone chính hãng từ Apple, Samsung, Xiaomi, OPPO." },
            new Category { Name = "Laptop", Icon = "laptop", DisplayOrder = 2, Description = "Laptop học tập, văn phòng, đồ họa và gaming." },
            new Category { Name = "Tablet", Icon = "tablet", DisplayOrder = 3, Description = "Máy tính bảng phục vụ học tập, làm việc và giải trí." },
            new Category { Name = "Âm thanh", Icon = "headphones", DisplayOrder = 4, Description = "Tai nghe, loa bluetooth và phụ kiện âm thanh." },
            new Category { Name = "Đồng hồ", Icon = "watch", DisplayOrder = 5, Description = "Smartwatch theo dõi sức khỏe và luyện tập." },
            new Category { Name = "PC, Màn hình", Icon = "monitor", DisplayOrder = 6, Description = "Màn hình, máy tính để bàn và thiết bị PC." },
            new Category { Name = "Phụ kiện", Icon = "plug", DisplayOrder = 7, Description = "Sạc, cáp, ốp lưng, balo và phụ kiện công nghệ." }
        };

        foreach (var category in categories)
        {
            await categoryRepository.AddAsync(category);
        }
    }

    private static async Task SeedProductsAsync(IProductRepository productRepository)
    {
        if ((await productRepository.GetAllAsync()).Any())
        {
            return;
        }

        var products = new[]
        {
            new Product
            {
                Name = "iPhone 16 Pro Max 256GB",
                Brand = "Apple",
                Category = "Điện thoại",
                Price = 30990000,
                OldPrice = 34990000,
                Stock = 18,
                ImageUrl = "https://images.unsplash.com/photo-1592750475338-74b7b21085ab?auto=format&fit=crop&w=700&q=80",
                Description = "Màn hình ProMotion, chip A18 Pro, camera chuyên nghiệp và pin bền bỉ cho người dùng cao cấp.",
                IsFeatured = true,
                IsHotDeal = true
            },
            new Product
            {
                Name = "Samsung Galaxy S25 Ultra 12GB 256GB",
                Brand = "Samsung",
                Category = "Điện thoại",
                Price = 26990000,
                OldPrice = 31990000,
                Stock = 24,
                ImageUrl = "https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?auto=format&fit=crop&w=700&q=80",
                Description = "Flagship Android với bút S Pen, camera zoom xa và các tính năng AI hỗ trợ công việc.",
                IsFeatured = true,
                IsHotDeal = true
            },
            new Product
            {
                Name = "Xiaomi 15T Pro 5G 512GB",
                Brand = "Xiaomi",
                Category = "Điện thoại",
                Price = 15990000,
                OldPrice = 18990000,
                Stock = 30,
                ImageUrl = "https://images.unsplash.com/photo-1601784551446-20c9e07cdbdb?auto=format&fit=crop&w=700&q=80",
                Description = "Cấu hình mạnh, sạc nhanh và màn hình rực rỡ trong tầm giá.",
                IsFeatured = true,
                IsHotDeal = true
            },
            new Product
            {
                Name = "OPPO Reno 13 5G 256GB",
                Brand = "OPPO",
                Category = "Điện thoại",
                Price = 10990000,
                OldPrice = 12990000,
                Stock = 22,
                ImageUrl = "https://images.unsplash.com/photo-1606041011872-596597976b25?auto=format&fit=crop&w=700&q=80",
                Description = "Thiết kế mỏng nhẹ, camera chân dung đẹp và sạc nhanh tiện dụng.",
                IsFeatured = true
            },
            new Product
            {
                Name = "MacBook Air M3 13 inch 16GB 512GB",
                Brand = "Apple",
                Category = "Laptop",
                Price = 28990000,
                OldPrice = 32990000,
                Stock = 12,
                ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?auto=format&fit=crop&w=700&q=80",
                Description = "Laptop mỏng nhẹ, pin dài, phù hợp học tập, văn phòng và sáng tạo nội dung.",
                IsFeatured = true,
                IsHotDeal = true
            },
            new Product
            {
                Name = "ASUS Vivobook 15 OLED",
                Brand = "ASUS",
                Category = "Laptop",
                Price = 16990000,
                OldPrice = 19990000,
                Stock = 16,
                ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?auto=format&fit=crop&w=700&q=80",
                Description = "Màn OLED sắc nét, bàn phím thoải mái và hiệu năng ổn định cho làm việc hằng ngày.",
                IsFeatured = true
            },
            new Product
            {
                Name = "iPad Air M2 11 inch Wi-Fi 128GB",
                Brand = "Apple",
                Category = "Tablet",
                Price = 15990000,
                OldPrice = 17990000,
                Stock = 14,
                ImageUrl = "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?auto=format&fit=crop&w=700&q=80",
                Description = "Tablet đa năng cho ghi chú, học tập, giải trí và chỉnh sửa hình ảnh.",
                IsFeatured = true
            },
            new Product
            {
                Name = "Tai nghe Sony WH-1000XM5",
                Brand = "Sony",
                Category = "Âm thanh",
                Price = 7190000,
                OldPrice = 8990000,
                Stock = 20,
                ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=700&q=80",
                Description = "Chống ồn chủ động, âm thanh chi tiết và thời lượng pin dài.",
                IsHotDeal = true
            },
            new Product
            {
                Name = "Apple Watch Series 10 GPS 42mm",
                Brand = "Apple",
                Category = "Đồng hồ",
                Price = 9990000,
                OldPrice = 11990000,
                Stock = 15,
                ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?auto=format&fit=crop&w=700&q=80",
                Description = "Theo dõi sức khỏe, luyện tập và nhận thông báo ngay trên cổ tay.",
                IsFeatured = true
            },
            new Product
            {
                Name = "Màn hình LG UltraGear 27 inch 2K 165Hz",
                Brand = "LG",
                Category = "PC, Màn hình",
                Price = 6990000,
                OldPrice = 8490000,
                Stock = 10,
                ImageUrl = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?auto=format&fit=crop&w=700&q=80",
                Description = "Màn hình gaming tần số quét cao, màu sắc tốt và chân đế linh hoạt.",
                IsHotDeal = true
            }
        };

        foreach (var product in products)
        {
            await productRepository.AddAsync(product);
        }
    }

    private static async Task SeedOrdersAsync(IOrderRepository orderRepository, IProductRepository productRepository)
    {
        if ((await orderRepository.GetAllAsync()).Any())
        {
            return;
        }

        var products = (await productRepository.GetAllAsync()).ToList();
        if (products.Count == 0)
        {
            return;
        }

        Product Pick(string keyword)
        {
            return products.FirstOrDefault(product => product.Name.Contains(keyword, StringComparison.InvariantCultureIgnoreCase))
                ?? products.First();
        }

        var iphone = Pick("iPhone");
        var samsung = Pick("Samsung");
        var macbook = Pick("MacBook");
        var sony = Pick("Sony");

        var orders = new[]
        {
            new Order
            {
                Code = "DH20260524001",
                CustomerName = "Nguyễn Minh Anh",
                CustomerEmail = "minhanh@example.com",
                Phone = "0901000001",
                Address = "Quận 1, TP. Hồ Chí Minh",
                Status = "Completed",
                PaymentStatus = "Paid",
                CreatedAt = DateTime.UtcNow.AddDays(-6),
                PaidAt = DateTime.UtcNow.AddDays(-6).AddHours(1),
                Items =
                [
                    new OrderItem { ProductId = iphone.Id, ProductName = iphone.Name, Quantity = 1, UnitPrice = iphone.Price },
                    new OrderItem { ProductId = sony.Id, ProductName = sony.Name, Quantity = 1, UnitPrice = sony.Price }
                ]
            },
            new Order
            {
                Code = "DH20260524002",
                CustomerName = "Trần Quốc Bảo",
                CustomerEmail = "quocbao@example.com",
                Phone = "0901000002",
                Address = "Quận Cầu Giấy, Hà Nội",
                Status = "Shipping",
                PaymentStatus = "Paid",
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                PaidAt = DateTime.UtcNow.AddDays(-3).AddHours(2),
                Items =
                [
                    new OrderItem { ProductId = samsung.Id, ProductName = samsung.Name, Quantity = 2, UnitPrice = samsung.Price }
                ]
            },
            new Order
            {
                Code = "DH20260524003",
                CustomerName = "Lê Hoàng Nam",
                CustomerEmail = "hoangnam@example.com",
                Phone = "0901000003",
                Address = "Quận Hải Châu, Đà Nẵng",
                Status = "Pending",
                PaymentStatus = "Unpaid",
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                Items =
                [
                    new OrderItem { ProductId = macbook.Id, ProductName = macbook.Name, Quantity = 1, UnitPrice = macbook.Price }
                ]
            }
        };

        foreach (var order in orders)
        {
            await orderRepository.AddAsync(order);
        }
    }
}
