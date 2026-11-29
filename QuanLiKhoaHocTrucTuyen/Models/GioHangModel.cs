namespace QuanLiKhoaHocTrucTuyen.Models;

public class GioHangModel
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public NguoiDungModel User { get; set; } = null!;

    public int CourseId { get; set; }
    public KhoaHocModel Course { get; set; } = null!;

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
