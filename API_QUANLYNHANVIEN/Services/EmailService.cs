using System.Net;
using System.Net.Mail;
using API_QUANLYNHANVIEN.Data;
using API_QUANLYNHANVIEN.Models.Entities;
using Microsoft.Extensions.Configuration;

namespace API_QUANLYNHANVIEN.Services
{
    public class EmailService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public EmailService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        /// <summary>
        /// Gửi email thật qua SMTP và lưu lịch sử vào bảng Emails.
        /// </summary>
        public async Task<EmailEntity> GuiEmailAsync(
            int? maNhanVien,
            string emailNhan,
            string tieuDe,
            string noiDung,
            bool isHtml = false)
        {
            // Lấy cấu hình EmailSettings trong appsettings.json
            var emailSection = _configuration.GetSection("EmailSettings");
            var smtpServer = emailSection["SmtpServer"];
            var port = int.Parse(emailSection["Port"] ?? "587");
            var enableSsl = bool.Parse(emailSection["EnableSsl"] ?? "true");
            var userName = emailSection["UserName"];
            var password = emailSection["Password"];
            var from = emailSection["From"];

            if (string.IsNullOrWhiteSpace(smtpServer) ||
                string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(from))
            {
                throw new InvalidOperationException("Thiếu cấu hình EmailSettings trong appsettings.json");
            }

            // Tạo mail message
            var mailMessage = new MailMessage
            {
                From = new MailAddress(from),
                Subject = tieuDe,
                Body = noiDung,
                IsBodyHtml = isHtml
            };
            mailMessage.To.Add(emailNhan);

            // Gửi mail qua SMTP
            using (var smtpClient = new SmtpClient(smtpServer, port))
            {
                smtpClient.EnableSsl = enableSsl;
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new NetworkCredential(userName, password);
                smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtpClient.Timeout = 10000; // 10 giây

                await smtpClient.SendMailAsync(mailMessage);
            }

            // Lưu lịch sử vào DB
            var email = new EmailEntity
            {
                MaNhanVien = maNhanVien,
                EmailNhan = emailNhan,
                TieuDe = tieuDe,
                NoiDung = noiDung,
                ThoiDiemGui = DateTime.Now
            };

            _context.Emails.Add(email);
            await _context.SaveChangesAsync();

            return email;
        }
    }
}
