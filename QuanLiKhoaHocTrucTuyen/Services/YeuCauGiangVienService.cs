using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuanLiKhoaHocTrucTuyen.Data;
using QuanLiKhoaHocTrucTuyen.Models;
using QuanLiKhoaHocTrucTuyen.Options;
using QuanLiKhoaHocTrucTuyen.Services.Interfaces;

namespace QuanLiKhoaHocTrucTuyen.Services;

public class YeuCauGiangVienService : IYeuCauGiangVienService
{
    private static readonly string[] AllowedExtensions = [".pdf", ".doc", ".docx", ".png", ".jpg", ".jpeg", ".txt"];

    private readonly UngDungDbContext _db;
    private readonly UserManager<NguoiDungModel> _userManager;
    private readonly ILuuTruTepService _fileStorage;
    private readonly IGuiEmailService _email;
    private readonly IThongBaoService _notifications;
    private readonly TinhNangHeThongOptions _features;

    public YeuCauGiangVienService(
        UngDungDbContext db,
        UserManager<NguoiDungModel> userManager,
        ILuuTruTepService fileStorage,
        IGuiEmailService email,
        IThongBaoService notifications,
        IOptions<TinhNangHeThongOptions> features)
    {
        _db = db;
        _userManager = userManager;
        _fileStorage = fileStorage;
        _email = email;
        _notifications = notifications;
        _features = features.Value;
    }

    public async Task<YeuCauGiangVienModel?> GetLatestForUserAsync(string userId)
    {
        return await _db.InstructorRequests
            .Include(r => r.User)
            .Include(r => r.ReviewedByAdmin)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.SubmittedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<List<YeuCauGiangVienModel>> GetAllAsync(TrangThaiYeuCauGiangVienEnum? statusFilter = null)
    {
        var query = _db.InstructorRequests
            .Include(r => r.User)
            .Include(r => r.ReviewedByAdmin)
            .AsQueryable();

        if (statusFilter.HasValue)
        {
            query = query.Where(r => r.Status == statusFilter.Value);
        }

        return await query.OrderBy(r => r.Status).ThenByDescending(r => r.SubmittedAt).ToListAsync();
    }

    public async Task<YeuCauGiangVienModel?> GetByIdAsync(int id)
    {
        return await _db.InstructorRequests
            .Include(r => r.User)
            .Include(r => r.ReviewedByAdmin)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<(bool Success, string? Error)> SubmitOrResubmitAsync(
        string userId,
        string expertise,
        int experienceYears,
        string bio,
        IFormFile cvFile,
        IFormFile? certificateFile)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return (false, "Không tìm thấy tài khoản.");

        if (await _userManager.IsInRoleAsync(user, VaiTroHeThong.Instructor))
            return (false, "Tài khoản của bạn đã có quyền Giảng viên.");

        var existingPending = await _db.InstructorRequests
            .AnyAsync(r => r.UserId == userId && r.Status == TrangThaiYeuCauGiangVienEnum.Pending);
        if (existingPending)
            return (false, "Bạn đã có một yêu cầu đang chờ Admin thẩm định.");

        var cvResult = await _fileStorage.SaveFileAsync(cvFile, "instructor-requests", AllowedExtensions, _features.MaxDocumentSizeBytes);
        if (!cvResult.Success || cvResult.RelativePath == null)
            return (false, cvResult.Error ?? "Không thể tải lên tệp CV.");

        string? certPath = null;
        if (certificateFile != null && certificateFile.Length > 0)
        {
            var certResult = await _fileStorage.SaveFileAsync(certificateFile, "instructor-requests", AllowedExtensions, _features.MaxDocumentSizeBytes);
            if (!certResult.Success)
            {
                _fileStorage.DeleteRelativeFile(cvResult.RelativePath);
                return (false, certResult.Error ?? "Không thể tải lên tệp chứng chỉ.");
            }
            certPath = certResult.RelativePath;
        }

        var request = new YeuCauGiangVienModel
        {
            UserId = userId,
            Expertise = expertise.Trim(),
            ExperienceYears = experienceYears,
            Bio = bio.Trim(),
            CvFilePath = cvResult.RelativePath,
            CertificateFilePath = certPath,
            Status = TrangThaiYeuCauGiangVienEnum.Pending,
            SubmittedAt = DateTime.UtcNow
        };

        _db.InstructorRequests.Add(request);
        await _db.SaveChangesAsync();

        return (true, null);
    }

    public async Task<(bool Success, string? Error)> ApproveAsync(int requestId, string adminId)
    {
        var request = await _db.InstructorRequests
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == requestId);
        if (request == null) return (false, "Không tìm thấy yêu cầu nâng cấp.");
        if (request.Status != TrangThaiYeuCauGiangVienEnum.Pending)
            return (false, "Yêu cầu này đã được xử lý trước đó.");

        if (!await _userManager.IsInRoleAsync(request.User, VaiTroHeThong.Instructor))
        {
            var roleRes = await _userManager.AddToRoleAsync(request.User, VaiTroHeThong.Instructor);
            if (!roleRes.Succeeded)
                return (false, "Không thể cấp quyền Giảng viên.");
        }

        request.Status = TrangThaiYeuCauGiangVienEnum.Approved;
        request.ReviewedAt = DateTime.UtcNow;
        request.ReviewedByAdminId = adminId;
        request.RejectionReason = null;
        await _db.SaveChangesAsync();

        await _notifications.CreateAsync(
            request.UserId,
            "Yêu cầu trở thành Giảng viên đã được duyệt",
            "Chúc mừng! Bạn đã được cấp quyền Giảng viên và có thể tạo khóa học ngay bây giờ.",
            "/Instructor/BangDieuKhien");

        if (!string.IsNullOrWhiteSpace(request.User.Email))
        {
            await _email.SendEmailAsync(
                request.User.Email,
                "[HUIT Learning] Chúc mừng! Hồ sơ Giảng viên đã được phê duyệt",
                $"<p>Xin chào <strong>{System.Net.WebUtility.HtmlEncode(request.User.FullName)}</strong>,</p><p>Hồ sơ nâng cấp Giảng viên của bạn trên <strong>HUIT Learning</strong> đã được Admin phê duyệt. Bạn vui lòng đăng xuất và đăng nhập lại (hoặc truy cập Kênh Giảng Viên) để bắt đầu xuất bản khóa học.</p>");
        }

        return (true, null);
    }

