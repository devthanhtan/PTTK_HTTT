using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLiKhoaHocTrucTuyen.Data;
using QuanLiKhoaHocTrucTuyen.Models;
using QuanLiKhoaHocTrucTuyen.Services.Interfaces;

namespace QuanLiKhoaHocTrucTuyen.Areas.Student.Controllers;

[Area("Student")]
[Authorize(Roles = VaiTroHeThong.Student)]
public class DonHangController : Controller
{
    private readonly UngDungDbContext _db;
    private readonly ICongThanhToanService _payment;

    public DonHangController(UngDungDbContext db, ICongThanhToanService payment)
    {
        _db = db;
        _payment = payment;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // Auto-cancel expired pending sessions (> 15 minutes)
        var expiryCutoff = DateTime.UtcNow.AddMinutes(-15);
        var expiredPending = await _db.Orders
            .Where(o => o.UserId == userId && o.Status == TrangThaiDonHangEnum.PendingPayment && o.CreatedAt < expiryCutoff)
            .ToListAsync();
        if (expiredPending.Any())
        {
            foreach (var o in expiredPending)
                o.Status = TrangThaiDonHangEnum.Cancelled;
            await _db.SaveChangesAsync();
        }

        // Only display finalized orders (Đã mua / Đã hủy)
        var orders = await _db.Orders
            .Include(o => o.Items).ThenInclude(i => i.Course)
            .Include(o => o.Transactions)
            .AsSplitQuery()
            .Where(o => o.UserId == userId && (o.Status == TrangThaiDonHangEnum.Paid || o.Status == TrangThaiDonHangEnum.Cancelled))
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return View(orders);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Retry(int orderId, CongThanhToanEnum provider)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

        var (success, redirectUrl, error) = await _payment.RetryOrderPaymentAsync(orderId, userId, provider, baseUrl, clientIp);
        if (!success || string.IsNullOrEmpty(redirectUrl))
        {
            TempData["Error"] = error ?? "Không thể thanh toán lại đơn hàng.";
            return RedirectToAction(nameof(Index));
        }

        return Redirect(redirectUrl);
    }
}
