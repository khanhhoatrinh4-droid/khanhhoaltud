using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : DbContext(options)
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
            new Category { CategoryId = 1, CategoryName = "Rửa chén", Description = "Nước rửa chén chanh 250 ml, Nước rửa chén quế can 3,8 kg" },
            new Category { CategoryId = 2, CategoryName = "Giặt quần áo", Description = "Nước giặt cửa trước 3,6 kg, Bột giặt túi 400 g" },
            new Category { CategoryId = 3, CategoryName = "Nước xả vải", Description = "Nước xả hương hoa 350 ml, Nước xả vải túi 1,6 lít" },
            new Category { CategoryId = 4, CategoryName = "Lau sàn", Description = "Nước lau sàn sả chanh 1,5 lít, Dung dịch lau sàn gỗ 1 lít" },
            new Category { CategoryId = 5, CategoryName = "Vệ sinh bếp", Description = "Xịt tẩy dầu mỡ 500 ml, Viên rửa bát hộp 20 viên" },
            new Category { CategoryId = 6, CategoryName = "Tẩy rửa nhà tắm", Description = "Gel tẩy bồn cầu 750 ml, Chai tẩy cặn vòi sen 300 ml" },
            new Category { CategoryId = 7, CategoryName = "Lau kính", Description = "Nước lau kính 500 ml, Nước lau kính túi 450 ml" },
            new Category { CategoryId = 8, CategoryName = "Tẩy trắng", Description = "Nước tẩy trắng Javel 1 lít, Bột tẩy oxy hộp 400 g" },
            new Category { CategoryId = 9, CategoryName = "Rửa tay", Description = "Nước rửa tay trà xanh 500 ml, Nước rửa tay túi 400 ml" },
            new Category { CategoryId = 10, CategoryName = "Dụng cụ vệ sinh", Description = "Miếng rửa chén 2 lớp bộ 3, Khăn lau đa năng 30 × 30 cm" });

        modelBuilder.Entity<Product>().HasData(
            new Product { ProductId = 1, Barcode = "893456789001", ProductName = "Nước rửa chén chanh 250 ml", Price = 12500m, StockQuantity = 150, CategoryId = 1 },
            new Product { ProductId = 2, Barcode = "893456789002", ProductName = "Nước giặt cửa trước 3,6 kg", Price = 135000m, StockQuantity = 40, CategoryId = 2 },
            new Product { ProductId = 3, Barcode = "893456789003", ProductName = "Nước xả hương hoa 350 ml", Price = 25000m, StockQuantity = 62, CategoryId = 3 },
            new Product { ProductId = 4, Barcode = "893456789004", ProductName = "Nước lau sàn sả chanh 1,5 lít", Price = 54000m, StockQuantity = 35, CategoryId = 4 },
            new Product { ProductId = 5, Barcode = "893456789005", ProductName = "Miếng rửa chén 2 lớp bộ 3", Price = 10000m, StockQuantity = 110, CategoryId = 10 },
            new Product { ProductId = 6, Barcode = "893456789006", ProductName = "Bột giặt túi 400 g", Price = 18000m, StockQuantity = 84, CategoryId = 2 },
            new Product { ProductId = 7, Barcode = "893456789007", ProductName = "Xịt tẩy dầu mỡ 500 ml", Price = 49000m, StockQuantity = 25, CategoryId = 5 },
            new Product { ProductId = 8, Barcode = "893456789008", ProductName = "Gel tẩy bồn cầu 750 ml", Price = 39000m, StockQuantity = 72, CategoryId = 6 },
            new Product { ProductId = 9, Barcode = "893456789009", ProductName = "Nước lau kính 500 ml", Price = 34500m, StockQuantity = 56, CategoryId = 7 },
            new Product { ProductId = 10, Barcode = "893456789010", ProductName = "Nước tẩy trắng Javel 1 lít", Price = 26000m, StockQuantity = 45, CategoryId = 8 },
            new Product { ProductId = 11, Barcode = "893456789011", ProductName = "Nước rửa tay trà xanh 500 ml", Price = 42000m, StockQuantity = 38, CategoryId = 9 },
            new Product { ProductId = 12, Barcode = "893456789012", ProductName = "Nước rửa chén quế can 3,8 kg", Price = 105000m, StockQuantity = 28, CategoryId = 1 },
            new Product { ProductId = 13, Barcode = "893456789013", ProductName = "Khăn lau đa năng 30 × 30 cm", Price = 9500m, StockQuantity = 120, CategoryId = 10 },
            new Product { ProductId = 14, Barcode = "893456789014", ProductName = "Nước xả vải túi 1,6 lít", Price = 89000m, StockQuantity = 52, CategoryId = 3 },
            new Product { ProductId = 15, Barcode = "893456789015", ProductName = "Dung dịch lau sàn gỗ 1 lít", Price = 68000m, StockQuantity = 48, CategoryId = 4 },
            new Product { ProductId = 16, Barcode = "893456789016", ProductName = "Viên rửa bát hộp 20 viên", Price = 125000m, StockQuantity = 30, CategoryId = 5 },
            new Product { ProductId = 17, Barcode = "893456789017", ProductName = "Chai tẩy cặn vòi sen 300 ml", Price = 45000m, StockQuantity = 96, CategoryId = 6 },
            new Product { ProductId = 18, Barcode = "893456789018", ProductName = "Nước lau kính túi 450 ml", Price = 24000m, StockQuantity = 50, CategoryId = 7 },
            new Product { ProductId = 19, Barcode = "893456789019", ProductName = "Bột tẩy oxy hộp 400 g", Price = 59000m, StockQuantity = 56, CategoryId = 8 },
            new Product { ProductId = 20, Barcode = "893456789020", ProductName = "Nước rửa tay túi 400 ml", Price = 32000m, StockQuantity = 42, CategoryId = 9 });

        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Phường Sài Gòn, Thành phố Hồ Chí Minh", RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Phường Xuân Hòa, Thành phố Hồ Chí Minh", RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Phường Gò Vấp, Thành phố Hồ Chí Minh", RewardPoints = 10 },
            new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "Phường Hạnh Thông, Thành phố Hồ Chí Minh", RewardPoints = 520, MembershipRank = "Bạch Kim" },
            new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "Phường Phú Nhuận, Thành phố Hồ Chí Minh", RewardPoints = 80, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 6, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0933678901", Address = "Phường Tân Bình, Thành phố Hồ Chí Minh", RewardPoints = 210, MembershipRank = "Bạc" },
            new Customer { CustomerId = 7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0944789012", Address = "Phường Hòa Hưng, Thành phố Hồ Chí Minh", RewardPoints = 15, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0966890123", Address = "Phường Tân Mỹ, Thành phố Hồ Chí Minh", RewardPoints = 410, MembershipRank = "Vàng" },
            new Customer { CustomerId = 9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0922901234", Address = "Phường An Lạc, Thành phố Hồ Chí Minh", RewardPoints = 95, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0971012345", Address = "Phường Khánh Hội, Thành phố Hồ Chí Minh", RewardPoints = 650, MembershipRank = "Bạch Kim" },
            new Customer { CustomerId = 11, CustomerName = "Trương Đình Trọng", PhoneNumber = "0982123456", Address = "Phường Thới An, Thành phố Hồ Chí Minh", RewardPoints = 30, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0904234567", Address = "Phường Long Phước, Thành phố Hồ Chí Minh", RewardPoints = 180, MembershipRank = "Bạc" },
            new Customer { CustomerId = 13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0915345678", Address = "Phường Tân Phú, Thành phố Hồ Chí Minh", RewardPoints = 290, MembershipRank = "Bạc" },
            new Customer { CustomerId = 14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0936456789", Address = "Phường Chánh Hưng, Thành phố Hồ Chí Minh", RewardPoints = 480, MembershipRank = "Vàng" },
            new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0977567890", Address = "Phường An Đông, Thành phố Hồ Chí Minh", RewardPoints = 4, MembershipRank = "Chuẩn" });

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
            new Order { OrderId = 1, OrderCode = "HD20261001-001", CreatedDate = new DateTime(2026, 10, 1, 8, 30, 0), CustomerId = 1, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 57000m, RewardPoints = 5 },
            new Order { OrderId = 2, OrderCode = "HD20261001-002", CreatedDate = new DateTime(2026, 10, 1, 9, 15, 0), CustomerId = 2, CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 145000m, RewardPoints = 14 },
            new Order { OrderId = 3, OrderCode = "HD20261001-003", CreatedDate = new DateTime(2026, 10, 1, 10, 0, 0), CustomerId = 3, CashierUsername = "cashier02", TotalItems = 10, FinalAmount = 95000m, RewardPoints = 9 },
            new Order { OrderId = 4, OrderCode = "HD20261002-001", CreatedDate = new DateTime(2026, 10, 2, 8, 45, 0), CustomerId = 4, CashierUsername = "cashier02", TotalItems = 4, FinalAmount = 138000m, RewardPoints = 13 },
            new Order { OrderId = 5, OrderCode = "HD20261002-002", CreatedDate = new DateTime(2026, 10, 2, 11, 20, 0), CustomerId = 5, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 69000m, RewardPoints = 6 },
            new Order { OrderId = 6, OrderCode = "HD20261003-001", CreatedDate = new DateTime(2026, 10, 3, 14, 10, 0), CustomerId = 6, CashierUsername = "cashier03", TotalItems = 1, FinalAmount = 54000m, RewardPoints = 5 },
            new Order { OrderId = 7, OrderCode = "HD20261003-002", CreatedDate = new DateTime(2026, 10, 3, 16, 40, 0), CustomerId = 7, CashierUsername = "cashier04", TotalItems = 5, FinalAmount = 90000m, RewardPoints = 9 },
            new Order { OrderId = 8, OrderCode = "HD20261004-001", CreatedDate = new DateTime(2026, 10, 4, 9, 05, 0), CustomerId = 8, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 170000m, RewardPoints = 17 },
            new Order { OrderId = 9, OrderCode = "HD20261004-002", CreatedDate = new DateTime(2026, 10, 4, 13, 30, 0), CustomerId = 9, CashierUsername = "cashier05", TotalItems = 4, FinalAmount = 138000m, RewardPoints = 13 },
            new Order { OrderId = 10, OrderCode = "HD20261005-001", CreatedDate = new DateTime(2026, 10, 5, 10, 50, 0), CustomerId = 10, CashierUsername = "cashier05", TotalItems = 4, FinalAmount = 156000m, RewardPoints = 15 },
            new Order { OrderId = 11, OrderCode = "HD20261005-002", CreatedDate = new DateTime(2026, 10, 5, 17, 15, 0), CustomerId = 11, CashierUsername = "cashier02", TotalItems = 8, FinalAmount = 76000m, RewardPoints = 7 },
            new Order { OrderId = 12, OrderCode = "HD20261006-001", CreatedDate = new DateTime(2026, 10, 6, 8, 20, 0), CustomerId = 12, CashierUsername = "cashier02", TotalItems = 2, FinalAmount = 108000m, RewardPoints = 10 },
            new Order { OrderId = 13, OrderCode = "HD20261006-002", CreatedDate = new DateTime(2026, 10, 6, 15, 00, 0), CustomerId = 13, CashierUsername = "cashier02", TotalItems = 3, FinalAmount = 78000m, RewardPoints = 7 },
            new Order { OrderId = 14, OrderCode = "HD20261007-001", CreatedDate = new DateTime(2026, 10, 7, 12, 10, 0), CustomerId = 14, CashierUsername = "cashier02", TotalItems = 1, FinalAmount = 125000m, RewardPoints = 12 },
            new Order { OrderId = 15, OrderCode = "HD20261007-002", CreatedDate = new DateTime(2026, 10, 7, 18, 45, 0), CustomerId = 15, CashierUsername = "cashier01", TotalItems = 4, FinalAmount = 40000m, RewardPoints = 4 });

        modelBuilder.Entity<OrderDetail>().HasData(
            new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 5, Quantity = 1, UnitPrice = 10000m, LineTotal = 10000m },
            new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 12500m, LineTotal = 12500m },
            new OrderDetail { OrderDetailId = 3, OrderId = 1, ProductId = 9, Quantity = 1, UnitPrice = 34500m, LineTotal = 34500m },
            new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 135000m, LineTotal = 135000m },
            new OrderDetail { OrderDetailId = 5, OrderId = 2, ProductId = 5, Quantity = 1, UnitPrice = 10000m, LineTotal = 10000m },
            new OrderDetail { OrderDetailId = 6, OrderId = 3, ProductId = 13, Quantity = 10, UnitPrice = 9500m, LineTotal = 95000m },
            new OrderDetail { OrderDetailId = 7, OrderId = 4, ProductId = 9, Quantity = 4, UnitPrice = 34500m, LineTotal = 138000m },
            new OrderDetail { OrderDetailId = 8, OrderId = 5, ProductId = 9, Quantity = 1, UnitPrice = 34500m, LineTotal = 34500m },
            new OrderDetail { OrderDetailId = 9, OrderId = 5, ProductId = 9, Quantity = 1, UnitPrice = 34500m, LineTotal = 34500m },
            new OrderDetail { OrderDetailId = 10, OrderId = 6, ProductId = 4, Quantity = 1, UnitPrice = 54000m, LineTotal = 54000m },
            new OrderDetail { OrderDetailId = 11, OrderId = 7, ProductId = 6, Quantity = 5, UnitPrice = 18000m, LineTotal = 90000m },
            new OrderDetail { OrderDetailId = 12, OrderId = 8, ProductId = 16, Quantity = 1, UnitPrice = 125000m, LineTotal = 125000m },
            new OrderDetail { OrderDetailId = 13, OrderId = 8, ProductId = 17, Quantity = 1, UnitPrice = 45000m, LineTotal = 45000m },
            new OrderDetail { OrderDetailId = 14, OrderId = 9, ProductId = 3, Quantity = 2, UnitPrice = 25000m, LineTotal = 50000m },
            new OrderDetail { OrderDetailId = 15, OrderId = 9, ProductId = 7, Quantity = 1, UnitPrice = 49000m, LineTotal = 49000m },
            new OrderDetail { OrderDetailId = 16, OrderId = 10, ProductId = 4, Quantity = 2, UnitPrice = 54000m, LineTotal = 108000m },
            new OrderDetail { OrderDetailId = 17, OrderId = 10, ProductId = 18, Quantity = 2, UnitPrice = 24000m, LineTotal = 48000m },
            new OrderDetail { OrderDetailId = 18, OrderId = 14, ProductId = 16, Quantity = 1, UnitPrice = 125000m, LineTotal = 125000m },
            new OrderDetail { OrderDetailId = 19, OrderId = 9, ProductId = 8, Quantity = 1, UnitPrice = 39000m, LineTotal = 39000m },
            new OrderDetail { OrderDetailId = 20, OrderId = 11, ProductId = 13, Quantity = 8, UnitPrice = 9500m, LineTotal = 76000m },
            new OrderDetail { OrderDetailId = 21, OrderId = 12, ProductId = 4, Quantity = 2, UnitPrice = 54000m, LineTotal = 108000m },
            new OrderDetail { OrderDetailId = 22, OrderId = 13, ProductId = 10, Quantity = 3, UnitPrice = 26000m, LineTotal = 78000m },
            new OrderDetail { OrderDetailId = 23, OrderId = 15, ProductId = 5, Quantity = 4, UnitPrice = 10000m, LineTotal = 40000m });
    }
}
