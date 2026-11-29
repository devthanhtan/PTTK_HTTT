# HUIT Learning — Hệ thống Bán và Học Khóa Học Trực Tuyến (ASP.NET Core 8 MVC)

**HUIT Learning** là nền tảng thương mại khóa học trực tuyến & hệ thống quản lý học tập (**Online Course Marketplace & LMS**) xây dựng trên **ASP.NET Core 8.0 MVC**, **Entity Framework Core 8 (Code First)**, **SQL Server** và **ASP.NET Core Identity**.

Giao diện phiên bản v2 theo phong cách **Editorial Bento & Glass** tối ưu đa thiết bị (Desktop, Tablet, Mobile), tích hợp **Three.js 3D Orbital Astrolabe**, **Lenis Smooth Scroll + GSAP ScrollTrigger**, **View Transitions API**, **phòng thi tập trung riêng biệt**, **xác thực OTP 6 chữ số qua email** và **cấp chứng chỉ PDF tích hợp mã QR**.

---

## 1. Công nghệ sử dụng

| Lớp | Công nghệ / Thư viện |
|---|---|
| **Backend** | ASP.NET Core 8.0 MVC & Razor Pages (Areas: `Student`, `Instructor`, `Admin`, `Identity`) |
| **ORM & CSDL** | Entity Framework Core 8.0 (`Code First`), SQL Server / SQL Server LocalDB (28 bảng đặt tên tiếng Việt) |
| **Xác thực & Phân quyền** | ASP.NET Core Identity (3 vai trò: `Admin`, `Instructor`, `Student` trong `VaiTroHeThong`) + Xác thực kích hoạt OTP 6 chữ số (`MaOtpEmailService`) |
| **Giao diện & Hiệu ứng** | Bootstrap 5, Bootstrap Icons, `Be Vietnam Pro`, `Corinthia` & `JetBrains Mono`, Three.js 3D Hero, Lenis Smooth Scroll, GSAP ScrollTrigger, View Transitions API, Chart.js |
| **Tiện ích nghiệp vụ** | **QuestPDF** (xuất chứng chỉ PDF cam–trắng chuẩn in kèm font Việt hóa), **QRCoder** (mã QR tra cứu công khai), **ClosedXML** (import ngân hàng câu hỏi Excel / xuất báo cáo Excel `.xlsx` & CSV theo Tháng/Năm), **MailKit** (SMTP Gmail), **Google.Apis.YouTube.v3** (upload video bài giảng dạng Unlisted) |
| **Kiểm thử & CI/CD** | xUnit (`QuanLiKhoaHocTrucTuyen.Tests`), GitHub Actions tự động triển khai lên hosting Somee |

---

## 2. Chức năng chi tiết theo từng vai trò

### 2.1. Khách vãng lai (Guest)
- **Trang chủ & Khám phá**: Hero 3D tương tác (Three.js), tìm kiếm nhanh theo từ khóa, lọc chuyên ngành, xem khóa học nổi bật và khóa học mới nhất.
- **Danh mục & Chi tiết khóa học**: Lọc đa tiêu chí (danh mục, trình độ, khoảng giá, sắp xếp), xem đề cương chi tiết, **học thử miễn phí** các bài giảng preview, xem đánh giá và hồ sơ giảng viên.
- **Đăng ký & Xác thực tài khoản**: Kiểm tra trùng email & chính sách mật khẩu trực tiếp theo thời gian thực, gửi **mã xác thực OTP 6 chữ số** về email (có hiệu lực 10 phút, chống spam gửi lại 60 giây, khóa sau 5 lần nhập sai) để kích hoạt tài khoản.
- **Tra cứu chứng chỉ công khai**: Tra cứu tính hợp lệ của chứng chỉ qua mã định danh hoặc quét mã QR (`/ChungChi/Verify`).

