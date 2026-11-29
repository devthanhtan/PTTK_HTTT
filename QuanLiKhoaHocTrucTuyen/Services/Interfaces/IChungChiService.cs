using QuanLiKhoaHocTrucTuyen.Models;

namespace QuanLiKhoaHocTrucTuyen.Services.Interfaces;

public interface IChungChiService
{
    Task<ChungChiModel> IssueOrGetCertificateAsync(string userId, int courseId, int quizAttemptId, string baseUrl);
    Task<ChungChiModel?> FindByCodeAsync(string code);
    Task<byte[]> GeneratePdfBytesAsync(ChungChiModel certificate);
    byte[] GenerateQrPngBytes(string qrData);
}
