namespace DigitDetective.Services;

/// <summary>
/// Remembers that the player has entered the game and gives every saved game the same owner key.
/// Nothing here talks to a server — everything stays on the device.
/// </summary>
public static class AuthService
{
    const string KeyId = "user_id";

    /// <summary>True once the player has tapped "Enter World of Digits".</summary>
    public static bool IsSignedIn => Preferences.ContainsKey(KeyId);

    // Internal owner key stored with every game. Kept as "guest" so games saved by
    // earlier versions of the app are still found. The player never sees this word.
    const string OwnerKey = "guest";

    /// <summary>Key used to tag each game saved in SQLite.</summary>
    public static string CurrentUserId => Preferences.Get(KeyId, OwnerKey);

    public static void Enter() => Preferences.Set(KeyId, OwnerKey);
}