### 2.2. Học viên (Student — Area `Student`)
- **Giỏ hàng & Thanh toán**: Tự động ẩn khóa học đã sở hữu khỏi trang trưng bày & tìm kiếm đối với tài khoản đó; hỗ trợ thanh toán **VNPAY** (2 phương thức: *VNPAY-QR* & *Thẻ nội địa / tài khoản ngân hàng* + xác thực OTP, ký HMAC-SHA512), **MoMo** (HMAC-SHA256) với cơ chế chống xử lý trùng (idempotent) và lịch sử đơn hàng 2 trạng thái gọn gàng (*Đã mua* / *Đã hủy*).
- **Phòng học trực tuyến (Cinema Learning Theater)**: Xem bài giảng Video (YouTube / HTML5) có **chống tua và theo dõi tiến độ theo thời gian thực** (hoàn thành bài video khi đạt ≥ 90% thời lượng), đọc bài giảng Tài liệu, tải tệp đính kèm, đặt câu hỏi Hỏi–Đáp (Q&A) theo bài học.
- **Phòng kiểm tra & Thi tập trung riêng biệt**: Giao diện phòng thi độc lập (`_ExamLayout.cshtml`, ẩn hoàn toàn thanh điều hướng gây xao nhãng), đồng hồ đếm ngược tự động nộp bài khi hết giờ, bảng điều hướng câu hỏi, đánh dấu câu cần xem lại, hộp thoại xác nhận nộp bài/thoát phòng thi và xem lại đáp án + lời giải chi tiết.
- **Chứng chỉ điện tử & Đánh giá**:
  - Tự động mở khóa bài thi cuối khóa khi tiến độ học đạt **100%**.
  - Tự động cấp **chứng chỉ PDF có mã QR** khi thi đạt điểm chuẩn.
  - Đánh giá & xếp hạng khóa học khi tiến độ học đạt **≥ 50%**.
- **Đăng ký trở thành Giảng viên**: Nộp hồ sơ chuyên môn kèm CV và bằng cấp để Admin xét duyệt.

### 2.3. Giảng viên (Instructor — Area `Instructor`)
- **Dashboard thống kê**: Theo dõi doanh thu thực nhận, số lượng học viên đăng ký và biểu đồ tăng trưởng theo khóa học.
- **Xây dựng khóa học & Giáo trình**: Tạo/sửa khóa học (tự tải ảnh bìa, đặt giá, trình độ), quản lý Chương học & Bài học (Video upload nền lên YouTube dạng *Unlisted* hoặc bài giảng Tài liệu kèm tệp đính kèm), gửi duyệt khóa học lên Quản trị viên.
- **Ngân hàng câu hỏi & Bài kiểm tra (Master–Detail 2 cột)**: Cột trái chọn nhanh khóa học (có ảnh bìa, tìm nhanh và đếm số câu hỏi/đề thi), tạo câu hỏi thủ công hoặc **nhập hàng loạt từ file Excel (`.xlsx`)**, thiết lập bài kiểm tra theo chương hoặc bài thi cuối khóa (thời gian, điểm đạt, số lượt thi tối đa).
- **Giải đáp Q&A**: Trả lời trực tiếp câu hỏi của học viên theo từng bài học.

### 2.4. Quản trị viên (Admin — Area `Admin`)
- **Dashboard tổng quan & Xuất báo cáo**: Thống kê GMV, doanh thu hoa hồng nền tảng, tăng trưởng người dùng/khóa học (Chart.js) và **xuất báo cáo theo Tháng / Năm** định dạng **Excel (`.xlsx` — 2 sheet)** hoặc **CSV UTF-8**.
- **Kiểm duyệt khóa học**: Xem chi tiết đề cương/video bài giảng, phê duyệt xuất bản hoặc từ chối kèm lý do.
- **Duyệt hồ sơ Giảng viên**: Xem CV/chứng chỉ và phê duyệt cấp quyền `Instructor` cho học viên.
- **Quản lý Người dùng, Đánh giá & Hoa hồng**: Khóa/mở khóa tài khoản, kiểm duyệt/ẩn đánh giá vi phạm, cấu hình tỷ lệ chiết khấu hoa hồng nền tảng / giảng viên.

---

## 3. Hướng dẫn cài đặt & sử dụng

### 3.1. Yêu cầu môi trường
- **.NET 8 SDK** (hoặc Visual Studio 2022 bản 17.13+ / VS 2026)
- **SQL Server Express LocalDB** (`(localdb)\mssqllocaldb`) hoặc SQL Server

### 3.2. Các bước khởi chạy trên máy Local
1. **Mở Solution**: Mở file `QuanLiKhoaHocTrucTuyen.slnx` bằng Visual Studio (hoặc mở thư mục `QuanLiKhoaHocTrucTuyen` bằng terminal).
2. **Khởi tạo / Cập nhật cơ sở dữ liệu**:
   ```powershell
   dotnet tool restore
   dotnet tool run dotnet-ef database update --project QuanLiKhoaHocTrucTuyen
   ```
   *(Hoặc trong Package Manager Console của Visual Studio chạy: `Update-Database`)*
