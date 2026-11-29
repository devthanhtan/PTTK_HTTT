using QuanLiKhoaHocTrucTuyen.Models;
using QuanLiKhoaHocTrucTuyen.ViewModels;

namespace QuanLiKhoaHocTrucTuyen.Services.Interfaces;

public interface IDanhMucKhoaHocService
{
    Task<(List<TheKhoaHocViewModel> Items, int TotalCount)> SearchApprovedCoursesAsync(
        string? keyword,
        int? categoryId,
        decimal? maxPrice,
        int? minRating,
        string? sort,
        int page = 1,
        int pageSize = 9,
        string? excludeOwnedByUserId = null);

    Task<KhoaHocModel?> GetPublicCourseDetailAsync(int id);
}
