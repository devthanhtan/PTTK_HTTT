using QuanLiKhoaHocTrucTuyen.Models;

namespace QuanLiKhoaHocTrucTuyen.ViewModels;

public class DanhMucKhoaHocViewModel
{
    public string? Keyword { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? MinRating { get; set; }
    public string? Sort { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 9;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    public List<DanhMucModel> Categories { get; set; } = new();
    public List<TheKhoaHocViewModel> Courses { get; set; } = new();
}

public class ChiTietKhoaHocViewModel
{
    public KhoaHocModel Course { get; set; } = null!;
    public bool IsOwned { get; set; }
    public bool IsInCart { get; set; }
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public int TotalLessons { get; set; }
    public int TotalDurationMinutes { get; set; }
    public List<DanhGiaKhoaHocModel> VisibleReviews { get; set; } = new();
}

public class ThanhToanMoPhongViewModel
{
    public DonHangModel Order { get; set; } = null!;
    public CongThanhToanEnum Provider { get; set; }
}

public class CongVnpayViewModel
{
    public DonHangModel Order { get; set; } = null!;
    public string QrCodeDataUri { get; set; } = string.Empty;
    public string MerchantName { get; set; } = "HUIT Learning";
    public string CustomerName { get; set; } = string.Empty;
}