3. **Chạy ứng dụng**: Nhấn **F5** trong Visual Studio hoặc chạy:
   ```powershell
   dotnet run --project QuanLiKhoaHocTrucTuyen/QuanLiKhoaHocTrucTuyen.csproj
   ```
   Hệ thống sẽ tự động áp dụng Migration (`MigrateAsync`) và tạo dữ liệu mẫu (`DuLieuMau.InitializeAsync`) ở lần khởi chạy đầu tiên.

### 3.3. Tài khoản mẫu & Kịch bản kiểm thử được khởi tạo sẵn

| Vai trò | Họ tên | Email đăng nhập | Mật khẩu | Dữ liệu mẫu sẵn có |
|---|---|---|---|---|
| **Quản trị viên (Admin)** | Quản Trị Viên HUIT Learning | `admin@eduspark.vn` | `Admin12345` | Toàn quyền quản trị, duyệt khóa học, duyệt giảng viên, xuất báo cáo Excel/CSV theo Tháng/Năm |
| **Giảng viên (Instructor)** | ThS. Nguyễn Minh Khôi | `instructor@eduspark.vn` | `Instructor12345` | Sở hữu 6 khóa học mẫu, ngân hàng câu hỏi, bài kiểm tra cuối khóa & câu hỏi Q&A |
| **Học viên (Tổng hợp)** | Trần Bảo Ngọc | `student@eduspark.vn` | `Student12345` | Kết hợp: Khóa 1 sẵn sàng thi cuối khóa (100%) + Khóa 2 đã cấp chứng chỉ `CERT-2026-HUIT0001` |
| **Học viên mới tạo** | Phạm Gia Huy | `student.new@eduspark.vn` | `Student12345` | **Chưa làm gì** (0 khóa học, 0 giỏ hàng, 0 đơn hàng, 0 chứng chỉ) — dùng test luồng mua & học từ đầu |
| **Học viên đủ điều kiện thi** | Nguyễn Thảo Vy | `student.exam@eduspark.vn` | `Student12345` | Đã học xong **100%** cả Khóa 1 & Khóa 2, chưa thi — vào phòng thi cuối khóa lấy chứng chỉ ngay |
| **Học viên đã có chứng chỉ** | Đặng Quốc Đạt | `student.certified@eduspark.vn` | `Student12345` | Đã thi đạt cả Khóa 1 (gồm lịch sử 1 lần chưa đạt + 1 lần đạt `100%`) & Khóa 2, sở hữu `CERT-2026-HUIT0002` và `CERT-2026-HUIT0003` |
| **Ứng viên Giảng viên** | Lê Hoàng Nam | `applicant@eduspark.vn` | `Student12345` | Có sẵn hồ sơ đăng ký nâng cấp Giảng viên đang ở trạng thái *Chờ duyệt* |

#### Gợi ý đáp án & mã tra cứu nhanh
- **Đáp án Bài thi cuối khóa Khóa 1** (*ASP.NET Core 8 MVC Thực Chiến* — 3 câu): `A`, `B`, `A`.
- **Đáp án Bài thi cuối khóa Khóa 2** (*Thiết Kế Responsive Bootstrap 5* — 2 câu): `B`, `C`.
- **Mã chứng chỉ hợp lệ để tra cứu tại `/ChungChi/Verify`:** `CERT-2026-HUIT0001` (Trần Bảo Ngọc), `CERT-2026-HUIT0002` & `CERT-2026-HUIT0003` (Đặng Quốc Đạt).

### 3.4. Chế độ nội bộ & Cấu hình dịch vụ ngoài (User Secrets)
Mặc định `appsettings.json` bật `"AppFeatures:UseMockServices": true` để chạy đầy đủ mọi luồng mà không cần API key. Khi cần kích hoạt dịch vụ thật trên máy local, dùng **User Secrets** (không commit lên Git):

