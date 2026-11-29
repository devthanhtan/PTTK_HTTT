using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuanLiKhoaHocTrucTuyen.Models;

namespace QuanLiKhoaHocTrucTuyen.Data;

public class UngDungDbContext : IdentityDbContext<NguoiDungModel>
{
    public UngDungDbContext(DbContextOptions<UngDungDbContext> options)
        : base(options)
    {
    }

    public DbSet<YeuCauGiangVienModel> InstructorRequests => Set<YeuCauGiangVienModel>();
    public DbSet<DanhMucModel> Categories => Set<DanhMucModel>();
    public DbSet<KhoaHocModel> Courses => Set<KhoaHocModel>();
    public DbSet<ChuongHocModel> Chapters => Set<ChuongHocModel>();
    public DbSet<BaiHocModel> Lessons => Set<BaiHocModel>();
    public DbSet<TaiLieuDinhKemModel> Attachments => Set<TaiLieuDinhKemModel>();
    public DbSet<GioHangModel> CartItems => Set<GioHangModel>();
    public DbSet<DonHangModel> Orders => Set<DonHangModel>();
    public DbSet<ChiTietDonHangModel> OrderItems => Set<ChiTietDonHangModel>();
    public DbSet<GiaoDichThanhToanModel> Transactions => Set<GiaoDichThanhToanModel>();
    public DbSet<DangKyKhoaHocModel> Enrollments => Set<DangKyKhoaHocModel>();
    public DbSet<TienDoBaiHocModel> LessonProgresses => Set<TienDoBaiHocModel>();
    public DbSet<CauHoiModel> Questions => Set<CauHoiModel>();
    public DbSet<BaiKiemTraModel> Quizzes => Set<BaiKiemTraModel>();
    public DbSet<CauHoiBaiKiemTraModel> QuizQuestions => Set<CauHoiBaiKiemTraModel>();
    public DbSet<LuotLamBaiModel> QuizAttempts => Set<LuotLamBaiModel>();
    public DbSet<ChungChiModel> Certificates => Set<ChungChiModel>();
    public DbSet<DanhGiaKhoaHocModel> Reviews => Set<DanhGiaKhoaHocModel>();
    public DbSet<CauHinhHoaHongModel> CommissionConfigs => Set<CauHinhHoaHongModel>();
    public DbSet<ThongBaoModel> Notifications => Set<ThongBaoModel>();
    public DbSet<HoiDapKhoaHocModel> CourseQuestions => Set<HoiDapKhoaHocModel>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Đặt tên 7 bảng ASP.NET Core Identity bằng tiếng Việt
        builder.Entity<NguoiDungModel>().ToTable("NguoiDung");
        builder.Entity<IdentityRole>().ToTable("VaiTro");
        builder.Entity<IdentityUserRole<string>>().ToTable("NguoiDungVaiTro");
        builder.Entity<IdentityUserClaim<string>>().ToTable("QuyenNguoiDung");
        builder.Entity<IdentityUserLogin<string>>().ToTable("DangNhapNgoai");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("QuyenVaiTro");
        builder.Entity<IdentityUserToken<string>>().ToTable("TokenNguoiDung");

