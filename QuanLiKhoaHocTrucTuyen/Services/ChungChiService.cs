using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using QuanLiKhoaHocTrucTuyen.Data;
using QuanLiKhoaHocTrucTuyen.Models;
using QuanLiKhoaHocTrucTuyen.Services.Interfaces;
using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuanLiKhoaHocTrucTuyen.Services;

public class ChungChiService : IChungChiService
{
    private readonly UngDungDbContext _db;
    private readonly IWebHostEnvironment _env;
    private static bool _fontsRegistered;
    private static readonly object _fontLock = new();

    static ChungChiService()
    {
        QuestPDF.Settings.UseSystemFonts = true;
        QuestPDF.Settings.ThrowOnMissingFontFamilies = false;
    }

    public ChungChiService(UngDungDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
        EnsureCustomFontsRegistered();
    }

    private void EnsureCustomFontsRegistered()
    {
        if (_fontsRegistered) return;
        lock (_fontLock)
        {
            if (_fontsRegistered) return;
            var fontsDir = Path.Combine(_env.WebRootPath, "fonts");
            if (Directory.Exists(fontsDir))
            {
                foreach (var fontFile in Directory.GetFiles(fontsDir, "*.ttf"))
                {
                    using var stream = File.OpenRead(fontFile);
                    FontManager.RegisterFontFromStream(stream);
                }
            }
            _fontsRegistered = true;
        }
    }

    public async Task<ChungChiModel> IssueOrGetCertificateAsync(string userId, int courseId, int quizAttemptId, string baseUrl)
    {
        var existing = await _db.Certificates
            .Include(c => c.Course).ThenInclude(co => co.Instructor)
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.UserId == userId && c.CourseId == courseId);

        if (existing != null)
            return existing;

        var user = await _db.Users.FirstAsync(u => u.Id == userId);
        var course = await _db.Courses.Include(c => c.Instructor).FirstAsync(c => c.Id == courseId);

        var code = $"CERT-{DateTime.UtcNow:yyyy}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        var verifyUrl = $"{baseUrl.TrimEnd('/')}/ChungChi/Verify?code={code}";

        var cert = new ChungChiModel
        {
            Code = code,
            UserId = userId,
            CourseId = courseId,
            QuizAttemptId = quizAttemptId,
            HolderName = user.FullName,
            CourseTitle = course.Title,
            IssuedAt = DateTime.UtcNow,
            QrData = verifyUrl
        };

        var pdfBytes = BuildPdf(cert, course.Instructor.FullName);
        var certDir = Path.Combine(_env.WebRootPath, "uploads", "certificates");
        Directory.CreateDirectory(certDir);
        var pdfFileName = $"{code}.pdf";
        await File.WriteAllBytesAsync(Path.Combine(certDir, pdfFileName), pdfBytes);
        cert.PdfPath = $"/uploads/certificates/{pdfFileName}";