```powershell
# Tắt chế độ giả lập để gọi VNPAY / MoMo / YouTube thật
dotnet user-secrets set "AppFeatures:UseMockServices" "false" --project QuanLiKhoaHocTrucTuyen

# Gmail SMTP gửi mã OTP 6 số thật (dùng Google App Password 16 ký tự)
dotnet user-secrets set "Smtp:Host" "smtp.gmail.com" --project QuanLiKhoaHocTrucTuyen
dotnet user-secrets set "Smtp:Port" "587" --project QuanLiKhoaHocTrucTuyen
dotnet user-secrets set "Smtp:EnableSsl" "true" --project QuanLiKhoaHocTrucTuyen
dotnet user-secrets set "Smtp:UserName" "<YOUR_GMAIL>" --project QuanLiKhoaHocTrucTuyen
dotnet user-secrets set "Smtp:Password" "<GMAIL_APP_PASSWORD>" --project QuanLiKhoaHocTrucTuyen
dotnet user-secrets set "Smtp:FromEmail" "<YOUR_GMAIL>" --project QuanLiKhoaHocTrucTuyen

# VNPAY Sandbox
dotnet user-secrets set "Vnpay:TmnCode" "<TMN_CODE>" --project QuanLiKhoaHocTrucTuyen
dotnet user-secrets set "Vnpay:HashSecret" "<HASH_SECRET>" --project QuanLiKhoaHocTrucTuyen
dotnet user-secrets set "Vnpay:BaseUrl" "https://sandbox.vnpaytest.vn/paymentv2/vpcpay.html" --project QuanLiKhoaHocTrucTuyen

# YouTube Data API v3 (upload video Unlisted)
dotnet user-secrets set "YouTube:ClientId" "<YT_CLIENT_ID>" --project QuanLiKhoaHocTrucTuyen
dotnet user-secrets set "YouTube:ClientSecret" "<YT_CLIENT_SECRET>" --project QuanLiKhoaHocTrucTuyen
dotnet user-secrets set "YouTube:RefreshToken" "<YT_REFRESH_TOKEN>" --project QuanLiKhoaHocTrucTuyen
```

### 3.5. Triển khai Hosting Somee (CI/CD GitHub Actions)
Workflow `.github/workflows/deploy-somee.yml` tự động build và deploy qua FTP lên Somee mỗi khi push lên nhánh `main` với 4 GitHub Secrets:
- `SOMEE_FTP_SERVER`, `SOMEE_FTP_USERNAME`, `SOMEE_FTP_PASSWORD`, `PROD_CONNECTION_STRING`.

### 3.6. Chạy Unit Tests (xUnit)
```powershell
dotnet test QuanLiKhoaHocTrucTuyen.slnx
```

---

## 4. Cấu trúc Cơ sở dữ liệu (28 bảng tiếng Việt)

Cơ sở dữ liệu SQL Server được thiết kế theo mô hình **EF Core Code First** trong `Data/UngDungDbContext.cs`, gồm **28 bảng đặt tên tiếng Việt** chia làm **4 phân hệ chính**.

### 4.1. Sơ đồ quan hệ thực thể cốt lõi (ERD)

```mermaid
erDiagram
    NguoiDung ||--o{ KhoaHoc : "giang_day"
    NguoiDung ||--o{ YeuCauGiangVien : "gui_ho_so"
    NguoiDung ||--o{ GioHang : "them_vao"
    NguoiDung ||--o{ DonHang : "dat_mua"
    NguoiDung ||--o{ DangKyKhoaHoc : "so_huu"
    NguoiDung ||--o{ LuotLamBai : "thuc_hien"
    NguoiDung ||--o{ ChungChi : "duoc_cap"
    NguoiDung ||--o{ DanhGiaKhoaHoc : "viet"
    NguoiDung ||--o{ ThongBao : "nhan"
    NguoiDung ||--o{ HoiDapKhoaHoc : "dat_cau_hoi"

    DanhMuc ||--o{ KhoaHoc : "phan_loai"
    KhoaHoc ||--o{ ChuongHoc : "gom_co"
    ChuongHoc ||--o{ BaiHoc : "chua"
    BaiHoc ||--o{ TaiLieuDinhKem : "dinh_kem"

    DonHang ||--o{ ChiTietDonHang : "bao_gom"
    DonHang ||--o{ GiaoDichThanhToan : "ghi_nhan"
    KhoaHoc ||--o{ ChiTietDonHang : "duoc_mua"

    DangKyKhoaHoc ||--o{ TienDoBaiHoc : "theo_doi"
    BaiHoc ||--o{ TienDoBaiHoc : "tien_do"

    KhoaHoc ||--o{ NganHangCauHoi : "chua"
    KhoaHoc ||--o{ BaiKiemTra : "co"
    ChuongHoc ||--o{ BaiKiemTra : "gan_voi"
    BaiKiemTra ||--o{ CauHoiBaiKiemTra : "gom"
    NganHangCauHoi ||--o{ CauHoiBaiKiemTra : "thuoc"
    BaiKiemTra ||--o{ LuotLamBai : "lich_su"
    LuotLamBai ||--o| ChungChi : "xac_nhan_dat"
```

