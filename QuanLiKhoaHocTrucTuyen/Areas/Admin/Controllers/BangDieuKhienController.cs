using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLiKhoaHocTrucTuyen.Data;
using QuanLiKhoaHocTrucTuyen.Services.Interfaces;

namespace QuanLiKhoaHocTrucTuyen.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = VaiTroHeThong.Admin)]
public class BangDieuKhienController : Controller
{
    private readonly IBaoCaoService _reports;

    public BangDieuKhienController(IBaoCaoService reports)
    {
        _reports = reports;
    }

    public async Task<IActionResult> Index(string period = "month")
    {
        var report = await _reports.GetAdminReportAsync(period);
        return View(report);
    }

    public async Task<IActionResult> ExportCsv(string period = "month", int? year = null, int? month = null)
    {
        var bytes = await _reports.ExportAdminReportCsvAsync(period, year, month);
        var suffix = year.HasValue
            ? (month.HasValue ? $"T{month.Value:D2}_{year.Value}" : $"Nam{year.Value}")
            : $"{period}_{DateTime.UtcNow.AddHours(7):yyyyMMdd}";
        return File(bytes, "text/csv; charset=utf-8", $"BaoCao_HUITLearning_{suffix}.csv");
    }

    public async Task<IActionResult> ExportReport(int year, int? month = null, string format = "xlsx")
    {
        var safeYear = Math.Clamp(year, 2020, DateTime.UtcNow.Year + 1);
        int? safeMonth = month.HasValue && month.Value >= 1 && month.Value <= 12 ? month.Value : null;
        var suffix = safeMonth.HasValue ? $"T{safeMonth.Value:D2}_{safeYear}" : $"Nam{safeYear}";

        if (string.Equals(format, "csv", StringComparison.OrdinalIgnoreCase))
        {
            var csvBytes = await _reports.ExportAdminReportCsvAsync("month", safeYear, safeMonth);
            return File(csvBytes, "text/csv; charset=utf-8", $"BaoCao_HUITLearning_{suffix}.csv");
        }

        var xlsxBytes = await _reports.ExportAdminReportExcelAsync(safeYear, safeMonth);
        return File(
            xlsxBytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"BaoCao_HUITLearning_{suffix}.xlsx");
    }
}
