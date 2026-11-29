using QuanLiKhoaHocTrucTuyen.Models;

namespace QuanLiKhoaHocTrucTuyen.Services.Interfaces;

public interface ITaiVideoYouTubeService
{
    ValueTask EnqueueLessonUploadAsync(int lessonId, CancellationToken ct = default);
    Task<(bool Success, string? YoutubeVideoId, string? Error)> UploadVideoAsync(BaiHocModel lesson, CancellationToken ct = default);
}
