using System.Threading.Channels;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using QuanLiKhoaHocTrucTuyen.Data;
using QuanLiKhoaHocTrucTuyen.Models;
using QuanLiKhoaHocTrucTuyen.Options;
using QuanLiKhoaHocTrucTuyen.Services;
using QuanLiKhoaHocTrucTuyen.Services.Interfaces;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;
QuestPDF.Settings.UseSystemFonts = true;
QuestPDF.Settings.ThrowOnMissingFontFamilies = false;

// Strongly-typed configuration options
builder.Services.Configure<TinhNangHeThongOptions>(builder.Configuration.GetSection("AppFeatures"));
builder.Services.Configure<CauHinhSmtpOptions>(builder.Configuration.GetSection("Smtp"));
builder.Services.Configure<CauHinhYouTubeOptions>(builder.Configuration.GetSection("YouTube"));
builder.Services.Configure<CauHinhVnpayOptions>(builder.Configuration.GetSection("Vnpay"));
builder.Services.Configure<CauHinhMomoOptions>(builder.Configuration.GetSection("Momo"));

// Database Context (EF Core 8 + SQL Server LocalDB)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Không tìm thấy chuỗi kết nối 'DefaultConnection'.");

builder.Services.AddDbContext<UngDungDbContext>(options =>
    options.UseSqlServer(connectionString));

// ASP.NET Core Identity with Individual Accounts & Roles
builder.Services.AddIdentity<NguoiDungModel, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.User.RequireUniqueEmail = true;

        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;

        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddEntityFrameworkStores<UngDungDbContext>()
    .AddDefaultTokenProviders()
    .AddDefaultUI();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.FromMinutes(1);
});

// Large upload limit for video lessons
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 157_286_400; // 150 MB
});

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddHttpClient();
builder.Services.AddMemoryCache();

// Application Services (DI)
builder.Services.AddSingleton<IMaOtpEmailService, MaOtpEmailService>();
builder.Services.AddTransient<GuiEmailMailKitService>();
builder.Services.AddTransient<IEmailSender>(sp => sp.GetRequiredService<GuiEmailMailKitService>());
builder.Services.AddTransient<IGuiEmailService>(sp => sp.GetRequiredService<GuiEmailMailKitService>());

builder.Services.AddSingleton(Channel.CreateUnbounded<int>());
builder.Services.AddScoped<ILuuTruTepService, LuuTruTepCucBoService>();
builder.Services.AddScoped<IThongBaoService, ThongBaoService>();
builder.Services.AddScoped<IYeuCauGiangVienService, YeuCauGiangVienService>();
builder.Services.AddScoped<IQuanLyNguoiDungService, QuanLyNguoiDungService>();
builder.Services.AddScoped<ITaiVideoYouTubeService, TaiVideoYouTubeService>();
builder.Services.AddScoped<IQuanLyKhoaHocService, QuanLyKhoaHocService>();
builder.Services.AddScoped<IDanhMucKhoaHocService, DanhMucKhoaHocService>();
builder.Services.AddScoped<IGioHangService, GioHangService>();
builder.Services.AddScoped<ICongThanhToanService, CongThanhToanService>();
builder.Services.AddScoped<ITienDoHocTapService, TienDoHocTapService>();
builder.Services.AddScoped<INhapCauHoiService, NhapCauHoiService>();
builder.Services.AddScoped<IChungChiService, ChungChiService>();
builder.Services.AddScoped<IBaiKiemTraService, BaiKiemTraService>();
builder.Services.AddScoped<IDanhGiaService, DanhGiaService>();
builder.Services.AddScoped<IBaoCaoService, BaoCaoService>();
builder.Services.AddHostedService<TaiVideoNenWorker>();

var app = builder.Build();

// Apply migrations and seed initial sample data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UngDungDbContext>();
    await db.Database.MigrateAsync();
}
await DuLieuMau.InitializeAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/TrangChu/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=BangDieuKhien}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=TrangChu}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
