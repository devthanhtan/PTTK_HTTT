namespace QuanLiKhoaHocTrucTuyen.Models;

public class ChiTietDonHangModel
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public DonHangModel Order { get; set; } = null!;

    public int CourseId { get; set; }
    public KhoaHocModel Course { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public decimal CommissionRatePercent { get; set; }
    public decimal PlatformAmount { get; set; }
    public decimal InstructorAmount { get; set; }
}
