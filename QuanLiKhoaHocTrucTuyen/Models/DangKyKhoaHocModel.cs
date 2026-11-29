namespace QuanLiKhoaHocTrucTuyen.Models;

public class DangKyKhoaHocModel
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public NguoiDungModel User { get; set; } = null!;

    public int CourseId { get; set; }
    public KhoaHocModel Course { get; set; } = null!;

    public int? OrderId { get; set; }
    public DonHangModel? Order { get; set; }

    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    public decimal ProgressPercent { get; set; }

    public DateTime? CompletedAt { get; set; }

    public ICollection<TienDoBaiHocModel> LessonProgresses { get; set; } = new List<TienDoBaiHocModel>();
}
