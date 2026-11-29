namespace BreakApp.Core.Time;

/// <summary>
/// An on/off signal that only counts once it has stayed on for <c>minimum</c> (filters short blips).
/// Used for "an app keeps the display on" (video playback): a video holds it for minutes, other apps flick it on for a moment.
/// </summary>
public sealed class SustainedSignal(TimeSpan minimum)
{
    private DateTime? _onSince;

    /// <summary>Last time the signal was on and had been on long enough, or null.</summary>
    public DateTime? LastActive { get; private set; }

    /// <summary>Feed the current value; returns true while it counts.</summary>
    public bool Update(bool on, DateTime now)
    {
        if (!on)
        {
            _onSince = null;
            return false;
        }
        _onSince ??= now;
        if (now - _onSince.Value < minimum) return false;
        LastActive = now;
        return true;
    }
}