        _db.Certificates.Add(cert);
        await _db.SaveChangesAsync();
        return cert;
    }

    public async Task<ChungChiModel?> FindByCodeAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        return await _db.Certificates
            .Include(c => c.Course).ThenInclude(co => co.Instructor)
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Code == code.Trim());
    }

    public Task<byte[]> GeneratePdfBytesAsync(ChungChiModel certificate)
    {
        var instructorName = certificate.Course?.Instructor?.FullName ?? "Giảng viên HUIT Learning";
        var pdfBytes = BuildPdf(certificate, instructorName);
        return Task.FromResult(pdfBytes);
    }

    public byte[] GenerateQrPngBytes(string qrData)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(qrData, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(data);
        return qrCode.GetGraphic(8);
    }

    public static string ToUnsignedName(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        var normalized = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);
        foreach (var ch in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        }

        return sb.ToString()
            .Normalize(NormalizationForm.FormC)
            .Replace('đ', 'd')
            .Replace('Đ', 'D')
            .ToUpperInvariant();
    }

    private byte[] BuildPdf(ChungChiModel cert, string instructorName)
    {
        EnsureCustomFontsRegistered();

        var qrBytes = GenerateQrPngBytes(cert.QrData);
        var frameSvg = BuildBackgroundFrameSvg();
        var logoSvg = BuildLogoSvg();
        var sealSvg = BuildSealSvg();
        var signatureSvg = BuildSignatureSvg();

        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(0);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontFamily("Be Vietnam Pro").FontColor("#1F2937"));

                // Full-page chamfered orange frame & guilloché waves behind content (guaranteed 1 page)
                page.Background().Svg(frameSvg).FitArea();

                // Center ceremonial content
                page.Content().PaddingHorizontal(60).PaddingTop(36).Column(col =>
                {
                    // Top Brand Logo Lockup (Centered)
                    col.Item().AlignCenter().Height(46).Width(205).Svg(logoSvg).FitArea();

                    // Ceremonial Title: C E R T I F I C A T E (ASCII serif)
                    col.Item().PaddingTop(12).AlignCenter()
                        .Text("C E R T I F I C A T E")
                        .FontFamily("Georgia")
                        .FontSize(36)
                        .Bold()
                        .FontColor("#EA580C");

                    // Bilingual Certification Subtitle (Be Vietnam Pro -> 100% clean Vietnamese diacritics)
                    col.Item().PaddingTop(6).AlignCenter()
                        .Text("NỀN TẢNG HỌC TẬP SỐ HUIT LEARNING CHỨNG NHẬN")
                        .FontFamily("Be Vietnam Pro")
                        .FontSize(11)
                        .Bold()
                        .LetterSpacing(0.05f)
                        .FontColor("#374151");

                    col.Item().PaddingTop(2).AlignCenter()
                        .Text("THIS IS TO CERTIFY THAT")
                        .FontFamily("Be Vietnam Pro")
                        .FontSize(9.5f)
                        .SemiBold()
                        .LetterSpacing(0.10f)
                        .FontColor("#6B7280");

                    // Recipient Name: Elegant Vietnamese signature calligraphy (Corinthia)
                    col.Item().PaddingTop(8).AlignCenter()
                        .Text(cert.HolderName)
                        .FontFamily("Corinthia")
                        .FontSize(54)
                        .Bold()
                        .FontColor("#111827");

                    // Refined horizontal orange accent rule under recipient name
                    col.Item().PaddingTop(2).AlignCenter().Width(340).LineHorizontal(1.3f).LineColor("#F97316");

                    // Course Completion Line
                    col.Item().PaddingTop(14).AlignCenter()
                        .Text("ĐÃ HOÀN THÀNH KHÓA HỌC / HAS SUCCESSFULLY COMPLETED THE COURSE")
                        .FontFamily("Be Vietnam Pro")
                        .FontSize(9.8f)
                        .SemiBold()
                        .LetterSpacing(0.03f)
                        .FontColor("#374151");

                    // Course Title
                    col.Item().PaddingTop(7).AlignCenter().PaddingHorizontal(36)
                        .Text(cert.CourseTitle.ToUpperInvariant())
                        .FontFamily("Be Vietnam Pro")
                        .FontSize(15)
                        .Bold()
                        .FontColor("#EA580C")
                        .AlignCenter();

                    // Course & ChungChiModel Metadata Line
                    col.Item().PaddingTop(6).AlignCenter()
                        .Text($"KHÓA HỌC / COURSE ID: HL-{cert.CourseId:D3}   ·   SỐ CC / CERT. NO: {cert.Code}")
                        .FontFamily("Be Vietnam Pro")
                        .FontSize(9)
                        .FontColor("#4B5563");
                });

                // Bottom 3-Column Official Footer anchored cleanly inside the single A4 page
                page.Footer().PaddingHorizontal(60).PaddingBottom(40).Row(footer =>
                {
                    // Left Column: QR Code + Issue Details
                    footer.RelativeItem(4).AlignBottom().Row(leftRow =>
                    {
                        leftRow.ConstantItem(66).AlignBottom().Border(1).BorderColor("#FED7AA").Background(Colors.White).Padding(3)
                            .Image(qrBytes);

                        leftRow.ConstantItem(10);

                        leftRow.RelativeItem().AlignBottom().Column(meta =>
                        {
                            meta.Spacing(3);
                            meta.Item().Text($"SỐ CC / CER. NO: {cert.Code}")
                                .FontFamily("Be Vietnam Pro").FontSize(8.2f).Bold().FontColor("#1F2937");
                            meta.Item().Text($"NGÀY CẤP / DATE OF ISSUE: {cert.IssuedAt.ToLocalTime():dd/MM/yyyy}")
                                .FontFamily("Be Vietnam Pro").FontSize(8.2f).FontColor("#4B5563");
                            meta.Item().Text("ĐƠN VỊ CẤP / ISSUER: HUIT LEARNING")
                                .FontFamily("Be Vietnam Pro").FontSize(8.2f).FontColor("#4B5563");
                            meta.Item().PaddingTop(2).Text("Quét mã QR để xác thực trực tuyến")
                                .FontFamily("Be Vietnam Pro").FontSize(7.5f).SemiBold().FontColor("#EA580C");
                        });
                    });

                    // Center Column: Scalloped Orange Official Seal
                    footer.RelativeItem(3).AlignCenter().AlignBottom()
                        .Width(96).Height(96).Svg(sealSvg).FitArea();

                    // Right Column: Signature + Instructor Name
                    footer.RelativeItem(4).AlignBottom().Column(sign =>
                    {
                        sign.Item().AlignCenter().Width(130).Height(42).Svg(signatureSvg).FitArea();
                        sign.Item().PaddingTop(2).AlignCenter().Width(175).LineHorizontal(1f).LineColor("#EA580C");
                        sign.Item().PaddingTop(6).AlignCenter()
                            .Text(instructorName.ToUpperInvariant())
                            .FontFamily("Be Vietnam Pro")
                            .FontSize(10.2f)
                            .Bold()
                            .FontColor("#1F2937");
                        sign.Item().PaddingTop(2).AlignCenter()
                            .Text("GIẢNG VIÊN HƯỚNG DẪN / INSTRUCTOR")
                            .FontFamily("Be Vietnam Pro")
                            .FontSize(8f)
                            .LetterSpacing(0.04f)
                            .FontColor("#6B7280");
                    });
                });
            });
        });

        return doc.GeneratePdf();
    }

    private static string BuildBackgroundFrameSvg() => """
        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 842 595" width="842" height="595">
          <rect width="842" height="595" fill="#FFFFFF"/>

          <!-- Sweeping bottom guilloché security waves in warm orange -->
          <g fill="none" stroke-linecap="round">
            <path d="M 18 572 C 180 545, 310 568, 440 465 C 540 385, 610 470, 695 535 C 745 572, 795 540, 828 498" stroke="#FDBA74" stroke-width="0.9" opacity="0.55"/>
            <path d="M 18 566 C 185 537, 318 560, 446 458 C 544 378, 616 463, 702 528 C 750 565, 798 532, 828 490" stroke="#FB923C" stroke-width="0.85" opacity="0.5"/>
            <path d="M 18 560 C 190 529, 326 552, 452 451 C 548 371, 622 456, 709 521 C 755 558, 801 524, 828 482" stroke="#F97316" stroke-width="0.8" opacity="0.42"/>
            <path d="M 18 554 C 195 521, 334 544, 458 444 C 552 364, 628 449, 716 514 C 760 551, 804 516, 828 474" stroke="#FDBA74" stroke-width="0.8" opacity="0.45"/>
            <path d="M 18 548 C 200 513, 342 536, 464 437 C 556 357, 634 442, 723 507 C 765 544, 807 508, 828 466" stroke="#FB923C" stroke-width="0.75" opacity="0.38"/>
            <path d="M 18 578 C 172 553, 302 576, 434 472 C 536 392, 604 477, 688 542 C 740 579, 792 548, 828 506" stroke="#FED7AA" stroke-width="0.95" opacity="0.65"/>
            <path d="M 18 584 C 165 561, 294 584, 428 479 C 532 399, 598 484, 681 549 C 735 586, 789 556, 828 514" stroke="#FDBA74" stroke-width="0.85" opacity="0.5"/>
            <path d="M 18 542 C 208 505, 350 528, 470 430 C 560 350, 640 435, 730 500 C 770 537, 810 500, 828 458" stroke="#EA580C" stroke-width="0.65" opacity="0.28"/>
            <path d="M 18 536 C 216 497, 358 520, 476 423 C 564 343, 646 428, 737 493 C 775 530, 813 492, 828 450" stroke="#F97316" stroke-width="0.6" opacity="0.24"/>
            <path d="M 18 530 C 224 489, 366 512, 482 416 C 568 336, 652 421, 744 486 C 780 523, 816 484, 828 442" stroke="#FDBA74" stroke-width="0.55" opacity="0.22"/>
            <!-- Secondary counter-wave -->
            <path d="M 18 505 C 160 560, 295 495, 420 540 C 540 582, 685 520, 824 558" stroke="#FB923C" stroke-width="0.7" opacity="0.32"/>
            <path d="M 18 513 C 168 568, 303 503, 428 548 C 548 590, 693 528, 824 566" stroke="#FDBA74" stroke-width="0.7" opacity="0.35"/>
            <path d="M 18 521 C 176 576, 311 511, 436 556 C 556 594, 701 536, 824 574" stroke="#EA580C" stroke-width="0.6" opacity="0.24"/>
          </g>

          <!-- Outer crisp orange rectangle -->
          <rect x="26" y="24" width="790" height="547" fill="none" stroke="#EA580C" stroke-width="1.35"/>

          <!-- Inner chamfered octagonal ceremonial frame (matching reference template) -->
          <polygon points="56,16 786,16 826,56 826,539 786,579 56,579 16,539 16,56"
                   fill="none" stroke="#EA580C" stroke-width="1.8"/>
          <polygon points="60,21 782,21 821,60 821,535 782,574 60,574 21,535 21,60"
                   fill="none" stroke="#FB923C" stroke-width="0.75"/>
        </svg>
        """;

    private static string BuildLogoSvg() => """
        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 320 76">
          <defs>
            <linearGradient id="hlLogoGrad" x1="0" y1="0" x2="64" y2="64" gradientUnits="userSpaceOnUse">
              <stop offset="0%" stop-color="#FB923C"/>
              <stop offset="55%" stop-color="#F97316"/>
              <stop offset="100%" stop-color="#EA580C"/>
            </linearGradient>
          </defs>
          <rect x="6" y="6" width="64" height="64" rx="16" fill="url(#hlLogoGrad)"/>
          <polygon points="38,21 60,31 38,41 16,31" fill="#FFFFFF"/>
          <path d="M24 36.5V45.5C24 48.2 30.3 51 38 51C45.7 51 52 48.2 52 45.5V36.5L38 43L24 36.5Z" fill="#FFFFFF"/>
          <line x1="56" y1="33" x2="56" y2="47" stroke="#FFFFFF" stroke-width="2.6" stroke-linecap="round"/>
          <circle cx="56" cy="49.5" r="3.2" fill="#FFFFFF"/>
          <text x="84" y="42" font-family="Segoe UI" font-size="28" font-weight="bold" fill="#1F2937">HUIT</text>
          <text x="158" y="42" font-family="Segoe UI" font-size="28" font-weight="bold" fill="#EA580C">Learning</text>
          <text x="85" y="60" font-family="Segoe UI" font-size="11.5" font-weight="bold" fill="#64748B" letter-spacing="3.2">DIGITAL ACADEMY</text>
        </svg>
        """;

    private static string BuildSealSvg() => """
        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 140 140">
          <defs>
            <radialGradient id="sealOrange" cx="42%" cy="35%" r="65%">
              <stop offset="0%" stop-color="#F97316"/>
              <stop offset="65%" stop-color="#EA580C"/>
              <stop offset="100%" stop-color="#9A3412"/>
            </radialGradient>
          </defs>
          <!-- Scalloped outer wax rosette -->
          <path d="M70,6 L78,12 L88,8 L94,17 L105,16 L108,26 L119,29 L119,40 L128,46 L125,57 L133,65 L127,75 L132,85 L123,93 L125,104 L115,109 L113,120 L102,122 L97,132 L86,130 L78,137 L70,132 L62,137 L54,130 L43,132 L38,122 L27,120 L25,109 L15,104 L17,93 L8,85 L13,75 L7,65 L15,57 L12,46 L21,40 L21,29 L32,26 L35,16 L46,17 L52,8 L62,12 Z"
                fill="url(#sealOrange)" stroke="#C2410C" stroke-width="1.5"/>
          <circle cx="70" cy="70" r="48" fill="none" stroke="#FFFFFF" stroke-width="1.8" opacity="0.9"/>
          <circle cx="70" cy="70" r="42" fill="#FFFFFF" opacity="0.16"/>
          <circle cx="70" cy="70" r="40" fill="none" stroke="#FED7AA" stroke-width="1" stroke-dasharray="3,2.5"/>
          <text x="70" y="45" text-anchor="middle" font-family="Segoe UI" font-size="7.5" font-weight="bold" fill="#FFF7ED" letter-spacing="1.4">CERTIFIED</text>
          <text x="70" y="75" text-anchor="middle" font-family="Georgia" font-size="22" font-weight="bold" fill="#FFFFFF" letter-spacing="1.5">HUIT</text>
          <text x="70" y="91" text-anchor="middle" font-family="Segoe UI" font-size="8.5" font-weight="bold" fill="#FFEDD5" letter-spacing="2">LEARNING</text>
          <polygon points="56,99 57.3,102 60.5,102.2 58,104.2 58.8,107.3 56,105.6 53.2,107.3 54,104.2 51.5,102.2 54.7,102" fill="#FED7AA"/>
          <polygon points="70,98 71.5,101.6 75.3,101.8 72.3,104.2 73.3,107.8 70,105.8 66.7,107.8 67.7,104.2 64.7,101.8 68.5,101.6" fill="#FFFFFF"/>
          <polygon points="84,99 85.3,102 88.5,102.2 86,104.2 86.8,107.3 84,105.6 81.2,107.3 82,104.2 79.5,102.2 82.7,102" fill="#FED7AA"/>
        </svg>
        """;

    private static string BuildSignatureSvg() => """
        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 180 56" fill="none">
          <path d="M18 42 C 24 14, 34 10, 32 36 C 31 44, 42 18, 49 24 C 54 28, 44 43, 55 39 C 66 35, 68 20, 76 26 C 82 30, 74 42, 85 38 C 94 35, 98 16, 108 12 C 114 10, 102 44, 114 40 C 126 36, 134 28, 162 31"
                stroke="#1E293B" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M24 46 C 64 41, 112 40, 152 43"
                stroke="#EA580C" stroke-width="1.1" stroke-linecap="round" opacity="0.65"/>
        </svg>
        """;
}
