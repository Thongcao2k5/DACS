using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MotoShop.Data.Constants;
using MotoShop.Data.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace MotoShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly MotoShopDbContext _context;

        public HomeController(MotoShopDbContext context)
        {
            _context = context;
        }

        private static readonly string[] CompletedBookingStatuses =
        {
            BookingStatusConst.Completed,
            BookingStatusConst.DaHoanThanh
        };

        private static readonly string[] CompletedOrderStatuses =
        {
            "Completed",
            "DaHoanThanh",
            "Delivered"
        };

        private IQueryable<ServiceRevenueRow> CompletedServiceRevenue()
        {
            return
                from b in _context.ServiceBookings.AsNoTracking()
                join s0 in _context.Services.AsNoTracking() on b.ServiceId equals s0.ServiceId into serviceJoin
                from s in serviceJoin.DefaultIfEmpty()
                join c0 in _context.ServiceCombos.AsNoTracking() on b.ComboId equals c0.ComboId into comboJoin
                from c in comboJoin.DefaultIfEmpty()
                where CompletedBookingStatuses.Contains(b.Status!)
                      && b.CompletedAt.HasValue
                select new ServiceRevenueRow
                {
                    CompletedAt = b.CompletedAt!.Value,
                    Amount = b.RevenueAmount > 0
                        ? b.RevenueAmount
                        : s != null
                        ? s.Price
                        : c != null
                            ? (c.DiscountPrice > 0 ? c.DiscountPrice : c.TotalPrice)
                            : 0m
                };
        }

        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;
            var today = now.Date;
            var tomorrow = today.AddDays(1);
            var yesterday = today.AddDays(-1);
            var firstDayOfMonth = new DateTime(now.Year, now.Month, 1);
            var firstDayOfLastMonth = firstDayOfMonth.AddMonths(-1);
            var sevenDaysAgo = today.AddDays(-6);

            // 1. Doanh thu hôm nay & hôm qua
            var orderRevenueToday = await _context.Orders.AsNoTracking()
                .Where(o => o.OrderDate >= today && o.OrderDate < tomorrow && CompletedOrderStatuses.Contains(o.Status))
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
            var svcRevenueToday = await CompletedServiceRevenue()
                .Where(s => s.CompletedAt >= today && s.CompletedAt < tomorrow)
                .SumAsync(s => (decimal?)s.Amount) ?? 0m;
            var revenueToday = orderRevenueToday + svcRevenueToday;

            var orderRevenueYesterday = await _context.Orders.AsNoTracking()
                .Where(o => o.OrderDate >= yesterday && o.OrderDate < today && CompletedOrderStatuses.Contains(o.Status))
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
            var svcRevenueYesterday = await CompletedServiceRevenue()
                .Where(s => s.CompletedAt >= yesterday && s.CompletedAt < today)
                .SumAsync(s => (decimal?)s.Amount) ?? 0m;
            var revenueYesterday = orderRevenueYesterday + svcRevenueYesterday;

            ViewBag.RevenueToday = revenueToday;
            ViewBag.RevenueVsYesterday = revenueYesterday > 0
                ? Math.Round((double)((revenueToday - revenueYesterday) / revenueYesterday * 100m), 1)
                : (revenueToday > 0 ? 100.0 : 0.0);

            // 2. Doanh thu tháng & tăng trưởng
            var orderThisMonth = await _context.Orders.AsNoTracking()
                .Where(o => o.OrderDate >= firstDayOfMonth && CompletedOrderStatuses.Contains(o.Status))
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
            var svcThisMonth = await CompletedServiceRevenue()
                .Where(s => s.CompletedAt >= firstDayOfMonth)
                .SumAsync(s => (decimal?)s.Amount) ?? 0m;
            var revenueThisMonth = orderThisMonth + svcThisMonth;

            var orderLastMonth = await _context.Orders.AsNoTracking()
                .Where(o => o.OrderDate >= firstDayOfLastMonth && o.OrderDate < firstDayOfMonth && CompletedOrderStatuses.Contains(o.Status))
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
            var svcLastMonth = await CompletedServiceRevenue()
                .Where(s => s.CompletedAt >= firstDayOfLastMonth && s.CompletedAt < firstDayOfMonth)
                .SumAsync(s => (decimal?)s.Amount) ?? 0m;
            var revenueLastMonth = orderLastMonth + svcLastMonth;

            ViewBag.OrderRevenueThisMonth = orderThisMonth;
            ViewBag.ServiceRevenueThisMonth = svcThisMonth;
            ViewBag.RevenueThisMonth = revenueThisMonth;
            ViewBag.RevenueGrowth = revenueLastMonth > 0
                ? Math.Round((double)((revenueThisMonth - revenueLastMonth) / revenueLastMonth * 100m), 1)
                : (revenueThisMonth > 0 ? 100.0 : 0.0);

            // 3. Biểu đồ doanh thu 7 ngày gần nhất (Đơn hàng vs Dịch vụ)
            var recentOrderRows = await _context.Orders.AsNoTracking()
                .Where(o => o.OrderDate >= sevenDaysAgo && o.OrderDate < tomorrow && CompletedOrderStatuses.Contains(o.Status))
                .Select(o => new { Day = o.OrderDate.Date, o.TotalAmount })
                .ToListAsync();
            var recentSvcRows = await CompletedServiceRevenue()
                .Where(s => s.CompletedAt >= sevenDaysAgo && s.CompletedAt < tomorrow)
                .Select(s => new { Day = s.CompletedAt.Date, s.Amount })
                .ToListAsync();

            var chartLabels = new List<string>(7);
            var orderSeries = new List<decimal>(7);
            var serviceSeries = new List<decimal>(7);
            for (int d = 0; d < 7; d++)
            {
                var date = sevenDaysAgo.AddDays(d);
                chartLabels.Add(date.ToString("dd/MM"));
                orderSeries.Add(recentOrderRows.Where(x => x.Day == date).Sum(x => x.TotalAmount));
                serviceSeries.Add(recentSvcRows.Where(x => x.Day == date).Sum(x => x.Amount));
            }
            ViewBag.ChartLabelsJson = JsonSerializer.Serialize(chartLabels);
            ViewBag.OrderChartJson  = JsonSerializer.Serialize(orderSeries);
            ViewBag.ServiceChartJson = JsonSerializer.Serialize(serviceSeries);

            // 4. Đơn hàng hôm nay & tháng này
            var ordersTodayQuery = _context.Orders.AsNoTracking().Where(o => o.OrderDate >= today && o.OrderDate < tomorrow);
            ViewBag.TotalOrdersToday     = await ordersTodayQuery.CountAsync();
            ViewBag.CompletedOrdersToday = await ordersTodayQuery.CountAsync(o => CompletedOrderStatuses.Contains(o.Status));
            ViewBag.PendingOrdersToday   = await ordersTodayQuery.CountAsync(o => o.Status == "Pending" || o.Status == "Processing" || o.Status == "DangXuLy");

            var monthlyOrdersQuery = _context.Orders.AsNoTracking().Where(o => o.OrderDate >= firstDayOfMonth);
            ViewBag.TotalOrdersMonth     = await monthlyOrdersQuery.CountAsync();
            ViewBag.CompletedOrdersMonth = await monthlyOrdersQuery.CountAsync(o => CompletedOrderStatuses.Contains(o.Status));
            ViewBag.ShippingOrdersMonth  = await monthlyOrdersQuery.CountAsync(o => o.Status == "Shipping" || o.Status == "DangGiao");
            ViewBag.PendingOrdersMonth   = await monthlyOrdersQuery.CountAsync(o => o.Status == "Pending" || o.Status == "Processing" || o.Status == "DangXuLy" || o.Status == "Confirmed");
            ViewBag.CancelledOrdersMonth = await monthlyOrdersQuery.CountAsync(o => o.Status == "Cancelled" || o.Status == "DaHuy");

            // 5. Khách hàng, Sản phẩm, Tồn kho thấp, Lịch hẹn, Chat
            ViewBag.TotalCustomers    = await _context.Customers.AsNoTracking().CountAsync();
            ViewBag.NewCustomersMonth = await _context.Customers.AsNoTracking().CountAsync(c => c.CreatedDate >= firstDayOfMonth);
            ViewBag.NewCustomersToday = await _context.Customers.AsNoTracking().CountAsync(c => c.CreatedDate >= today && c.CreatedDate < tomorrow);
            ViewBag.ActiveProducts    = await _context.Products.AsNoTracking().CountAsync(p => p.IsActive);

            ViewBag.PendingBookingsCount = await _context.ServiceBookings.AsNoTracking()
                .CountAsync(b => b.Status == BookingStatusConst.Pending || b.Status == BookingStatusConst.Confirmed);
            ViewBag.TotalBookingsMonth = await _context.ServiceBookings.AsNoTracking()
                .CountAsync(b => b.BookingDate >= firstDayOfMonth);
            ViewBag.UnreadChatsCount = await _context.ChatConversations.AsNoTracking()
                .SumAsync(c => (int?)c.UnreadByAdminCount) ?? 0;

            ViewBag.LowStockCount = await _context.ProductVariants.AsNoTracking()
                .CountAsync(v => v.Product != null && v.Product.IsActive && v.StockQuantity <= v.MinStockLevel);
            ViewBag.LowStockVariants = await _context.ProductVariants.AsNoTracking()
                .Include(v => v.Product)
                .Where(v => v.Product != null && v.Product.IsActive && v.StockQuantity <= v.MinStockLevel)
                .OrderBy(v => v.StockQuantity)
                .Take(5)
                .ToListAsync();

            ViewBag.TopProducts = await _context.Products.AsNoTracking()
                .Include(p => p.Brand)
                .Include(p => p.Images)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.SoldCount)
                .Take(4)
                .ToListAsync();

            ViewBag.RecentBookings = await _context.ServiceBookings.AsNoTracking()
                .Include(b => b.Service)
                .OrderByDescending(b => b.BookingDate)
                .Take(5)
                .ToListAsync();

            var recentOrders = await _context.Orders.AsNoTracking()
                .Include(o => o.Customer)
                .OrderByDescending(o => o.OrderDate)
                .Take(6)
                .ToListAsync();

            return View(recentOrders);
        }

        private sealed class ServiceRevenueRow
        {
            public DateTime CompletedAt { get; set; }
            public decimal Amount { get; set; }
        }
    }
}
