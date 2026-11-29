using Microsoft.Extensions.Options;
using QuanLiKhoaHocTrucTuyen.Models;
using QuanLiKhoaHocTrucTuyen.Options;
using QuanLiKhoaHocTrucTuyen.Services;

namespace QuanLiKhoaHocTrucTuyen.Tests;

public class CourseReviewAndCartRulesTests
{
    [Fact]
    public async Task SubmitForReview_BlocksWhenVideoNotReady()
    {
        using var db = HoTroKiemThuHelper.CreateInMemoryDb();
        db.Categories.Add(new DanhMucModel { Id = 1, Name = "Web", Slug = "web" });
        var course = new KhoaHocModel
        {
            Id = 1,
            Title = "Course 1",
            Slug = "c1",
            ShortDescription = "s",
            Description = "d",
            CategoryId = 1,
            InstructorId = "inst1",
            Status = TrangThaiKhoaHocEnum.Draft,
            Chapters =
            [
                new ChuongHocModel
                {
                    Id = 1,
                    Title = "Ch1",
                    SortOrder = 1,
                    Lessons =
                    [
                        new BaiHocModel { Id = 1, Title = "Video Processing", LessonType = LoaiBaiHocEnum.Video, VideoStatus = TrangThaiVideoEnum.Processing }
                    ]
                }
            ]
        };
        db.Courses.Add(course);
        await db.SaveChangesAsync();

        var env = new HoTroKiemThuHelper.FakeWebHostEnvironment();
        var svc = new QuanLyKhoaHocService(
            db,
            new LuuTruTepCucBoService(env),
            new HoTroKiemThuHelper.FakeYouTubeUploadService(),
            new ThongBaoService(db),
            Microsoft.Extensions.Options.Options.Create(new TinhNangHeThongOptions()));

        var (success, reasons) = await svc.SubmitForReviewAsync(1, "inst1");
        Assert.False(success);
        Assert.Contains(reasons, r => r.Contains("Video Processing"));
    }

    [Fact]
    public async Task AddToCart_BlocksAlreadyOwnedCourse()
    {
        using var db = HoTroKiemThuHelper.CreateInMemoryDb();
        db.Courses.Add(new KhoaHocModel { Id = 1, Title = "C1", Slug = "c1", ShortDescription = "s", Description = "d", InstructorId = "inst", Status = TrangThaiKhoaHocEnum.Approved });
        db.Enrollments.Add(new DangKyKhoaHocModel { UserId = "stu1", CourseId = 1 });
        await db.SaveChangesAsync();

        var cart = new GioHangService(db);
        var (success, error) = await cart.AddToCartAsync("stu1", 1);
        Assert.False(success);
        Assert.Contains("sở hữu", error);
    }
}
