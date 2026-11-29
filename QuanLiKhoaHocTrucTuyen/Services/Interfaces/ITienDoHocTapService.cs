using QuanLiKhoaHocTrucTuyen.Models;

namespace QuanLiKhoaHocTrucTuyen.Services.Interfaces;

public record KetQuaCapNhatTienDoResult(
    bool Success,
    int WatchedSeconds,
    int LastPositionSeconds,
    bool LessonCompleted,
    decimal CourseProgressPercent,
    int CompletedLessons,
    int TotalLessons,
    bool FinalExamUnlocked,
    string? Error = null);

public interface ITienDoHocTapService
{
    Task<DangKyKhoaHocModel?> GetEnrollmentWithCourseAsync(string userId, int courseId);
    Task<KetQuaCapNhatTienDoResult> RecordWatchProgressAsync(string userId, int lessonId, int deltaWatchedSeconds, int currentPositionSeconds);
    Task<KetQuaCapNhatTienDoResult> MarkDocumentLessonCompletedAsync(string userId, int lessonId);
    Task<(bool Success, string? Error)> AskQuestionAsync(string userId, int courseId, int? lessonId, string questionText);
    bool IsVideoCompletionReached(int watchedSeconds, int durationSeconds);
}