### 4.2. Chi tiết 28 bảng dữ liệu

#### Nhóm 1: Tài khoản & Phân quyền (ASP.NET Core Identity — 7 bảng)
| Tên bảng SQL | Entity C# (`Models/`) | Mô tả chức năng |
|---|---|---|
| `NguoiDung` | `NguoiDungModel` | Thông tin người dùng (`Id`, `Email`, `FullName`, `AvatarUrl`, `Headline`, `Bio`, `IsLockedByAdmin`, `CreatedAt`, mật khẩu băm & trạng thái xác thực email) |
| `VaiTro` | `IdentityRole` | Danh sách vai trò hệ thống (`Admin`, `Instructor`, `Student`) |
| `NguoiDungVaiTro` | `IdentityUserRole` | Bảng trung gian gán vai trò cho người dùng (`UserId`, `RoleId`) |
| `QuyenNguoiDung` | `IdentityUserClaim` | Các claim mở rộng gắn trực tiếp với từng người dùng |
| `QuyenVaiTro` | `IdentityRoleClaim` | Các claim gắn với từng vai trò |
| `DangNhapNgoai` | `IdentityUserLogin` | Liên kết đăng nhập ngoài (nếu kích hoạt OAuth) |
| `TokenNguoiDung` | `IdentityUserToken` | Token xác thực của ASP.NET Core Identity |

#### Nhóm 2: Khóa học, Giáo trình & Giảng viên (6 bảng)
| Tên bảng SQL | Entity C# (`Models/`) | Khóa & Ràng buộc chính | Mô tả chức năng |
|---|---|---|---|
| `DanhMuc` | `DanhMucModel` | PK `Id`, Unique `Slug` | Chuyên ngành đào tạo (Lập trình Web, CSDL, UI/UX, DevOps & Cloud...) |
| `KhoaHoc` | `KhoaHocModel` | PK `Id`, Unique `Slug`, FK `CategoryId`, `InstructorId`, `ReviewedByAdminId` | Thông tin khóa học, giá bán (`decimal(18,2)`), trình độ, ảnh bìa, trạng thái duyệt (`TrangThaiKhoaHocEnum`) |
| `ChuongHoc` | `ChuongHocModel` | PK `Id`, FK `CourseId` (Cascade) | Danh sách chương trong giáo trình khóa học theo `SortOrder` |
| `BaiHoc` | `BaiHocModel` | PK `Id`, FK `ChapterId` (Cascade) | Bài giảng Video (YouTube ID / trạng thái upload nền) hoặc Tài liệu HTML, thời lượng, cờ `IsFreePreview` |
| `TaiLieuDinhKem` | `TaiLieuDinhKemModel` | PK `Id`, FK `LessonId` (Cascade) | Tệp đính kèm (PDF, slide, mã nguồn) theo từng bài học |
| `YeuCauGiangVien` | `YeuCauGiangVienModel` | PK `Id`, FK `UserId`, `ReviewedByAdminId` | Hồ sơ đăng ký trở thành giảng viên (chuyên môn, số năm kinh nghiệm, CV, chứng chỉ, trạng thái duyệt) |

#### Nhóm 3: Giỏ hàng, Đơn hàng & Tài chính (5 bảng)
| Tên bảng SQL | Entity C# (`Models/`) | Khóa & Ràng buộc chính | Mô tả chức năng |
|---|---|---|---|
| `GioHang` | `GioHangModel` | PK `Id`, Unique `(UserId, CourseId)` | Các khóa học học viên đang chọn trước khi thanh toán |
| `DonHang` | `DonHangModel` | PK `Id`, Unique `OrderCode`, FK `UserId` | Đơn hàng thanh toán, tổng tiền, cổng thanh toán (`CongThanhToanEnum`), trạng thái (`TrangThaiDonHangEnum`) |
| `ChiTietDonHang` | `ChiTietDonHangModel` | PK `Id`, FK `OrderId` (Cascade), `CourseId` | Từng khóa học trong đơn, đơn giá, tỷ lệ hoa hồng, doanh thu nền tảng (`PlatformAmount`) và thực nhận giảng viên (`InstructorAmount`) |
| `GiaoDichThanhToan` | `GiaoDichThanhToanModel` | PK `Id`, FK `OrderId` (Cascade) | Nhật ký giao dịch trả về từ cổng thanh toán (mã giao dịch, mã phản hồi, payload thô) phục vụ đối soát |
| `CauHinhHoaHong` | `CauHinhHoaHongModel` | PK `Id`, FK `UpdatedByAdminId` | Lịch sử cấu hình tỷ lệ hoa hồng nền tảng (`PlatformRatePercent`, mặc định 20%) |

