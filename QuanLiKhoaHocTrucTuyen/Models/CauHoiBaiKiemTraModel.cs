namespace QuanLiKhoaHocTrucTuyen.Models;

public class CauHoiBaiKiemTraModel
{
    public int QuizId { get; set; }
    public BaiKiemTraModel Quiz { get; set; } = null!;

    public int QuestionId { get; set; }
    public CauHoiModel Question { get; set; } = null!;

    public int SortOrder { get; set; }
}
