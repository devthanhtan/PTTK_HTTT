using System.ComponentModel.DataAnnotations;

namespace QuanLiKhoaHocTrucTuyen.Models;

public class DonHangModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(64)]
    public string OrderCode { get; set; } = string.Empty;

    [Required]
    public string UserId { get; set; } = string.Empty;
    public NguoiDungModel User { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public TrangThaiDonHangEnum Status { get; set; } = TrangThaiDonHangEnum.PendingPayment;

    public CongThanhToanEnum PaymentProvider { get; set; } = CongThanhToanEnum.VNPAY;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }

    public ICollection<ChiTietDonHangModel> Items { get; set; } = new List<ChiTietDonHangModel>();
    public ICollection<GiaoDichThanhToanModel> Transactions { get; set; } = new List<GiaoDichThanhToanModel>();
}