#### Nhóm 4: Học tập, Kiểm tra, Chứng chỉ & Tương tác (10 bảng)
| Tên bảng SQL | Entity C# (`Models/`) | Khóa & Ràng buộc chính | Mô tả chức năng |
|---|---|---|---|
| `DangKyKhoaHoc` | `DangKyKhoaHocModel` | PK `Id`, Unique `(UserId, CourseId)`, FK `OrderId` | Ghi danh sở hữu khóa học của học viên và phần trăm tiến độ tổng (`ProgressPercent`) |
| `TienDoBaiHoc` | `TienDoBaiHocModel` | PK `Id`, Unique `(EnrollmentId, LessonId)` | Tiến độ từng bài học (số giây đã xem, thời điểm hoàn thành khi đạt ≥ 90% video hoặc đánh dấu xong tài liệu) |
| `NganHangCauHoi` | `CauHoiModel` | PK `Id`, FK `CourseId` (Cascade) | Ngân hàng câu hỏi trắc nghiệm 4 lựa chọn (`OptionA`–`D`, đáp án đúng, giải thích) theo từng khóa học |
| `BaiKiemTra` | `BaiKiemTraModel` | PK `Id`, FK `CourseId`, `ChapterId` (nullable) | Cấu hình bài kiểm tra chương hoặc bài thi cuối khóa (`IsFinalExam`, `DurationMinutes`, `PassingScorePercent`, `MaxAttempts`) |
| `CauHoiBaiKiemTra` | `CauHoiBaiKiemTraModel` | Composite PK `(QuizId, QuestionId)` | Bảng nối chọn câu hỏi từ ngân hàng đưa vào từng đề kiểm tra |
| `LuotLamBai` | `LuotLamBaiModel` | PK `Id`, FK `QuizId` (Cascade), `UserId` | Lưu từng lượt thi của học viên (thời điểm bắt đầu/nộp, đáp án đã chọn dạng JSON, điểm %, số câu đúng, đạt/chưa đạt) |
| `ChungChi` | `ChungChiModel` | PK `Id`, Unique `Code`, Unique `(UserId, CourseId)`, FK `QuizAttemptId` | Chứng chỉ hoàn thành khóa học có mã xác thực duy nhất dùng để sinh PDF & mã QR công khai |
| `DanhGiaKhoaHoc` | `DanhGiaKhoaHocModel` | PK `Id`, Unique `(UserId, CourseId)` | Đánh giá sao (1–5★) và nhận xét của học viên sau khi học ≥ 50% khóa học |
| `ThongBao` | `ThongBaoModel` | PK `Id`, FK `UserId` (Cascade) | Thông báo hệ thống (thanh toán thành công, duyệt khóa học, duyệt giảng viên, cấp chứng chỉ, phản hồi Q&A) |
| `HoiDapKhoaHoc` | `HoiDapKhoaHocModel` | PK `Id`, FK `CourseId`, `LessonId`, `StudentId`, `AnsweredById` | Câu hỏi thắc mắc của học viên trong phòng học và câu trả lời từ giảng viên |

---

## 5. Quy ước đặt tên mã nguồn (PascalCase Tiếng Việt + Hậu tố Kỹ thuật)

Toàn bộ class, interface và file nghiệp vụ trong dự án tuân thủ nhất quán chuẩn **PascalCase tiếng Việt không dấu + hậu tố tiếng Anh chuẩn kỹ thuật** (`Model`, `Enum`, `Service`, `Controller`, `ViewModel`, `ViewComponent`, `Options`, `Helper`, `Worker`, `Dto`, `Tests`):

