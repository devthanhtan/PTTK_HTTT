using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace QuanLiKhoaHocTrucTuyen.Models;

public class NguoiDungModel : IdentityUser
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
    [StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? AvatarUrl { get; set; }

    [StringLength(200)]
    public string? Headline { get; set; }

    [StringLength(2000)]
    public string? Bio { get; set; }

    public bool IsLockedByAdmin { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<YeuCauGiangVienModel> InstructorRequests { get; set; } = new List<YeuCauGiangVienModel>();
    public ICollection<KhoaHocModel> CoursesTeaching { get; set; } = new List<KhoaHocModel>();
    public ICollection<GioHangModel> CartItems { get; set; } = new List<GioHangModel>();
    public ICollection<DonHangModel> Orders { get; set; } = new List<DonHangModel>();
    public ICollection<DangKyKhoaHocModel> Enrollments { get; set; } = new List<DangKyKhoaHocModel>();
    public ICollection<DanhGiaKhoaHocModel> Reviews { get; set; } = new List<DanhGiaKhoaHocModel>();
    public ICollection<ChungChiModel> Certificates { get; set; } = new List<ChungChiModel>();
    public ICollection<ThongBaoModel> Notifications { get; set; } = new List<ThongBaoModel>();
    public ICollection<LuotLamBaiModel> QuizAttempts { get; set; } = new List<LuotLamBaiModel>();
    public ICollection<HoiDapKhoaHocModel> AskedQuestions { get; set; } = new List<HoiDapKhoaHocModel>();
}
