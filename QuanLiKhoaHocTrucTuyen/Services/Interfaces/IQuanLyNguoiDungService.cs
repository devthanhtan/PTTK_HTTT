namespace QuanLiKhoaHocTrucTuyen.Services.Interfaces;

public record TomTatNguoiDungDto(
    string Id,
    string FullName,
    string Email,
    bool EmailConfirmed,
    bool IsLocked,
    DateTime CreatedAt,
    List<string> Roles);

public interface IQuanLyNguoiDungService
{
    Task<List<TomTatNguoiDungDto>> SearchUsersAsync(string? keyword, string? role);
    Task<(bool Success, string? Error)> ToggleLockAsync(string targetUserId, string currentAdminId);
}
