using QuanLiKhoaHocTrucTuyen.Models;

namespace QuanLiKhoaHocTrucTuyen.Areas.Student.ViewModels;

public class YeuCauCapNhatTienDoModel
{
    public int LessonId { get; set; }
    public int DeltaWatchedSeconds { get; set; }
    public int CurrentPositionSeconds { get; set; }
}

public class PhongHocTrucTuyenViewModel
{
    public DangKyKhoaHocModel Enrollment { get; set; } = null!;
    public KhoaHocModel Course => Enrollment.Course;
    public BaiHocModel? CurrentLesson { get; set; }
    public TienDoBaiHocModel? CurrentProgress { get; set; }
    public Dictionary<int, TienDoBaiHocModel> ProgressByLessonId { get; set; } = new();
    public int CompletedLessonsCount { get; set; }
    public int TotalLessonsCount { get; set; }
    public bool CanTakeFinalExam => Enrollment.ProgressPercent >= 100m;
    public bool CanReview => Enrollment.ProgressPercent >= 50m;
    public DanhGiaKhoaHocModel? ExistingReview { get; set; }
    public ChungChiModel? ExistingCertificate { get; set; }
    public List<HoiDapKhoaHocModel> Questions { get; set; } = new();
}
