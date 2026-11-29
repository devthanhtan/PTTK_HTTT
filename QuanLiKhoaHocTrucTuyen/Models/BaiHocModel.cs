using System.ComponentModel.DataAnnotations;

namespace QuanLiKhoaHocTrucTuyen.Models;

public class BaiHocModel
{
    public int Id { get; set; }

    public int ChapterId { get; set; }
    public ChuongHocModel Chapter { get; set; } = null!;

    [Required(ErrorMessage = "Vui lòng nhập tên bài học")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    public LoaiBaiHocEnum LessonType { get; set; } = LoaiBaiHocEnum.Video;

    public int SortOrder { get; set; } = 1;

    public int DurationSeconds { get; set; }

    public bool IsFreePreview { get; set; }

    [StringLength(500)]
    public string? LocalVideoPath { get; set; }

    [StringLength(100)]
    public string? YoutubeVideoId { get; set; }

    public TrangThaiVideoEnum VideoStatus { get; set; } = TrangThaiVideoEnum.None;

    [StringLength(1000)]
    public string? VideoErrorMessage { get; set; }

    public string? ContentHtml { get; set; }

    public ICollection<TaiLieuDinhKemModel> Attachments { get; set; } = new List<TaiLieuDinhKemModel>();
    public ICollection<TienDoBaiHocModel> LessonProgresses { get; set; } = new List<TienDoBaiHocModel>();
    public ICollection<HoiDapKhoaHocModel> QnaQuestions { get; set; } = new List<HoiDapKhoaHocModel>();
}
