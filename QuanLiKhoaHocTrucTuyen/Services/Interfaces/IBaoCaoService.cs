using QuanLiKhoaHocTrucTuyen.Models;

namespace QuanLiKhoaHocTrucTuyen.Services.Interfaces;

public record ThongKeTheoKyDto(
    string Label,
    decimal GrossRevenue,
    decimal PlatformAmount,
    decimal InstructorAmount,
    int NewEnrollments,
    int NewUsers);

public record ThongKeTuongTacKhoaHocDto(
    int CourseId,
    string Title,
    string InstructorName,
    int EnrollmentCount,
    decimal AvgProgressPercent,
    double AvgRating,
    decimal Revenue);

public class BaoCaoGiangVienDto
{
    public string Period { get; set; } = "month";
    public int TotalCourses { get; set; }
    public int ApprovedCourses { get; set; }
    public int TotalStudents { get; set; }
    public decimal TotalNetRevenue { get; set; }
    public double AverageRating { get; set; }
    public int UnreadQna { get; set; }
    public List<ThongKeTheoKyDto> Buckets { get; set; } = new();
    public List<ThongKeTuongTacKhoaHocDto> CourseStats { get; set; } = new();
}

public class BaoCaoQuanTriDto
{
    public string Period { get; set; } = "month";
    public int TotalUsers { get; set; }
    public int PendingInstructorRequests { get; set; }
    public int PendingCourses { get; set; }
    public int TotalCourses { get; set; }
    public decimal TotalGrossRevenue { get; set; }
    public decimal TotalPlatformCommission { get; set; }
    public decimal TotalInstructorPayout { get; set; }
    public decimal CurrentCommissionRate { get; set; }
    public List<ThongKeTheoKyDto> Buckets { get; set; } = new();
    public List<ThongKeTuongTacKhoaHocDto> TopCourses { get; set; } = new();
}

public interface IBaoCaoService
{
    Task<BaoCaoGiangVienDto> GetInstructorReportAsync(string instructorId, string period);
    Task<BaoCaoQuanTriDto> GetAdminReportAsync(string period);
    Task<byte[]> ExportAdminReportCsvAsync(string period, int? year = null, int? month = null);
    Task<byte[]> ExportAdminReportExcelAsync(int year, int? month);
    Task<CauHinhHoaHongModel> GetLatestCommissionAsync();
    Task UpdateCommissionAsync(decimal ratePercent, string? note, string adminId);
}
