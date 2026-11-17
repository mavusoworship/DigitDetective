namespace DigitDetective.Services;

/// <summary>
/// Vibration feedback. Three distinct "feels":
///   KeyTap -> one very short tick (every keypad press)
///   Wrong  -> short double buzz   (wrong code / invalid entry)
///   Win    -> rising triple pulse + long buzz (victory)
/// Every call is safe: on devices without a vibration motor nothing happens.
/// </summary>
public static class FeedbackService
{
    public static void KeyTap()
    {
        try
        {
            if (HapticFeedback.Default.IsSupported)
                HapticFeedback.Default.Perform(HapticFeedbackType.Click);
            else if (Vibration.Default.IsSupported)
                Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(15));
        }
        catch { /* feedback must never crash the game */ }
    }

    public static void Wrong() =>
        _ = Pattern((90, 80), (90, 0));

    public static void Win() =>
        _ = Pattern((120, 90), (120, 90), (120, 90), (450, 0));

    // (vibrate ms, pause ms) pairs played one after another.
    static async Task Pattern(params (int on, int off)[] steps)
    {
        try
        {
            if (!Vibration.Default.IsSupported) return;
            foreach (var (on, off) in steps)
            {
                Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(on));
                await Task.Delay(on + off);
            }
        }
        catch { /* ignore */ }
    }
}
