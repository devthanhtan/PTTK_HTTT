using System.ComponentModel.DataAnnotations;

namespace QuanLiKhoaHocTrucTuyen.Models;

public class KhoaHocModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên khóa học")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(220)]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mô tả ngắn")]
    [StringLength(500)]
    public string ShortDescription { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mô tả chi tiết")]
    public string Description { get; set; } = string.Empty;

    [StringLength(500)]
    public string? ThumbnailUrl { get; set; }

    [StringLength(100)]
    public string? IntroYoutubeId { get; set; }

    [StringLength(50)]
    public string Level { get; set; } = "Cơ bản";

    [Range(0, 100000000, ErrorMessage = "Học phí phải lớn hơn hoặc bằng 0")]
    public decimal Price { get; set; }

    public int CategoryId { get; set; }
    public DanhMucModel Category { get; set; } = null!;

    [Required]
    public string InstructorId { get; set; } = string.Empty;
    public NguoiDungModel Instructor { get; set; } = null!;

    public TrangThaiKhoaHocEnum Status { get; set; } = TrangThaiKhoaHocEnum.Draft;

    [StringLength(1000)]
    public string? RejectionReason { get; set; }

    public string? ReviewedByAdminId { get; set; }
    public NguoiDungModel? ReviewedByAdmin { get; set; }
    public DateTime? ReviewedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ChuongHocModel> Chapters { get; set; } = new List<ChuongHocModel>();
    public ICollection<GioHangModel> CartItems { get; set; } = new List<GioHangModel>();
    public ICollection<ChiTietDonHangModel> OrderItems { get; set; } = new List<ChiTietDonHangModel>();
    public ICollection<DangKyKhoaHocModel> Enrollments { get; set; } = new List<DangKyKhoaHocModel>();
    public ICollection<CauHoiModel> Questions { get; set; } = new List<CauHoiModel>();
    public ICollection<BaiKiemTraModel> Quizzes { get; set; } = new List<BaiKiemTraModel>();
    public ICollection<ChungChiModel> Certificates { get; set; } = new List<ChungChiModel>();
    public ICollection<DanhGiaKhoaHocModel> Reviews { get; set; } = new List<DanhGiaKhoaHocModel>();
    public ICollection<HoiDapKhoaHocModel> QnaQuestions { get; set; } = new List<HoiDapKhoaHocModel>();
}