        // Đặt tên 21 bảng nghiệp vụ bằng tiếng Việt và cấu hình quan hệ
        builder.Entity<YeuCauGiangVienModel>(e =>
        {
            e.ToTable("YeuCauGiangVien");

            e.HasOne(x => x.User)
                .WithMany(u => u.InstructorRequests)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.ReviewedByAdmin)
                .WithMany()
                .HasForeignKey(x => x.ReviewedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<DanhMucModel>(e =>
        {
            e.ToTable("DanhMuc");
            e.HasIndex(x => x.Slug).IsUnique();
        });

        builder.Entity<KhoaHocModel>(e =>
        {
            e.ToTable("KhoaHoc");
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Price).HasColumnType("decimal(18,2)");

            e.HasOne(x => x.Category)
                .WithMany(c => c.Courses)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Instructor)
                .WithMany(u => u.CoursesTeaching)
                .HasForeignKey(x => x.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.ReviewedByAdmin)
                .WithMany()
                .HasForeignKey(x => x.ReviewedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ChuongHocModel>(e =>
        {
            e.ToTable("ChuongHoc");

            e.HasOne(x => x.Course)
                .WithMany(c => c.Chapters)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<BaiHocModel>(e =>
        {
            e.ToTable("BaiHoc");

            e.HasOne(x => x.Chapter)
                .WithMany(c => c.Lessons)
                .HasForeignKey(x => x.ChapterId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<TaiLieuDinhKemModel>(e =>
        {
            e.ToTable("TaiLieuDinhKem");

            e.HasOne(x => x.Lesson)
                .WithMany(l => l.Attachments)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<GioHangModel>(e =>
        {
            e.ToTable("GioHang");
            e.HasIndex(x => new { x.UserId, x.CourseId }).IsUnique();

            e.HasOne(x => x.User)
                .WithMany(u => u.CartItems)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Course)
                .WithMany(c => c.CartItems)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<DonHangModel>(e =>
        {
            e.ToTable("DonHang");
            e.HasIndex(x => x.OrderCode).IsUnique();
            e.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");

            e.HasOne(x => x.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ChiTietDonHangModel>(e =>
        {
            e.ToTable("ChiTietDonHang");
            e.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
            e.Property(x => x.CommissionRatePercent).HasColumnType("decimal(5,2)");
            e.Property(x => x.PlatformAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.InstructorAmount).HasColumnType("decimal(18,2)");

            e.HasOne(x => x.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Course)
                .WithMany(c => c.OrderItems)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<GiaoDichThanhToanModel>(e =>
        {
            e.ToTable("GiaoDichThanhToan");
            e.Property(x => x.Amount).HasColumnType("decimal(18,2)");

            e.HasOne(x => x.Order)
                .WithMany(o => o.Transactions)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<DangKyKhoaHocModel>(e =>
        {
            e.ToTable("DangKyKhoaHoc");
            e.HasIndex(x => new { x.UserId, x.CourseId }).IsUnique();
            e.Property(x => x.ProgressPercent).HasColumnType("decimal(5,2)");

            e.HasOne(x => x.User)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Order)
                .WithMany()
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<TienDoBaiHocModel>(e =>
        {
            e.ToTable("TienDoBaiHoc");
            e.HasIndex(x => new { x.EnrollmentId, x.LessonId }).IsUnique();

            e.HasOne(x => x.Enrollment)
                .WithMany(en => en.LessonProgresses)
                .HasForeignKey(x => x.EnrollmentId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Lesson)
                .WithMany(l => l.LessonProgresses)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<CauHoiModel>(e =>
        {
            e.ToTable("NganHangCauHoi");

            e.HasOne(x => x.Course)
                .WithMany(c => c.Questions)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<BaiKiemTraModel>(e =>
        {
            e.ToTable("BaiKiemTra");

            e.HasOne(x => x.Course)
                .WithMany(c => c.Quizzes)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Chapter)
                .WithMany(c => c.Quizzes)
                .HasForeignKey(x => x.ChapterId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<CauHoiBaiKiemTraModel>(e =>
        {
            e.ToTable("CauHoiBaiKiemTra");
            e.HasKey(x => new { x.QuizId, x.QuestionId });

            e.HasOne(x => x.Quiz)
                .WithMany(q => q.QuizQuestions)
                .HasForeignKey(x => x.QuizId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Question)
                .WithMany(q => q.QuizQuestions)
                .HasForeignKey(x => x.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<LuotLamBaiModel>(e =>
        {
            e.ToTable("LuotLamBai");
            e.Property(x => x.ScorePercent).HasColumnType("decimal(5,2)");

            e.HasOne(x => x.Quiz)
                .WithMany(q => q.Attempts)
                .HasForeignKey(x => x.QuizId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.User)
                .WithMany(u => u.QuizAttempts)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ChungChiModel>(e =>
        {
            e.ToTable("ChungChi");
            e.HasIndex(x => x.Code).IsUnique();
            e.HasIndex(x => new { x.UserId, x.CourseId }).IsUnique();

            e.HasOne(x => x.User)
                .WithMany(u => u.Certificates)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Course)
                .WithMany(c => c.Certificates)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.QuizAttempt)
                .WithMany()
                .HasForeignKey(x => x.QuizAttemptId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<DanhGiaKhoaHocModel>(e =>
        {
            e.ToTable("DanhGiaKhoaHoc");
            e.HasIndex(x => new { x.UserId, x.CourseId }).IsUnique();

            e.HasOne(x => x.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Course)
                .WithMany(c => c.Reviews)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<CauHinhHoaHongModel>(e =>
        {
            e.ToTable("CauHinhHoaHong");
            e.Property(x => x.PlatformRatePercent).HasColumnType("decimal(5,2)");

            e.HasOne(x => x.UpdatedByAdmin)
                .WithMany()
                .HasForeignKey(x => x.UpdatedByAdminId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<ThongBaoModel>(e =>
        {
            e.ToTable("ThongBao");

            e.HasOne(x => x.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<HoiDapKhoaHocModel>(e =>
        {
            e.ToTable("HoiDapKhoaHoc");

            e.HasOne(x => x.Course)
                .WithMany(c => c.QnaQuestions)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Lesson)
                .WithMany(l => l.QnaQuestions)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.SetNull);

            e.HasOne(x => x.Student)
                .WithMany(u => u.AskedQuestions)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.AnsweredBy)
                .WithMany()
                .HasForeignKey(x => x.AnsweredById)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
