using Microsoft.Extensions.Caching.Memory;
using QuanLiKhoaHocTrucTuyen.Services;

namespace QuanLiKhoaHocTrucTuyen.Tests;

public class EmailOtpServiceTests
{
    [Fact]
    public void GenerateAndVerifyOtp_SucceedsOnce_AndRejectsReuse()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var svc = new MaOtpEmailService(cache);

        var issued = svc.GenerateOtp("user@gmail.com");
        Assert.True(issued.Success);
        Assert.Equal(6, issued.Code.Length);
        Assert.All(issued.Code, c => Assert.True(char.IsDigit(c)));

        var ok = svc.VerifyOtp("USER@GMAIL.COM", issued.Code);
        Assert.True(ok.Success);

        var replay = svc.VerifyOtp("user@gmail.com", issued.Code);
        Assert.False(replay.Success);
    }

    [Fact]
    public void GenerateOtp_EnforcesResendCooldown()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var svc = new MaOtpEmailService(cache);

        var first = svc.GenerateOtp("cooldown@gmail.com");
        Assert.True(first.Success);

        var second = svc.GenerateOtp("cooldown@gmail.com", enforceCooldown: true);
        Assert.False(second.Success);
        Assert.True(second.CooldownSeconds > 0);
    }

    [Fact]
    public void VerifyOtp_LocksOutAfterFiveWrongAttempts()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var svc = new MaOtpEmailService(cache);

        var issued = svc.GenerateOtp("attempts@gmail.com");
        var wrongCode = issued.Code == "000000" ? "999999" : "000000";

        for (int i = 0; i < 5; i++)
        {
            var res = svc.VerifyOtp("attempts@gmail.com", wrongCode);
            Assert.False(res.Success);
        }

        // Even the real code should now fail because OTP was invalidated after 5 wrong tries
        var afterLockout = svc.VerifyOtp("attempts@gmail.com", issued.Code);
        Assert.False(afterLockout.Success);
    }
}
