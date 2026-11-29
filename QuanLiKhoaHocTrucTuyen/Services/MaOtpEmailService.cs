using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.Extensions.Caching.Memory;
using QuanLiKhoaHocTrucTuyen.Services.Interfaces;

namespace QuanLiKhoaHocTrucTuyen.Services;

public class MaOtpEmailService : IMaOtpEmailService
{
    private const int OtpExpiryMinutes = 10;
    private const int ResendCooldownSeconds = 60;
    private const int MaxVerifyAttempts = 5;

    private readonly IMemoryCache _cache;

    private sealed class OtpEntry
    {
        public required byte[] CodeHash { get; init; }
        public required DateTime ExpiresAtUtc { get; init; }
        public required DateTime ResendAllowedAtUtc { get; init; }
        public int FailedAttempts { get; set; }
    }

    public MaOtpEmailService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public KetQuaCapMaOtpResult GenerateOtp(string email, bool enforceCooldown = false)
    {
        var key = BuildCacheKey(email);
        var now = DateTime.UtcNow;

        if (enforceCooldown && _cache.TryGetValue<OtpEntry>(key, out var existing) && existing != null)
        {
            var remaining = (int)Math.Ceiling((existing.ResendAllowedAtUtc - now).TotalSeconds);
            if (remaining > 0)
            {
                return new KetQuaCapMaOtpResult(
                    Success: false,
                    Code: string.Empty,
                    ExpiresInMinutes: OtpExpiryMinutes,
                    CooldownSeconds: remaining,
                    ErrorMessage: $"Vui lòng chờ {remaining} giây trước khi yêu cầu gửi lại mã mới.");
            }
        }

        var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString("D6");
        var entry = new OtpEntry
        {
            CodeHash = ComputeHash(email, code),
            ExpiresAtUtc = now.AddMinutes(OtpExpiryMinutes),
            ResendAllowedAtUtc = now.AddSeconds(ResendCooldownSeconds),
            FailedAttempts = 0
        };

        _cache.Set(key, entry, TimeSpan.FromMinutes(OtpExpiryMinutes));

        return new KetQuaCapMaOtpResult(
            Success: true,
            Code: code,
            ExpiresInMinutes: OtpExpiryMinutes,
            CooldownSeconds: ResendCooldownSeconds);
    }

    public KetQuaXacThucOtpResult VerifyOtp(string email, string code)
    {
        var cleanCode = (code ?? string.Empty).Trim().Replace(" ", "");
        if (cleanCode.Length != 6 || !cleanCode.All(char.IsDigit))
        {
            return new KetQuaXacThucOtpResult(false, "Mã xác thực OTP phải gồm đúng 6 chữ số.");
        }

        var key = BuildCacheKey(email);
        if (!_cache.TryGetValue<OtpEntry>(key, out var entry) || entry == null)
        {
            return new KetQuaXacThucOtpResult(false, "Mã xác thực đã hết hạn hoặc không tồn tại. Vui lòng bấm gửi lại mã mới.");
        }

        if (DateTime.UtcNow > entry.ExpiresAtUtc)
        {
            _cache.Remove(key);
            return new KetQuaXacThucOtpResult(false, "Mã xác thực đã hết hạn (quá 10 phút). Vui lòng gửi lại mã mới.");
        }

        if (entry.FailedAttempts >= MaxVerifyAttempts)
        {
            _cache.Remove(key);
            return new KetQuaXacThucOtpResult(false, "Bạn đã nhập sai quá 5 lần. Vui lòng yêu cầu gửi lại mã OTP mới.");
        }

        var candidateHash = ComputeHash(email, cleanCode);
        if (!CryptographicOperations.FixedTimeEquals(entry.CodeHash, candidateHash))
        {
            entry.FailedAttempts++;
            var left = Math.Max(0, MaxVerifyAttempts - entry.FailedAttempts);
            if (left == 0)
            {
                _cache.Remove(key);
                return new KetQuaXacThucOtpResult(false, "Mã OTP không chính xác và đã vượt quá số lần thử. Vui lòng gửi lại mã mới.", 0);
            }

            return new KetQuaXacThucOtpResult(false, $"Mã OTP không chính xác. Bạn còn {left} lần thử.", left);
        }

        _cache.Remove(key);
        return new KetQuaXacThucOtpResult(true);
    }

