using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLiKhoaHocTrucTuyen.Data;
using QuanLiKhoaHocTrucTuyen.Models;
using QuanLiKhoaHocTrucTuyen.Services.Interfaces;

namespace QuanLiKhoaHocTrucTuyen.Services;

public class BaoCaoService : IBaoCaoService
{
    private readonly UngDungDbContext _db;

    public BaoCaoService(UngDungDbContext db)
    {
        _db = db;
    }

    public async Task<CauHinhHoaHongModel> GetLatestCommissionAsync()
    {
        return await _db.CommissionConfigs
            .Include(c => c.UpdatedByAdmin)
            .OrderByDescending(c => c.UpdatedAt)
            .FirstOrDefaultAsync()
            ?? new CauHinhHoaHongModel { PlatformRatePercent = 20m, UpdatedAt = DateTime.UtcNow };
    }

    public async Task UpdateCommissionAsync(decimal ratePercent, string? note, string adminId)
    {
        _db.CommissionConfigs.Add(new CauHinhHoaHongModel
        {
            PlatformRatePercent = ratePercent,
            Note = note?.Trim(),
            UpdatedByAdminId = adminId,
            UpdatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
    }

    public async Task<BaoCaoGiangVienDto> GetInstructorReportAsync(string instructorId, string period)
    {
        period = NormalizePeriod(period);

        var courses = await _db.Courses
            .Include(c => c.Enrollments)
            .Include(c => c.Reviews)
            .Include(c => c.OrderItems).ThenInclude(oi => oi.Order)
            .AsSplitQuery()
            .Where(c => c.InstructorId == instructorId)
            .ToListAsync();

        var paidItems = courses.SelectMany(c => c.OrderItems)
            .Where(oi => oi.Order.Status == TrangThaiDonHangEnum.Paid)
            .ToList();

        var enrollments = courses.SelectMany(c => c.Enrollments).ToList();
        var visibleReviews = courses.SelectMany(c => c.Reviews).Where(r => !r.IsHidden).ToList();

        var buckets = BuildBuckets(period, paidItems, enrollments, []);

        return new BaoCaoGiangVienDto
        {
            Period = period,
            TotalCourses = courses.Count,
            ApprovedCourses = courses.Count(c => c.Status == TrangThaiKhoaHocEnum.Approved),
            TotalStudents = enrollments.Count,
            TotalNetRevenue = paidItems.Sum(i => i.InstructorAmount),
            AverageRating = visibleReviews.Any() ? Math.Round(visibleReviews.Average(r => r.Rating), 1) : 0,
            UnreadQna = await _db.CourseQuestions.CountAsync(q => q.Course.InstructorId == instructorId && q.AnswerText == null),
            Buckets = buckets,
            CourseStats = courses.Select(c =>
            {
                var cReviews = c.Reviews.Where(r => !r.IsHidden).ToList();
                var cPaid = c.OrderItems.Where(oi => oi.Order.Status == TrangThaiDonHangEnum.Paid).ToList();
                return new ThongKeTuongTacKhoaHocDto(
                    c.Id,
                    c.Title,
                    "",
                    c.Enrollments.Count,
                    c.Enrollments.Any() ? Math.Round(c.Enrollments.Average(e => e.ProgressPercent), 1) : 0m,
                    cReviews.Any() ? Math.Round(cReviews.Average(r => r.Rating), 1) : 0,
                    cPaid.Sum(i => i.InstructorAmount));
            }).OrderByDescending(x => x.Revenue).ToList()
        };
    }

    public async Task<BaoCaoQuanTriDto> GetAdminReportAsync(string period)
    {
        period = NormalizePeriod(period);

        var paidItems = await _db.OrderItems
            .Include(oi => oi.Order)
            .Include(oi => oi.Course)
            .Where(oi => oi.Order.Status == TrangThaiDonHangEnum.Paid)
            .ToListAsync();

        var enrollments = await _db.Enrollments.ToListAsync();
        var users = await _db.Users.ToListAsync();

        var courses = await _db.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Enrollments)
            .Include(c => c.Reviews)
            .Include(c => c.OrderItems).ThenInclude(oi => oi.Order)
            .AsSplitQuery()
            .ToListAsync();

        var latestCommission = await GetLatestCommissionAsync();

        return new BaoCaoQuanTriDto
        {
            Period = period,
            TotalUsers = users.Count,
            PendingInstructorRequests = await _db.InstructorRequests.CountAsync(r => r.Status == TrangThaiYeuCauGiangVienEnum.Pending),
            PendingCourses = courses.Count(c => c.Status == TrangThaiKhoaHocEnum.PendingReview),
            TotalCourses = courses.Count,
            TotalGrossRevenue = paidItems.Sum(i => i.UnitPrice),
            TotalPlatformCommission = paidItems.Sum(i => i.PlatformAmount),
            TotalInstructorPayout = paidItems.Sum(i => i.InstructorAmount),
            CurrentCommissionRate = latestCommission.PlatformRatePercent,
            Buckets = BuildBuckets(period, paidItems, enrollments, users),
            TopCourses = courses
                .Where(c => c.Status == TrangThaiKhoaHocEnum.Approved)
                .Select(c =>
                {
                    var visibleReviews = c.Reviews.Where(r => !r.IsHidden).ToList();
                    var cPaid = c.OrderItems.Where(oi => oi.Order.Status == TrangThaiDonHangEnum.Paid).ToList();
                    return new ThongKeTuongTacKhoaHocDto(
                        c.Id,
                        c.Title,
                        c.Instructor.FullName,
                        c.Enrollments.Count,
                        c.Enrollments.Any() ? Math.Round(c.Enrollments.Average(e => e.ProgressPercent), 1) : 0m,
                        visibleReviews.Any() ? Math.Round(visibleReviews.Average(r => r.Rating), 1) : 0,
                        cPaid.Sum(i => i.UnitPrice));
                })
                .OrderByDescending(x => x.EnrollmentCount)
                .ThenByDescending(x => x.AvgProgressPercent)
                .Take(10)
                .ToList()
        };
    }

    public async Task<byte[]> ExportAdminReportCsvAsync(string period, int? year = null, int? month = null)
    {
        if (year.HasValue)
        {
            var data = await BuildFilteredExportDataAsync(year.Value, month);
            var csv = new StringBuilder();
            csv.AppendLine($"\"BÁO CÁO DOANH THU HUIT LEARNING - {data.PeriodTitle}\"");
            csv.AppendLine();
            csv.AppendLine("KyThongKe,SoDonThanhCong,DoanhThuTong,HoaHongNenTang,ThuNhapGiangVien,DangKyMoi,TaiKhoanMoi");
            foreach (var row in data.PeriodRows)
            {
                csv.AppendLine($"\"{row.Label}\",{row.PaidOrders},{row.GrossRevenue.ToString("0.00", CultureInfo.InvariantCulture)},{row.PlatformAmount.ToString("0.00", CultureInfo.InvariantCulture)},{row.InstructorAmount.ToString("0.00", CultureInfo.InvariantCulture)},{row.NewEnrollments},{row.NewUsers}");
            }
            csv.AppendLine($"\"TỔNG CỘNG\",{data.TotalPaidOrders},{data.TotalGrossRevenue.ToString("0.00", CultureInfo.InvariantCulture)},{data.TotalPlatformAmount.ToString("0.00", CultureInfo.InvariantCulture)},{data.TotalInstructorAmount.ToString("0.00", CultureInfo.InvariantCulture)},{data.TotalNewEnrollments},{data.TotalNewUsers}");

            csv.AppendLine();
            csv.AppendLine("MaDon,NgayThanhToan,HocVien,Email,KhoaHoc,CongTT,DoanhThu,HoaHongNenTang,ThuNhapGiangVien");
            foreach (var o in data.OrderDetails)
            {
                csv.AppendLine($"\"{o.OrderCode}\",\"{o.PaidAtLocal:dd/MM/yyyy HH:mm}\",\"{EscapeCsv(o.StudentName)}\",\"{EscapeCsv(o.StudentEmail)}\",\"{EscapeCsv(o.CourseTitle)}\",\"{o.Provider}\",{o.GrossRevenue.ToString("0.00", CultureInfo.InvariantCulture)},{o.PlatformAmount.ToString("0.00", CultureInfo.InvariantCulture)},{o.InstructorAmount.ToString("0.00", CultureInfo.InvariantCulture)}");
            }

            return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
        }

        var report = await GetAdminReportAsync(period);
        var sb = new StringBuilder();
        sb.AppendLine("Ky,DoanhThuTong,HoaHongNenTang,ThuNhapGiangVien,DangKyMoi,TaiKhoanMoi");
        foreach (var b in report.Buckets)
        {
            sb.AppendLine($"\"{b.Label}\",{b.GrossRevenue.ToString("0.00", CultureInfo.InvariantCulture)},{b.PlatformAmount.ToString("0.00", CultureInfo.InvariantCulture)},{b.InstructorAmount.ToString("0.00", CultureInfo.InvariantCulture)},{b.NewEnrollments},{b.NewUsers}");
        }
        sb.AppendLine();
        sb.AppendLine("KhoaHoc,GiangVien,HocVien,TienDoTB(%),DanhGiaTB,DoanhThu");
        foreach (var c in report.TopCourses)
        {
            sb.AppendLine($"\"{EscapeCsv(c.Title)}\",\"{EscapeCsv(c.InstructorName)}\",{c.EnrollmentCount},{c.AvgProgressPercent.ToString("0.0", CultureInfo.InvariantCulture)},{c.AvgRating.ToString("0.0", CultureInfo.InvariantCulture)},{c.Revenue.ToString("0.00", CultureInfo.InvariantCulture)}");
        }

        // UTF-8 BOM for clean Vietnamese display in Microsoft Excel
        var preamble = Encoding.UTF8.GetPreamble();
        var body = Encoding.UTF8.GetBytes(sb.ToString());
        return preamble.Concat(body).ToArray();
    }

    public async Task<byte[]> ExportAdminReportExcelAsync(int year, int? month)
    {
        var data = await BuildFilteredExportDataAsync(year, month);

        using var wb = new XLWorkbook();

        // Sheet 1: Summary & Breakdown
        var ws1 = wb.Worksheets.Add("TongQuan");
        ws1.Cell(1, 1).Value = $"BÁO CÁO DOANH THU & HOẠT ĐỘNG HUIT LEARNING — {data.PeriodTitle.ToUpperInvariant()}";
        ws1.Range(1, 1, 1, 7).Merge().Style
            .Font.SetBold(true)
            .Font.SetFontSize(13)
            .Font.SetFontColor(XLColor.White)
            .Fill.SetBackgroundColor(XLColor.FromHtml("#0F4C81"))
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
            .Alignment.SetVertical(XLAlignmentVerticalValues.Center);
        ws1.Row(1).Height = 30;

        ws1.Cell(2, 1).Value = $"Ngày xuất báo cáo: {DateTime.UtcNow.AddHours(7):dd/MM/yyyy HH:mm} (GMT+7)";
        ws1.Range(2, 1, 2, 7).Merge().Style
            .Font.SetItalic(true)
            .Font.SetFontColor(XLColor.FromHtml("#64748B"));

        string[] headers1 =
        [
            month.HasValue ? "Ngày" : "Tháng",
            "Số đơn thành công",
            "Tổng doanh thu (VNĐ)",
            "Hoa hồng nền tảng (VNĐ)",
            "Thu nhập Giảng viên (VNĐ)",
            "Ghi danh mới",
            "Tài khoản mới"
        ];
        for (int i = 0; i < headers1.Length; i++)
        {
            var cell = ws1.Cell(4, i + 1);
            cell.Value = headers1[i];
            cell.Style.Font.SetBold(true);
            cell.Style.Font.SetFontColor(XLColor.FromHtml("#0F172A"));
            cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#EFF6FF"));
            cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
        }

        int r = 5;
        foreach (var row in data.PeriodRows)
        {
            ws1.Cell(r, 1).Value = row.Label;
            ws1.Cell(r, 2).Value = row.PaidOrders;
            ws1.Cell(r, 3).Value = row.GrossRevenue;
            ws1.Cell(r, 4).Value = row.PlatformAmount;
            ws1.Cell(r, 5).Value = row.InstructorAmount;
            ws1.Cell(r, 6).Value = row.NewEnrollments;
            ws1.Cell(r, 7).Value = row.NewUsers;
            ws1.Range(r, 3, r, 5).Style.NumberFormat.Format = "#,##0";
            ws1.Range(r, 1, r, 7).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            r++;
        }

        // Totals Row
        ws1.Cell(r, 1).Value = "TỔNG CỘNG";
        ws1.Cell(r, 2).Value = data.TotalPaidOrders;
        ws1.Cell(r, 3).Value = data.TotalGrossRevenue;
        ws1.Cell(r, 4).Value = data.TotalPlatformAmount;
        ws1.Cell(r, 5).Value = data.TotalInstructorAmount;
        ws1.Cell(r, 6).Value = data.TotalNewEnrollments;
        ws1.Cell(r, 7).Value = data.TotalNewUsers;
        ws1.Range(r, 3, r, 5).Style.NumberFormat.Format = "#,##0";
        ws1.Range(r, 1, r, 7).Style
            .Font.SetBold(true)
            .Fill.SetBackgroundColor(XLColor.FromHtml("#FFF7ED"))
            .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

        ws1.Columns().AdjustToContents();

        // Sheet 2: Detailed Paid Orders
        var ws2 = wb.Worksheets.Add("ChiTietDonHang");
        ws2.Cell(1, 1).Value = $"CHI TIẾT ĐƠN HÀNG ĐÃ THANH TOÁN — {data.PeriodTitle.ToUpperInvariant()}";
        ws2.Range(1, 1, 1, 9).Merge().Style
            .Font.SetBold(true)
            .Font.SetFontSize(12)
            .Font.SetFontColor(XLColor.White)
            .Fill.SetBackgroundColor(XLColor.FromHtml("#0F4C81"))
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        ws2.Row(1).Height = 28;

        string[] headers2 =
        [
            "Mã đơn hàng",
            "Ngày thanh toán",
            "Học viên",
            "Email",
            "Khóa học",
            "Cổng TT",
            "Doanh thu (VNĐ)",
            "Hoa hồng sàn (VNĐ)",
            "Thu nhập GV (VNĐ)"
        ];
        for (int i = 0; i < headers2.Length; i++)
        {
            var cell = ws2.Cell(3, i + 1);
            cell.Value = headers2[i];
            cell.Style.Font.SetBold(true);
            cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#EFF6FF"));
            cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
        }

        int r2 = 4;
        if (!data.OrderDetails.Any())
        {
            ws2.Cell(r2, 1).Value = "Không có giao dịch thanh toán thành công nào trong kỳ báo cáo này.";
            ws2.Range(r2, 1, r2, 9).Merge().Style.Font.SetItalic(true).Font.SetFontColor(XLColor.FromHtml("#64748B"));
        }
        else
        {
            foreach (var o in data.OrderDetails)
            {
                ws2.Cell(r2, 1).Value = o.OrderCode;
                ws2.Cell(r2, 2).Value = o.PaidAtLocal.ToString("dd/MM/yyyy HH:mm");
                ws2.Cell(r2, 3).Value = o.StudentName;
                ws2.Cell(r2, 4).Value = o.StudentEmail;
                ws2.Cell(r2, 5).Value = o.CourseTitle;
                ws2.Cell(r2, 6).Value = o.Provider;
                ws2.Cell(r2, 7).Value = o.GrossRevenue;
                ws2.Cell(r2, 8).Value = o.PlatformAmount;
                ws2.Cell(r2, 9).Value = o.InstructorAmount;
                ws2.Range(r2, 7, r2, 9).Style.NumberFormat.Format = "#,##0";
                ws2.Range(r2, 1, r2, 9).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                r2++;
            }
        }

        ws2.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    private sealed record FilteredPeriodRow(
        string Label,
        int PaidOrders,
        decimal GrossRevenue,
        decimal PlatformAmount,
        decimal InstructorAmount,
        int NewEnrollments,
        int NewUsers);

    private sealed record FilteredOrderDetailRow(
        string OrderCode,
        DateTime PaidAtLocal,
        string StudentName,
        string StudentEmail,
        string CourseTitle,
        string Provider,
        decimal GrossRevenue,
        decimal PlatformAmount,
        decimal InstructorAmount);

    private sealed class FilteredExportData
    {
        public string PeriodTitle { get; init; } = string.Empty;
        public List<FilteredPeriodRow> PeriodRows { get; init; } = new();
        public List<FilteredOrderDetailRow> OrderDetails { get; init; } = new();
        public int TotalPaidOrders { get; init; }
        public decimal TotalGrossRevenue { get; init; }
        public decimal TotalPlatformAmount { get; init; }
        public decimal TotalInstructorAmount { get; init; }
        public int TotalNewEnrollments { get; init; }
        public int TotalNewUsers { get; init; }
    }

    private async Task<FilteredExportData> BuildFilteredExportDataAsync(int year, int? month)
    {
        var safeYear = Math.Clamp(year, 2020, DateTime.UtcNow.Year + 1);
        int? safeMonth = month.HasValue ? Math.Clamp(month.Value, 1, 12) : null;

        // Compute UTC range matching Vietnam local time (UTC+7)
        DateTime localStart = safeMonth.HasValue
            ? new DateTime(safeYear, safeMonth.Value, 1, 0, 0, 0)
            : new DateTime(safeYear, 1, 1, 0, 0, 0);
        DateTime localEnd = safeMonth.HasValue
            ? localStart.AddMonths(1)
            : localStart.AddYears(1);

        var utcStart = DateTime.SpecifyKind(localStart.AddHours(-7), DateTimeKind.Utc);
        var utcEnd = DateTime.SpecifyKind(localEnd.AddHours(-7), DateTimeKind.Utc);

        var paidItems = await _db.OrderItems
            .Include(oi => oi.Order).ThenInclude(o => o.User)
            .Include(oi => oi.Course)
            .Where(oi => oi.Order.Status == TrangThaiDonHangEnum.Paid &&
                         (oi.Order.PaidAt ?? oi.Order.CreatedAt) >= utcStart &&
                         (oi.Order.PaidAt ?? oi.Order.CreatedAt) < utcEnd)
            .OrderBy(oi => oi.Order.PaidAt ?? oi.Order.CreatedAt)
            .ToListAsync();

        var enrollments = await _db.Enrollments
            .Where(e => e.EnrolledAt >= utcStart && e.EnrolledAt < utcEnd)
            .ToListAsync();

        var users = await _db.Users
            .Where(u => u.CreatedAt >= utcStart && u.CreatedAt < utcEnd)
            .ToListAsync();

        var rows = new List<FilteredPeriodRow>();

        if (safeMonth.HasValue)
        {
            var daysInMonth = DateTime.DaysInMonth(safeYear, safeMonth.Value);
            for (int day = 1; day <= daysInMonth; day++)
            {
                var dLocalStart = new DateTime(safeYear, safeMonth.Value, day, 0, 0, 0);
                var dUtcStart = DateTime.SpecifyKind(dLocalStart.AddHours(-7), DateTimeKind.Utc);
                var dUtcEnd = dUtcStart.AddDays(1);

                var dayItems = paidItems.Where(x => (x.Order.PaidAt ?? x.Order.CreatedAt) >= dUtcStart && (x.Order.PaidAt ?? x.Order.CreatedAt) < dUtcEnd).ToList();
                var dayEnrolls = enrollments.Count(e => e.EnrolledAt >= dUtcStart && e.EnrolledAt < dUtcEnd);
                var dayUsers = users.Count(u => u.CreatedAt >= dUtcStart && u.CreatedAt < dUtcEnd);

                // Keep days with activity (or if month has zero activity, still include summary cleanly)
                if (dayItems.Count > 0 || dayEnrolls > 0 || dayUsers > 0)
                {
                    rows.Add(new FilteredPeriodRow(
                        dLocalStart.ToString("dd/MM/yyyy"),
                        dayItems.Select(x => x.OrderId).Distinct().Count(),
                        dayItems.Sum(x => x.UnitPrice),
                        dayItems.Sum(x => x.PlatformAmount),
                        dayItems.Sum(x => x.InstructorAmount),
                        dayEnrolls,
                        dayUsers));
                }
            }

            if (rows.Count == 0)
            {
                rows.Add(new FilteredPeriodRow($"Tháng {safeMonth.Value:D2}/{safeYear}", 0, 0m, 0m, 0m, 0, 0));
            }
        }
        else
        {
            for (int m = 1; m <= 12; m++)
            {
                var mLocalStart = new DateTime(safeYear, m, 1, 0, 0, 0);
                var mUtcStart = DateTime.SpecifyKind(mLocalStart.AddHours(-7), DateTimeKind.Utc);
                var mUtcEnd = DateTime.SpecifyKind(mLocalStart.AddMonths(1).AddHours(-7), DateTimeKind.Utc);

                var mItems = paidItems.Where(x => (x.Order.PaidAt ?? x.Order.CreatedAt) >= mUtcStart && (x.Order.PaidAt ?? x.Order.CreatedAt) < mUtcEnd).ToList();
                var mEnrolls = enrollments.Count(e => e.EnrolledAt >= mUtcStart && e.EnrolledAt < mUtcEnd);
                var mUsers = users.Count(u => u.CreatedAt >= mUtcStart && u.CreatedAt < mUtcEnd);

                rows.Add(new FilteredPeriodRow(
                    $"Tháng {m:D2}/{safeYear}",
                    mItems.Select(x => x.OrderId).Distinct().Count(),
                    mItems.Sum(x => x.UnitPrice),
                    mItems.Sum(x => x.PlatformAmount),
                    mItems.Sum(x => x.InstructorAmount),
                    mEnrolls,
                    mUsers));
            }
        }

        var orderDetails = paidItems.Select(oi => new FilteredOrderDetailRow(
            oi.Order.OrderCode,
            (oi.Order.PaidAt ?? oi.Order.CreatedAt).AddHours(7),
            oi.Order.User?.FullName ?? "Học viên",
            oi.Order.User?.Email ?? "",
            oi.Course?.Title ?? "-",
            oi.Order.PaymentProvider.ToString(),
            oi.UnitPrice,
            oi.PlatformAmount,
            oi.InstructorAmount)).ToList();

        return new FilteredExportData
        {
            PeriodTitle = safeMonth.HasValue ? $"Tháng {safeMonth.Value:D2}/{safeYear}" : $"Năm {safeYear}",
            PeriodRows = rows,
            OrderDetails = orderDetails,
            TotalPaidOrders = paidItems.Select(x => x.OrderId).Distinct().Count(),
            TotalGrossRevenue = paidItems.Sum(x => x.UnitPrice),
            TotalPlatformAmount = paidItems.Sum(x => x.PlatformAmount),
            TotalInstructorAmount = paidItems.Sum(x => x.InstructorAmount),
            TotalNewEnrollments = enrollments.Count,
            TotalNewUsers = users.Count
        };
    }

    private static string EscapeCsv(string? value) => (value ?? string.Empty).Replace("\"", "\"\"");

    private static string NormalizePeriod(string? period) =>
        string.Equals(period, "week", StringComparison.OrdinalIgnoreCase) ? "week" : "month";

    private static List<ThongKeTheoKyDto> BuildBuckets(
        string period,
        List<ChiTietDonHangModel> paidItems,
        List<DangKyKhoaHocModel> enrollments,
        List<NguoiDungModel> users)
    {
        var now = DateTime.UtcNow;
        var results = new List<ThongKeTheoKyDto>();

        if (period == "week")
        {
            // Last 8 weeks
            var currentWeekStart = StartOfWeek(now.Date);
            for (int i = 7; i >= 0; i--)
            {
                var start = currentWeekStart.AddDays(-7 * i);
                var end = start.AddDays(7);

                var itemsInPeriod = paidItems.Where(x => (x.Order.PaidAt ?? x.Order.CreatedAt) >= start && (x.Order.PaidAt ?? x.Order.CreatedAt) < end).ToList();
                var enrollsInPeriod = enrollments.Count(e => e.EnrolledAt >= start && e.EnrolledAt < end);
                var usersInPeriod = users.Count(u => u.CreatedAt >= start && u.CreatedAt < end);

                results.Add(new ThongKeTheoKyDto(
                    $"{start:dd/MM} - {end.AddDays(-1):dd/MM}",
                    itemsInPeriod.Sum(x => x.UnitPrice),
                    itemsInPeriod.Sum(x => x.PlatformAmount),
                    itemsInPeriod.Sum(x => x.InstructorAmount),
                    enrollsInPeriod,
                    usersInPeriod));
            }
        }
        else
        {
            // Last 6 months
            var currentMonthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            for (int i = 5; i >= 0; i--)
            {
                var start = currentMonthStart.AddMonths(-i);
                var end = start.AddMonths(1);

                var itemsInPeriod = paidItems.Where(x => (x.Order.PaidAt ?? x.Order.CreatedAt) >= start && (x.Order.PaidAt ?? x.Order.CreatedAt) < end).ToList();
                var enrollsInPeriod = enrollments.Count(e => e.EnrolledAt >= start && e.EnrolledAt < end);
                var usersInPeriod = users.Count(u => u.CreatedAt >= start && u.CreatedAt < end);

                results.Add(new ThongKeTheoKyDto(
                    $"T{start:MM/yyyy}",
                    itemsInPeriod.Sum(x => x.UnitPrice),
                    itemsInPeriod.Sum(x => x.PlatformAmount),
                    itemsInPeriod.Sum(x => x.InstructorAmount),
                    enrollsInPeriod,
                    usersInPeriod));
            }
        }

        return results;
    }

    private static DateTime StartOfWeek(DateTime dt)
    {
        int diff = (7 + (dt.DayOfWeek - DayOfWeek.Monday)) % 7;
        return DateTime.SpecifyKind(dt.AddDays(-1 * diff).Date, DateTimeKind.Utc);
    }
}
