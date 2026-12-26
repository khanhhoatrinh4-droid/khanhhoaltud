using Microsoft.EntityFrameworkCore;
using Gourmet.API.Models;

namespace Gourmet.API.Data;

public class GourmetDbContext(DbContextOptions<GourmetDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Category>().HasIndex(x => x.CategoryName).IsUnique();
        modelBuilder.Entity<Product>().HasIndex(x => x.Barcode).IsUnique();
        modelBuilder.Entity<Product>().HasOne(x => x.Category).WithMany(x => x.Products)
            .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Customer>().HasIndex(x => x.PhoneNumber).IsUnique();
        modelBuilder.Entity<Customer>().Property(x => x.RewardPoints).HasDefaultValue(0);
        modelBuilder.Entity<Customer>().Property(x => x.MembershipRank).HasDefaultValue("Chuẩn");
        modelBuilder.Entity<User>().HasIndex(x => x.Username).IsUnique();
        modelBuilder.Entity<Order>().HasIndex(x => x.OrderCode).IsUnique();
        modelBuilder.Entity<Order>().HasOne<User>().WithMany()
            .HasForeignKey(x => x.CashierUsername).HasPrincipalKey(x => x.Username);
        modelBuilder.Entity<OrderDetail>().HasOne(x => x.Product).WithMany()
            .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Mì và pasta", Description = "Mì ramen vị miso Nhật Bản 100 g, Mì spaghetti số 5 Ý 500 g" },
            new Category { CategoryId = 2, CategoryName = "Dầu ăn và giấm", Description = "Dầu ô liu nguyên chất Tây Ban Nha 500 ml, Giấm balsamic Modena Ý 250 ml" },
            new Category { CategoryId = 3, CategoryName = "Bánh quy", Description = "Bánh quy bơ Đan Mạch 454 g, Bánh quy lúa mì Anh 250 g" },
            new Category { CategoryId = 4, CategoryName = "Sữa và phô mai", Description = "Sữa tươi nguyên kem Úc 1 lít, Phô mai cheddar New Zealand 200 g" },
            new Category { CategoryId = 5, CategoryName = "Gia vị và nước sốt", Description = "Sốt cà chua basil Ý 350 g, Nước tương Nhật Bản 250 ml" },
            new Category { CategoryId = 6, CategoryName = "Đồ hộp", Description = "Cá ngừ ngâm dầu Thái Lan 185 g, Đào ngâm Hy Lạp 820 g" },
            new Category { CategoryId = 7, CategoryName = "Cà phê và trà", Description = "Cà phê hạt Arabica Colombia 250 g, Trà Earl Grey Anh hộp 25 túi" },
            new Category { CategoryId = 8, CategoryName = "Hạt dinh dưỡng", Description = "Hạnh nhân rang Mỹ 200 g, Hạt mắc ca Úc 150 g" },
            new Category { CategoryId = 9, CategoryName = "Sô cô la", Description = "Sô cô la đen 70% Bỉ 100 g, Sô cô la sữa Thụy Sĩ 100 g" },
            new Category { CategoryId = 10, CategoryName = "Nước trái cây", Description = "Nước ép táo New Zealand 1 lít, Nước ép nho đỏ Tây Ban Nha 1 lít" },
            new Category { CategoryId = 11, CategoryName = "Trái cây tươi", Description = "Táo Envy New Zealand túi 1 kg, Nho xanh không hạt Úc hộp 500 g" },
            new Category { CategoryId = 12, CategoryName = "Thịt bò nhập khẩu", Description = "Thăn ngoại bò Úc 300 g, Ba chỉ bò Mỹ cuộn 500 g" },
            new Category { CategoryId = 13, CategoryName = "Hải sản đông lạnh", Description = "Phi lê cá hồi Na Uy 250 g, Sò điệp Nhật Bản 300 g" },
            new Category { CategoryId = 14, CategoryName = "Thịt nguội và xúc xích", Description = "Thịt nguội Parma Ý 80 g, Xúc xích Bratwurst Đức 300 g" },
            new Category { CategoryId = 15, CategoryName = "Ngũ cốc ăn sáng", Description = "Yến mạch cán dẹt Úc 500 g, Ngũ cốc granola trái cây Đức 375 g" },
            new Category { CategoryId = 16, CategoryName = "Mật ong và mứt", Description = "Mật ong Manuka New Zealand 250 g, Mứt dâu tây Pháp 370 g" },
            new Category { CategoryId = 17, CategoryName = "Gạo và ngũ cốc nguyên hạt", Description = "Gạo Japonica Nhật Bản 2 kg, Hạt diêm mạch Peru 500 g" },
            new Category { CategoryId = 18, CategoryName = "Rong biển và tảo", Description = "Rong biển cuộn cơm Hàn Quốc 10 lá, Tảo bẹ kombu Nhật Bản 100 g" },
            new Category { CategoryId = 19, CategoryName = "Kem lạnh", Description = "Kem vani Pháp 460 ml, Kem trà xanh Nhật Bản 100 ml" },
            new Category { CategoryId = 20, CategoryName = "Trái cây sấy", Description = "Nam việt quất sấy Mỹ 200 g, Mơ sấy Thổ Nhĩ Kỳ 250 g" });

        modelBuilder.Entity<Product>().HasData(
            new Product { ProductId = 1, Barcode = "893456789001", ProductName = "Mì ramen vị miso Nhật Bản 100 g", Price = 35000m, StockQuantity = 150, CategoryId = 1 },
            new Product { ProductId = 2, Barcode = "893456789002", ProductName = "Dầu ô liu nguyên chất Tây Ban Nha 500 ml", Price = 245000m, StockQuantity = 40, CategoryId = 2 },
            new Product { ProductId = 3, Barcode = "893456789003", ProductName = "Bánh quy bơ Đan Mạch 454 g", Price = 145000m, StockQuantity = 62, CategoryId = 3 },
            new Product { ProductId = 4, Barcode = "893456789004", ProductName = "Sữa tươi nguyên kem Úc 1 lít", Price = 48000m, StockQuantity = 35, CategoryId = 4 },
            new Product { ProductId = 5, Barcode = "893456789005", ProductName = "Sốt cà chua basil Ý 350 g", Price = 79000m, StockQuantity = 110, CategoryId = 5 },
            new Product { ProductId = 6, Barcode = "893456789006", ProductName = "Cá ngừ ngâm dầu Thái Lan 185 g", Price = 42000m, StockQuantity = 84, CategoryId = 6 },
            new Product { ProductId = 7, Barcode = "893456789007", ProductName = "Cà phê hạt Arabica Colombia 250 g", Price = 210000m, StockQuantity = 25, CategoryId = 7 },
            new Product { ProductId = 8, Barcode = "893456789008", ProductName = "Hạnh nhân rang Mỹ 200 g", Price = 139000m, StockQuantity = 72, CategoryId = 8 },
            new Product { ProductId = 9, Barcode = "893456789009", ProductName = "Sô cô la đen 70% Bỉ 100 g", Price = 89000m, StockQuantity = 56, CategoryId = 9 },
            new Product { ProductId = 10, Barcode = "893456789010", ProductName = "Nước ép táo New Zealand 1 lít", Price = 95000m, StockQuantity = 45, CategoryId = 10 },
            new Product { ProductId = 11, Barcode = "893456789011", ProductName = "Mì spaghetti số 5 Ý 500 g", Price = 59000m, StockQuantity = 38, CategoryId = 1 },
            new Product { ProductId = 12, Barcode = "893456789012", ProductName = "Giấm balsamic Modena Ý 250 ml", Price = 129000m, StockQuantity = 28, CategoryId = 2 },
            new Product { ProductId = 13, Barcode = "893456789013", ProductName = "Bánh quy lúa mì Anh 250 g", Price = 65000m, StockQuantity = 120, CategoryId = 3 },
            new Product { ProductId = 14, Barcode = "893456789014", ProductName = "Phô mai cheddar New Zealand 200 g", Price = 115000m, StockQuantity = 52, CategoryId = 4 },
            new Product { ProductId = 15, Barcode = "893456789015", ProductName = "Nước tương Nhật Bản 250 ml", Price = 72000m, StockQuantity = 48, CategoryId = 5 },
            new Product { ProductId = 16, Barcode = "893456789016", ProductName = "Đào ngâm Hy Lạp 820 g", Price = 99000m, StockQuantity = 30, CategoryId = 6 },
            new Product { ProductId = 17, Barcode = "893456789017", ProductName = "Trà Earl Grey Anh hộp 25 túi", Price = 125000m, StockQuantity = 96, CategoryId = 7 },
            new Product { ProductId = 18, Barcode = "893456789018", ProductName = "Hạt mắc ca Úc 150 g", Price = 169000m, StockQuantity = 50, CategoryId = 8 },
            new Product { ProductId = 19, Barcode = "893456789019", ProductName = "Sô cô la sữa Thụy Sĩ 100 g", Price = 85000m, StockQuantity = 56, CategoryId = 9 },
            new Product { ProductId = 20, Barcode = "893456789020", ProductName = "Nước ép nho đỏ Tây Ban Nha 1 lít", Price = 105000m, StockQuantity = 42, CategoryId = 10 },
            new Product { ProductId = 21, Barcode = "893456789021", ProductName = "Táo Envy New Zealand túi 1 kg", Price = 159000m, StockQuantity = 32, CategoryId = 11 },
            new Product { ProductId = 22, Barcode = "893456789022", ProductName = "Nho xanh không hạt Úc hộp 500 g", Price = 129000m, StockQuantity = 24, CategoryId = 11 },
            new Product { ProductId = 23, Barcode = "893456789023", ProductName = "Thăn ngoại bò Úc 300 g", Price = 195000m, StockQuantity = 18, CategoryId = 12 },
            new Product { ProductId = 24, Barcode = "893456789024", ProductName = "Ba chỉ bò Mỹ cuộn 500 g", Price = 149000m, StockQuantity = 25, CategoryId = 12 },
            new Product { ProductId = 25, Barcode = "893456789025", ProductName = "Phi lê cá hồi Na Uy 250 g", Price = 165000m, StockQuantity = 22, CategoryId = 13 },
            new Product { ProductId = 26, Barcode = "893456789026", ProductName = "Sò điệp Nhật Bản 300 g", Price = 235000m, StockQuantity = 16, CategoryId = 13 },
            new Product { ProductId = 27, Barcode = "893456789027", ProductName = "Thịt nguội Parma Ý 80 g", Price = 139000m, StockQuantity = 20, CategoryId = 14 },
            new Product { ProductId = 28, Barcode = "893456789028", ProductName = "Xúc xích Bratwurst Đức 300 g", Price = 115000m, StockQuantity = 30, CategoryId = 14 },
            new Product { ProductId = 29, Barcode = "893456789029", ProductName = "Yến mạch cán dẹt Úc 500 g", Price = 79000m, StockQuantity = 50, CategoryId = 15 },
            new Product { ProductId = 30, Barcode = "893456789030", ProductName = "Ngũ cốc granola trái cây Đức 375 g", Price = 125000m, StockQuantity = 36, CategoryId = 15 },
            new Product { ProductId = 31, Barcode = "893456789031", ProductName = "Mật ong Manuka New Zealand 250 g", Price = 449000m, StockQuantity = 12, CategoryId = 16 },
            new Product { ProductId = 32, Barcode = "893456789032", ProductName = "Mứt dâu tây Pháp 370 g", Price = 109000m, StockQuantity = 28, CategoryId = 16 },
            new Product { ProductId = 33, Barcode = "893456789033", ProductName = "Gạo Japonica Nhật Bản 2 kg", Price = 219000m, StockQuantity = 35, CategoryId = 17 },
            new Product { ProductId = 34, Barcode = "893456789034", ProductName = "Hạt diêm mạch Peru 500 g", Price = 145000m, StockQuantity = 27, CategoryId = 17 },
            new Product { ProductId = 35, Barcode = "893456789035", ProductName = "Rong biển cuộn cơm Hàn Quốc 10 lá", Price = 45000m, StockQuantity = 75, CategoryId = 18 },
            new Product { ProductId = 36, Barcode = "893456789036", ProductName = "Tảo bẹ kombu Nhật Bản 100 g", Price = 119000m, StockQuantity = 33, CategoryId = 18 },
            new Product { ProductId = 37, Barcode = "893456789037", ProductName = "Kem vani Pháp 460 ml", Price = 199000m, StockQuantity = 17, CategoryId = 19 },
            new Product { ProductId = 38, Barcode = "893456789038", ProductName = "Kem trà xanh Nhật Bản 100 ml", Price = 49000m, StockQuantity = 46, CategoryId = 19 },
            new Product { ProductId = 39, Barcode = "893456789039", ProductName = "Nam việt quất sấy Mỹ 200 g", Price = 95000m, StockQuantity = 38, CategoryId = 20 },
            new Product { ProductId = 40, Barcode = "893456789040", ProductName = "Mơ sấy Thổ Nhĩ Kỳ 250 g", Price = 115000m, StockQuantity = 26, CategoryId = 20 });

        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "32 Lê Duẩn, phường Sài Gòn, Thành phố Hồ Chí Minh", RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "91A Trần Quốc Thảo, phường Xuân Hòa, Thành phố Hồ Chí Minh", RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "318/6 Quang Trung, phường Gò Vấp, Thành phố Hồ Chí Minh", RewardPoints = 65 },
            new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "35 Nguyễn Thái Sơn, phường Hạnh Thông, Thành phố Hồ Chí Minh", RewardPoints = 520, MembershipRank = "Bạch Kim" },
            new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "147 Nguyễn Văn Trỗi, phường Phú Nhuận, Thành phố Hồ Chí Minh", RewardPoints = 80, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 6, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0933678901", Address = "40/12 Ấp Bắc, phường Tân Bình, Thành phố Hồ Chí Minh", RewardPoints = 210, MembershipRank = "Bạc" },
            new Customer { CustomerId = 7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0944789012", Address = "26 Tam Đảo, phường Hòa Hưng, Thành phố Hồ Chí Minh", RewardPoints = 21, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0966890123", Address = "15 Tân Phú, phường Tân Mỹ, Thành phố Hồ Chí Minh", RewardPoints = 410, MembershipRank = "Vàng" },
            new Customer { CustomerId = 9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0922901234", Address = "509/3 Kinh Dương Vương, phường An Lạc, Thành phố Hồ Chí Minh", RewardPoints = 95, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0971012345", Address = "73 Tân Vĩnh, phường Khánh Hội, Thành phố Hồ Chí Minh", RewardPoints = 650, MembershipRank = "Bạch Kim" },
            new Customer { CustomerId = 11, CustomerName = "Trương Đình Trọng", PhoneNumber = "0982123456", Address = "328B Lê Văn Khương, phường Thới An, Thành phố Hồ Chí Minh", RewardPoints = 52, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0904234567", Address = "225 Long Thuận, phường Long Phước, Thành phố Hồ Chí Minh", RewardPoints = 180, MembershipRank = "Bạc" },
            new Customer { CustomerId = 13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0915345678", Address = "62/5 Thoại Ngọc Hầu, phường Tân Phú, Thành phố Hồ Chí Minh", RewardPoints = 290, MembershipRank = "Bạc" },
            new Customer { CustomerId = 14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0936456789", Address = "18 Dương Quang Đông, phường Chánh Hưng, Thành phố Hồ Chí Minh", RewardPoints = 480, MembershipRank = "Vàng" },
            new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0977567890", Address = "768 Trần Hưng Đạo, phường An Đông, Thành phố Hồ Chí Minh", RewardPoints = 31, MembershipRank = "Chuẩn" });

        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, Username = "admin01", FullName = "Trịnh Khánh Hòa", Role = "Admin", PasswordHash = "AQAAAAIAAYagAAAAEJtH6O8v1EdX32GsfCo+1WMPP7OjHiQiFjUvh9mvrCZKZA20fSeeYV59LJeVBwTdzw==" },
            new User { UserId = 2, Username = "admin02", FullName = "Trần Giám Đốc", Role = "Admin", PasswordHash = "AQAAAAIAAYagAAAAELknkQpz4FBDNji5chOmW8jAYm+fOVKmfs/d1e86jKE1EdV/ST6B5PXNXSNkcxeIuQ==" },
            new User { UserId = 3, Username = "cashier01", FullName = "Lê Thu Ngân", Role = "Cashier", PasswordHash = "AQAAAAIAAYagAAAAEE9Y9Vp30piHrkOrEpa635fj/udnoHbsneA1RAwF1XSAHoB+by0FVK1PcVjTRFEAww==" },
            new User { UserId = 4, Username = "cashier02", FullName = "Phạm Bán Hàng", Role = "Cashier", PasswordHash = "AQAAAAIAAYagAAAAEG0B+KBLO6nX+wUdnPlrGP3qSMvzSz+aNoOJTTd45BqGrxdpJlh+R/KSsVYzC9tjxg==" },
            new User { UserId = 5, Username = "cashier03", FullName = "Hoàng Thu Ngân", Role = "Cashier", PasswordHash = "AQAAAAIAAYagAAAAEJvp58Squ/7xupjeIonI/JZYzBSI6P76obm2dHK0UguchbnK8KHv/03GofLkaYhUUA==" },
            new User { UserId = 6, Username = "cashier04", FullName = "Vũ Thị Quầy", Role = "Cashier", PasswordHash = "AQAAAAIAAYagAAAAEDuXRvenABjEZwsnRnSMgzXP0BhNjhsAJ/YcO8ePRJ92UjyvTOC74+/D8jUoYSf48Q==" },
            new User { UserId = 7, Username = "cashier05", FullName = "Đỗ Bán Lẻ", Role = "Cashier", PasswordHash = "AQAAAAIAAYagAAAAEHs/JhpQkX+6n9SDdJDhcHBDJGWamG1AWLPeI0LVvK2BiX7hW2ebC7G1K1Egu4No7A==" },
            new User { UserId = 8, Username = "ware01", FullName = "Ngô Quản Kho", Role = "Warehouse", PasswordHash = "AQAAAAIAAYagAAAAEORob3SB3E4DJx9KqgYJHjAU5QpAr7sKfWl4xLcLSxlro8SJk9crGRb3/mtdFrnawg==" },
            new User { UserId = 9, Username = "ware02", FullName = "Bùi Kiểm Kê", Role = "Warehouse", PasswordHash = "AQAAAAIAAYagAAAAEG6Fg8hLzNSCKj3OwvZu7yPNWWNriP5ouivCDyX1Z3tiPFi5qJLMijMMELh9CYveKw==" },
            new User { UserId = 10, Username = "ware03", FullName = "Dương Thủ Kho", Role = "Warehouse", PasswordHash = "AQAAAAIAAYagAAAAEFkXROJYo+acZ7xMHkjm0n4Vd84tuybnPVShMNV9xD3BnecuU5T7A8Twnt6zvoZb8w==" },
            new User { UserId = 11, Username = "ware04", FullName = "Lý Nhập Hàng", Role = "Warehouse", PasswordHash = "AQAAAAIAAYagAAAAEArt7vtAWmVBvcCGjz+D0aIyZm3fJLOJCr3bhxr+ntRtY8J32Ms4Sq8Xde/W7MKsEw==" },
            new User { UserId = 12, Username = "admin_backup", FullName = "Đặng Hỗ Trợ", Role = "Admin", PasswordHash = "AQAAAAIAAYagAAAAENVwpfALk7/z64Jyeoa2FTfiaFSnuH16yEGlnOzWi4Gq8zn4zcQoQq6lA3e8xKbf4w==" },
            new User { UserId = 13, Username = "cashier06", FullName = "Hồ Ca Chiều", Role = "Cashier", PasswordHash = "AQAAAAIAAYagAAAAENbUZvffekXyTxh2e9nc8DKHJ20GyXoMl5GGEZSCqcT0I4cY2kJo2XUSIax7VvDTiw==" },
            new User { UserId = 14, Username = "ware05", FullName = "Trương Vận Chuyển", Role = "Warehouse", PasswordHash = "AQAAAAIAAYagAAAAEHpxQIfNSSJkZg7uxP37J0En+snq/7Ot3BuS+1zqyAD7RfMNAxA9u31SIejNqlmOGg==" },
            new User { UserId = 15, Username = "supervisor", FullName = "Mai Giám Sát", Role = "Admin", PasswordHash = "AQAAAAIAAYagAAAAEH6DOqEMRxlhAfTlRB50C8Mbktau/hB48XXLOlRtVDIP9rNBpNUMc/+oKmpH/vb0pg==" });

        modelBuilder.Entity<Order>().HasData(
            new Order { OrderId = 1, OrderCode = "HD20261001-001", CreatedDate = new DateTime(2026, 10, 1, 8, 30, 0), CustomerId = 1, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 203000m, RewardPoints = 20 },
            new Order { OrderId = 2, OrderCode = "HD20261001-002", CreatedDate = new DateTime(2026, 10, 1, 9, 15, 0), CustomerId = 2, CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 324000m, RewardPoints = 32 },
            new Order { OrderId = 3, OrderCode = "HD20261001-003", CreatedDate = new DateTime(2026, 10, 1, 10, 0, 0), CustomerId = 3, CashierUsername = "cashier02", TotalItems = 10, FinalAmount = 650000m, RewardPoints = 65 },
            new Order { OrderId = 4, OrderCode = "HD20261002-001", CreatedDate = new DateTime(2026, 10, 2, 8, 45, 0), CustomerId = 4, CashierUsername = "cashier02", TotalItems = 4, FinalAmount = 356000m, RewardPoints = 35 },
            new Order { OrderId = 5, OrderCode = "HD20261002-002", CreatedDate = new DateTime(2026, 10, 2, 11, 20, 0), CustomerId = 5, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 178000m, RewardPoints = 17 },
            new Order { OrderId = 6, OrderCode = "HD20261003-001", CreatedDate = new DateTime(2026, 10, 3, 14, 10, 0), CustomerId = 6, CashierUsername = "cashier03", TotalItems = 1, FinalAmount = 48000m, RewardPoints = 4 },
            new Order { OrderId = 7, OrderCode = "HD20261003-002", CreatedDate = new DateTime(2026, 10, 3, 16, 40, 0), CustomerId = 7, CashierUsername = "cashier04", TotalItems = 5, FinalAmount = 210000m, RewardPoints = 21 },
            new Order { OrderId = 8, OrderCode = "HD20261004-001", CreatedDate = new DateTime(2026, 10, 4, 9, 05, 0), CustomerId = 8, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 224000m, RewardPoints = 22 },
            new Order { OrderId = 9, OrderCode = "HD20261004-002", CreatedDate = new DateTime(2026, 10, 4, 13, 30, 0), CustomerId = 9, CashierUsername = "cashier05", TotalItems = 4, FinalAmount = 639000m, RewardPoints = 63 },
            new Order { OrderId = 10, OrderCode = "HD20261005-001", CreatedDate = new DateTime(2026, 10, 5, 10, 50, 0), CustomerId = 10, CashierUsername = "cashier05", TotalItems = 4, FinalAmount = 434000m, RewardPoints = 43 },
            new Order { OrderId = 11, OrderCode = "HD20261005-002", CreatedDate = new DateTime(2026, 10, 5, 17, 15, 0), CustomerId = 11, CashierUsername = "cashier02", TotalItems = 8, FinalAmount = 520000m, RewardPoints = 52 },
            new Order { OrderId = 12, OrderCode = "HD20261006-001", CreatedDate = new DateTime(2026, 10, 6, 8, 20, 0), CustomerId = 12, CashierUsername = "cashier02", TotalItems = 2, FinalAmount = 96000m, RewardPoints = 9 },
            new Order { OrderId = 13, OrderCode = "HD20261006-002", CreatedDate = new DateTime(2026, 10, 6, 15, 00, 0), CustomerId = 13, CashierUsername = "cashier02", TotalItems = 3, FinalAmount = 285000m, RewardPoints = 28 },
            new Order { OrderId = 14, OrderCode = "HD20261007-001", CreatedDate = new DateTime(2026, 10, 7, 12, 10, 0), CustomerId = 14, CashierUsername = "cashier02", TotalItems = 1, FinalAmount = 99000m, RewardPoints = 9 },
            new Order { OrderId = 15, OrderCode = "HD20261007-002", CreatedDate = new DateTime(2026, 10, 7, 18, 45, 0), CustomerId = 15, CashierUsername = "cashier01", TotalItems = 4, FinalAmount = 316000m, RewardPoints = 31 });

        modelBuilder.Entity<OrderDetail>().HasData(
            new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 5, Quantity = 1, UnitPrice = 79000m, LineTotal = 79000m },
            new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 35000m, LineTotal = 35000m },
            new OrderDetail { OrderDetailId = 3, OrderId = 1, ProductId = 9, Quantity = 1, UnitPrice = 89000m, LineTotal = 89000m },
            new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 245000m, LineTotal = 245000m },
            new OrderDetail { OrderDetailId = 5, OrderId = 2, ProductId = 5, Quantity = 1, UnitPrice = 79000m, LineTotal = 79000m },
            new OrderDetail { OrderDetailId = 6, OrderId = 3, ProductId = 13, Quantity = 10, UnitPrice = 65000m, LineTotal = 650000m },
            new OrderDetail { OrderDetailId = 7, OrderId = 4, ProductId = 9, Quantity = 4, UnitPrice = 89000m, LineTotal = 356000m },
            new OrderDetail { OrderDetailId = 8, OrderId = 5, ProductId = 9, Quantity = 1, UnitPrice = 89000m, LineTotal = 89000m },
            new OrderDetail { OrderDetailId = 9, OrderId = 5, ProductId = 9, Quantity = 1, UnitPrice = 89000m, LineTotal = 89000m },
            new OrderDetail { OrderDetailId = 10, OrderId = 6, ProductId = 4, Quantity = 1, UnitPrice = 48000m, LineTotal = 48000m },
            new OrderDetail { OrderDetailId = 11, OrderId = 7, ProductId = 6, Quantity = 5, UnitPrice = 42000m, LineTotal = 210000m },
            new OrderDetail { OrderDetailId = 12, OrderId = 8, ProductId = 16, Quantity = 1, UnitPrice = 99000m, LineTotal = 99000m },
            new OrderDetail { OrderDetailId = 13, OrderId = 8, ProductId = 17, Quantity = 1, UnitPrice = 125000m, LineTotal = 125000m },
            new OrderDetail { OrderDetailId = 14, OrderId = 9, ProductId = 3, Quantity = 2, UnitPrice = 145000m, LineTotal = 290000m },
            new OrderDetail { OrderDetailId = 15, OrderId = 9, ProductId = 7, Quantity = 1, UnitPrice = 210000m, LineTotal = 210000m },
            new OrderDetail { OrderDetailId = 16, OrderId = 10, ProductId = 4, Quantity = 2, UnitPrice = 48000m, LineTotal = 96000m },
            new OrderDetail { OrderDetailId = 17, OrderId = 10, ProductId = 18, Quantity = 2, UnitPrice = 169000m, LineTotal = 338000m },
            new OrderDetail { OrderDetailId = 18, OrderId = 14, ProductId = 16, Quantity = 1, UnitPrice = 99000m, LineTotal = 99000m },
            new OrderDetail { OrderDetailId = 19, OrderId = 9, ProductId = 8, Quantity = 1, UnitPrice = 139000m, LineTotal = 139000m },
            new OrderDetail { OrderDetailId = 20, OrderId = 11, ProductId = 13, Quantity = 8, UnitPrice = 65000m, LineTotal = 520000m },
            new OrderDetail { OrderDetailId = 21, OrderId = 12, ProductId = 4, Quantity = 2, UnitPrice = 48000m, LineTotal = 96000m },
            new OrderDetail { OrderDetailId = 22, OrderId = 13, ProductId = 10, Quantity = 3, UnitPrice = 95000m, LineTotal = 285000m },
            new OrderDetail { OrderDetailId = 23, OrderId = 15, ProductId = 5, Quantity = 4, UnitPrice = 79000m, LineTotal = 316000m });
    }
}
