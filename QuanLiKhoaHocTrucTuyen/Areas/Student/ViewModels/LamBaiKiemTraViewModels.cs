using QuanLiKhoaHocTrucTuyen.Models;
using QuanLiKhoaHocTrucTuyen.Services.Interfaces;

namespace QuanLiKhoaHocTrucTuyen.Areas.Student.ViewModels;

public class ThongTinBaiKiemTraViewModel
{
    public BaiKiemTraModel Quiz { get; set; } = null!;
    public KetQuaDieuKienThiResult Eligibility { get; set; } = null!;
    public List<LuotLamBaiModel> PastAttempts { get; set; } = new();
    public ChungChiModel? ChungChiModel { get; set; }
}

public class LamBaiKiemTraViewModel
{
    public LuotLamBaiModel Attempt { get; set; } = null!;
    public BaiKiemTraModel Quiz => Attempt.Quiz;
    public List<CauHoiModel> Questions { get; set; } = new();
    public int RemainingSeconds { get; set; }
}

public class KetQuaBaiKiemTraViewModel
{
    public LuotLamBaiModel Attempt { get; set; } = null!;
    public BaiKiemTraModel Quiz => Attempt.Quiz;
    public Dictionary<int, string> SelectedAnswers { get; set; } = new();
    public List<CauHoiModel> Questions { get; set; } = new();
    public ChungChiModel? ChungChiModel { get; set; }
    public bool CanRetake { get; set; }
}
