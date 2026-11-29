namespace QuanLiKhoaHocTrucTuyen.Models;

public enum TrangThaiYeuCauGiangVienEnum
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

public enum LoaiBaiHocEnum
{
    Video = 0,
    Document = 1
}

public enum TrangThaiVideoEnum
{
    None = 0,
    Processing = 1,
    Ready = 2,
    Error = 3
}

public enum TrangThaiKhoaHocEnum
{
    Draft = 0,
    PendingReview = 1,
    Approved = 2,
    Rejected = 3
}

public enum TrangThaiDonHangEnum
{
    PendingPayment = 0,
    Paid = 1,
    Cancelled = 2
}

public enum CongThanhToanEnum
{
    VNPAY = 0,
    MoMo = 1
}

public enum TrangThaiGiaoDichEnum
{
    Pending = 0,
    Success = 1,
    Failed = 2
}
