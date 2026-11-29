using System.ComponentModel.DataAnnotations;
using QuanLiKhoaHocTrucTuyen.Models;
using QuanLiKhoaHocTrucTuyen.Services.Interfaces;

namespace QuanLiKhoaHocTrucTuyen.Areas.Admin.ViewModels;

public class DanhSachNguoiDungViewModel
{
    public string? Keyword { get; set; }
    public string? Role { get; set; }
    public List<TomTatNguoiDungDto> Users { get; set; } = new();
}

public class DanhSachYeuCauGiangVienViewModel
{
    public TrangThaiYeuCauGiangVienEnum? StatusFilter { get; set; }
    public List<YeuCauGiangVienModel> Requests { get; set; } = new();
}

public class TuChoiYeuCauInputModel
{
    public int RequestId { get; set; }

    [Required(ErrorMessage = "Bắt buộc nhập lý do từ chối.")]
    [StringLength(1000)]
    public string RejectionReason { get; set; } = string.Empty;
}

public class DanhSachKhoaHocQuanTriViewModel
{
    public TrangThaiKhoaHocEnum? StatusFilter { get; set; }
    public List<KhoaHocModel> Courses { get; set; } = new();
}

public class TuChoiKhoaHocInputModel
{
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Bắt buộc nhập lý do từ chối khóa học.")]
    [StringLength(1000)]
    public string RejectionReason { get; set; } = string.Empty;
}
