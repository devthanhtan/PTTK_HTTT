using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using QuanLiKhoaHocTrucTuyen.Models;
using QuanLiKhoaHocTrucTuyen.Services.Interfaces;

namespace QuanLiKhoaHocTrucTuyen.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class ResendEmailConfirmationModel : PageModel
{
    private readonly UserManager<NguoiDungModel> _userManager;
    private readonly IEmailSender _emailSender;
    private readonly IMaOtpEmailService _otpService;
    private readonly ILogger<ResendEmailConfirmationModel> _logger;

    public ResendEmailConfirmationModel(
        UserManager<NguoiDungModel> userManager,
        IEmailSender emailSender,
        IMaOtpEmailService otpService,
        ILogger<ResendEmailConfirmationModel> logger)
    {
        _userManager = userManager;
        _emailSender = emailSender;
        _otpService = otpService;
        _logger = logger;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Vui lòng nhập email.")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        public string Email { get; set; } = string.Empty;
    }

    public void OnGet(string? email = null)
    {
        if (!string.IsNullOrWhiteSpace(email))
            Input.Email = email.Trim();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var normalizedEmail = Input.Email.Trim();
        var user = await _userManager.FindByEmailAsync(normalizedEmail);
        if (user == null)
        {
            ModelState.AddModelError("Input.Email", "Không tìm thấy tài khoản với email này.");
            return Page();
        }

        if (user.EmailConfirmed)
        {
            TempData["SuccessMessage"] = "Tài khoản này đã được kích hoạt. Bạn có thể đăng nhập ngay.";
            return RedirectToPage("./Login");
        }

        var otp = _otpService.GenerateOtp(normalizedEmail, enforceCooldown: true);
        if (!otp.Success)
        {
            TempData["ErrorMessage"] = otp.ErrorMessage;
            return RedirectToPage("RegisterConfirmation", new { email = normalizedEmail });
        }

        var userId = await _userManager.GetUserIdAsync(user);
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var callbackUrl = Url.Page("/Account/ConfirmEmail", null, new { area = "Identity", userId, code = encodedToken }, Request.Scheme);

        var htmlBody = _otpService.BuildActivationEmailHtml(user.FullName, otp.Code, callbackUrl, otp.ExpiresInMinutes);
        try
        {
            await _emailSender.SendEmailAsync(
                normalizedEmail,
                $"[HUIT Learning] Mã xác thực tài khoản của bạn: {otp.Code}",
                htmlBody);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Không thể gửi lại email OTP tới {Email}.", normalizedEmail);
            TempData["ErrorMessage"] = "Gửi email OTP thất bại. Vui lòng kiểm tra cấu hình Gmail SMTP.";
        }

        return RedirectToPage("RegisterConfirmation", new { email = normalizedEmail });
    }
}
