using QuanLiKhoaHocTrucTuyen.Models;

namespace QuanLiKhoaHocTrucTuyen.Services.Interfaces;

public record KetQuaThanhToanResult(
    bool IsSuccess,
    bool SignatureValid,
    bool AlreadyProcessed,
    string OrderCode,
    string Message);

public interface ICongThanhToanService
{
    Task<(bool Success, DonHangModel? Order, string? RedirectUrl, string? Error)> CreateOrderAndPaymentUrlAsync(
        string userId,
        CongThanhToanEnum provider,
        string baseUrl,
        string clientIp,
        string? bankCode = null);

    Task<(bool Success, string? RedirectUrl, string? Error)> RetryOrderPaymentAsync(
        int orderId,
        string userId,
        CongThanhToanEnum provider,
        string baseUrl,
        string clientIp,
        string? bankCode = null);

    Task<KetQuaThanhToanResult> ProcessVnpayCallbackAsync(IReadOnlyDictionary<string, string> queryParams, string rawPayload);
    Task<KetQuaThanhToanResult> ProcessMomoCallbackAsync(IReadOnlyDictionary<string, string> queryParams, string rawPayload);

    string BuildSignedMockSuccessQuery(DonHangModel order, CongThanhToanEnum provider, string transactionNo);
    string BuildSignedMockFailureQuery(DonHangModel order, CongThanhToanEnum provider, bool isCancel);
}
