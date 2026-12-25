using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MotoShop.Data.Data;
using System;
using System.Threading.Tasks;

namespace MotoShop.Controllers
{
    public class ConsultationController : Controller
    {
        private readonly MotoShopDbContext _context;

        public ConsultationController(MotoShopDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit([FromBody] ConsultationRequest request)
        {
            if (string.IsNullOrEmpty(request.Phone)) 
                return Json(new { success = false, message = "Vui lòng nhập số điện thoại" });

            _context.Consultations.Add(new MotoShop.Data.Models.Consultation
            {
                CustomerName = request.Name ?? "Khách hàng",
                Phone = request.Phone ?? "",
                Message = request.Message ?? "",
                ProductId = request.ProductId,
                CreatedAt = DateTime.Now
            });
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Cảm ơn bạn! Chúng tôi sẽ liên hệ tư vấn sớm nhất." });
        }

        public class ConsultationRequest
        {
            public string? Name { get; set; }
            public string? Phone { get; set; }
            public string? Message { get; set; }
            public int? ProductId { get; set; }
        }
    }
}
