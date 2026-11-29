using BreakApp.Core.Time;

namespace BreakApp.Core.Tests;

public class SustainedSignalTests
{
    private static readonly DateTime T0 = new(2026, 11, 29, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void ShortBlip_DoesNotCount()
    {
        // Some apps switch "keep the display on" on for a moment; that is not someone watching a video.
        var s = new SustainedSignal(TimeSpan.FromSeconds(5));
        Assert.False(s.Update(true, T0));
        Assert.False(s.Update(true, T0.AddSeconds(2)));
        Assert.False(s.Update(false, T0.AddSeconds(3)));
        Assert.Null(s.LastActive);
    }

    [Fact]
    public void HeldLongEnough_Counts_AndKeepsCounting()
    {
        var s = new SustainedSignal(TimeSpan.FromSeconds(5));
        s.Update(true, T0);
        Assert.True(s.Update(true, T0.AddSeconds(5)));
        Assert.True(s.Update(true, T0.AddSeconds(60)));
        Assert.Equal(T0.AddSeconds(60), s.LastActive);
        Assert.False(s.Update(false, T0.AddSeconds(61)));
        Assert.Equal(T0.AddSeconds(60), s.LastActive);
    }

    [Fact]
    public void Interrupted_StartsOver()
    {
        var s = new SustainedSignal(TimeSpan.FromSeconds(5));
        s.Update(true, T0);
        s.Update(false, T0.AddSeconds(4));
        Assert.False(s.Update(true, T0.AddSeconds(6)));
        Assert.True(s.Update(true, T0.AddSeconds(11)));
    }
}
