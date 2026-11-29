using System.Text.RegularExpressions;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using QuanLiKhoaHocTrucTuyen.Options;
using QuanLiKhoaHocTrucTuyen.Services.Interfaces;

namespace QuanLiKhoaHocTrucTuyen.Services;

public class GuiEmailMailKitService : IGuiEmailService
{
    private readonly CauHinhSmtpOptions _smtp;
    private readonly TinhNangHeThongOptions _features;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<GuiEmailMailKitService> _logger;

    public GuiEmailMailKitService(
        IOptions<CauHinhSmtpOptions> smtp,
        IOptions<TinhNangHeThongOptions> features,
        IWebHostEnvironment env,
        ILogger<GuiEmailMailKitService> logger)
    {
        _smtp = smtp.Value;
        _features = features.Value;
        _env = env;
        _logger = logger;
    }

    public bool IsRealSmtpConfigured =>
        !string.IsNullOrWhiteSpace(_smtp.Host)
        && !string.IsNullOrWhiteSpace(_smtp.UserName)
        && !string.IsNullOrWhiteSpace(_smtp.Password);

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var senderName = string.IsNullOrWhiteSpace(_smtp.FromName) ? "HUIT Learning" : _smtp.FromName;

        // If real SMTP credentials (e.g., Gmail App Password) are configured, always send real email.
        // Otherwise fall back cleanly to local MockEmails for offline/dev testing.
        if (!IsRealSmtpConfigured)
        {
            var mockDir = Path.Combine(_env.ContentRootPath, "App_Data", "MockEmails");
            Directory.CreateDirectory(mockDir);
            var safeEmail = Regex.Replace(email, @"[^a-zA-Z0-9._-]", "_");
            var filePath = Path.Combine(mockDir, $"{DateTime.UtcNow:yyyyMMddHHmmssfff}_{safeEmail}.html");
            var content = $"<!-- From: {senderName} | To: {email} | Subject: {subject} -->\n{htmlMessage}";
            await File.WriteAllTextAsync(filePath, content);
            _logger.LogInformation("[MockEmail - HUIT Learning] Đã lưu email tới {Email} với tiêu đề '{Subject}' tại {FilePath}", email, subject, filePath);
            return;
        }

        var fromEmail = string.IsNullOrWhiteSpace(_smtp.FromEmail) || _smtp.FromEmail.EndsWith(".local", StringComparison.OrdinalIgnoreCase)
            ? _smtp.UserName
            : _smtp.FromEmail;

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(senderName, fromEmail));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = subject;
        message.Body = new BodyBuilder { HtmlBody = htmlMessage }.ToMessageBody();

        using var client = new SmtpClient();
        var secureSocket = _smtp.Port == 465
            ? SecureSocketOptions.SslOnConnect
            : (_smtp.EnableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto);

        await client.ConnectAsync(_smtp.Host, _smtp.Port, secureSocket);
        await client.AuthenticateAsync(_smtp.UserName, _smtp.Password);
        await client.SendAsync(new SmtpSendRequest(message));
        await client.DisconnectAsync(true);
        _logger.LogInformation("Đã gửi email SMTP thật tới {Email} với tiêu đề '{Subject}'", email, subject);
    }

    public async Task<string?> GetLatestMockConfirmationUrlAsync(string email)
    {
        var html = await ReadLatestMockEmailAsync(email);
        if (html == null) return null;

        var match = Regex.Match(html, @"href=[""']([^""']*ConfirmEmail[^""']*)[""']", RegexOptions.IgnoreCase);
        return match.Success ? System.Net.WebUtility.HtmlDecode(match.Groups[1].Value) : null;
    }

    public async Task<string?> GetLatestMockOtpAsync(string email)
    {
        var html = await ReadLatestMockEmailAsync(email);
        if (html == null) return null;

        var match = Regex.Match(html, @"data-otp-code=[""'](\d{6})[""']", RegexOptions.IgnoreCase);
        return match.Success ? match.Groups[1].Value : null;
    }

    private async Task<string?> ReadLatestMockEmailAsync(string email)
    {
        var mockDir = Path.Combine(_env.ContentRootPath, "App_Data", "MockEmails");
        if (!Directory.Exists(mockDir)) return null;

        var safeEmail = Regex.Replace(email, @"[^a-zA-Z0-9._-]", "_");
        var latestFile = Directory.GetFiles(mockDir, $"*_{safeEmail}.html")
            .OrderByDescending(f => f)
            .FirstOrDefault();
        if (latestFile == null) return null;

        return await File.ReadAllTextAsync(latestFile);
    }
}