    public async Task<(bool Success, string? Error)> RejectAsync(int requestId, string adminId, string rejectionReason)
    {
        if (string.IsNullOrWhiteSpace(rejectionReason))
            return (false, "Vui lòng nhập lý do từ chối.");

        var request = await _db.InstructorRequests
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == requestId);
        if (request == null) return (false, "Không tìm thấy yêu cầu nâng cấp.");
        if (request.Status != TrangThaiYeuCauGiangVienEnum.Pending)
            return (false, "Yêu cầu này đã được xử lý trước đó.");

        request.Status = TrangThaiYeuCauGiangVienEnum.Rejected;
        request.RejectionReason = rejectionReason.Trim();
        request.ReviewedAt = DateTime.UtcNow;
        request.ReviewedByAdminId = adminId;
        await _db.SaveChangesAsync();

        await _notifications.CreateAsync(
            request.UserId,
            "Hồ sơ Giảng viên cần bổ sung",
            $"Yêu cầu bị từ chối với lý do: {request.RejectionReason}. Bạn có thể bổ sung hồ sơ và gửi lại.",
            "/Student/DangKyGiangVien");

        if (!string.IsNullOrWhiteSpace(request.User.Email))
        {
            await _email.SendEmailAsync(
                request.User.Email,
                "[HUIT Learning] Thông báo kết quả thẩm định hồ sơ Giảng viên",
                $"<p>Xin chào <strong>{System.Net.WebUtility.HtmlEncode(request.User.FullName)}</strong>,</p><p>Hồ sơ Giảng viên trên <strong>HUIT Learning</strong> của bạn chưa đạt yêu cầu với lý do:</p><blockquote>{System.Net.WebUtility.HtmlEncode(request.RejectionReason)}</blockquote><p>Bạn có thể bổ sung hồ sơ và gửi xét duyệt lại trong mục Hồ sơ Học viên.</p>");
        }

        return (true, null);
    }
}
