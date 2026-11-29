using System.ComponentModel.DataAnnotations;

namespace QuanLiKhoaHocTrucTuyen.Models;

public class HoiDapKhoaHocModel
{
    public int Id { get; set; }

    public int CourseId { get; set; }
    public KhoaHocModel Course { get; set; } = null!;

    public int? LessonId { get; set; }
    public BaiHocModel? Lesson { get; set; }

    [Required]
    public string StudentId { get; set; } = string.Empty;
    public NguoiDungModel Student { get; set; } = null!;

    [Required(ErrorMessage = "Vui lòng nhập nội dung câu hỏi")]
    [StringLength(2000)]
    public string QuestionText { get; set; } = string.Empty;

    [StringLength(4000)]
    public string? AnswerText { get; set; }

    public string? AnsweredById { get; set; }
    public NguoiDungModel? AnsweredBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? AnsweredAt { get; set; }
}
