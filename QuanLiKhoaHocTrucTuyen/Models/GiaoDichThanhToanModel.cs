using System.ComponentModel.DataAnnotations;

namespace QuanLiKhoaHocTrucTuyen.Models;

public class GiaoDichThanhToanModel
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public DonHangModel Order { get; set; } = null!;

    public CongThanhToanEnum Provider { get; set; }

    [StringLength(100)]
    public string? TransactionNo { get; set; }

    public decimal Amount { get; set; }

    public TrangThaiGiaoDichEnum Status { get; set; } = TrangThaiGiaoDichEnum.Pending;

    public bool SignatureValid { get; set; }

    public string? RawPayload { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
