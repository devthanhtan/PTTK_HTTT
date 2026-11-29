using QuanLiKhoaHocTrucTuyen.Models;

namespace QuanLiKhoaHocTrucTuyen.Services.Interfaces;

public interface IDanhGiaService
{
    bool CanStudentReview(DangKyKhoaHocModel enrollment);
    Task<(bool Success, string? Error)> SaveReviewAsync(string userId, int courseId, int rating, string? comment);
    Task<List<DanhGiaKhoaHocModel>> GetAllReviewsForAdminAsync(bool? hiddenOnly = null);
    Task<(bool Success, string? Error)> ToggleHideReviewAsync(int reviewId);
    Task<(bool Success, string? Error)> DeleteReviewAsync(int reviewId);
}