    public int GetResendCooldownSeconds(string email)
    {
        var key = BuildCacheKey(email);
        if (_cache.TryGetValue<OtpEntry>(key, out var entry) && entry != null)
        {
            var remaining = (int)Math.Ceiling((entry.ResendAllowedAtUtc - DateTime.UtcNow).TotalSeconds);
            return Math.Max(0, remaining);
        }
        return 0;
    }

    public string BuildActivationEmailHtml(string fullName, string otpCode, string? fallbackConfirmUrl, int expiresInMinutes)
    {
        var safeName = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(fullName) ? "bạn" : fullName);
        var safeCode = WebUtility.HtmlEncode(otpCode);
        var linkBlock = string.IsNullOrWhiteSpace(fallbackConfirmUrl)
            ? string.Empty
            : $@"<p style=""margin:20px 0 0;font-size:13px;color:#64748b;"">Hoặc kích hoạt trực tiếp bằng liên kết: <a href=""{HtmlEncoder.Default.Encode(fallbackConfirmUrl)}"" style=""color:#0f4c81;font-weight:600;"">Xác thực tài khoản ngay</a></p>";

        return $@"<!DOCTYPE html>
<html lang=""vi"">
<body style=""margin:0;padding:24px;background-color:#f5f7fb;font-family:'Segoe UI',Roboto,Helvetica,Arial,sans-serif;color:#0f172a;"">
  <div style=""max-width:520px;margin:0 auto;background:#ffffff;border-radius:16px;border:1px solid #e2e8f0;overflow:hidden;"">
    <div style=""background:linear-gradient(135deg,#0b192c 0%,#0f4c81 100%);padding:24px 28px;color:#ffffff;"">
      <div style=""font-size:18px;font-weight:800;letter-spacing:-0.02em;"">HUIT <span style=""color:#f97316;"">Learning</span></div>
      <div style=""font-size:12px;opacity:0.8;margin-top:4px;"">Mã xác thực kích hoạt tài khoản</div>
    </div>
    <div style=""padding:28px;"">
      <p style=""margin:0 0 12px;font-size:15px;"">Xin chào <strong>{safeName}</strong>,</p>
      <p style=""margin:0 0 20px;font-size:14px;line-height:1.6;color:#475569;"">
        Cảm ơn bạn đã đăng ký tài khoản tại <strong>HUIT Learning</strong>. Vui lòng nhập mã xác thực OTP gồm 6 chữ số bên dưới để kích hoạt tài khoản của bạn:
      </p>
      <div data-otp-code=""{safeCode}"" style=""background:#f8fafc;border:1px dashed #cbd5e1;border-radius:12px;padding:18px;text-align:center;margin:0 0 20px;"">
        <span style=""font-family:'JetBrains Mono',Consolas,monospace;font-size:32px;font-weight:800;letter-spacing:10px;color:#0f4c81;"">{safeCode}</span>
      </div>
      <p style=""margin:0;font-size:13px;line-height:1.6;color:#64748b;"">
        Mã có hiệu lực trong <strong>{expiresInMinutes} phút</strong>. Tuyệt đối không chia sẻ mã này cho bất kỳ ai. Nếu bạn không thực hiện đăng ký này, hãy bỏ qua email này.
      </p>
      {linkBlock}
    </div>
    <div style=""padding:16px 28px;background:#f8fafc;border-top:1px solid #e2e8f0;font-size:12px;color:#94a3b8;text-align:center;"">
      &copy; {DateTime.UtcNow.Year} HUIT Learning · Digital Academy
    </div>
  </div>
</body>
</html>";
    }

    private static string BuildCacheKey(string email) =>
        $"huit_email_otp:{(email ?? string.Empty).Trim().ToLowerInvariant()}";

    private static byte[] ComputeHash(string email, string code)
    {
        var payload = $"{(email ?? string.Empty).Trim().ToLowerInvariant()}:{code}";
        return SHA256.HashData(Encoding.UTF8.GetBytes(payload));
    }
}