### 5.1. Danh sách Controllers chính
| Khu vực (Area) | Controllers |
|---|---|
| **Công khai (Root)** | `TrangChuController`, `KhoaHocController`, `ChungChiController`, `ThanhToanController` |
| **Area `Student`** | `BangDieuKhienController`, `GioHangController`, `DonHangController`, `HocTapController`, `BaiKiemTraController`, `ChungChiController`, `DanhGiaController`, `HoSoController`, `DangKyGiangVienController` |
| **Area `Instructor`** | `BangDieuKhienController`, `KhoaHocController`, `CauHoiController`, `BaiKiemTraController`, `HoiDapController` |
| **Area `Admin`** | `BangDieuKhienController`, `NguoiDungController`, `YeuCauGiangVienController`, `KhoaHocController`, `HoaHongController`, `DanhGiaController` |

### 5.2. Danh sách Services & ViewComponents
- **Services (`Services/` & `Services/Interfaces/`):** `IDanhMucKhoaHocService` / `DanhMucKhoaHocService`, `IQuanLyKhoaHocService` / `QuanLyKhoaHocService`, `IGioHangService` / `GioHangService`, `ICongThanhToanService` / `CongThanhToanService`, `ITienDoHocTapService` / `TienDoHocTapService`, `IBaiKiemTraService` / `BaiKiemTraService`, `INhapCauHoiService` / `NhapCauHoiService`, `IChungChiService` / `ChungChiService`, `IDanhGiaService` / `DanhGiaService`, `IYeuCauGiangVienService` / `YeuCauGiangVienService`, `IQuanLyNguoiDungService` / `QuanLyNguoiDungService`, `IBaoCaoService` / `BaoCaoService`, `IThongBaoService` / `ThongBaoService`, `IGuiEmailService` / `GuiEmailMailKitService`, `IMaOtpEmailService` / `MaOtpEmailService`, `ILuuTruTepService` / `LuuTruTepCucBoService`, `ITaiVideoYouTubeService` / `TaiVideoYouTubeService`, `TaiVideoNenWorker`, `DuongDanSlugHelper`.
- **ViewComponents (`ViewComponents/`):** `SoLuongGioHangViewComponent`, `MenuDanhMucViewComponent`, `ThongBaoChuaDocViewComponent`.

---

## 6. Cấu trúc thư mục mã nguồn

```text
QuanLiKhoaHocTrucTuyen/
├── .github/workflows/deploy-somee.yml    # CI/CD tự động deploy lên Somee
├── QuanLiKhoaHocTrucTuyen.slnx           # Solution chính
├── QuanLiKhoaHocTrucTuyen/               # Project Web ASP.NET Core 8 MVC
│   ├── Areas/
│   │   ├── Admin/                        # BangDieuKhien, NguoiDung, YeuCauGiangVien, KhoaHoc, HoaHong, DanhGia
│   │   ├── Identity/                     # Đăng nhập, Đăng ký, Xác thực OTP 6 số
│   │   ├── Instructor/                   # BangDieuKhien, KhoaHoc, CauHoi, BaiKiemTra, HoiDap
│   │   └── Student/                      # BangDieuKhien, GioHang, DonHang, HocTap, BaiKiemTra, ChungChi, DanhGia, HoSo, DangKyGiangVien
│   ├── Controllers/                      # TrangChuController, KhoaHocController, ThanhToanController, ChungChiController
│   ├── Data/                             # UngDungDbContext (28 bảng tiếng Việt), VaiTroHeThong, DuLieuMau
│   ├── Migrations/                       # EF Core Migrations (InitialCreate)
│   ├── Models/                           # 22 *Model + DanhMucEnum + LoiViewModel
│   ├── Options/                          # CauHinhHeThongOptions (TinhNangHeThong, Smtp, YouTube, Vnpay, Momo)
│   ├── Services/                         # 19 *Service / *Helper / *Worker & Interfaces/
│   ├── ViewComponents/                   # SoLuongGioHang, MenuDanhMuc, ThongBaoChuaDoc
│   ├── ViewModels/                       # TrangChuViewModel, DanhMucKhoaHocViewModels
│   ├── Views/                            # TrangChu, KhoaHoc, ThanhToan, ChungChi & Shared (_Layout, _DashboardLayout, _ExamLayout)
│   └── wwwroot/                          # CSS v2, JS (Lenis/GSAP/Three.js), fonts Việt hóa (BeVietnamPro, Corinthia), ảnh bìa 16:9
└── QuanLiKhoaHocTrucTuyen.Tests/         # Unit Tests xUnit (*Tests.cs & HoTroKiemThuHelper.cs)
```
