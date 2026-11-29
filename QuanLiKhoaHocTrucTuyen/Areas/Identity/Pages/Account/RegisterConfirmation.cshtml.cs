using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using QuanLiKhoaHocTrucTuyen.Models;
using QuanLiKhoaHocTrucTuyen.Services.Interfaces;

namespace QuanLiKhoaHocTrucTuyen.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterConfirmationModel : PageModel
{
    private readonly UserManager<NguoiDungModel> _userManager;
    private readonly SignInManager<NguoiDungModel> _signInManager;
    private readonly IGuiEmailService _emailService;
    private readonly IMaOtpEmailService _otpService;
    private readonly ILogger<RegisterConfirmationModel> _logger;

    public RegisterConfirmationModel(
        UserManager<NguoiDungModel> userManager,
        SignInManager<NguoiDungModel> signInManager,
        IGuiEmailService emailService,
        IMaOtpEmailService otpService,
        ILogger<RegisterConfirmationModel> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailService = emailService;
        _otpService = otpService;
        _logger = logger;
    }

    [BindProperty]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    public string? ReturnUrl { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Vui lòng nhập đủ 6 chữ số mã OTP.")]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "Mã OTP gồm đúng 6 chữ số.")]
    public string OtpCode { get; set; } = string.Empty;

    public bool IsRealSmtpConfigured { get; set; }
    public string? MockOtpCode { get; set; }
    public string? EmailConfirmationUrl { get; set; }
    public int ResendCooldownSeconds { get; set; }
    public string? StatusMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(string? email, string? returnUrl = null)
    {
        if (string.IsNullOrWhiteSpace(email))
            return RedirectToPage("/Index");

        var user = await _userManager.FindByEmailAsync(email.Trim());
        if (user == null)
            return NotFound($"Không tìm thấy tài khoản với email '{email}'.");

        if (await _userManager.IsEmailConfirmedAsync(user))
        {
            TempData["SuccessMessage"] = "Tài khoản này đã được kích hoạt. Bạn có thể đăng nhập ngay.";
            return RedirectToPage("./Login", new { returnUrl });
        }

        Email = email.Trim();
        ReturnUrl = returnUrl ?? Url.Content("~/");
        await PopulateViewStateAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostVerifyOtpAsync()
    {
        ReturnUrl ??= Url.Content("~/");
        if (string.IsNullOrWhiteSpace(Email))
            return RedirectToPage("./Register");

        var user = await _userManager.FindByEmailAsync(Email.Trim());
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Không tìm thấy tài khoản tương ứng.");
            await PopulateViewStateAsync();
            return Page();
        }

        if (await _userManager.IsEmailConfirmedAsync(user))
        {
            await _signInManager.SignInAsync(user, isPersistent: false);
            return LocalRedirect(ReturnUrl);
        }

        if (!ModelState.IsValid)
        {
            await PopulateViewStateAsync();
            return Page();
        }

        var verification = _otpService.VerifyOtp(Email.Trim(), OtpCode);
        if (!verification.Success)
        {
            ModelState.AddModelError(nameof(OtpCode), verification.ErrorMessage ?? "Mã OTP không hợp lệ.");
            await PopulateViewStateAsync();
            return Page();
        }

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var confirmResult = await _userManager.ConfirmEmailAsync(user, token);
        if (!confirmResult.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Không thể kích hoạt tài khoản lúc này. Vui lòng thử lại.");
            await PopulateViewStateAsync();
            return Page();
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        _logger.LogInformation("Người dùng {Email} đã kích hoạt tài khoản thành công bằng mã OTP.", user.Email);
        TempData["SuccessMessage"] = "Kích hoạt tài khoản thành công! Chào mừng bạn đến với HUIT Learning.";
        return LocalRedirect(ReturnUrl);
    }

    public async Task<IActionResult> OnPostResendOtpAsync()
    {
        ReturnUrl ??= Url.Content("~/");
        ModelState.Clear();

        if (string.IsNullOrWhiteSpace(Email))
            return RedirectToPage("./Register");

        var normalizedEmail = Email.Trim();
        var user = await _userManager.FindByEmailAsync(normalizedEmail);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Không tìm thấy tài khoản tương ứng.");
            await PopulateViewStateAsync();
            return Page();
        }

        if (await _userManager.IsEmailConfirmedAsync(user))
        {
            TempData["SuccessMessage"] = "Tài khoản của bạn đã được kích hoạt. Vui lòng đăng nhập.";
            return RedirectToPage("./Login", new { returnUrl = ReturnUrl });
        }

        var otp = _otpService.GenerateOtp(normalizedEmail, enforceCooldown: true);
        if (!otp.Success)
        {
            ModelState.AddModelError(string.Empty, otp.ErrorMessage ?? "Vui lòng chờ trước khi gửi lại mã.");
            await PopulateViewStateAsync();
            return Page();
        }

        var userId = await _userManager.GetUserIdAsync(user);
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var callbackUrl = Url.Page(
            "/Account/ConfirmEmail",
            pageHandler: null,
            values: new { area = "Identity", userId, code = encodedToken, returnUrl = ReturnUrl },
            protocol: Request.Scheme);

        var htmlBody = _otpService.BuildActivationEmailHtml(user.FullName, otp.Code, callbackUrl, otp.ExpiresInMinutes);
        try
        {
            await _emailService.SendEmailAsync(
                normalizedEmail,
                $"[HUIT Learning] Mã xác thực OTP mới của bạn: {otp.Code}",
                htmlBody);
            StatusMessage = "Mã xác thực OTP mới đã được gửi đến email của bạn.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Không thể gửi lại email OTP tới {Email}.", normalizedEmail);
            ModelState.AddModelError(string.Empty, "Gửi lại email OTP thất bại. Vui lòng kiểm tra cấu hình Gmail SMTP.");
        }

        await PopulateViewStateAsync();
        return Page();
    }

    private async Task PopulateViewStateAsync()
    {
        IsRealSmtpConfigured = _emailService.IsRealSmtpConfigured;
        ResendCooldownSeconds = _otpService.GetResendCooldownSeconds(Email);
        if (!IsRealSmtpConfigured)
        {
            MockOtpCode = await _emailService.GetLatestMockOtpAsync(Email);
            EmailConfirmationUrl = await _emailService.GetLatestMockConfirmationUrlAsync(Email);
        }
    }
}
