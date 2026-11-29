namespace QuanLiKhoaHocTrucTuyen.Services.Interfaces;

public record KetQuaCapMaOtpResult(bool Success, string Code, int ExpiresInMinutes, int CooldownSeconds, string? ErrorMessage = null);

public record KetQuaXacThucOtpResult(bool Success, string? ErrorMessage = null, int RemainingAttempts = 0);

public interface IMaOtpEmailService
{
    KetQuaCapMaOtpResult GenerateOtp(string email, bool enforceCooldown = false);
    KetQuaXacThucOtpResult VerifyOtp(string email, string code);
    int GetResendCooldownSeconds(string email);
    string BuildActivationEmailHtml(string fullName, string otpCode, string? fallbackConfirmUrl, int expiresInMinutes);
}
