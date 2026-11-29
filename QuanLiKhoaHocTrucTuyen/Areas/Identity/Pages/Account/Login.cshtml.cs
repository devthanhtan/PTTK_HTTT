using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using QuanLiKhoaHocTrucTuyen.Models;

namespace QuanLiKhoaHocTrucTuyen.Areas.Identity.Pages.Account;

public class LoginModel : PageModel
{
    private readonly SignInManager<NguoiDungModel> _signInManager;
    private readonly UserManager<NguoiDungModel> _userManager;
    private readonly ILogger<LoginModel> _logger;

    public LoginModel(
        SignInManager<NguoiDungModel> signInManager,
        UserManager<NguoiDungModel> userManager,
        ILogger<LoginModel> logger)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _logger = logger;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }
    public string? UnconfirmedEmail { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Vui lòng nhập email.")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Ghi nhớ đăng nhập")]
        public bool RememberMe { get; set; }
    }

    public async Task OnGetAsync(string? returnUrl = null)
    {
        if (!string.IsNullOrEmpty(ErrorMessage))
        {
            ModelState.AddModelError(string.Empty, ErrorMessage);
        }

        ReturnUrl = returnUrl ?? Url.Content("~/");
        await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");

        if (!ModelState.IsValid)
            return Page();

        var normalizedEmail = Input.Email.Trim();
        var user = await _userManager.FindByEmailAsync(normalizedEmail);
        if (user != null)
        {
            if (user.IsLockedByAdmin)
            {
                ModelState.AddModelError(string.Empty, "Tài khoản của bạn đã bị Quản trị viên khóa. Vui lòng liên hệ hỗ trợ.");
                return Page();
            }

            if (!await _userManager.IsEmailConfirmedAsync(user))
            {
                UnconfirmedEmail = normalizedEmail;
                ModelState.AddModelError(string.Empty, "Tài khoản chưa được kích hoạt. Vui lòng nhập mã xác thực OTP đã gửi về email.");
                return Page();
            }
        }

        var result = await _signInManager.PasswordSignInAsync(
            normalizedEmail,
            Input.Password,
            Input.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            _logger.LogInformation("Người dùng {Email} đăng nhập thành công.", normalizedEmail);
            return LocalRedirect(returnUrl);
        }

        if (result.IsLockedOut)
        {
            return RedirectToPage("./Lockout");
        }

        ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không chính xác.");
        return Page();
    }
}
