using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using QuanLiKhoaHocTrucTuyen.Data;
using QuanLiKhoaHocTrucTuyen.Models;
using QuanLiKhoaHocTrucTuyen.Services.Interfaces;

namespace QuanLiKhoaHocTrucTuyen.Areas.Identity.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly UserManager<NguoiDungModel> _userManager;
    private readonly IEmailSender _emailSender;
    private readonly IMaOtpEmailService _otpService;
    private readonly ILogger<RegisterModel> _logger;

    public RegisterModel(
        UserManager<NguoiDungModel> userManager,
        IEmailSender emailSender,
        IMaOtpEmailService otpService,
        ILogger<RegisterModel> logger)
    {
        _userManager = userManager;
        _emailSender = emailSender;
        _otpService = otpService;
        _logger = logger;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
        [StringLength(120, ErrorMessage = "Họ và tên tối đa 120 ký tự.")]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email.")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
        [StringLength(100, ErrorMessage = "{0} phải có ít nhất {2} ký tự.", MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu.")]
        [DataType(DataType.Password)]
        [Display(Name = "Xác nhận mật khẩu")]
        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var normalizedEmail = Input.Email.Trim();
        var existing = await _userManager.FindByEmailAsync(normalizedEmail);
        if (existing != null)
        {
            ModelState.AddModelError("Input.Email", "Email này đã được đăng ký trước đó.");
            return Page();
        }

        var user = new NguoiDungModel
        {
            FullName = Input.FullName.Trim(),
            Email = normalizedEmail,
            UserName = normalizedEmail,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, Input.Password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, VaiTroHeThong.Student);
            _logger.LogInformation("Người dùng mới đã đăng ký: {Email}", user.Email);

            var userId = await _userManager.GetUserIdAsync(user);
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var callbackUrl = Url.Page(
                "/Account/ConfirmEmail",
                pageHandler: null,
                values: new { area = "Identity", userId, code = encodedToken, returnUrl },
                protocol: Request.Scheme);

            var otp = _otpService.GenerateOtp(normalizedEmail, enforceCooldown: false);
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
                _logger.LogError(ex, "Không thể gửi email OTP tới {Email}. Vui lòng kiểm tra cấu hình SMTP.", normalizedEmail);
                TempData["ErrorMessage"] = "Tài khoản đã được tạo nhưng gửi email OTP thất bại. Vui lòng kiểm tra cấu hình Gmail SMTP và thử gửi lại mã.";
            }

            return RedirectToPage("RegisterConfirmation", new { email = normalizedEmail, returnUrl });
        }

        foreach (var error in result.Errors)
        {
            var msg = error.Code switch
            {
                "DuplicateEmail" or "DuplicateUserName" => "Email này đã được sử dụng.",
                "PasswordTooShort" => "Mật khẩu phải có ít nhất 8 ký tự.",
                "PasswordRequiresDigit" => "Mật khẩu phải chứa ít nhất một chữ số (0-9).",
                "PasswordRequiresLower" => "Mật khẩu phải chứa ít nhất một chữ cái thường (a-z).",
                _ => error.Description
            };
            ModelState.AddModelError(string.Empty, msg);
        }

        return Page();
    }
}
