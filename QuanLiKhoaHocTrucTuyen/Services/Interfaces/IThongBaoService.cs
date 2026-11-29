using QuanLiKhoaHocTrucTuyen.Models;

namespace QuanLiKhoaHocTrucTuyen.Services.Interfaces;

public interface IThongBaoService
{
    Task CreateAsync(string userId, string title, string message, string? linkUrl = null);
    Task<List<ThongBaoModel>> GetRecentForUserAsync(string userId, int take = 10);
    Task<int> CountUnreadAsync(string userId);
    Task MarkAllReadAsync(string userId);
}
