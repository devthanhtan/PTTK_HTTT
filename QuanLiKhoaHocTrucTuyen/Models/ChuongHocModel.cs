using System.ComponentModel.DataAnnotations;

namespace QuanLiKhoaHocTrucTuyen.Models;

public class ChuongHocModel
{
    public int Id { get; set; }

    public int CourseId { get; set; }
    public KhoaHocModel Course { get; set; } = null!;

    [Required(ErrorMessage = "Vui lòng nhập tên chương")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public int SortOrder { get; set; } = 1;

    public ICollection<BaiHocModel> Lessons { get; set; } = new List<BaiHocModel>();
    public ICollection<BaiKiemTraModel> Quizzes { get; set; } = new List<BaiKiemTraModel>();
}
