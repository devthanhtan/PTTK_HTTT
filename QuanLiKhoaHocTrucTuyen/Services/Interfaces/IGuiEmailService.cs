using Microsoft.AspNetCore.Identity.UI.Services;

namespace QuanLiKhoaHocTrucTuyen.Services.Interfaces;

public interface IGuiEmailService : IEmailSender
{
    bool IsRealSmtpConfigured { get; }
    Task<string?> GetLatestMockConfirmationUrlAsync(string email);
    Task<string?> GetLatestMockOtpAsync(string email);
}
