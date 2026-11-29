using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLiKhoaHocTrucTuyen.Data;
using QuanLiKhoaHocTrucTuyen.Models;
using QuanLiKhoaHocTrucTuyen.Services.Interfaces;

namespace QuanLiKhoaHocTrucTuyen.Areas.Student.Controllers;

[Area("Student")]
[Authorize(Roles = VaiTroHeThong.Student)]
public class GioHangController : Controller
{
    private readonly IGioHangService _cart;
    private readonly ICongThanhToanService _payment;

    public GioHangController(IGioHangService cart, ICongThanhToanService payment)
    {
        _cart = cart;
        _payment = payment;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var items = await _cart.GetCartItemsAsync(CurrentUserId);
        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int courseId, string? returnUrl)
    {
        var res = await _cart.AddToCartAsync(CurrentUserId, courseId);
        TempData[res.Success ? "Success" : "Error"] = res.Success
            ? "Đã thêm khóa học vào giỏ hàng."
            : res.Error;

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int courseId)
    {
        await _cart.RemoveFromCartAsync(CurrentUserId, courseId);
        TempData["Success"] = "Đã xóa khóa học khỏi giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(string? paymentMethod, CongThanhToanEnum? provider, string? bankCode)
    {
        var resolvedProvider = provider ?? CongThanhToanEnum.VNPAY;
        var resolvedBankCode = bankCode;

        if (!string.IsNullOrWhiteSpace(paymentMethod))
        {
            switch (paymentMethod.Trim().ToUpperInvariant())
            {
                case "VNPAY":
                case "VNPAY_QR":
                    resolvedProvider = CongThanhToanEnum.VNPAY;
                    resolvedBankCode = null;
                    break;
                case "VNPAY_NCB":
                    resolvedProvider = CongThanhToanEnum.VNPAY;
                    resolvedBankCode = "NCB";
                    break;
                case "MOMO":
                    resolvedProvider = CongThanhToanEnum.MoMo;
                    resolvedBankCode = null;
                    break;
            }
        }

        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        var (success, _, redirectUrl, error) = await _payment.CreateOrderAndPaymentUrlAsync(
            CurrentUserId,
            resolvedProvider,
            baseUrl,
            clientIp,
            resolvedBankCode);

        if (!success || string.IsNullOrEmpty(redirectUrl))
        {
            TempData["Error"] = error ?? "Không thể khởi tạo thanh toán.";
            return RedirectToAction(nameof(Index));
        }

        return Redirect(redirectUrl);
    }
}
