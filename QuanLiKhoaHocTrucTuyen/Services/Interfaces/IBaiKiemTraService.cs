using QuanLiKhoaHocTrucTuyen.Models;

namespace QuanLiKhoaHocTrucTuyen.Services.Interfaces;

public record KetQuaDieuKienThiResult(
    bool CanStart,
    string? Reason,
    int AttemptsUsed,
    int MaxAttempts);

public interface IBaiKiemTraService
{
    Task<KetQuaDieuKienThiResult> CheckEligibilityAsync(string userId, int quizId);
    Task<(bool Success, LuotLamBaiModel? Attempt, string? Error)> StartAttemptAsync(string userId, int quizId);
    Task<(bool Success, LuotLamBaiModel? Attempt, ChungChiModel? IssuedCertificate, string? Error)> SubmitAttemptAsync(
        string userId,
        int attemptId,
        Dictionary<int, string> selectedAnswers,
        string baseUrl);

    bool IsFinalExamUnlocked(DangKyKhoaHocModel enrollment);
}
