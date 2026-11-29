using QuanLiKhoaHocTrucTuyen.Models;

namespace QuanLiKhoaHocTrucTuyen.Services.Interfaces;

public record KetQuaNhapCauHoiResult(
    bool Success,
    int ImportedCount,
    List<string> RowErrors);

public interface INhapCauHoiService
{
    byte[] GenerateExcelTemplate();
    Task<KetQuaNhapCauHoiResult> ImportFromStreamAsync(int courseId, Stream stream, string fileExtension);
}
