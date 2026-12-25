using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MotoShop.Data.Enums;
using MotoShop.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MotoShop.Data.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(MotoShopDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            try
            {
                // 1. SEED ROLES
                if (!roleManager.Roles.Any())
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                    await roleManager.CreateAsync(new IdentityRole("Staff"));
                    await roleManager.CreateAsync(new IdentityRole("Customer"));
                }

                // 2. SEED ADMIN & DEMO USER
                if (!userManager.Users.Any(u => u.UserName == "admin@motoshop.vn"))
                {
                    var admin = new IdentityUser
                    {
                        UserName = "admin@motoshop.vn",
                        Email = "admin@motoshop.vn",
                        EmailConfirmed = true
                    };
                    await userManager.CreateAsync(admin, "Admin@123");
                    await userManager.AddToRoleAsync(admin, "Admin");
                }

                if (!userManager.Users.Any(u => u.UserName == "user@motoshop.vn"))
                {
                    var demoUser = new IdentityUser
                    {
                        UserName = "user@motoshop.vn",
                        Email = "user@motoshop.vn",
                        EmailConfirmed = true
                    };
                    var createRes = await userManager.CreateAsync(demoUser, "User@123");
                    if (createRes.Succeeded)
                    {
                        await userManager.AddToRoleAsync(demoUser, "Customer");
                        if (!context.Customers.Any(c => c.UserId == demoUser.Id || c.Email == "user@motoshop.vn"))
                        {
                            context.Customers.Add(new Customer
                            {
                                UserId = demoUser.Id,
                                FullName = "Khách hàng Demo",
                                Email = "user@motoshop.vn",
                                Phone = "0909123456",
                                Address = "123 Đường Số 1, Quận 1, TP.HCM",
                                CreatedDate = DateTime.Now
                            });
                            await context.SaveChangesAsync();
                        }
                    }
                }

                // 3. SEED STORE SETTINGS
                if (!context.StoreSettings.Any())
                {
                    context.StoreSettings.Add(new StoreSetting
                    {
                        StoreName = "MotoShop DACS",
                        Phone = "0123.456.789",
                        Email = "support@motoshop.vn",
                        Address = "123 Đường Số 1, Quận 1, TP.HCM",
                        Facebook = "https://facebook.com/motoshop",
                        Zalo = "https://zalo.me/0123456789",
                        LogoUrl = "/assets/img/logo.png"
                    });
                    await context.SaveChangesAsync();
                }

                // 4. SEED MOTORBIKE MODELS
                if (!context.MotorbikeModels.Any())
                {
                    var honda = new MotorbikeModel { ModelName = "Honda", Manufacturer = "Honda" };
                    var yamaha = new MotorbikeModel { ModelName = "Yamaha", Manufacturer = "Yamaha" };
                    var suzuki = new MotorbikeModel { ModelName = "Suzuki", Manufacturer = "Suzuki" };
                    var kawasaki = new MotorbikeModel { ModelName = "Kawasaki", Manufacturer = "Kawasaki" };
                    context.MotorbikeModels.AddRange(honda, yamaha, suzuki, kawasaki);
                    await context.SaveChangesAsync();

                    context.MotorbikeModels.AddRange(new List<MotorbikeModel>
                    {
                        new MotorbikeModel { ModelName = "Wave Alpha", ParentId = honda.ModelId, Manufacturer = "Honda" },
                        new MotorbikeModel { ModelName = "Winner X", ParentId = honda.ModelId, Manufacturer = "Honda" },
                        new MotorbikeModel { ModelName = "Vario 160", ParentId = honda.ModelId, Manufacturer = "Honda" },
                        new MotorbikeModel { ModelName = "Air Blade 160", ParentId = honda.ModelId, Manufacturer = "Honda" },
                        new MotorbikeModel { ModelName = "PCX 160", ParentId = honda.ModelId, Manufacturer = "Honda" },
                        new MotorbikeModel { ModelName = "SH 125i", ParentId = honda.ModelId, Manufacturer = "Honda" },
                        new MotorbikeModel { ModelName = "CB150R", ParentId = honda.ModelId, Manufacturer = "Honda" },
                        new MotorbikeModel { ModelName = "Exciter 155", ParentId = yamaha.ModelId, Manufacturer = "Yamaha" },
                        new MotorbikeModel { ModelName = "NVX 155", ParentId = yamaha.ModelId, Manufacturer = "Yamaha" },
                        new MotorbikeModel { ModelName = "FreeGo 125", ParentId = yamaha.ModelId, Manufacturer = "Yamaha" },
                        new MotorbikeModel { ModelName = "MT-07", ParentId = yamaha.ModelId, Manufacturer = "Yamaha" },
                        new MotorbikeModel { ModelName = "Raider R150", ParentId = suzuki.ModelId, Manufacturer = "Suzuki" },
                        new MotorbikeModel { ModelName = "Ninja 400", ParentId = kawasaki.ModelId, Manufacturer = "Kawasaki" }
                    });
                    await context.SaveChangesAsync();
                }

                // 5. SEED CATEGORIES
                if (!context.Categories.Any())
                {
                    context.Categories.AddRange(new List<Category>
                    {
                        new Category { CategoryName = "Dầu nhớt & Bôi trơn",  Slug = "dau-nhot-boi-tron",  Icon = "bxs-droplet",     ImageUrl = "/assets/img/categories/dau-nhot-boi-tron.png", IsActive = true },
                        new Category { CategoryName = "Lốp xe & Vành",         Slug = "lop-xe-vanh",        Icon = "bx-rotate-right",  ImageUrl = "/assets/img/categories/lop-xe-vanh.png",       IsActive = true },
                        new Category { CategoryName = "Hệ thống phanh",        Slug = "he-thong-phanh",     Icon = "bxs-stop-circle",  ImageUrl = "/assets/img/categories/he-thong-phanh.png",    IsActive = true },
                        new Category { CategoryName = "Giảm xóc",              Slug = "giam-xoc",           Icon = "bx-equalizer",     ImageUrl = "/assets/img/categories/giam-xoc.png",          IsActive = true },
                        new Category { CategoryName = "Ắc quy & Điện",         Slug = "ac-quy-dien",        Icon = "bx-bolt-circle",   ImageUrl = "/assets/img/categories/ac-quy-dien.png",       IsActive = true },
                        new Category { CategoryName = "Mũ & Bảo hộ",           Slug = "mu-bao-ho",          Icon = "bx-hard-hat",      ImageUrl = "/assets/img/categories/mu-bao-ho.png",         IsActive = true },
                        new Category { CategoryName = "Phụ tùng & Phụ kiện",   Slug = "phu-tung-phu-kien",  Icon = "bx-cog",           ImageUrl = "/assets/img/categories/phu-tung-phu-kien.png", IsActive = true }
                    });
                    await context.SaveChangesAsync();
                }

                // 6. SEED BRANDS — thêm từng brand nếu chưa có (upsert-style)
                var brandList = new List<(string Name, string Logo)>
                {
                    ("Motul", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/91/Motul_logo.svg/512px-Motul_logo.svg.png"),
                    ("Liqui Moly", "https://upload.wikimedia.org/wikipedia/commons/thumb/2/27/Liqui-Moly_logo.svg/512px-Liqui-Moly_logo.svg.png"),
                    ("Brembo", "https://upload.wikimedia.org/wikipedia/commons/thumb/1/18/Brembo_logo.svg/512px-Brembo_logo.svg.png"),
                    ("Michelin", "https://upload.wikimedia.org/wikipedia/commons/thumb/3/38/Michelin_logo.svg/512px-Michelin_logo.svg.png"),
                    ("Ohlins", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/6e/Ohlins_logo.svg/512px-Ohlins_logo.svg.png"),
                    ("YSS", "https://yssthailand.com/images/stories/logo/yss_logo.png"),
                    ("Honda", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7b/Honda_Logo.svg/512px-Honda_Logo.svg.png"),
                    ("Yamaha", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/47/Yamaha_Motor_logo.svg/512px-Yamaha_Motor_logo.svg.png"),
                    ("NGK", "https://upload.wikimedia.org/wikipedia/commons/thumb/1/1e/NGK_logo.svg/512px-NGK_logo.svg.png")
                };
                foreach (var (name, logo) in brandList)
                {
                    if (!context.Brands.Any(b => b.BrandName == name))
                    {
                        context.Brands.Add(new Brand { BrandName = name, LogoUrl = logo });
                    }
                }
                await context.SaveChangesAsync();

                // 7. SEED SHIPPING METHODS
                if (!context.ShippingMethods.Any())
                {
                    context.ShippingMethods.AddRange(new List<ShippingMethod>
                    {
                        new ShippingMethod { Name = "Giao hàng nhanh", Cost = 30000, EstimatedDays = "2-3 ngày", IsActive = true },
                        new ShippingMethod { Name = "Hỏa tốc 2H",     Cost = 50000, EstimatedDays = "2 giờ",    IsActive = true },
                        new ShippingMethod { Name = "Tiêu chuẩn",     Cost = 15000, EstimatedDays = "4-5 ngày", IsActive = true }
                    });
                    await context.SaveChangesAsync();
                }

                // 8. SEED SERVICE CATEGORIES + SERVICES + COMBOS
                // Chỉ seed khi chưa có danh mục. Không xóa dữ liệu dịch vụ/booking hiện có trong seeder.
                if (!context.ServiceCategories.Any())
                {
                    // --- Danh mục dịch vụ ---
                    var scBaoDuong = new ServiceCategory { CategoryName = "Bảo dưỡng", Slug = "bao-duong", Icon = "bx-wrench", DisplayOrder = 1 };
                    var scRuaXe   = new ServiceCategory { CategoryName = "Rửa xe",    Slug = "rua-xe",    Icon = "bx-droplet",    DisplayOrder = 2 };
                    var scCuuHo   = new ServiceCategory { CategoryName = "Cứu hộ",    Slug = "cuu-ho",    Icon = "bx-car-crash",  DisplayOrder = 3 };
                    var scDoXe    = new ServiceCategory { CategoryName = "Độ xe",     Slug = "do-xe",     Icon = "bx-customize",  DisplayOrder = 4 };
                    var scPhuTung = new ServiceCategory { CategoryName = "Phụ tùng",  Slug = "phu-tung",  Icon = "bx-cog",        DisplayOrder = 5 };
                    var scKiemTra = new ServiceCategory { CategoryName = "Kiểm tra",  Slug = "kiem-tra",  Icon = "bx-search-alt", DisplayOrder = 6 };
                    context.ServiceCategories.AddRange(scBaoDuong, scRuaXe, scCuuHo, scDoXe, scPhuTung, scKiemTra);
                    await context.SaveChangesAsync();

                    // ── BẢO DƯỠNG ──
                    var sv01 = new Service { ServiceName = "Thay nhớt máy + lọc dầu", Slug = "thay-nhot-may-loc-dau", CategoryId = scBaoDuong.CategoryId, Price = 20000, OriginalPrice = null, Duration = 15, WarrantyDays = 90, IsPopular = true, Tags = "nhanh,chinh-hang,bao-hanh", ShortDescription = "Dầu nhớt chính hãng, thay lọc dầu mới, kiểm tra mức dầu toàn diện.", Description = "Sử dụng dầu nhớt chính hãng Motul, Castrol hoặc theo yêu cầu khách hàng. Thay lọc dầu mới, kiểm tra mức dầu, vệ sinh nắp đổ dầu. Bảo hành 3 tháng hoặc 3.000km.", TotalBookings = 342, AverageRating = 4.9m, TotalReviews = 128, ImageUrl = "https://images.unsplash.com/photo-1619642751034-765dfdf7c58e?w=800", IsActive = true };
                    var sv02 = new Service { ServiceName = "Bảo dưỡng định kỳ 5.000km", Slug = "bao-duong-dinh-ky-5000km", CategoryId = scBaoDuong.CategoryId, Price = 280000, OriginalPrice = 350000, Duration = 45, WarrantyDays = 30, IsPopular = true, Tags = "toan-dien,dinh-ky,bao-hanh", ShortDescription = "Thay nhớt, lọc gió, bugi, kiểm tra phanh, xích nhông toàn diện.", Description = "Gói bảo dưỡng định kỳ 5.000km bao gồm: thay dầu nhớt + lọc dầu, vệ sinh lọc gió, thay bugi, kiểm tra và hiệu chỉnh phanh trước/sau, kiểm tra xích nhông, bơm lốp đúng áp suất, kiểm tra đèn và điện. Phù hợp cho tất cả dòng xe tay ga và côn tay.", TotalBookings = 215, AverageRating = 4.8m, TotalReviews = 89, ImageUrl = "https://images.unsplash.com/photo-1571068316344-75bc76f77890?w=800", IsActive = true };
                    var sv03 = new Service { ServiceName = "Thay lốp xe + cân bằng bánh", Slug = "thay-lop-xe-can-bang-banh", CategoryId = scBaoDuong.CategoryId, Price = 50000, OriginalPrice = null, Duration = 20, WarrantyDays = 30, IsPopular = false, Tags = "lop-xe,michelin,dunlop", ShortDescription = "Thay lốp Michelin, Dunlop, IRC chính hãng. Cân bằng và chỉnh áp suất chuẩn.", Description = "Thay lốp xe chính hãng các thương hiệu: Michelin, Dunlop, IRC, Maxxis. Bao gồm công thay, cân bằng bánh, kiểm tra và bơm áp suất chuẩn theo khuyến cáo nhà sản xuất. Hỗ trợ tất cả kích thước lốp phổ biến tại Việt Nam.", TotalBookings = 178, AverageRating = 4.7m, TotalReviews = 64, ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=800", IsActive = true };
                    var sv04 = new Service { ServiceName = "Sửa phanh + thay má phanh", Slug = "sua-phanh-thay-ma-phanh", CategoryId = scBaoDuong.CategoryId, Price = 80000, OriginalPrice = null, Duration = 30, WarrantyDays = 30, IsPopular = false, Tags = "phanh,an-toan,brembo", ShortDescription = "Kiểm tra, hiệu chỉnh phanh trước/sau. Thay má phanh Brembo chính hãng nếu cần.", Description = "Kiểm tra toàn bộ hệ thống phanh: má phanh, đĩa phanh, dầu phanh, dây phanh. Hiệu chỉnh độ ăn phanh, thay má phanh Brembo nếu mòn dưới mức an toàn. Giá chưa bao gồm phụ tùng thay thế.", TotalBookings = 143, AverageRating = 4.9m, TotalReviews = 52, ImageUrl = "https://images.unsplash.com/photo-1507035895480-2b3156c31fc8?w=800", IsActive = true };
                    var sv05 = new Service { ServiceName = "Thay bugi + vệ sinh kim phun", Slug = "thay-bugi-ve-sinh-kim-phun", CategoryId = scBaoDuong.CategoryId, Price = 45000, OriginalPrice = null, Duration = 25, WarrantyDays = 30, IsPopular = false, Tags = "bugi,ngk,kim-phun", ShortDescription = "Thay bugi NGK chính hãng, vệ sinh kim phun xăng, cân chỉnh hỗn hợp nhiên liệu.", Description = "Thay bugi NGK Standard hoặc Iridium theo yêu cầu. Vệ sinh kim phun xăng bằng máy siêu âm chuyên dụng, cân chỉnh hỗn hợp nhiên liệu, kiểm tra cảm biến. Giúp xe tiết kiệm xăng và tăng hiệu suất động cơ.", TotalBookings = 98, AverageRating = 4.6m, TotalReviews = 38, ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=800", IsActive = true };

                    // ── RỬA XE ──
                    var sv06 = new Service { ServiceName = "Rửa xe cơ bản", Slug = "rua-xe-co-ban", CategoryId = scRuaXe.CategoryId, Price = 30000, OriginalPrice = null, Duration = 20, WarrantyDays = 0, IsPopular = true, Tags = "rua-xe,sach-se,nhanh", ShortDescription = "Rửa sạch toàn bộ xe bằng máy xịt áp lực cao, lau khô, xịt bóng nhựa.", Description = "Rửa xe bằng máy xịt áp lực cao Karcher chuyên dụng. Xà phòng xe máy chuyên dụng, không ăn mòn sơn. Lau khô bằng khăn microfiber, xịt bóng nhựa đen cho các chi tiết nhựa.", TotalBookings = 512, AverageRating = 4.7m, TotalReviews = 201, ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=800", IsActive = true };
                    var sv07 = new Service { ServiceName = "Rửa xe cao cấp + đánh bóng", Slug = "rua-xe-cao-cap-danh-bong", CategoryId = scRuaXe.CategoryId, Price = 80000, OriginalPrice = 100000, Duration = 45, WarrantyDays = 0, IsPopular = false, Tags = "danh-bong,cao-cap,bong-dep", ShortDescription = "Rửa sạch, đánh bóng toàn thân xe, xử lý vết xước nhẹ, bảo vệ sơn.", Description = "Rửa xe áp lực cao, đánh bóng toàn thân bằng máy polisher chuyên nghiệp. Xử lý vết xước nhẹ, phục hồi độ bóng sơn, phủ nano bảo vệ sơn 3 tháng. Kết quả: xe sáng bóng như mới xuất xưởng.", TotalBookings = 87, AverageRating = 4.8m, TotalReviews = 34, ImageUrl = "https://images.unsplash.com/photo-1607860108855-64acf2078ed9?w=800", IsActive = true };
                    var sv08 = new Service { ServiceName = "Vệ sinh nồi xe ga", Slug = "ve-sinh-noi-xe-ga", CategoryId = scRuaXe.CategoryId, Price = 150000, OriginalPrice = null, Duration = 30, WarrantyDays = 7, IsPopular = true, Tags = "noi-xe-ga,ve-sinh,boc-hon", ShortDescription = "Làm sạch bộ nồi CVT giúp xe chạy bốc hơn, tiết kiệm nhiên liệu.", Description = "Tháo và vệ sinh toàn bộ bộ nồi CVT: puly trước/sau, dây curoa, bi nhông. Làm sạch bụi bẩn, kiểm tra độ mòn dây curoa và bi nhông, tư vấn thay thế nếu cần. Xe chạy bốc hơn 15-20% sau khi vệ sinh.", TotalBookings = 234, AverageRating = 4.9m, TotalReviews = 98, ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=800", IsActive = true };
                    var sv09 = new Service { ServiceName = "Vệ sinh bình xăng + thông nhiên liệu", Slug = "ve-sinh-binh-xang-thong-nhien-lieu", CategoryId = scRuaXe.CategoryId, Price = 120000, OriginalPrice = null, Duration = 40, WarrantyDays = 14, IsPopular = false, Tags = "binh-xang,thong-nhien-lieu,xe-cu", ShortDescription = "Vệ sinh bình xăng, lọc xăng, thông đường dẫn nhiên liệu. Phù hợp xe cũ hay nghẹt xăng.", Description = "Tháo vệ sinh bình xăng bằng dung dịch chuyên dụng, thay lọc xăng mới, thông và kiểm tra toàn bộ đường dẫn nhiên liệu. Phù hợp cho xe bị nghẹt xăng, chạy không đều, hay tắt máy đột ngột.", TotalBookings = 76, AverageRating = 4.7m, TotalReviews = 29, ImageUrl = "https://images.unsplash.com/photo-1507035895480-2b3156c31fc8?w=800", IsActive = true };
                    var sv10 = new Service { ServiceName = "Phủ nano bảo vệ xe", Slug = "phu-nano-bao-ve-xe", CategoryId = scRuaXe.CategoryId, Price = 200000, OriginalPrice = 250000, Duration = 60, WarrantyDays = 90, IsPopular = false, Tags = "nano,bao-ve-son,chong-xuoc", ShortDescription = "Phủ lớp nano ceramic bảo vệ sơn xe khỏi bụi bẩn, UV và xước nhẹ trong 3 tháng.", Description = "Làm sạch bề mặt, clay bar loại bỏ tạp chất, phủ lớp nano ceramic chuyên dụng. Bảo vệ sơn xe khỏi tia UV, bụi bẩn, mưa axit, vết xước nhẹ. Xe dễ rửa hơn, bóng đẹp bền 3-6 tháng.", TotalBookings = 45, AverageRating = 4.8m, TotalReviews = 18, ImageUrl = "https://images.unsplash.com/photo-1607860108855-64acf2078ed9?w=800", IsActive = true };

                    // ── CỨU HỘ ──
                    var sv11 = new Service { ServiceName = "Cứu hộ xe chết máy tại chỗ", Slug = "cuu-ho-xe-chet-may-tai-cho", CategoryId = scCuuHo.CategoryId, Price = 150000, OriginalPrice = null, Duration = 30, WarrantyDays = 0, IsPopular = true, Tags = "cuu-ho,khan-cap,24-7", ShortDescription = "Kỹ thuật viên đến tận nơi xử lý xe chết máy trong vòng 30 phút.", Description = "Dịch vụ cứu hộ khẩn cấp 24/7. Kỹ thuật viên có kinh nghiệm sẽ đến tận nơi trong vòng 30 phút (nội thành). Xử lý các sự cố: hết xăng, hỏng điện, chết ắc quy, hỏng khởi động. Phí di chuyển tính theo km nếu ngoài nội thành.", TotalBookings = 189, AverageRating = 4.9m, TotalReviews = 76, ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=800", IsActive = true };
                    var sv12 = new Service { ServiceName = "Thay ắc quy tại chỗ", Slug = "thay-ac-quy-tai-cho", CategoryId = scCuuHo.CategoryId, Price = 50000, OriginalPrice = null, Duration = 15, WarrantyDays = 365, IsPopular = false, Tags = "ac-quy,thay-tai-cho,gs-yuasa", ShortDescription = "Mang ắc quy mới đến tận nơi, thay và test ngay tại chỗ. Bảo hành 12 tháng.", Description = "Kỹ thuật viên mang ắc quy GS, Yuasa, Motobatt chính hãng đến tận nơi thay. Test máy phát điện, kiểm tra hệ thống điện tổng thể. Bảo hành ắc quy 12 tháng, đổi mới nếu lỗi.", TotalBookings = 134, AverageRating = 4.8m, TotalReviews = 54, ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=800", IsActive = true };
                    var sv13 = new Service { ServiceName = "Vá lốp khẩn cấp tại chỗ", Slug = "va-lop-khan-cap-tai-cho", CategoryId = scCuuHo.CategoryId, Price = 80000, OriginalPrice = null, Duration = 20, WarrantyDays = 30, IsPopular = true, Tags = "va-lop,kep-dinh,nhanh", ShortDescription = "Vá lốp không ruột (tubeless) tại chỗ bằng dây vá chuyên nghiệp. Nhanh chóng và bền.", Description = "Vá lốp tubeless bằng dây vá Moto chuyên nghiệp hoặc vá nguội tùy mức độ hỏng. Bơm lại áp suất chuẩn, kiểm tra rò rỉ. Không áp dụng cho lốp hỏng quá 3 lỗ hoặc hỏng thành lốp.", TotalBookings = 267, AverageRating = 4.7m, TotalReviews = 103, ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=800", IsActive = true };
                    var sv14 = new Service { ServiceName = "Kéo xe về xưởng", Slug = "keo-xe-ve-xuong", CategoryId = scCuuHo.CategoryId, Price = 200000, OriginalPrice = null, Duration = 60, WarrantyDays = 0, IsPopular = false, Tags = "keo-xe,tai-nan,hu-nang", ShortDescription = "Kéo xe về xưởng khi hỏng nặng không sửa được tại chỗ. Phí tính theo km.", Description = "Dịch vụ kéo xe bằng xe tải chuyên dụng. Phí cơ bản 200.000₫ trong bán kính 5km, +20.000₫/km tiếp theo. Đội ngũ chuyên nghiệp, bảo đảm xe nguyên vẹn trong quá trình vận chuyển. Hỗ trợ 24/7.", TotalBookings = 78, AverageRating = 4.6m, TotalReviews = 31, ImageUrl = "https://images.unsplash.com/photo-1619642751034-765dfdf7c58e?w=800", IsActive = true };
                    var sv15 = new Service { ServiceName = "Sạc ắc quy tại chỗ", Slug = "sac-ac-quy-tai-cho", CategoryId = scCuuHo.CategoryId, Price = 30000, OriginalPrice = null, Duration = 45, WarrantyDays = 0, IsPopular = false, Tags = "sac-ac-quy,het-dien,nhanh", ShortDescription = "Sạc ắc quy nhanh tại chỗ bằng máy sạc thông minh. Xong trong 30-45 phút.", Description = "Sạc ắc quy bằng máy sạc CTEK hoặc NOCO chuyên nghiệp. Phục hồi ắc quy bị hết hoàn toàn, kiểm tra sức khỏe ắc quy sau khi sạc, tư vấn có nên thay mới không.", TotalBookings = 156, AverageRating = 4.8m, TotalReviews = 58, ImageUrl = "https://images.unsplash.com/photo-1507035895480-2b3156c31fc8?w=800", IsActive = true };

                    // ── ĐỘ XE ──
                    var sv16 = new Service { ServiceName = "Lắp đèn LED + đèn trợ sáng", Slug = "lap-den-led-den-tro-sang", CategoryId = scDoXe.CategoryId, Price = 150000, OriginalPrice = 180000, Duration = 60, WarrantyDays = 180, IsPopular = true, Tags = "den-led,do-xe,sang-hon", ShortDescription = "Lắp đèn LED pha sáng hơn, đèn trợ sáng 30W-50W. Bảo hành 6 tháng.", Description = "Thay thế đèn pha halogen sang LED cao cấp sáng gấp 3 lần. Lắp thêm đèn trợ sáng Yamaha, Osram 30-50W cho xe phượt và xe côn. Đi dây điện gọn gàng, chống nước IP67. Bảo hành 6 tháng.", TotalBookings = 145, AverageRating = 4.8m, TotalReviews = 56, ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=800", IsActive = true };
                    var sv17 = new Service { ServiceName = "Lắp giảm xóc hậu Ohlins/YSS", Slug = "lap-giam-xoc-hau-ohlins-yss", CategoryId = scDoXe.CategoryId, Price = 200000, OriginalPrice = null, Duration = 45, WarrantyDays = 30, IsPopular = false, Tags = "giam-xoc,ohlins,yss,do-xe", ShortDescription = "Tháo lắp giảm xóc hậu cao cấp Ohlins, YSS. Cân chỉnh chiều cao và độ cứng.", Description = "Tháo giảm xóc hậu cũ, lắp giảm xóc Ohlins S36E hoặc YSS G-Plus theo yêu cầu. Cân chỉnh chiều cao xe, điều chỉnh độ cứng phù hợp cân nặng người lái. Kiểm tra góc lái sau khi lắp. Giá chưa bao gồm giảm xóc.", TotalBookings = 89, AverageRating = 4.9m, TotalReviews = 34, ImageUrl = "https://images.unsplash.com/photo-1571068316344-75bc76f77890?w=800", IsActive = true };
                    var sv18 = new Service { ServiceName = "Lắp ốp nội thất + decal", Slug = "lap-op-noi-that-decal", CategoryId = scDoXe.CategoryId, Price = 100000, OriginalPrice = null, Duration = 60, WarrantyDays = 90, IsPopular = false, Tags = "op-xe,decal,do-ngoai-that", ShortDescription = "Lắp ốp nhựa ABS cao cấp, dán decal tem xe theo yêu cầu. 100+ mẫu có sẵn.", Description = "Lắp ốp nội thất, ốp bình xăng, ốp đuôi xe bằng nhựa ABS cao cấp không phai màu. Dán decal tem xe theo mẫu có sẵn hoặc thiết kế theo yêu cầu. Bảo hành không bong tróc 3 tháng.", TotalBookings = 67, AverageRating = 4.7m, TotalReviews = 25, ImageUrl = "https://images.unsplash.com/photo-1607860108855-64acf2078ed9?w=800", IsActive = true };
                    var sv19 = new Service { ServiceName = "Lắp hệ thống âm thanh Bluetooth", Slug = "lap-he-thong-am-thanh-bluetooth", CategoryId = scDoXe.CategoryId, Price = 300000, OriginalPrice = 380000, Duration = 90, WarrantyDays = 180, IsPopular = false, Tags = "am-thanh,bluetooth,loa-xe", ShortDescription = "Lắp loa Bluetooth không dây, kết nối điện thoại, nghe nhạc khi lái xe.", Description = "Lắp hệ thống loa Bluetooth chống nước IPX5 lên ghi đông hoặc yên xe. Kết nối điện thoại qua Bluetooth, âm lượng lớn rõ ràng ngay cả khi chạy tốc độ cao. Tích hợp nút điều khiển trên tay lái. Bảo hành 6 tháng.", TotalBookings = 43, AverageRating = 4.6m, TotalReviews = 17, ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=800", IsActive = true };
                    var sv20 = new Service { ServiceName = "Lắp khóa chống trộm thông minh", Slug = "lap-khoa-chong-trom-thong-minh", CategoryId = scDoXe.CategoryId, Price = 180000, OriginalPrice = null, Duration = 60, WarrantyDays = 365, IsPopular = true, Tags = "khoa-chong-trom,bao-mat,gps", ShortDescription = "Lắp khóa chống trộm cảm biến rung + cảnh báo điện thoại. Bảo hành 12 tháng.", Description = "Lắp hệ thống chống trộm thông minh: cảm biến rung, còi cảnh báo 120dB, gửi thông báo về điện thoại qua app. Một số model có tích hợp GPS theo dõi vị trí xe realtime. Giá chưa bao gồm thiết bị.", TotalBookings = 112, AverageRating = 4.8m, TotalReviews = 44, ImageUrl = "https://images.unsplash.com/photo-1619642751034-765dfdf7c58e?w=800", IsActive = true };

                    // ── PHỤ TÙNG ──
                    var sv21 = new Service { ServiceName = "Thay xích nhông đĩa", Slug = "thay-xich-nhong-dia", CategoryId = scPhuTung.CategoryId, Price = 60000, OriginalPrice = null, Duration = 30, WarrantyDays = 90, IsPopular = true, Tags = "xich-nhong,cong-thay,chinh-hang", ShortDescription = "Công thay xích nhông đĩa chính hãng Honda/Yamaha. Cân chỉnh xích đúng độ căng.", Description = "Tháo lắp bộ xích nhông đĩa, cân chỉnh độ căng xích theo tiêu chuẩn nhà sản xuất. Bôi mỡ chuyên dụng, kiểm tra độ mòn và tư vấn chu kỳ thay tiếp theo. Giá chưa bao gồm xích nhông.", TotalBookings = 198, AverageRating = 4.8m, TotalReviews = 78, ImageUrl = "https://images.unsplash.com/photo-1571068316344-75bc76f77890?w=800", IsActive = true };
                    var sv22 = new Service { ServiceName = "Thay gương + đèn xi nhan", Slug = "thay-guong-den-xi-nhan", CategoryId = scPhuTung.CategoryId, Price = 30000, OriginalPrice = null, Duration = 15, WarrantyDays = 30, IsPopular = false, Tags = "guong,xi-nhan,chinh-hang", ShortDescription = "Thay gương chiếu hậu và đèn xi nhan chính hãng. Nhanh chóng, giá rẻ.", Description = "Thay gương chiếu hậu Honda, Yamaha, Piaggio chính hãng. Thay bóng đèn xi nhan, kiểm tra mạch điện. Giá là công lắp, chưa bao gồm phụ tùng. Hỗ trợ tư vấn chọn gương phù hợp xe.", TotalBookings = 145, AverageRating = 4.7m, TotalReviews = 55, ImageUrl = "https://images.unsplash.com/photo-1507035895480-2b3156c31fc8?w=800", IsActive = true };
                    var sv23 = new Service { ServiceName = "Thay dây curoa xe ga", Slug = "thay-day-curoa-xe-ga", CategoryId = scPhuTung.CategoryId, Price = 80000, OriginalPrice = null, Duration = 40, WarrantyDays = 90, IsPopular = false, Tags = "day-curoa,xe-ga,chinh-hang", ShortDescription = "Thay dây curoa chính hãng, kiểm tra bi nhông, điều chỉnh côn tự động.", Description = "Tháo hộp số CVT, thay dây curoa mới chính hãng theo đúng model xe. Kiểm tra và thay bi nhông nếu mòn, vệ sinh và bôi mỡ hộp số, cân chỉnh côn tự động. Giá chưa bao gồm dây curoa.", TotalBookings = 167, AverageRating = 4.8m, TotalReviews = 64, ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=800", IsActive = true };
                    var sv24 = new Service { ServiceName = "Thay lọc gió + vệ sinh bộ chế hòa khí", Slug = "thay-loc-gio-ve-sinh-bo-che-hoa-khi", CategoryId = scPhuTung.CategoryId, Price = 50000, OriginalPrice = null, Duration = 30, WarrantyDays = 30, IsPopular = false, Tags = "loc-gio,che-hoa-khi,tiet-kiem-xang", ShortDescription = "Thay lọc gió mới, vệ sinh bộ chế hòa khí giúp xe tiết kiệm xăng hơn 10%.", Description = "Thay lọc gió theo đúng OEM xe, vệ sinh buồng phao và kim ga bộ chế hòa khí bằng dung dịch chuyên dụng. Cân chỉnh tỉ lệ hỗn hợp nhiên liệu-không khí tối ưu. Giá chưa bao gồm lọc gió.", TotalBookings = 123, AverageRating = 4.7m, TotalReviews = 47, ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=800", IsActive = true };
                    var sv25 = new Service { ServiceName = "Thay nhớt hộp số + nhớt phuộc", Slug = "thay-nhot-hop-so-nhot-phuoc", CategoryId = scPhuTung.CategoryId, Price = 35000, OriginalPrice = null, Duration = 20, WarrantyDays = 30, IsPopular = false, Tags = "nhot-hop-so,nhot-phuoc,bao-duong", ShortDescription = "Thay nhớt hộp số xe côn tay và nhớt phuộc trước. Thường bị bỏ qua khi bảo dưỡng.", Description = "Thay nhớt hộp số xe côn tay (thường bỏ quên khi thay nhớt định kỳ), thay nhớt phuộc trước giúp phuộc êm hơn. Kiểm tra độ rò rỉ, tư vấn chu kỳ thay tiếp theo. Giá chưa bao gồm nhớt.", TotalBookings = 89, AverageRating = 4.8m, TotalReviews = 33, ImageUrl = "https://images.unsplash.com/photo-1619642751034-765dfdf7c58e?w=800", IsActive = true };

                    // ── KIỂM TRA ──
                    var sv26 = new Service { ServiceName = "Kiểm tra tổng quát miễn phí", Slug = "kiem-tra-tong-quat-mien-phi", CategoryId = scKiemTra.CategoryId, Price = 0, OriginalPrice = null, Duration = 20, WarrantyDays = 0, IsPopular = true, Tags = "mien-phi,kiem-tra,tu-van", ShortDescription = "Kiểm tra 20 hạng mục an toàn miễn phí. Nhận báo cáo tình trạng xe chi tiết.", Description = "Kiểm tra 20 hạng mục: phanh, lốp, đèn, điện, nhớt, xích, phuộc, bugi, lọc gió, ắc quy... Nhận báo cáo chi tiết tình trạng xe, tư vấn ưu tiên sửa chữa. Hoàn toàn miễn phí, không ép mua thêm dịch vụ.", TotalBookings = 456, AverageRating = 4.9m, TotalReviews = 187, ImageUrl = "https://images.unsplash.com/photo-1571068316344-75bc76f77890?w=800", IsActive = true };
                    var sv27 = new Service { ServiceName = "Kiểm tra hệ thống điện", Slug = "kiem-tra-he-thong-dien", CategoryId = scKiemTra.CategoryId, Price = 50000, OriginalPrice = null, Duration = 30, WarrantyDays = 0, IsPopular = false, Tags = "kiem-tra-dien,ac-quy,may-phat", ShortDescription = "Kiểm tra ắc quy, máy phát điện, hệ thống đánh lửa, relay và cầu chì toàn bộ.", Description = "Dùng thiết bị chuyên dụng kiểm tra: sức khỏe ắc quy (CCA), điện áp máy phát, bộ nạp điện, hệ thống đánh lửa, relay, cầu chì. Tìm nguyên nhân xe hay hết điện, khởi động yếu, đèn chớp tắt bất thường.", TotalBookings = 134, AverageRating = 4.8m, TotalReviews = 51, ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=800", IsActive = true };
                    var sv28 = new Service { ServiceName = "Đọc lỗi động cơ (OBD/FI)", Slug = "doc-loi-dong-co-obd-fi", CategoryId = scKiemTra.CategoryId, Price = 80000, OriginalPrice = null, Duration = 20, WarrantyDays = 0, IsPopular = false, Tags = "doc-loi,fi,obd,cam-bien", ShortDescription = "Đọc và xóa lỗi hệ thống FI (phun xăng điện tử) bằng thiết bị chuyên dụng.", Description = "Kết nối thiết bị chẩn đoán chuyên dụng đọc mã lỗi động cơ FI/EFI. Xác định chính xác cảm biến hoặc linh kiện lỗi, xóa lỗi sau khi sửa chữa. Hỗ trợ Honda (HDS), Yamaha (YDT), Suzuki, Kawasaki.", TotalBookings = 98, AverageRating = 4.8m, TotalReviews = 38, ImageUrl = "https://images.unsplash.com/photo-1507035895480-2b3156c31fc8?w=800", IsActive = true };
                    var sv29 = new Service { ServiceName = "Kiểm tra và cân chỉnh carburetor", Slug = "kiem-tra-can-chinh-carburetor", CategoryId = scKiemTra.CategoryId, Price = 60000, OriginalPrice = null, Duration = 30, WarrantyDays = 14, IsPopular = false, Tags = "carburetor,can-chinh,xe-cu", ShortDescription = "Kiểm tra, vệ sinh và cân chỉnh bộ chế hòa khí cho xe dùng xăng cơ học (không FI).", Description = "Tháo vệ sinh toàn bộ bộ chế hòa khí, cân chỉnh vít gió, kim ga, phao xăng đúng mực. Phù hợp xe cũ dùng carburetor: Wave cũ, Dream, xe côn đời cũ. Xe chạy đều hơn, tiết kiệm xăng hơn.", TotalBookings = 78, AverageRating = 4.7m, TotalReviews = 29, ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=800", IsActive = true };
                    var sv30 = new Service { ServiceName = "Kiểm tra trước chuyến đi dài", Slug = "kiem-tra-truoc-chuyen-di-dai", CategoryId = scKiemTra.CategoryId, Price = 100000, OriginalPrice = 150000, Duration = 45, WarrantyDays = 0, IsPopular = true, Tags = "truoc-chuyen-di,phuot,an-toan", ShortDescription = "Kiểm tra toàn diện xe trước chuyến phượt dài. Đảm bảo an toàn tuyệt đối cho hành trình.", Description = "Gói kiểm tra chuyên biệt cho chuyến đi dài: lốp xe (áp suất, độ mòn, vết nứt), phanh (má phanh, dầu phanh), xích nhông (độ căng, độ mòn), đèn chiếu sáng, ắc quy và điện, nhớt máy, lọc gió. Cấp báo cáo kiểm tra kèm khuyến nghị. Phù hợp xe côn tay và xe phượt.", TotalBookings = 167, AverageRating = 4.9m, TotalReviews = 68, ImageUrl = "https://images.unsplash.com/photo-1607860108855-64acf2078ed9?w=800", IsActive = true };

                    context.Services.AddRange(sv01, sv02, sv03, sv04, sv05, sv06, sv07, sv08, sv09, sv10, sv11, sv12, sv13, sv14, sv15, sv16, sv17, sv18, sv19, sv20, sv21, sv22, sv23, sv24, sv25, sv26, sv27, sv28, sv29, sv30);
                    await context.SaveChangesAsync();

                    // --- ServiceImages chi tiết ---
                    context.ServiceImages.AddRange(
                        new ServiceImage { ServiceId = sv01.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1619642751034-765dfdf7c58e?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv01.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=1200", DisplayOrder = 2 },
                        new ServiceImage { ServiceId = sv01.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=1200", DisplayOrder = 3 },
                        new ServiceImage { ServiceId = sv01.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1607860108855-64acf2078ed9?w=1200", DisplayOrder = 4 },
                        new ServiceImage { ServiceId = sv02.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1571068316344-75bc76f77890?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv02.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=1200", DisplayOrder = 2 },
                        new ServiceImage { ServiceId = sv02.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=1200", DisplayOrder = 3 },
                        new ServiceImage { ServiceId = sv03.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv03.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1571068316344-75bc76f77890?w=1200", DisplayOrder = 2 },
                        new ServiceImage { ServiceId = sv04.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1507035895480-2b3156c31fc8?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv04.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=1200", DisplayOrder = 2 },
                        new ServiceImage { ServiceId = sv05.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv06.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv06.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1507035895480-2b3156c31fc8?w=1200", DisplayOrder = 2 },
                        new ServiceImage { ServiceId = sv07.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1607860108855-64acf2078ed9?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv07.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=1200", DisplayOrder = 2 },
                        new ServiceImage { ServiceId = sv08.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv08.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1619642751034-765dfdf7c58e?w=1200", DisplayOrder = 2 },
                        new ServiceImage { ServiceId = sv09.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1507035895480-2b3156c31fc8?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv10.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1607860108855-64acf2078ed9?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv11.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv11.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=1200", DisplayOrder = 2 },
                        new ServiceImage { ServiceId = sv12.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv13.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv13.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=1200", DisplayOrder = 2 },
                        new ServiceImage { ServiceId = sv14.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1619642751034-765dfdf7c58e?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv15.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1507035895480-2b3156c31fc8?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv16.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv16.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=1200", DisplayOrder = 2 },
                        new ServiceImage { ServiceId = sv17.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1571068316344-75bc76f77890?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv18.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1607860108855-64acf2078ed9?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv19.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv20.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1619642751034-765dfdf7c58e?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv21.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1571068316344-75bc76f77890?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv22.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1507035895480-2b3156c31fc8?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv23.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv24.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv25.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1619642751034-765dfdf7c58e?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv26.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1571068316344-75bc76f77890?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv26.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1619642751034-765dfdf7c58e?w=1200", DisplayOrder = 2 },
                        new ServiceImage { ServiceId = sv27.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv28.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1507035895480-2b3156c31fc8?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv29.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv30.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1607860108855-64acf2078ed9?w=1200", DisplayOrder = 1 },
                        new ServiceImage { ServiceId = sv30.ServiceId, ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=1200", DisplayOrder = 2 }
                    );
                    await context.SaveChangesAsync();

                    // --- Combo dịch vụ ---
                    var combo1 = new ServiceCombo { ComboName = "Gói Bảo dưỡng Cơ bản",    TotalPrice = 65000,  DiscountPrice = 55000,  Description = "Gói tiết kiệm cho bảo dưỡng hàng tháng. Thay nhớt + thay bugi trong một lần ghé.",                                               ImageUrl = "https://images.unsplash.com/photo-1619642751034-765dfdf7c58e?w=800" };
                    var combo2 = new ServiceCombo { ComboName = "Gói Bảo dưỡng Toàn Diện", TotalPrice = 375000, DiscountPrice = 320000, Description = "Gói bảo dưỡng định kỳ đầy đủ nhất. Phù hợp xe đã chạy 5.000–10.000km.",                                                      ImageUrl = "https://images.unsplash.com/photo-1571068316344-75bc76f77890?w=800" };
                    var combo3 = new ServiceCombo { ComboName = "Gói Rửa xe + Bảo dưỡng",  TotalPrice = 110000, DiscountPrice = 90000,  Description = "Kết hợp thay nhớt và rửa xe cao cấp. Xe vừa bảo dưỡng vừa sạch bóng.",                                                        ImageUrl = "https://images.unsplash.com/photo-1607860108855-64acf2078ed9?w=800" };
                    var combo4 = new ServiceCombo { ComboName = "Gói An Toàn Phanh + Lốp", TotalPrice = 130000, DiscountPrice = 110000, Description = "Kiểm tra và sửa phanh, thay lốp cùng lúc. An toàn toàn diện cho cả xe.",                                                      ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=800" };
                    var combo5 = new ServiceCombo { ComboName = "Gói Phượt An Toàn",        TotalPrice = 290000, DiscountPrice = 240000, Description = "Chuẩn bị hoàn hảo trước chuyến phượt dài. Đảm bảo xe luôn trong trạng thái tốt nhất.",                                        ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=800" };
                    var combo6 = new ServiceCombo { ComboName = "Gói Độ xe Cơ bản",         TotalPrice = 430000, DiscountPrice = 380000, Description = "Gói độ xe phổ biến nhất: LED sáng hơn, giảm xóc tốt hơn, ngoại thất đẹp hơn.",                                                ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=800" };
                    context.ServiceCombos.AddRange(combo1, combo2, combo3, combo4, combo5, combo6);
                    await context.SaveChangesAsync();

                    context.ServiceComboItems.AddRange(
                        new ServiceComboItem { ComboId = combo1.ComboId, ServiceId = sv01.ServiceId },
                        new ServiceComboItem { ComboId = combo1.ComboId, ServiceId = sv05.ServiceId },
                        new ServiceComboItem { ComboId = combo2.ComboId, ServiceId = sv02.ServiceId },
                        new ServiceComboItem { ComboId = combo2.ComboId, ServiceId = sv05.ServiceId },
                        new ServiceComboItem { ComboId = combo2.ComboId, ServiceId = sv25.ServiceId },
                        new ServiceComboItem { ComboId = combo2.ComboId, ServiceId = sv26.ServiceId },
                        new ServiceComboItem { ComboId = combo3.ComboId, ServiceId = sv01.ServiceId },
                        new ServiceComboItem { ComboId = combo3.ComboId, ServiceId = sv07.ServiceId },
                        new ServiceComboItem { ComboId = combo4.ComboId, ServiceId = sv03.ServiceId },
                        new ServiceComboItem { ComboId = combo4.ComboId, ServiceId = sv04.ServiceId },
                        new ServiceComboItem { ComboId = combo5.ComboId, ServiceId = sv30.ServiceId },
                        new ServiceComboItem { ComboId = combo5.ComboId, ServiceId = sv04.ServiceId },
                        new ServiceComboItem { ComboId = combo5.ComboId, ServiceId = sv03.ServiceId },
                        new ServiceComboItem { ComboId = combo5.ComboId, ServiceId = sv21.ServiceId },
                        new ServiceComboItem { ComboId = combo6.ComboId, ServiceId = sv16.ServiceId },
                        new ServiceComboItem { ComboId = combo6.ComboId, ServiceId = sv17.ServiceId },
                        new ServiceComboItem { ComboId = combo6.ComboId, ServiceId = sv18.ServiceId }
                    );
                    await context.SaveChangesAsync();
                }

                // 9. SEED PRODUCTS
                if (!context.Products.Any())
                {
                    var catMap   = await context.Categories.ToDictionaryAsync(c => c.Slug ?? "", c => c.CategoryId);
                    var brandMap = await context.Brands.ToDictionaryAsync(b => b.BrandName, b => b.BrandId);

                    int cOil  = catMap.GetValueOrDefault("dau-nhot-boi-tron");
                    int cTire = catMap.GetValueOrDefault("lop-xe-vanh");
                    int cBrk  = catMap.GetValueOrDefault("he-thong-phanh");
                    int cShk  = catMap.GetValueOrDefault("giam-xoc");
                    int cBat  = catMap.GetValueOrDefault("ac-quy-dien");
                    int cHelm = catMap.GetValueOrDefault("mu-bao-ho");
                    int cPart = catMap.GetValueOrDefault("phu-tung-phu-kien");

                    int bMotul = brandMap.GetValueOrDefault("Motul");
                    int bLiqui = brandMap.GetValueOrDefault("Liqui Moly");
                    int bBrem  = brandMap.GetValueOrDefault("Brembo");
                    int bMich  = brandMap.GetValueOrDefault("Michelin");
                    int bOhl   = brandMap.GetValueOrDefault("Ohlins");
                    int bYSS   = brandMap.GetValueOrDefault("YSS");
                    int bHonda = brandMap.GetValueOrDefault("Honda");
                    int bYama  = brandMap.GetValueOrDefault("Yamaha");
                    int bNGK   = brandMap.GetValueOrDefault("NGK");

                    var products = new List<Product>
                    {
                        new Product { CategoryId = cOil,  BrandId = bMotul, ProductName = "Dầu nhớt Motul 3000 4T",        Slug = "dau-nhot-motul-3000-4t",       Description = "Dầu nhớt khoáng Motul 3000 4T đặc biệt cho xe máy 4 thì. Bảo vệ động cơ tối ưu, giảm ma sát và mài mòn.",           IsFeatured = true,  IsActive = true, SoldCount = 420 },
                        new Product { CategoryId = cOil,  BrandId = bMotul, ProductName = "Dầu nhớt Motul 7100 4T",        Slug = "dau-nhot-motul-7100-4t",       Description = "Nhớt tổng hợp 100% Motul 7100 4T cao cấp. Hiệu suất vượt trội, phù hợp xe thể thao và xe phân khối lớn.",         IsFeatured = true,  IsActive = true, SoldCount = 312 },
                        new Product { CategoryId = cOil,  BrandId = bLiqui, ProductName = "Dầu nhớt Liqui Moly Scooter",  Slug = "dau-nhot-liqui-moly-scooter",  Description = "Nhớt bán tổng hợp Liqui Moly đặc chế cho xe tay ga. Bảo vệ bộ côn CVT, giảm tiêu hao nhiên liệu.",                  IsFeatured = false, IsActive = true, SoldCount = 198 },
                        new Product { CategoryId = cOil,  BrandId = bHonda, ProductName = "Lọc dầu Honda chính hãng",     Slug = "loc-dau-honda-chinh-hang",     Description = "Lọc dầu chính hãng Honda phù hợp Wave Alpha, Wave RSX, AirBlade, SH. Lọc sạch tạp chất, bảo vệ động cơ.",           IsFeatured = false, IsActive = true, SoldCount = 534 },
                        new Product { CategoryId = cTire, BrandId = bMich,  ProductName = "Lốp Michelin Pilot Street 2",  Slug = "lop-michelin-pilot-street-2",  Description = "Lốp Michelin Pilot Street 2 chống trượt vượt trội, bền bỉ trên mọi địa hình. Tiêu chuẩn OEM xe Honda, Yamaha.",       IsFeatured = true,  IsActive = true, SoldCount = 267 },
                        new Product { CategoryId = cTire, BrandId = bMich,  ProductName = "Lốp Michelin City Grip 2",     Slug = "lop-michelin-city-grip-2",     Description = "Lốp Michelin City Grip 2 thiết kế riêng cho đô thị. Bám đường xuất sắc khi trời mưa, tiếng ồn thấp.",                IsFeatured = false, IsActive = true, SoldCount = 189 },
                        new Product { CategoryId = cTire, BrandId = bMich,  ProductName = "Lốp Dunlop TT900 GP",          Slug = "lop-dunlop-tt900-gp",          Description = "Lốp Dunlop TT900 GP thể thao, kết cấu đặc biệt giúp xe bám đường ở tốc độ cao. Phù hợp xe côn tay.",                IsFeatured = false, IsActive = true, SoldCount = 145 },
                        new Product { CategoryId = cBrk,  BrandId = bBrem,  ProductName = "Má phanh Brembo Sintered",     Slug = "ma-phanh-brembo-sintered",     Description = "Má phanh Brembo Sintered hiệu năng cao, chịu nhiệt tốt. Tăng lực phanh 30% so với má phanh thường. Cho Wave, AirBlade.", IsFeatured = true,  IsActive = true, SoldCount = 356 },
                        new Product { CategoryId = cBrk,  BrandId = bMotul, ProductName = "Dầu phanh Motul RBF 660",      Slug = "dau-phanh-motul-rbf-660",      Description = "Dầu phanh Motul RBF 660 DOT 4 Racing. Điểm sôi khô 325°C, điểm sôi ướt 204°C. Dành cho xe thể thao.",              IsFeatured = false, IsActive = true, SoldCount = 123 },
                        new Product { CategoryId = cShk,  BrandId = bYSS,   ProductName = "Giảm xóc YSS G-Plus",          Slug = "giam-xoc-yss-g-plus",          Description = "Giảm xóc sau YSS G-Plus nâng cấp, hành trình 330mm. Điều chỉnh độ cứng 5 cấp. Phù hợp Wave, Future, Exciter.",      IsFeatured = true,  IsActive = true, SoldCount = 98  },
                        new Product { CategoryId = cShk,  BrandId = bOhl,   ProductName = "Giảm xóc Ohlins S36E",         Slug = "giam-xoc-ohlins-s36e",         Description = "Giảm xóc Ohlins S36E cao cấp nhập khẩu chính hãng Thụy Điển. Công nghệ TTX, êm ái và ổn định tuyệt vời.",           IsFeatured = true,  IsActive = true, SoldCount = 43  },
                        new Product { CategoryId = cBat,  BrandId = bHonda, ProductName = "Ắc quy GS GTZ5S",              Slug = "ac-quy-gs-gtz5s",              Description = "Ắc quy GS GTZ5S 12V-3.5Ah MF không cần bảo dưỡng. Khởi động mạnh mẽ, tuổi thọ cao. Bảo hành 12 tháng.",             IsFeatured = false, IsActive = true, SoldCount = 234 },
                        new Product { CategoryId = cHelm, BrandId = bYama,  ProductName = "Mũ bảo hiểm AGV K1 S",         Slug = "mu-bao-hiem-agv-k1-s",         Description = "Mũ AGV K1 S full face cao cấp nhập khẩu Ý. Vỏ ngoài sợi composite, lưỡi trai kép chống sương mù. Chứng nhận DOT+ECE.", IsFeatured = true,  IsActive = true, SoldCount = 76  },
                        new Product { CategoryId = cPart, BrandId = bNGK,   ProductName = "Bugi NGK CR8E",                Slug = "bugi-ngk-cr8e",                Description = "Bugi NGK CR8E chính hãng, phù hợp Honda Wave, AirBlade, Vario. Đánh lửa ổn định, bền bỉ, tiết kiệm nhiên liệu.",     IsFeatured = false, IsActive = true, SoldCount = 678 },
                        new Product { CategoryId = cPart, BrandId = bNGK,   ProductName = "Bugi NGK Iridium CPR8EAIX",   Slug = "bugi-ngk-iridium-cpr8eaix",   Description = "Bugi NGK Iridium cao cấp, điện cực iridium siêu mảnh. Tuổi thọ gấp 4 lần bugi thường. Xe chạy mượt và tiết kiệm xăng.", IsFeatured = false, IsActive = true, SoldCount = 245 },
                        new Product { CategoryId = cPart, BrandId = bYama,  ProductName = "Bộ nhông xích Yamaha Exciter", Slug = "nhong-xich-yamaha-exciter",    Description = "Bộ nhông xích chính hãng Yamaha cho Exciter 155. Thép tôi cứng, chống mài mòn. Bao gồm xích 428H, nhông trước 14T, đĩa 42T.", IsFeatured = false, IsActive = true, SoldCount = 167 },
                        new Product { CategoryId = cPart, BrandId = bHonda, ProductName = "Lọc gió Honda Air Blade 160",  Slug = "loc-gio-honda-air-blade-160",  Description = "Lọc gió chính hãng Honda cho Air Blade 160. Lọc bụi hiệu quả, đảm bảo hỗn hợp nhiên liệu tối ưu.",                  IsFeatured = false, IsActive = true, SoldCount = 312 },
                        new Product { CategoryId = cPart, BrandId = bHonda, ProductName = "Gương chiếu hậu Honda SH",     Slug = "guong-chieu-hau-honda-sh",     Description = "Gương chiếu hậu chính hãng Honda SH 125i/150i. Tầm nhìn rộng, chống chói, điều chỉnh dễ dàng.",                    IsFeatured = false, IsActive = true, SoldCount = 89  },
                        new Product { CategoryId = cOil,  BrandId = bHonda, ProductName = "Nhớt phuộc Honda 10W30",       Slug = "nhot-phuoc-honda-10w30",       Description = "Dầu nhớt phuộc trước chính hãng Honda 10W30. Giữ phuộc hoạt động êm ái, chống rò rỉ, bảo hành 30 ngày.",              IsFeatured = false, IsActive = true, SoldCount = 145 },
                        new Product { CategoryId = cBrk,  BrandId = bBrem,  ProductName = "Dầu phanh Brembo Dot 4",       Slug = "dau-phanh-brembo-dot4",        Description = "Dầu phanh Brembo DOT 4 Racing. Điểm sôi cao, độ nhớt ổn định theo nhiệt độ. Phù hợp mọi xe có phanh đĩa.",           IsFeatured = false, IsActive = true, SoldCount = 134 },
                    };
                    context.Products.AddRange(products);
                    await context.SaveChangesAsync();

                    // Variants
                    var imgOil1  = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=600";
                    var imgOil2  = "https://images.unsplash.com/photo-1619642751034-765dfdf7c58e?w=600";
                    var imgTire  = "https://images.unsplash.com/photo-1571068316344-75bc76f77890?w=600";
                    var imgBrk   = "https://images.unsplash.com/photo-1507035895480-2b3156c31fc8?w=600";
                    var imgShk   = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=600";
                    var imgBat   = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=600";
                    var imgHelm  = "https://images.unsplash.com/photo-1607860108855-64acf2078ed9?w=600";
                    var imgPart  = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=600";

                    var p = products; // shorthand
                    var variants = new List<ProductVariant>
                    {
                        // Motul 3000
                        new ProductVariant { ProductId = p[0].ProductId, VariantName = "Motul 3000 4T 10W40 - 0.8L", Price = 95000,    OriginalPrice = 110000,  CostPrice = 70000,  StockQuantity = 150, SKU = "MOT3000-08", ImageUrl = imgOil1 },
                        new ProductVariant { ProductId = p[0].ProductId, VariantName = "Motul 3000 4T 10W40 - 1L",   Price = 115000,   OriginalPrice = 130000,  CostPrice = 85000,  StockQuantity = 120, SKU = "MOT3000-10", ImageUrl = imgOil1 },
                        // Motul 7100
                        new ProductVariant { ProductId = p[1].ProductId, VariantName = "Motul 7100 4T 10W40 - 1L",   Price = 195000,   OriginalPrice = null,     CostPrice = 145000, StockQuantity = 80,  SKU = "MOT7100-10", ImageUrl = imgOil2 },
                        new ProductVariant { ProductId = p[1].ProductId, VariantName = "Motul 7100 4T 5W40 - 1L",    Price = 205000,   OriginalPrice = null,     CostPrice = 155000, StockQuantity = 60,  SKU = "MOT7100-5W", ImageUrl = imgOil2 },
                        // Liqui Moly
                        new ProductVariant { ProductId = p[2].ProductId, VariantName = "Liqui Moly Scooter 10W40 - 0.8L", Price = 185000, OriginalPrice = 210000, CostPrice = 140000, StockQuantity = 70,  SKU = "LQSC-08",   ImageUrl = imgOil1 },
                        // Lọc dầu Honda
                        new ProductVariant { ProductId = p[3].ProductId, VariantName = "Lọc dầu Honda Wave/AirBlade", Price = 35000,    OriginalPrice = null,     CostPrice = 22000,  StockQuantity = 200, SKU = "LDHONDA-WA", ImageUrl = imgPart },
                        new ProductVariant { ProductId = p[3].ProductId, VariantName = "Lọc dầu Honda SH/PCX",        Price = 42000,    OriginalPrice = null,     CostPrice = 28000,  StockQuantity = 180, SKU = "LDHONDA-SH", ImageUrl = imgPart },
                        // Michelin Pilot Street 2
                        new ProductVariant { ProductId = p[4].ProductId, VariantName = "Pilot Street 2 90/90-14 F",   Price = 450000,   OriginalPrice = 490000,  CostPrice = 340000, StockQuantity = 45,  SKU = "MCH-PS2-F",  ImageUrl = imgTire },
                        new ProductVariant { ProductId = p[4].ProductId, VariantName = "Pilot Street 2 100/80-14 R",  Price = 490000,   OriginalPrice = 530000,  CostPrice = 370000, StockQuantity = 40,  SKU = "MCH-PS2-R",  ImageUrl = imgTire },
                        // Michelin City Grip 2
                        new ProductVariant { ProductId = p[5].ProductId, VariantName = "City Grip 2 90/90-14",         Price = 420000,   OriginalPrice = null,     CostPrice = 315000, StockQuantity = 35,  SKU = "MCH-CG2-14", ImageUrl = imgTire },
                        new ProductVariant { ProductId = p[5].ProductId, VariantName = "City Grip 2 100/90-10",        Price = 395000,   OriginalPrice = null,     CostPrice = 295000, StockQuantity = 30,  SKU = "MCH-CG2-10", ImageUrl = imgTire },
                        // Dunlop TT900
                        new ProductVariant { ProductId = p[6].ProductId, VariantName = "TT900 GP 80/90-17 F",          Price = 320000,   OriginalPrice = 350000,  CostPrice = 240000, StockQuantity = 55,  SKU = "DUN-TT9-F",  ImageUrl = imgTire },
                        new ProductVariant { ProductId = p[6].ProductId, VariantName = "TT900 GP 100/90-17 R",         Price = 360000,   OriginalPrice = 390000,  CostPrice = 270000, StockQuantity = 50,  SKU = "DUN-TT9-R",  ImageUrl = imgTire },
                        // Brembo Sintered
                        new ProductVariant { ProductId = p[7].ProductId, VariantName = "Brembo Sin. Wave Alpha/RSX",   Price = 250000,   OriginalPrice = 290000,  CostPrice = 185000, StockQuantity = 60,  SKU = "BRE-SIN-WA", ImageUrl = imgBrk },
                        new ProductVariant { ProductId = p[7].ProductId, VariantName = "Brembo Sin. AirBlade/Vario",   Price = 280000,   OriginalPrice = 320000,  CostPrice = 210000, StockQuantity = 55,  SKU = "BRE-SIN-AB", ImageUrl = imgBrk },
                        new ProductVariant { ProductId = p[7].ProductId, VariantName = "Brembo Sin. Exciter/NVX",      Price = 350000,   OriginalPrice = 390000,  CostPrice = 265000, StockQuantity = 40,  SKU = "BRE-SIN-EX", ImageUrl = imgBrk },
                        // Dầu phanh Motul RBF 660
                        new ProductVariant { ProductId = p[8].ProductId, VariantName = "Motul RBF 660 DOT4 - 250ml",  Price = 280000,   OriginalPrice = null,     CostPrice = 210000, StockQuantity = 40,  SKU = "MOTRB-250",  ImageUrl = imgBrk },
                        // YSS G-Plus
                        new ProductVariant { ProductId = p[9].ProductId, VariantName = "YSS G-Plus Wave Alpha/RSX",    Price = 1250000,  OriginalPrice = 1450000, CostPrice = 950000, StockQuantity = 25,  SKU = "YSS-GP-WA",  ImageUrl = imgShk },
                        new ProductVariant { ProductId = p[9].ProductId, VariantName = "YSS G-Plus AirBlade/PCX",      Price = 1450000,  OriginalPrice = 1650000, CostPrice = 1100000,StockQuantity = 20,  SKU = "YSS-GP-AB",  ImageUrl = imgShk },
                        new ProductVariant { ProductId = p[9].ProductId, VariantName = "YSS G-Plus Exciter 155",        Price = 1550000,  OriginalPrice = 1750000, CostPrice = 1180000,StockQuantity = 18,  SKU = "YSS-GP-EX",  ImageUrl = imgShk },
                        // Ohlins S36E
                        new ProductVariant { ProductId = p[10].ProductId, VariantName = "Ohlins S36E 330mm Black",     Price = 3500000,  OriginalPrice = null,     CostPrice = 2700000,StockQuantity = 10,  SKU = "OHL-S36-BK", ImageUrl = imgShk },
                        new ProductVariant { ProductId = p[10].ProductId, VariantName = "Ohlins S36E 350mm Gold",      Price = 3800000,  OriginalPrice = null,     CostPrice = 2950000,StockQuantity = 8,   SKU = "OHL-S36-GD", ImageUrl = imgShk },
                        // Ắc quy GS
                        new ProductVariant { ProductId = p[11].ProductId, VariantName = "GS GTZ5S 12V-3.5Ah MF",      Price = 320000,   OriginalPrice = null,     CostPrice = 240000, StockQuantity = 40,  SKU = "GS-GTZ5S",   ImageUrl = imgBat },
                        new ProductVariant { ProductId = p[11].ProductId, VariantName = "GS YTX9-BS 12V-8Ah MF",      Price = 580000,   OriginalPrice = null,     CostPrice = 440000, StockQuantity = 25,  SKU = "GS-YTX9",    ImageUrl = imgBat },
                        // Mũ AGV K1 S
                        new ProductVariant { ProductId = p[12].ProductId, VariantName = "AGV K1 S - Size M - Đen",    Price = 1800000,  OriginalPrice = 2100000, CostPrice = 1380000,StockQuantity = 15,  SKU = "AGV-K1-M-BK",ImageUrl = imgHelm },
                        new ProductVariant { ProductId = p[12].ProductId, VariantName = "AGV K1 S - Size L - Đen",    Price = 1800000,  OriginalPrice = 2100000, CostPrice = 1380000,StockQuantity = 12,  SKU = "AGV-K1-L-BK",ImageUrl = imgHelm },
                        new ProductVariant { ProductId = p[12].ProductId, VariantName = "AGV K1 S - Size XL - Trắng", Price = 1900000,  OriginalPrice = 2200000, CostPrice = 1450000,StockQuantity = 10,  SKU = "AGV-K1-XL-W",ImageUrl = imgHelm },
                        // Bugi NGK CR8E
                        new ProductVariant { ProductId = p[13].ProductId, VariantName = "NGK CR8E - 1 cái",            Price = 45000,    OriginalPrice = null,     CostPrice = 30000,  StockQuantity = 300, SKU = "NGK-CR8E-1", ImageUrl = imgPart },
                        new ProductVariant { ProductId = p[13].ProductId, VariantName = "NGK CR8E - Hộp 10 cái",      Price = 420000,   OriginalPrice = 450000,  CostPrice = 285000, StockQuantity = 50,  SKU = "NGK-CR8E-10",ImageUrl = imgPart },
                        // Bugi NGK Iridium
                        new ProductVariant { ProductId = p[14].ProductId, VariantName = "NGK Iridium CPR8EAIX",        Price = 125000,   OriginalPrice = null,     CostPrice = 88000,  StockQuantity = 120, SKU = "NGK-IRD-8",  ImageUrl = imgPart },
                        // Nhông xích Yamaha
                        new ProductVariant { ProductId = p[15].ProductId, VariantName = "Bộ nhông xích Exciter 155 - Standard", Price = 380000, OriginalPrice = 420000, CostPrice = 285000, StockQuantity = 30, SKU = "YAM-NX-EX-STD", ImageUrl = imgPart },
                        new ProductVariant { ProductId = p[15].ProductId, VariantName = "Bộ nhông xích Exciter 155 - Racing",   Price = 520000, OriginalPrice = null,    CostPrice = 395000, StockQuantity = 20, SKU = "YAM-NX-EX-RC",  ImageUrl = imgPart },
                        // Lọc gió Air Blade
                        new ProductVariant { ProductId = p[16].ProductId, VariantName = "Lọc gió Air Blade 160 chính hãng",    Price = 85000,  OriginalPrice = null,     CostPrice = 55000,  StockQuantity = 90,  SKU = "HONDA-LG-AB",  ImageUrl = imgPart },
                        // Gương SH
                        new ProductVariant { ProductId = p[17].ProductId, VariantName = "Gương SH 125i - Bên phải",    Price = 180000,   OriginalPrice = null,     CostPrice = 130000, StockQuantity = 35,  SKU = "HONDA-GU-SH-R",ImageUrl = imgPart },
                        new ProductVariant { ProductId = p[17].ProductId, VariantName = "Gương SH 125i - Bên trái",    Price = 180000,   OriginalPrice = null,     CostPrice = 130000, StockQuantity = 35,  SKU = "HONDA-GU-SH-L",ImageUrl = imgPart },
                        // Nhớt phuộc
                        new ProductVariant { ProductId = p[18].ProductId, VariantName = "Nhớt phuộc Honda 10W30 - 100ml", Price = 45000, OriginalPrice = null,     CostPrice = 30000,  StockQuantity = 110, SKU = "HONDA-NP-100", ImageUrl = imgOil1 },
                        // Dầu phanh Brembo
                        new ProductVariant { ProductId = p[19].ProductId, VariantName = "Brembo DOT 4 Racing - 250ml", Price = 220000,   OriginalPrice = null,     CostPrice = 165000, StockQuantity = 45,  SKU = "BRE-DOT4-250", ImageUrl = imgBrk },
                    };
                    context.ProductVariants.AddRange(variants);
                    await context.SaveChangesAsync();

                    // Primary images for each product
                    var productImages = products.SelectMany((pr, i) =>
                    {
                        string[] imgs = i switch
                        {
                            0 or 1 or 2 => new[] { imgOil1, imgOil2 },
                            3           => new[] { imgPart, imgOil1 },
                            4 or 5 or 6 => new[] { imgTire, imgBrk },
                            7 or 8      => new[] { imgBrk,  imgShk },
                            9 or 10     => new[] { imgShk,  imgBrk },
                            11          => new[] { imgBat,  imgPart },
                            12          => new[] { imgHelm, imgPart },
                            _           => new[] { imgPart, imgOil1 },
                        };
                        return imgs.Select((url, idx) => new ProductImage
                        {
                            ProductId    = pr.ProductId,
                            ImageUrl     = url,
                            IsPrimary    = idx == 0,
                            DisplayOrder = idx
                        });
                    }).ToList();
                    context.ProductImages.AddRange(productImages);
                    await context.SaveChangesAsync();
                }

                // 10. SEED CUSTOMERS
                if (!context.Customers.Any())
                {
                    var customers = new[]
                    {
                        new Customer { FullName = "Nguyễn Văn An",     Email = "an.nguyen@gmail.com",     Phone = "0901234561", Address = "12 Lê Lợi, Q.1, TP.HCM",          CreatedDate = DateTime.Now.AddDays(-180) },
                        new Customer { FullName = "Trần Thị Bích",     Email = "bich.tran@gmail.com",     Phone = "0912345672", Address = "34 Nguyễn Huệ, Q.1, TP.HCM",      CreatedDate = DateTime.Now.AddDays(-150) },
                        new Customer { FullName = "Lê Minh Cường",     Email = "cuong.le@gmail.com",      Phone = "0923456783", Address = "56 Trần Hưng Đạo, Q.5, TP.HCM",   CreatedDate = DateTime.Now.AddDays(-130) },
                        new Customer { FullName = "Phạm Thị Duyên",    Email = "duyen.pham@gmail.com",    Phone = "0934567894", Address = "78 Điện Biên Phủ, Q.3, TP.HCM",   CreatedDate = DateTime.Now.AddDays(-110) },
                        new Customer { FullName = "Hoàng Văn Đức",     Email = "duc.hoang@gmail.com",     Phone = "0945678905", Address = "90 Cách Mạng Tháng 8, Q.10",       CreatedDate = DateTime.Now.AddDays(-95)  },
                        new Customer { FullName = "Vũ Thị Hoa",        Email = "hoa.vu@gmail.com",        Phone = "0956789016", Address = "23 Bình Thạnh, TP.HCM",            CreatedDate = DateTime.Now.AddDays(-80)  },
                        new Customer { FullName = "Đặng Văn Hùng",     Email = "hung.dang@gmail.com",     Phone = "0967890127", Address = "45 Phú Nhuận, TP.HCM",             CreatedDate = DateTime.Now.AddDays(-70)  },
                        new Customer { FullName = "Bùi Thị Lan",       Email = "lan.bui@gmail.com",       Phone = "0978901238", Address = "67 Gò Vấp, TP.HCM",               CreatedDate = DateTime.Now.AddDays(-60)  },
                        new Customer { FullName = "Ngô Văn Long",      Email = "long.ngo@gmail.com",      Phone = "0989012349", Address = "89 Tân Bình, TP.HCM",              CreatedDate = DateTime.Now.AddDays(-50)  },
                        new Customer { FullName = "Đinh Thị Mai",      Email = "mai.dinh@gmail.com",      Phone = "0990123450", Address = "101 Quận 7, TP.HCM",              CreatedDate = DateTime.Now.AddDays(-40)  },
                        new Customer { FullName = "Lý Văn Nam",        Email = "nam.ly@gmail.com",        Phone = "0901357901", Address = "15 Bình Dương",                    CreatedDate = DateTime.Now.AddDays(-30)  },
                        new Customer { FullName = "Tô Thị Oanh",       Email = "oanh.to@gmail.com",       Phone = "0912468012", Address = "27 Đồng Nai",                      CreatedDate = DateTime.Now.AddDays(-20)  },
                        new Customer { FullName = "Hồ Văn Phúc",       Email = "phuc.ho@gmail.com",       Phone = "0923579123", Address = "39 Long An",                       CreatedDate = DateTime.Now.AddDays(-12)  },
                        new Customer { FullName = "Dương Thị Quỳnh",   Email = "quynh.duong@gmail.com",   Phone = "0934680234", Address = "51 Tiền Giang",                    CreatedDate = DateTime.Now.AddDays(-7)   },
                        new Customer { FullName = "Châu Văn Rồng",     Email = "rong.chau@gmail.com",     Phone = "0945791345", Address = "63 Vũng Tàu",                      CreatedDate = DateTime.Now.AddDays(-3)   },
                    };
                    context.Customers.AddRange(customers);
                    await context.SaveChangesAsync();
                }

                // 11. SEED ORDERS + ORDER ITEMS + STATUS HISTORY
                if (!context.Orders.Any())
                {
                    var allCustomers = await context.Customers.ToListAsync();
                    var allVariants  = await context.ProductVariants.ToListAsync();
                    if (allCustomers.Any() && allVariants.Any())
                    {
                        var rng = new Random(42);
                        var statuses   = new[] { "Completed","Completed","Completed","Completed","Completed","Pending","Confirmed","Shipping","Cancelled" };
                        var pmethods   = new[] { "COD","COD","VNPay","VNPay","Momo","ZaloPay" };
                        var allOrders  = new List<Order>();
                        var allItems   = new List<OrderItem>();
                        var allHistory = new List<OrderStatusHistory>();

                        for (int i = 0; i < 100; i++)
                        {
                            var customer = allCustomers[rng.Next(allCustomers.Count)];
                            var status   = statuses[rng.Next(statuses.Length)];
                            var date     = DateTime.Now.AddDays(-rng.Next(1, 91)).Date.AddHours(rng.Next(8, 21)).AddMinutes(rng.Next(0, 60));

                            // 1-3 items per order
                            int itemCount = rng.Next(1, 4);
                            var picked = Enumerable.Range(0, itemCount)
                                .Select(_ => allVariants[rng.Next(allVariants.Count)])
                                .ToList();

                            decimal total = 0;
                            var oItems = picked.Select(v => {
                                int qty = rng.Next(1, 4);
                                decimal price = v.Price;
                                total += qty * price;
                                return new OrderItem { ProductVariantId = v.ProductVariantId, Quantity = qty, Price = price };
                            }).ToList();

                            var order = new Order
                            {
                                CustomerId    = customer.CustomerId,
                                OrderDate     = date,
                                TotalAmount   = total,
                                DiscountAmount = 0,
                                Status        = status,
                                ShippingAddress = customer.Address,
                                PaymentMethod = pmethods[rng.Next(pmethods.Length)],
                                PaymentStatus = status == "Cancelled" ? "Refunded" : status == "Completed" ? "Paid" : "Pending",
                            };
                            allOrders.Add(order);
                            oItems.ForEach(it => it.Order = order);
                            allItems.AddRange(oItems);

                            if (status == "Completed")
                            {
                                allHistory.Add(new OrderStatusHistory
                                {
                                    Order = order,
                                    Status = "Confirmed",
                                    ChangedDate = date.AddHours(rng.Next(1, 3))
                                });
                                allHistory.Add(new OrderStatusHistory
                                {
                                    Order = order,
                                    Status = "Shipping",
                                    ChangedDate = date.AddHours(rng.Next(4, 12))
                                });
                                allHistory.Add(new OrderStatusHistory
                                {
                                    Order = order,
                                    Status = "Completed",
                                    ChangedDate = date.AddHours(rng.Next(24, 72))
                                });
                            }
                            else if (status == "Cancelled")
                            {
                                allHistory.Add(new OrderStatusHistory { Order = order, Status = "Cancelled", ChangedDate = date.AddHours(rng.Next(1, 5)) });
                            }
                        }

                        context.Orders.AddRange(allOrders);
                        await context.SaveChangesAsync();

                        // Gán OrderId sau khi lưu
                        allItems.ForEach(it => it.OrderId = it.Order!.OrderId);
                        allHistory.ForEach(h => h.OrderId = h.Order!.OrderId);
                        // Xóa reference để tránh duplicate insert
                        allItems.ForEach(it => it.Order = null);
                        allHistory.ForEach(h => h.Order = null);

                        context.OrderItems.AddRange(allItems);
                        context.OrderStatusHistory.AddRange(allHistory);
                        await context.SaveChangesAsync();
                    }
                }

                // 12. SEED BANNERS + SLIDERS
                if (!context.Banners.Any())
                {
                    context.Banners.AddRange(
                        new Banner { Title = "Khuyến mãi mùa hè - Giảm đến 30%",       ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=1200", LinkUrl = "/san-pham",      Position = "home-top",    DisplayOrder = 1, IsActive = true },
                        new Banner { Title = "Nhớt Motul chính hãng - Ưu đãi tháng 5",  ImageUrl = "https://images.unsplash.com/photo-1619642751034-765dfdf7c58e?w=1200", LinkUrl = "/san-pham/dau-nhot-motul-3000-4t", Position = "home-top", DisplayOrder = 2, IsActive = true },
                        new Banner { Title = "Dịch vụ bảo dưỡng - Miễn phí kiểm tra",   ImageUrl = "https://images.unsplash.com/photo-1571068316344-75bc76f77890?w=1200", LinkUrl = "/dich-vu",       Position = "home-mid",    DisplayOrder = 1, IsActive = true },
                        new Banner { Title = "Lốp Michelin - Bám đường mọi điều kiện",  ImageUrl = "https://images.unsplash.com/photo-1507035895480-2b3156c31fc8?w=1200", LinkUrl = "/san-pham/lop-michelin-pilot-street-2", Position = "sidebar", DisplayOrder = 1, IsActive = true }
                    );
                    await context.SaveChangesAsync();
                }

                if (!context.Sliders.Any())
                {
                    context.Sliders.AddRange(
                        new Slider { Title = "MotoShop - Phụ tùng xe máy chính hãng",        ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=1600", LinkUrl = "/san-pham",  Position = 1, IsActive = true },
                        new Slider { Title = "Dịch vụ bảo dưỡng chuyên nghiệp tại nhà",      ImageUrl = "https://images.unsplash.com/photo-1571068316344-75bc76f77890?w=1600", LinkUrl = "/dich-vu",   Position = 2, IsActive = true },
                        new Slider { Title = "Giảm xóc YSS & Ohlins - Nhập khẩu chính hãng", ImageUrl = "https://images.unsplash.com/photo-1596461404969-9ae70f2830c1?w=1600", LinkUrl = "/san-pham",  Position = 3, IsActive = true },
                        new Slider { Title = "Mũ bảo hiểm AGV - An toàn tuyệt đối",          ImageUrl = "https://images.unsplash.com/photo-1607860108855-64acf2078ed9?w=1600", LinkUrl = "/san-pham",  Position = 4, IsActive = true },
                        new Slider { Title = "Bugi NGK - Đánh lửa ổn định, tiết kiệm xăng",  ImageUrl = "https://images.unsplash.com/photo-1449426468159-d96dbf08f19f?w=1600", LinkUrl = "/san-pham",  Position = 5, IsActive = true }
                    );
                    await context.SaveChangesAsync();
                }

                // 14. SEED NEW PROMOTIONS VOUCHERS
                if (!context.Promotions.Any(p => p.PromotionType == PromotionType.Voucher))
                {
                    context.Promotions.AddRange(
                        new Promotion
                        {
                            Name = "WELCOME10",
                            Slug = "welcome10",
                            PromotionType = PromotionType.Voucher,
                            DiscountType = DiscountType.Percent,
                            DiscountValue = 10,
                            MinOrderAmount = 200000,
                            CouponCode = "WELCOME10",
                            StartDate = DateTime.Now.AddDays(-1),
                            EndDate = DateTime.Now.AddMonths(3),
                            UsageLimit = 100,
                            UsedCount = 23,
                            IsActive = true
                        },
                        new Promotion
                        {
                            Name = "MOTOSHOP50",
                            Slug = "motoshop50",
                            PromotionType = PromotionType.Voucher,
                            DiscountType = DiscountType.Fixed,
                            DiscountValue = 50000,
                            MinOrderAmount = 500000,
                            CouponCode = "MOTOSHOP50",
                            StartDate = DateTime.Now.AddDays(-1),
                            EndDate = DateTime.Now.AddMonths(2),
                            UsageLimit = 50,
                            UsedCount = 8,
                            IsActive = true
                        },
                        new Promotion
                        {
                            Name = "SUMMER20",
                            Slug = "summer20",
                            PromotionType = PromotionType.Voucher,
                            DiscountType = DiscountType.Percent,
                            DiscountValue = 20,
                            MinOrderAmount = 300000,
                            CouponCode = "SUMMER20",
                            StartDate = DateTime.Now.AddDays(-1),
                            EndDate = DateTime.Now.AddMonths(1),
                            UsageLimit = 200,
                            UsedCount = 67,
                            IsActive = true
                        },
                        new Promotion
                        {
                            Name = "VIP100K",
                            Slug = "vip100k",
                            PromotionType = PromotionType.Voucher,
                            DiscountType = DiscountType.Fixed,
                            DiscountValue = 100000,
                            MinOrderAmount = 1000000,
                            CouponCode = "VIP100K",
                            StartDate = DateTime.Now.AddDays(-1),
                            EndDate = DateTime.Now.AddMonths(6),
                            UsageLimit = 20,
                            UsedCount = 3,
                            IsActive = true
                        },
                        new Promotion
                        {
                            Name = "FREESHIP",
                            Slug = "freeship",
                            PromotionType = PromotionType.Voucher,
                            DiscountType = DiscountType.Fixed,
                            DiscountValue = 30000,
                            MinOrderAmount = 150000,
                            CouponCode = "FREESHIP",
                            StartDate = DateTime.Now.AddDays(-1),
                            EndDate = DateTime.Now.AddMonths(1),
                            UsageLimit = 500,
                            UsedCount = 134,
                            IsActive = true
                        }
                    );
                    await context.SaveChangesAsync();
                }

                // 15. SEED WEIGHT GROUPS
                if (!context.WeightGroups.Any())
                {
                    context.WeightGroups.AddRange(
                        new WeightGroup { Name = "Hàng nhẹ", DefaultWeight = 300, MinWeight = 1, MaxWeight = 499, Description = "Bugi, xi nhan, bao tay, lọc gió, dây dầu, phụ kiện nhỏ" },
                        new WeightGroup { Name = "Hàng trung bình", DefaultWeight = 1000, MinWeight = 500, MaxWeight = 1999, Description = "Dầu nhớt 1L, đĩa phanh, heo dầu, nhông sên dĩa, ắc quy nhỏ" },
                        new WeightGroup { Name = "Hàng nặng", DefaultWeight = 3000, MinWeight = 2000, MaxWeight = 4999, Description = "Lốp xe, giảm xóc bộ đôi, ắc quy lớn, bình nhớt 4L" },
                        new WeightGroup { Name = "Hàng rất nặng", DefaultWeight = 6000, MinWeight = 5000, MaxWeight = 50000, Description = "Bộ phuộc + bình dầu, bộ lốp + vành, động cơ" }
                    );
                    await context.SaveChangesAsync();
                }

                // 16. SEED EVENT POPUP
                if (!context.EventPopups.Any())
                {
                    context.EventPopups.Add(new EventPopup
                    {
                        EventType = "FlashSale",
                        Title = "Flash Sale Cuối Tuần — Giảm đến 40%!",
                        Subtitle = "Chỉ còn trong thời gian giới hạn",
                        Description = "Áp dụng cho tất cả sản phẩm Phụ tùng & Phụ kiện",
                        Conditions = "Đơn tối thiểu 200k · Mỗi KH 1 lần/ngày",
                        CouponCode = "FLASHSALE40",
                        CtaText = "Mua ngay",
                        CtaUrl = "/Product/Promotion",
                        StartDate = DateTime.Now.AddDays(-1),
                        EndDate = DateTime.Now.AddDays(7),
                        TotalQty = 200,
                        IsEnabled = true
                    });
                    await context.SaveChangesAsync();
                }

                // 17. SYNC LOCAL BRAND LOGOS IF USING DEFAULT WIKIMEDIA/EMPTY URLS
                var localBrandLogos = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["Honda"] = "/uploads/brands/honda.svg",
                    ["Yamaha"] = "/uploads/brands/yamaha.svg",
                    ["Michelin"] = "/uploads/brands/michelin.svg",
                    ["Castrol"] = "/uploads/brands/castrol.svg",
                    ["Yuasa"] = "/uploads/brands/yuasa.svg",
                    ["AGV"] = "/uploads/brands/agv.svg",
                    ["Brembo"] = "/uploads/brands/brembo.svg",
                    ["Liqui Moly"] = "/uploads/brands/liquimoly.svg",
                    ["Motul"] = "/uploads/brands/motul.svg",
                    ["NGK"] = "/uploads/brands/ngk.svg",
                    ["Ohlins"] = "/uploads/brands/ohlins.svg",
                    ["YSS"] = "/uploads/brands/yss.png",
                    ["Motobatt"] = "/uploads/brands/motobatt.png",
                    ["MTX"] = "/uploads/brands/mtx.png",
                    ["CRG"] = "/uploads/brands/crg.png",
                    ["FKR"] = "/uploads/brands/fkr.png",
                    ["FMF"] = "/uploads/brands/fmf.png",
                    ["Faito"] = "/uploads/brands/faito.png",
                    ["Kozi"] = "/uploads/brands/kozi.png",
                    ["Orange"] = "/uploads/brands/orange.png",
                    ["RGV"] = "/uploads/brands/rgv.png",
                    ["Apido"] = "/uploads/brands/apido.png",
                    ["Senarc"] = "/uploads/brands/senarc.png",
                    ["Yaguso"] = "/uploads/brands/yaguso.png",
                    ["Malossi"] = "/uploads/brands/malossi.png",
                    ["Tân Lân"] = "/uploads/brands/tan_lan.png",
                    ["Tan Lan"] = "/uploads/brands/tan_lan.png",
                    ["Tilier"] = "/uploads/brands/tr_tiller.png",
                    ["TR Tilier"] = "/uploads/brands/tr_tiller.png",
                    ["CYT Racing"] = "/uploads/brands/ct_cytracing.png"
                };

                var brandsToUpdate = await context.Brands.ToListAsync();
                var brandChanged = false;
                foreach (var b in brandsToUpdate)
                {
                    if (localBrandLogos.TryGetValue(b.BrandName, out var logoPath) && b.LogoUrl != logoPath)
                    {
                        b.LogoUrl = logoPath;
                        brandChanged = true;
                    }
                }
                if (brandChanged)
                {
                    await context.SaveChangesAsync();
                }

                // 18. SEED BLOG CATEGORIES & BLOGS
                if (!context.BlogCategories.Any())
                {
                    context.BlogCategories.AddRange(
                        new BlogCategory { Name = "Bảo dưỡng xe máy", Slug = "bao-duong-xe-may" },
                        new BlogCategory { Name = "Kinh nghiệm chọn phụ tùng", Slug = "kinh-nghiem-chon-phu-tung" },
                        new BlogCategory { Name = "An toàn & Phượt", Slug = "an-toan-phuot" },
                        new BlogCategory { Name = "Tin tức & Khuyến mãi", Slug = "tin-tuc-khuyen-mai" }
                    );
                    await context.SaveChangesAsync();
                }

                if (!context.Blogs.Any())
                {
                    var blogCats = await context.BlogCategories.ToDictionaryAsync(c => c.Slug ?? "", c => c.Id);
                    int bcBaoDuong = blogCats.GetValueOrDefault("bao-duong-xe-may", 1);
                    int bcPhuTung  = blogCats.GetValueOrDefault("kinh-nghiem-chon-phu-tung", bcBaoDuong);
                    int bcAnToan   = blogCats.GetValueOrDefault("an-toan-phuot", bcBaoDuong);
                    int bcTinTuc   = blogCats.GetValueOrDefault("tin-tuc-khuyen-mai", bcBaoDuong);

                    context.Blogs.AddRange(
                        new Blog
                        {
                            Title = "Hướng dẫn chọn dầu nhớt phù hợp cho từng dòng xe số, xe tay ga và côn tay",
                            Slug = "huong-dan-chon-dau-nhot-phu-hop",
                            CategoryId = bcPhuTung,
                            Thumbnail = "/Service Image/thay-nhot-xe-may.webp",
                            IsPublished = true,
                            Status = 1,
                            CreatedDate = DateTime.Now.AddDays(-1),
                            MetaTitle = "Hướng dẫn chọn dầu nhớt xe máy đúng chuẩn | MotoShop",
                            MetaDescription = "Phân biệt chuẩn JASO MA2, MB và cấp độ nhớt 10W-40, 10W-50 để xe bốc và bền máy hơn.",
                            Content = @"<p>Dầu nhớt là “máu” của động cơ xe máy. Chọn đúng chuẩn nhớt giúp máy êm, tản nhiệt tốt và kéo dài tuổi thọ chi tiết cơ khí thêm hàng chục nghìn km.</p>
<h3>1. Phân biệt chuẩn JASO MA2 và JASO MB</h3>
<ul>
  <li><strong>JASO MA / MA2:</strong> Dành cho xe số và xe côn tay có ly hợp ướt (Wave, Sirius, Exciter, Winner X), giúp lá côn bám chắc, không bị trượt nồi khi tăng tốc.</li>
  <li><strong>JASO MB:</strong> Tối ưu hệ số ma sát thấp cho xe tay ga ly hợp khô (Vision, Air Blade, SH, Vario), giúp xe lướt nhẹ và tiết kiệm xăng.</li>
</ul>
<h3>2. Nên chọn cấp độ nhớt SAE nào?</h3>
<p>Tại khí hậu nóng ẩm Việt Nam, nhớt <strong>10W-40</strong> phù hợp đi phố hằng ngày. Nếu thường xuyên đi tour xa, chạy tua cao hoặc xe đã vận hành trên 40.000 km, bạn nên nâng lên <strong>10W-50</strong> hoặc dòng tổng hợp hoàn toàn như Motul 7100 để chống loãng nhớt ở nhiệt độ cao.</p>
<blockquote>Khuyến nghị từ xưởng MotoShop: Thay nhớt máy mỗi 1.500–2.000 km (bán tổng hợp) hoặc 2.500–3.000 km (tổng hợp toàn phần), kèm thay nhớt láp sau mỗi 2 lần thay nhớt máy đối với xe ga.</blockquote>"
                        },
                        new Blog
                        {
                            Title = "Lịch bảo dưỡng xe máy định kỳ giúp xe chạy êm, tiết kiệm xăng hơn 15%",
                            Slug = "cach-bao-duong-xe-may-dinh-ky",
                            CategoryId = bcBaoDuong,
                            Thumbnail = "/Service Image/bao-duong-xe-may-tong-quat.webp",
                            IsPublished = true,
                            Status = 1,
                            CreatedDate = DateTime.Now.AddDays(-3),
                            MetaTitle = "Lịch bảo dưỡng xe máy định kỳ chuẩn hãng | MotoShop",
                            MetaDescription = "Tổng hợp các mốc km vàng để vệ sinh nồi, thay bugi, lọc gió, nước làm mát và kiểm tra hệ thống phanh.",
                            Content = @"<p>Nhiều chủ xe chỉ mang xe đi sửa khi xe có dấu hiệu ì máy hoặc chết máy giữa đường. Thực tế, tuân thủ mốc bảo dưỡng định kỳ rẻ hơn rất nhiều so với chi phí đại tu.</p>
<h3>Các mốc bảo dưỡng quan trọng cần nhớ</h3>
<ul>
  <li><strong>Mỗi 2.000 km:</strong> Thay nhớt máy, kiểm tra áp suất lốp và tăng xích (xe số/côn tay).</li>
  <li><strong>Mỗi 6.000 – 8.000 km:</strong> Vệ sinh bộ nồi CVT (xe ga), kiểm tra má phanh, vệ sinh kim phun và lọc gió.</li>
  <li><strong>Mỗi 12.000 – 15.000 km:</strong> Thay bugi mới, thay lọc gió, thay nước làm mát và súc rửa buồng đốt.</li>
  <li><strong>Mỗi 20.000 km:</strong> Kiểm tra dây curoa, bi nồi hoặc bộ nhông sên dĩa để tránh đứt giữa đường.</li>
</ul>
<p>Tại xưởng MotoShop, bạn có thể đặt lịch <strong>Kiểm tra tổng quát 20 hạng mục hoàn toàn miễn phí</strong> trước khi quyết định thay thế bất kỳ phụ tùng nào.</p>"
                        },
                        new Blog
                        {
                            Title = "Top 5 phụ tùng nâng cấp đáng tiền nhất cho xe đi phố & đi tour",
                            Slug = "top-5-phu-tung-nang-cap",
                            CategoryId = bcPhuTung,
                            Thumbnail = "/Service Image/lap-phu-kien-do-choi-xe.webp",
                            IsPublished = true,
                            Status = 1,
                            CreatedDate = DateTime.Now.AddDays(-5),
                            MetaTitle = "Top 5 phụ tùng nâng cấp xe máy đáng tiền | MotoShop",
                            MetaDescription = "Gợi ý 5 món nâng cấp thực dụng: lốp Michelin, má phanh Brembo, phuộc YSS/Ohlins, bugi Iridium và bi nồi.",
                            Content = @"<p>Không cần độ chế rườm rà, chỉ cần tập trung vào 5 món phụ tùng cốt lõi dưới đây, cảm giác lái và độ an toàn của chiếc xe sẽ thay đổi rõ rệt.</p>
<ol>
  <li><strong>Lốp không săm bám đường tốt (Michelin Pilot Street 2 / City Grip 2):</strong> Rút ngắn quãng đường phanh khi trời mưa và ôm cua đầm chắc.</li>
  <li><strong>Má phanh hiệu năng cao (Brembo / Nissin chính hãng):</strong> Bóp phanh nhạy, ít kêu rít và chịu nhiệt tốt khi đổ đèo.</li>
  <li><strong>Giảm xóc sau nâng cấp (YSS / Ohlins):</strong> Giảm xóc zin thường nhanh yếu sau 2 năm; nâng cấp phuộc giúp qua gờ giảm tốc êm ái, không sàn lắc.</li>
  <li><strong>Bugi Iridium (NGK):</strong> Đánh lửa gọn và ổn định ở vòng tua cao, giúp xe đề nhạy vào buổi sáng và đốt sạch nhiên liệu hơn.</li>
  <li><strong>Bộ bi nồi &amp; dây curoa chính hãng cho xe ga:</strong> Khắc phục triệt để bệnh rung đầu khi lên ga nhẹ.</li>
</ol>"
                        },
                        new Blog
                        {
                            Title = "Xe tay ga bị rung đầu, hụt ga lúc mới đề pa: Nguyên nhân và cách trị dứt điểm",
                            Slug = "xe-tay-ga-bi-rung-dau-va-cach-khac-phuc",
                            CategoryId = bcBaoDuong,
                            Thumbnail = "/Service Image/ve-sinh-noi-xe-ga.webp",
                            IsPublished = true,
                            Status = 1,
                            CreatedDate = DateTime.Now.AddDays(-7),
                            MetaTitle = "Cách trị bệnh rung đầu trên xe tay ga | MotoShop",
                            MetaDescription = "Tìm hiểu lý do xe ga bị giật cục ở dải tốc độ thấp 0-20km/h và quy trình vệ sinh nồi CVT chuẩn.",
                            Content = @"<p>Tình trạng giật cục, rung đầu xe ở dải tốc độ 0–20 km/h là “bệnh kinh niên” trên Air Blade, Vision, Lead hay SH sau một thời gian di chuyển trong phố kẹt xe.</p>
<h3>3 thủ phạm chính gây rung đầu</h3>
<ul>
  <li><strong>Bụi bẩn bám dày trong chuông nồi và bố ba càng:</strong> Bố bắt không đều vào chuông tạo ra độ rung truyền lên tay lái.</li>
  <li><strong>Bi nồi bị móp mép (vuông cạnh):</strong> Khi tăng ga, bi lăn không mượt khiến máy gào nhưng xe lên chậm.</li>
  <li><strong>Lò xo ba càng yếu hoặc dây curoa rão:</strong> Làm sai thời điểm bắt côn.</li>
</ul>
<blockquote>Chỉ mất khoảng 30 phút tháo kiểm tra và vệ sinh nồi CVT bằng dung dịch chuyên dụng tại MotoShop, xe sẽ mượt mà và thoát máy hơn hẳn.</blockquote>"
                        },
                        new Blog
                        {
                            Title = "Dấu hiệu má phanh sắp hết và cách chọn bố thắng phù hợp tránh ăn mòn đĩa",
                            Slug = "dau-hieu-ma-phanh-mon-va-cach-chon-bo-thang",
                            CategoryId = bcAnToan,
                            Thumbnail = "/Service Image/thay-bo-thang-heo-dau.jpg",
                            IsPublished = true,
                            Status = 1,
                            CreatedDate = DateTime.Now.AddDays(-10),
                            MetaTitle = "Dấu hiệu má phanh mòn và lưu ý thay bố thắng | MotoShop",
                            MetaDescription = "Đừng đợi đến khi phanh phát ra tiếng kim loại rít chói tai mới thay má phanh vì lúc đó đĩa phanh có thể đã bị xước sâu.",
                            Content = @"<p>Hệ thống phanh quyết định trực tiếp sự an toàn của bạn trong những tình huống phanh gấp. Kiểm tra má phanh mất chưa tới 1 phút nhưng thường bị bỏ quên.</p>
<h3>4 dấu hiệu cảnh báo cần thay má phanh ngay</h3>
<ul>
  <li>Phanh có tiếng kêu “két két” kim loại chói tai khi bóp nhẹ.</li>
  <li>Tay phanh hoặc bàn đạp phanh bị sâu bất thường dù đã tăng chỉnh.</li>
  <li>Soi vào khe heo dầu thấy phần thịt bố mỏng dưới 2 mm.</li>
  <li>Dầu phanh trong mắt thăm xuống dưới vạch LOWER hoặc chuyển màu đen đục.</li>
</ul>
<p>Khi thay má phanh mới tại MotoShop, kỹ thuật viên luôn vệ sinh piston heo dầu, kiểm tra độ đảo đĩa phanh và châm/xả gió dầu phanh DOT4 nếu cần.</p>"
                        },
                        new Blog
                        {
                            Title = "Khi nào cần thay nhông sên dĩa? Mẹo tăng sên đúng chuẩn tại nhà",
                            Slug = "khi-nao-can-thay-nhong-sen-dia-chuan",
                            CategoryId = bcBaoDuong,
                            Thumbnail = "/Service Image/thay-nhong-sen-dia.jpg",
                            IsPublished = true,
                            Status = 1,
                            CreatedDate = DateTime.Now.AddDays(-13),
                            MetaTitle = "Cách nhận biết nhông sên dĩa đến hạn thay | MotoShop",
                            MetaDescription = "Hướng dẫn kiểm tra độ rơ sên, răng dĩa nhọn và cách bôi trơn giúp bộ nhông sên dĩa bền gấp đôi.",
                            Content = @"<p>Với xe số và xe côn tay, bộ nhông sên dĩa (NSD) mòn không chỉ gây tiếng kêu lạch cạch khó chịu mà còn tiềm ẩn nguy cơ tuột hoặc đứt sên khi chạy nhanh.</p>
<h3>Nhận biết NSD đã đến lúc thay cả bộ</h3>
<ul>
  <li>Răng dĩa sau bị nhọn hoắt như mũi kim hoặc nghiêng hẳn về một phía.</li>
  <li>Kéo thử sợi sên ở vị trí 3 giờ trên dĩa sau thấy hở ra hơn nửa mắt răng.</li>
  <li>Sên bị “chùng không đều” — đoạn căng cứng, đoạn lại võng xuống khi quay bánh.</li>
</ul>
<p><strong>Lưu ý nhỏ:</strong> Độ chùng tiêu chuẩn của sên thường nằm trong khoảng 20–30 mm. Không nên tăng sên quá căng vì sẽ làm nhanh hỏng bạc đạn đùm và cốt nhông máy.</p>"
                        },
                        new Blog
                        {
                            Title = "Kinh nghiệm chọn lốp xe máy bám đường tốt khi trời mưa Sài Gòn",
                            Slug = "kinh-nghiem-chon-lop-xe-may-mua-mua",
                            CategoryId = bcAnToan,
                            Thumbnail = "/uploads/categories/lop-xe.jpg",
                            IsPublished = true,
                            Status = 1,
                            CreatedDate = DateTime.Now.AddDays(-16),
                            MetaTitle = "Chọn lốp xe máy chống trượt mùa mưa | MotoShop",
                            MetaDescription = "Đọc rãnh thoát nước, năm sản xuất DOT và áp suất lốp chuẩn để an toàn trên mặt đường trơn trượt.",
                            Content = @"<p>Mùa mưa khiến mặt đường nhựa trơn trượt và ngập nước cục bộ. Một bộ lốp còn gai tốt có rãnh thoát nước sâu giúp giảm đáng kể nguy cơ trượt bánh (hydroplaning).</p>
<h3>3 tiêu chí chọn lốp an toàn</h3>
<ul>
  <li><strong>Kiểm tra mã tuần/năm sản xuất (DOT):</strong> Ưu tiên lốp sản xuất trong vòng 12–18 tháng gần nhất để cao su còn độ đàn hồi tối ưu.</li>
  <li><strong>Thiết kế gai lốp có rãnh phụ rẽ nước:</strong> Các dòng như Michelin City Grip 2 hay Pilot Street 2 nổi bật nhờ hệ thống rãnh xé nước từ tâm ra mép lốp.</li>
  <li><strong>Bơm đúng áp suất khuyến cáo:</strong> Lốp quá non dễ cán đinh và méo vành; lốp quá căng làm giảm diện tích tiếp xúc mặt đường.</li>
</ul>"
                        },
                        new Blog
                        {
                            Title = "5 lưu ý bảo vệ ắc quy xe máy và cách nhận biết xe sắp hết bình",
                            Slug = "luu-y-bao-ve-ac-quy-xe-may-ben-lau",
                            CategoryId = bcPhuTung,
                            Thumbnail = "/uploads/categories/ac-quy.jpg",
                            IsPublished = true,
                            Status = 1,
                            CreatedDate = DateTime.Now.AddDays(-19),
                            MetaTitle = "Cách kiểm tra và kéo dài tuổi thọ ắc quy xe máy | MotoShop",
                            MetaDescription = "Ắc quy yếu làm xe Smartkey khó mở khóa hoặc hệ thống FI báo lỗi. Xem ngay dấu hiệu cần kiểm tra bình.",
                            Content = @"<p>Các dòng xe tay ga đời mới tích hợp Smartkey, Idling Stop và phun xăng điện tử FI phụ thuộc hoàn toàn vào sức khỏe bình ắc quy (không còn cần đạp khởi động).</p>
<h3>Dấu hiệu bình ắc quy đang xuống cấp</h3>
<ul>
  <li>Đèn đồng hồ mờ đi rõ rệt khi bấm nút đề, tiếng đề yếu và ngắt quãng.</li>
  <li>Tính năng Idling Stop (tạm dừng 3 giây) không tự kích hoạt dù xe đủ nhiệt độ.</li>
  <li>Còi kêu nhỏ tiếng, xi nhan nháy chậm hoặc không đều.</li>
</ul>
<p>MotoShop hỗ trợ đo dòng tải CCA miễn phí tại xưởng và <strong>cứu hộ thay bình GS / Yuasa / Motobatt tận nơi</strong> nếu xe bạn bất ngờ hết bình giữa đường.</p>"
                        },
                        new Blog
                        {
                            Title = "MotoShop ưu đãi mùa bảo dưỡng: Giảm đến 20% gói Combo & Miễn phí kiểm tra 20 hạng mục",
                            Slug = "motoshop-uu-dai-bao-duong-combo-giam-20",
                            CategoryId = bcTinTuc,
                            Thumbnail = "/assets/img/blogs/uu-dai-bao-duong-combo.jpg",
                            IsPublished = true,
                            Status = 1,
                            CreatedDate = DateTime.Now,
                            MetaTitle = "Ưu đãi gói Combo bảo dưỡng MotoShop | MotoShop",
                            MetaDescription = "Đặt lịch online nhận ngay ưu đãi Combo bảo dưỡng tiết kiệm tới 20% kèm kiểm tra 20 hạng mục an toàn miễn phí.",
                            Content = @"<p>Nhằm tri ân khách hàng đồng hành cùng MotoShop, xưởng dịch vụ chính thức áp dụng <strong>chương trình ưu đãi Combo bảo dưỡng toàn diện</strong> dành cho khách đặt lịch trực tuyến.</p>
<h3>Chi tiết ưu đãi dành cho bạn</h3>
<ul>
  <li><strong>Miễn phí 100%</strong> gói kiểm tra tổng quát 20 hạng mục an toàn (phanh, lốp, nhớt, điện, nhông sên, phuộc...).</li>
  <li><strong>Tiết kiệm đến 20%</strong> khi chọn các gói Combo như Bảo dưỡng Toàn Diện, An Toàn Phanh + Lốp hoặc Rửa xe + Thay nhớt.</li>
  <li><strong>Ưu tiên giữ slot &amp; kỹ thuật viên riêng</strong> theo đúng khung giờ đã đặt, không phải chờ đợi.</li>
  <li><strong>Tặng kèm mã giảm giá <code>WELCOME10</code></strong> khi mua phụ tùng chính hãng tại cửa hàng.</li>
</ul>
<p>Hãy truy cập mục <a href=""/Service""><strong>Dịch vụ MotoShop</strong></a> ngay hôm nay để chọn gói phù hợp và đặt lịch chỉ trong 30 giây!</p>"
                        }
                    );
                    await context.SaveChangesAsync();
                }

                var promoBlog = await context.Blogs.FirstOrDefaultAsync(b => b.Slug == "motoshop-uu-dai-bao-duong-combo-giam-20");
                if (promoBlog != null && promoBlog.Thumbnail == "/uploads/categories/mu-bao-hiem.jpg")
                {
                    promoBlog.Thumbnail = "/assets/img/blogs/uu-dai-bao-duong-combo.jpg";
                    await context.SaveChangesAsync();
                }

                await RepairMojibakeSeededDataAsync(context);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERR] Seeding Error: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private static bool HasMojibake(string? s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            return s.Contains("á»") || s.Contains("áº") || s.Contains("Ä‘") || s.Contains("Ä\u0090") ||
                   s.Contains("Ă") || s.Contains("Æ°") || s.Contains("â€");
        }

        private static async Task RepairMojibakeSeededDataAsync(MotoShopDbContext context)
        {
            var changed = false;

            var store = await context.StoreSettings.FirstOrDefaultAsync(s => s.StoreName == "MotoShop DACS");
            if (store != null && HasMojibake(store.Address))
            {
                store.Address = "123 Đường Số 1, Quận 1, TP.HCM";
                changed = true;
            }

            var categoryFix = new Dictionary<string, string>
            {
                ["dau-nhot-boi-tron"] = "Dầu nhớt & Bôi trơn",
                ["lop-xe-vanh"] = "Lốp xe & Vành",
                ["he-thong-phanh"] = "Hệ thống phanh",
                ["giam-xoc"] = "Giảm xóc",
                ["ac-quy-dien"] = "Ắc quy & Điện",
                ["mu-bao-ho"] = "Mũ & Bảo hộ",
                ["phu-tung-phu-kien"] = "Phụ tùng & Phụ kiện"
            };
            foreach (var c in await context.Categories.ToListAsync())
            {
                if (c.Slug != null && categoryFix.TryGetValue(c.Slug, out var name))
                {
                    if (HasMojibake(c.CategoryName))
                    {
                        c.CategoryName = name;
                        changed = true;
                    }
                    var expectedImg = $"/assets/img/categories/{c.Slug}.png";
                    if (string.IsNullOrWhiteSpace(c.ImageUrl))
                    {
                        c.ImageUrl = expectedImg;
                        changed = true;
                    }
                }
            }

            var svcCatFix = new Dictionary<string, string>
            {
                ["bao-duong"] = "Bảo dưỡng",
                ["rua-xe"] = "Rửa xe",
                ["cuu-ho"] = "Cứu hộ",
                ["do-xe"] = "Độ xe",
                ["phu-tung"] = "Phụ tùng",
                ["kiem-tra"] = "Kiểm tra"
            };
            foreach (var sc in await context.ServiceCategories.ToListAsync())
            {
                if (sc.Slug != null && svcCatFix.TryGetValue(sc.Slug, out var name) && HasMojibake(sc.CategoryName))
                {
                    sc.CategoryName = name;
                    changed = true;
                }
            }

            var serviceFix = new Dictionary<string, (string Name, string ShortDesc, string Desc)>
            {
                ["thay-nhot-may-loc-dau"] = ("Thay nhớt máy + lọc dầu", "Dầu nhớt chính hãng, thay lọc dầu mới, kiểm tra mức dầu toàn diện.", "Sử dụng dầu nhớt chính hãng Motul, Castrol hoặc theo yêu cầu khách hàng. Thay lọc dầu mới, kiểm tra mức dầu, vệ sinh nắp đổ dầu. Bảo hành 3 tháng hoặc 3.000km."),
                ["bao-duong-dinh-ky-5000km"] = ("Bảo dưỡng định kỳ 5.000km", "Thay nhớt, lọc gió, bugi, kiểm tra phanh, xích nhông toàn diện.", "Gói bảo dưỡng định kỳ 5.000km bao gồm: thay dầu nhớt + lọc dầu, vệ sinh lọc gió, thay bugi, kiểm tra và hiệu chỉnh phanh trước/sau, kiểm tra xích nhông, bơm lốp đúng áp suất, kiểm tra đèn và điện. Phù hợp cho tất cả dòng xe tay ga và côn tay."),
                ["thay-lop-xe-can-bang-banh"] = ("Thay lốp xe + cân bằng bánh", "Thay lốp Michelin, Dunlop, IRC chính hãng. Cân bằng và chỉnh áp suất chuẩn.", "Thay lốp xe chính hãng các thương hiệu: Michelin, Dunlop, IRC, Maxxis. Bao gồm công thay, cân bằng bánh, kiểm tra và bơm áp suất chuẩn theo khuyến cáo nhà sản xuất. Hỗ trợ tất cả kích thước lốp phổ biến tại Việt Nam."),
                ["sua-phanh-thay-ma-phanh"] = ("Sửa phanh + thay má phanh", "Kiểm tra, hiệu chỉnh phanh trước/sau. Thay má phanh Brembo chính hãng nếu cần.", "Kiểm tra toàn bộ hệ thống phanh: má phanh, đĩa phanh, dầu phanh, dây phanh. Hiệu chỉnh độ ăn phanh, thay má phanh Brembo nếu mòn dưới mức an toàn. Giá chưa bao gồm phụ tùng thay thế."),
                ["thay-bugi-ve-sinh-kim-phun"] = ("Thay bugi + vệ sinh kim phun", "Thay bugi NGK chính hãng, vệ sinh kim phun xăng, cân chỉnh hỗn hợp nhiên liệu.", "Thay bugi NGK Standard hoặc Iridium theo yêu cầu. Vệ sinh kim phun xăng bằng máy siêu âm chuyên dụng, cân chỉnh hỗn hợp nhiên liệu, kiểm tra cảm biến. Giúp xe tiết kiệm xăng và tăng hiệu suất động cơ."),
                ["rua-xe-co-ban"] = ("Rửa xe cơ bản", "Rửa sạch toàn bộ xe bằng máy xịt áp lực cao, lau khô, xịt bóng nhựa.", "Rửa xe bằng máy xịt áp lực cao Karcher chuyên dụng. Xà phòng xe máy chuyên dụng, không ăn mòn sơn. Lau khô bằng khăn microfiber, xịt bóng nhựa đen cho các chi tiết nhựa."),
                ["rua-xe-cao-cap-danh-bong"] = ("Rửa xe cao cấp + đánh bóng", "Rửa sạch, đánh bóng toàn thân xe, xử lý vết xước nhẹ, bảo vệ sơn.", "Rửa xe áp lực cao, đánh bóng toàn thân bằng máy polisher chuyên nghiệp. Xử lý vết xước nhẹ, phục hồi độ bóng sơn, phủ nano bảo vệ sơn 3 tháng. Kết quả: xe sáng bóng như mới xuất xưởng."),
                ["ve-sinh-noi-xe-ga"] = ("Vệ sinh nồi xe ga", "Làm sạch bộ nồi CVT giúp xe chạy bốc hơn, tiết kiệm nhiên liệu.", "Tháo và vệ sinh toàn bộ bộ nồi CVT: puly trước/sau, dây curoa, bi nhông. Làm sạch bụi bẩn, kiểm tra độ mòn dây curoa và bi nhông, tư vấn thay thế nếu cần. Xe chạy bốc hơn 15-20% sau khi vệ sinh."),
                ["ve-sinh-binh-xang-thong-nhien-lieu"] = ("Vệ sinh bình xăng + thông nhiên liệu", "Vệ sinh bình xăng, lọc xăng, thông đường dẫn nhiên liệu. Phù hợp xe cũ hay nghẹt xăng.", "Tháo vệ sinh bình xăng bằng dung dịch chuyên dụng, thay lọc xăng mới, thông và kiểm tra toàn bộ đường dẫn nhiên liệu. Phù hợp cho xe bị nghẹt xăng, chạy không đều, hay tắt máy đột ngột."),
                ["phu-nano-bao-ve-xe"] = ("Phủ nano bảo vệ xe", "Phủ lớp nano ceramic bảo vệ sơn xe khỏi bụi bẩn, UV và xước nhẹ trong 3 tháng.", "Làm sạch bề mặt, clay bar loại bỏ tạp chất, phủ lớp nano ceramic chuyên dụng. Bảo vệ sơn xe khỏi tia UV, bụi bẩn, mưa axit, vết xước nhẹ. Xe dễ rửa hơn, bóng đẹp bền 3-6 tháng."),
                ["cuu-ho-xe-chet-may-tai-cho"] = ("Cứu hộ xe chết máy tại chỗ", "Kỹ thuật viên đến tận nơi xử lý xe chết máy trong vòng 30 phút.", "Dịch vụ cứu hộ khẩn cấp 24/7. Kỹ thuật viên có kinh nghiệm sẽ đến tận nơi trong vòng 30 phút (nội thành). Xử lý các sự cố: hết xăng, hỏng điện, chết ắc quy, hỏng khởi động. Phí di chuyển tính theo km nếu ngoài nội thành."),
                ["thay-ac-quy-tai-cho"] = ("Thay ắc quy tại chỗ", "Mang ắc quy mới đến tận nơi, thay và test ngay tại chỗ. Bảo hành 12 tháng.", "Kỹ thuật viên mang ắc quy GS, Yuasa, Motobatt chính hãng đến tận nơi thay. Test máy phát điện, kiểm tra hệ thống điện tổng thể. Bảo hành ắc quy 12 tháng, đổi mới nếu lỗi."),
                ["va-lop-khan-cap-tai-cho"] = ("Vá lốp khẩn cấp tại chỗ", "Vá lốp không ruột (tubeless) tại chỗ bằng dây vá chuyên nghiệp. Nhanh chóng và bền.", "Vá lốp tubeless bằng dây vá Moto chuyên nghiệp hoặc vá nguội tùy mức độ hỏng. Bơm lại áp suất chuẩn, kiểm tra rò rỉ. Không áp dụng cho lốp hỏng quá 3 lỗ hoặc hỏng thành lốp."),
                ["keo-xe-ve-xuong"] = ("Kéo xe về xưởng", "Kéo xe về xưởng khi hỏng nặng không sửa được tại chỗ. Phí tính theo km.", "Dịch vụ kéo xe bằng xe tải chuyên dụng. Phí cơ bản 200.000₫ trong bán kính 5km, +20.000₫/km tiếp theo. Đội ngũ chuyên nghiệp, bảo đảm xe nguyên vẹn trong quá trình vận chuyển. Hỗ trợ 24/7."),
                ["sac-ac-quy-tai-cho"] = ("Sạc ắc quy tại chỗ", "Sạc ắc quy nhanh tại chỗ bằng máy sạc thông minh. Xong trong 30-45 phút.", "Sạc ắc quy bằng máy sạc CTEK hoặc NOCO chuyên nghiệp. Phục hồi ắc quy bị hết hoàn toàn, kiểm tra sức khỏe ắc quy sau khi sạc, tư vấn có nên thay mới không."),
                ["lap-den-led-den-tro-sang"] = ("Lắp đèn LED + đèn trợ sáng", "Lắp đèn LED pha sáng hơn, đèn trợ sáng 30W-50W. Bảo hành 6 tháng.", "Thay thế đèn pha halogen sang LED cao cấp sáng gấp 3 lần. Lắp thêm đèn trợ sáng Yamaha, Osram 30-50W cho xe phượt và xe côn. Đi dây điện gọn gàng, chống nước IP67. Bảo hành 6 tháng."),
                ["lap-giam-xoc-hau-ohlins-yss"] = ("Lắp giảm xóc hậu Ohlins/YSS", "Tháo lắp giảm xóc hậu cao cấp Ohlins, YSS. Cân chỉnh chiều cao và độ cứng.", "Tháo giảm xóc hậu cũ, lắp giảm xóc Ohlins S36E hoặc YSS G-Plus theo yêu cầu. Cân chỉnh chiều cao xe, điều chỉnh độ cứng phù hợp cân nặng người lái. Kiểm tra góc lái sau khi lắp. Giá chưa bao gồm giảm xóc."),
                ["lap-op-noi-that-decal"] = ("Lắp ốp nội thất + decal", "Lắp ốp nhựa ABS cao cấp, dán decal tem xe theo yêu cầu. 100+ mẫu có sẵn.", "Lắp ốp nội thất, ốp bình xăng, ốp đuôi xe bằng nhựa ABS cao cấp không phai màu. Dán decal tem xe theo mẫu có sẵn hoặc thiết kế theo yêu cầu. Bảo hành không bong tróc 3 tháng."),
                ["lap-he-thong-am-thanh-bluetooth"] = ("Lắp hệ thống âm thanh Bluetooth", "Lắp loa Bluetooth không dây, kết nối điện thoại, nghe nhạc khi lái xe.", "Lắp hệ thống loa Bluetooth chống nước IPX5 lên ghi đông hoặc yên xe. Kết nối điện thoại qua Bluetooth, âm lượng lớn rõ ràng ngay cả khi chạy tốc độ cao. Tích hợp nút điều khiển trên tay lái. Bảo hành 6 tháng."),
                ["lap-khoa-chong-trom-thong-minh"] = ("Lắp khóa chống trộm thông minh", "Lắp khóa chống trộm cảm biến rung + cảnh báo điện thoại. Bảo hành 12 tháng.", "Lắp hệ thống chống trộm thông minh: cảm biến rung, còi cảnh báo 120dB, gửi thông báo về điện thoại qua app. Một số model có tích hợp GPS theo dõi vị trí xe realtime. Giá chưa bao gồm thiết bị."),
                ["thay-xich-nhong-dia"] = ("Thay xích nhông đĩa", "Công thay xích nhông đĩa chính hãng Honda/Yamaha. Cân chỉnh xích đúng độ căng.", "Tháo lắp bộ xích nhông đĩa, cân chỉnh độ căng xích theo tiêu chuẩn nhà sản xuất. Bôi mỡ chuyên dụng, kiểm tra độ mòn và tư vấn chu kỳ thay tiếp theo. Giá chưa bao gồm xích nhông."),
                ["thay-guong-den-xi-nhan"] = ("Thay gương + đèn xi nhan", "Thay gương chiếu hậu và đèn xi nhan chính hãng. Nhanh chóng, giá rẻ.", "Thay gương chiếu hậu Honda, Yamaha, Piaggio chính hãng. Thay bóng đèn xi nhan, kiểm tra mạch điện. Giá là công lắp, chưa bao gồm phụ tùng. Hỗ trợ tư vấn chọn gương phù hợp xe."),
                ["thay-day-curoa-xe-ga"] = ("Thay dây curoa xe ga", "Thay dây curoa chính hãng, kiểm tra bi nhông, điều chỉnh côn tự động.", "Tháo hộp số CVT, thay dây curoa mới chính hãng theo đúng model xe. Kiểm tra và thay bi nhông nếu mòn, vệ sinh và bôi mỡ hộp số, cân chỉnh côn tự động. Giá chưa bao gồm dây curoa."),
                ["thay-loc-gio-ve-sinh-bo-che-hoa-khi"] = ("Thay lọc gió + vệ sinh bộ chế hòa khí", "Thay lọc gió mới, vệ sinh bộ chế hòa khí giúp xe tiết kiệm xăng hơn 10%.", "Thay lọc gió theo đúng OEM xe, vệ sinh buồng phao và kim ga bộ chế hòa khí bằng dung dịch chuyên dụng. Cân chỉnh tỉ lệ hỗn hợp nhiên liệu-không khí tối ưu. Giá chưa bao gồm lọc gió."),
                ["thay-nhot-hop-so-nhot-phuoc"] = ("Thay nhớt hộp số + nhớt phuộc", "Thay nhớt hộp số xe côn tay và nhớt phuộc trước. Thường bị bỏ qua khi bảo dưỡng.", "Thay nhớt hộp số xe côn tay (thường bỏ quên khi thay nhớt định kỳ), thay nhớt phuộc trước giúp phuộc êm hơn. Kiểm tra độ rò rỉ, tư vấn chu kỳ thay tiếp theo. Giá chưa bao gồm nhớt."),
                ["kiem-tra-tong-quat-mien-phi"] = ("Kiểm tra tổng quát miễn phí", "Kiểm tra 20 hạng mục an toàn miễn phí. Nhận báo cáo tình trạng xe chi tiết.", "Kiểm tra 20 hạng mục: phanh, lốp, đèn, điện, nhớt, xích, phuộc, bugi, lọc gió, ắc quy... Nhận báo cáo chi tiết tình trạng xe, tư vấn ưu tiên sửa chữa. Hoàn toàn miễn phí, không ép mua thêm dịch vụ."),
                ["kiem-tra-he-thong-dien"] = ("Kiểm tra hệ thống điện", "Kiểm tra ắc quy, máy phát điện, hệ thống đánh lửa, relay và cầu chì toàn bộ.", "Dùng thiết bị chuyên dụng kiểm tra: sức khỏe ắc quy (CCA), điện áp máy phát, bộ nạp điện, hệ thống đánh lửa, relay, cầu chì. Tìm nguyên nhân xe hay hết điện, khởi động yếu, đèn chớp tắt bất thường."),
                ["doc-loi-dong-co-obd-fi"] = ("Đọc lỗi động cơ (OBD/FI)", "Đọc và xóa lỗi hệ thống FI (phun xăng điện tử) bằng thiết bị chuyên dụng.", "Kết nối thiết bị chẩn đoán chuyên dụng đọc mã lỗi động cơ FI/EFI. Xác định chính xác cảm biến hoặc linh kiện lỗi, xóa lỗi sau khi sửa chữa. Hỗ trợ Honda (HDS), Yamaha (YDT), Suzuki, Kawasaki."),
                ["kiem-tra-can-chinh-carburetor"] = ("Kiểm tra và cân chỉnh carburetor", "Kiểm tra, vệ sinh và cân chỉnh bộ chế hòa khí cho xe dùng xăng cơ học (không FI).", "Tháo vệ sinh toàn bộ bộ chế hòa khí, cân chỉnh vít gió, kim ga, phao xăng đúng mực. Phù hợp xe cũ dùng carburetor: Wave cũ, Dream, xe côn đời cũ. Xe chạy đều hơn, tiết kiệm xăng hơn."),
                ["kiem-tra-truoc-chuyen-di-dai"] = ("Kiểm tra trước chuyến đi dài", "Kiểm tra toàn diện xe trước chuyến phượt dài. Đảm bảo an toàn tuyệt đối cho hành trình.", "Gói kiểm tra chuyên biệt cho chuyến đi dài: lốp xe (áp suất, độ mòn, vết nứt), phanh (má phanh, dầu phanh), xích nhông (độ căng, độ mòn), đèn chiếu sáng, ắc quy và điện, nhớt máy, lọc gió. Cấp báo cáo kiểm tra kèm khuyến nghị. Phù hợp xe côn tay và xe phượt.")
            };
            foreach (var sv in await context.Services.ToListAsync())
            {
                if (sv.Slug != null && serviceFix.TryGetValue(sv.Slug, out var fix) &&
                    (HasMojibake(sv.ServiceName) || HasMojibake(sv.ShortDescription) || HasMojibake(sv.Description)))
                {
                    sv.ServiceName = fix.Name;
                    sv.ShortDescription = fix.ShortDesc;
                    sv.Description = fix.Desc;
                    changed = true;
                }
            }

            var comboFix = new (decimal TotalPrice, string Name, string Desc)[]
            {
                (65000m, "Gói Bảo dưỡng Cơ bản", "Gói tiết kiệm cho bảo dưỡng hàng tháng. Thay nhớt + thay bugi trong một lần ghé."),
                (375000m, "Gói Bảo dưỡng Toàn Diện", "Gói bảo dưỡng định kỳ đầy đủ nhất. Phù hợp xe đã chạy 5.000–10.000km."),
                (110000m, "Gói Rửa xe + Bảo dưỡng", "Kết hợp thay nhớt và rửa xe cao cấp. Xe vừa bảo dưỡng vừa sạch bóng."),
                (130000m, "Gói An Toàn Phanh + Lốp", "Kiểm tra và sửa phanh, thay lốp cùng lúc. An toàn toàn diện cho cả xe."),
                (290000m, "Gói Phượt An Toàn", "Chuẩn bị hoàn hảo trước chuyến phượt dài. Đảm bảo xe luôn trong trạng thái tốt nhất."),
                (430000m, "Gói Độ xe Cơ bản", "Gói độ xe phổ biến nhất: LED sáng hơn, giảm xóc tốt hơn, ngoại thất đẹp hơn.")
            };
            foreach (var cb in await context.ServiceCombos.ToListAsync())
            {
                if (HasMojibake(cb.ComboName) || HasMojibake(cb.Description))
                {
                    var match = comboFix.FirstOrDefault(x => x.TotalPrice == cb.TotalPrice);
                    if (!string.IsNullOrEmpty(match.Name))
                    {
                        cb.ComboName = match.Name;
                        cb.Description = match.Desc;
                        changed = true;
                    }
                }
            }

            if (changed)
            {
                await context.SaveChangesAsync();
            }
        }
    }
}
