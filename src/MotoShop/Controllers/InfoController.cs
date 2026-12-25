using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MotoShop.Data.Data;
using MotoShop.Data.Models;
using System;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MotoShop.Controllers
{
    public class InfoController : Controller
    {
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _config;
        private readonly MotoShopDbContext _context;

        public InfoController(IEmailSender emailSender, IConfiguration config, MotoShopDbContext context)
        {
            _emailSender = emailSender;
            _config = config;
            _context = context;
        }

        public IActionResult AboutUs()
        {
            return View();
        }

        public async Task<IActionResult> Contact()
        {
            var settings = await _context.StoreSettings.AsNoTracking().FirstOrDefaultAsync();
            ViewBag.StoreName    = settings?.StoreName ?? "MotoShop";
            ViewBag.StorePhone   = settings?.Phone ?? "0123.456.789";
            ViewBag.StoreEmail   = settings?.Email ?? "support@motoshop.vn";
            ViewBag.StoreAddress = settings?.Address ?? "123 Đường Số 1, Quận 1, TP.HCM";
            ViewBag.StoreFb      = settings?.Facebook ?? "https://facebook.com";
            ViewBag.StoreZalo    = settings?.Zalo ?? "https://zalo.me/0123456789";

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                var customer = await _context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.UserId == userId);
                if (customer != null)
                {
                    ViewBag.PrefillName  = customer.FullName;
                    ViewBag.PrefillEmail = customer.Email;
                    ViewBag.PrefillPhone = customer.Phone;
                }
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(string fullName, string email, string phone, string subject, string message)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
            {
                return Json(new { success = false, message = "Vui lòng điền đầy đủ Họ tên, Email và Nội dung tin nhắn." });
            }

            try
            {
                var topic = string.IsNullOrWhiteSpace(subject) ? "Liên hệ chung" : subject.Trim();

                // Lưu vào bảng Consultations để Admin theo dõi ngay cả khi SMTP chưa cấu hình
                _context.Consultations.Add(new Consultation
                {
                    CustomerName = fullName.Trim(),
                    Phone = string.IsNullOrWhiteSpace(phone) ? email.Trim() : phone.Trim(),
                    Message = $"[{topic}] (Email: {email.Trim()}) {message.Trim()}",
                    CreatedAt = DateTime.Now
                });
                await _context.SaveChangesAsync();

                // Cố gắng gửi email thông báo (không làm hỏng luồng nếu SMTP chưa cấu hình)
                try
                {
                    string adminEmail = _config["Email:AdminReceiver"]
                        ?? _config["EmailSettings:SenderEmail"]
                        ?? _config["Email:SenderEmail"]
                        ?? "admin@motoshop.vn";

                    if (!string.IsNullOrWhiteSpace(adminEmail) && !adminEmail.Contains("YOUR_GMAIL", StringComparison.OrdinalIgnoreCase))
                    {
                        string safeFullName = WebUtility.HtmlEncode(fullName);
                        string safeEmail    = WebUtility.HtmlEncode(email);
                        string safePhone    = WebUtility.HtmlEncode(phone ?? "");
                        string safeSubject  = WebUtility.HtmlEncode(topic);
                        string safeMessage  = WebUtility.HtmlEncode(message).Replace("\n", "<br/>");

                        string emailBody = $@"
                            <h3>Tin nhắn liên hệ mới từ MotoShop</h3>
                            <p><b>Họ tên:</b> {safeFullName}</p>
                            <p><b>Email:</b> {safeEmail}</p>
                            <p><b>Số điện thoại:</b> {safePhone}</p>
                            <p><b>Chủ đề:</b> {safeSubject}</p>
                            <p><b>Nội dung:</b><br/>{safeMessage}</p>
                        ";

                        await _emailSender.SendEmailAsync(adminEmail, $"[CONTACT] {topic}", emailBody);
                    }
                }
                catch
                {
                    // Đã lưu DB thành công; bỏ qua lỗi SMTP ở môi trường chưa cấu hình email
                }

                return Json(new { success = true, message = "Cảm ơn bạn! Yêu cầu liên hệ đã được ghi nhận, MotoShop sẽ phản hồi trong vòng 15–30 phút." });
            }
            catch
            {
                return Json(new { success = false, message = "Có lỗi xảy ra khi gửi tin nhắn. Vui lòng thử lại sau." });
            }
        }

        public IActionResult Branches()
        {
            return View();
        }

        public IActionResult PrivacyPolicy()
        {
            return View();
        }

        public IActionResult ReturnPolicy()
        {
            return View();
        }

        public IActionResult ShippingPolicy()
        {
            return View();
        }

        public IActionResult TermsOfService()
        {
            return View();
        }

        public IActionResult WarrantyPolicy()
        {
            return View();
        }

        public IActionResult Page404()
        {
            return View();
        }
    }
}
