using Plugin.Maui.Audio;

namespace DigitDetective.Services;

/// <summary>
/// Lets the player pick their own song and plays it on a loop while a round is running.
/// The file is copied into the app's private folder so it still works after restart.
/// Requires the NuGet package Plugin.Maui.Audio.
/// </summary>
public static class MusicService
{
    const string KeyPath = "song_path";
    const string KeyName = "song_name";
    const string KeyMuted = "music_muted";

    static IAudioPlayer? _player;

    public static bool HasSong =>
        Preferences.Get(KeyPath, "") is { Length: > 0 } p && File.Exists(p);

    public static string SongName => HasSong ? Preferences.Get(KeyName, "My song") : "No song selected";

    public static bool Muted
    {
        get => Preferences.Get(KeyMuted, false);
        set
        {
            Preferences.Set(KeyMuted, value);
            if (value) Pause();
        }
    }

    /// <summary>Opens the file picker. Returns true when a new song was stored.</summary>
    public static async Task<bool> PickSongAsync()
    {
        var audioTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            [DevicePlatform.Android] = new[] { "audio/*" },
            [DevicePlatform.iOS] = new[] { "public.audio" },
            [DevicePlatform.MacCatalyst] = new[] { "public.audio" },
            [DevicePlatform.WinUI] = new[] { ".mp3", ".wav", ".m4a", ".aac", ".ogg", ".flac" }
        });

        var file = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Choose your song",
            FileTypes = audioTypes
        });
        if (file is null) return false;

        DisposePlayer();

        var oldPath = Preferences.Get(KeyPath, "");
        var dest = Path.Combine(FileSystem.AppDataDirectory, "my_song" + Path.GetExtension(file.FileName));

        await using (var src = await file.OpenReadAsync())
        await using (var dst = File.Create(dest))
            await src.CopyToAsync(dst);

        if (oldPath.Length > 0 && oldPath != dest && File.Exists(oldPath))
            File.Delete(oldPath);

        Preferences.Set(KeyPath, dest);
        Preferences.Set(KeyName, file.FileName);
        return true;
    }

    public static void Play()
    {
        if (Muted || !EnsurePlayer()) return;
        try { if (!_player!.IsPlaying) _player.Play(); }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[Music] {ex}"); }
    }

    public static void Pause()
    {
        try { if (_player?.IsPlaying == true) _player.Pause(); }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[Music] {ex}"); }
    }

    /// <summary>Stops and rewinds (used when a new round is opened).</summary>
    public static void Stop()
    {
        try { _player?.Stop(); }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[Music] {ex}"); }
    }

    static bool EnsurePlayer()
    {
        if (_player is not null) return true;
        if (!HasSong) return false;
        try
        {
            _player = AudioManager.Current.CreatePlayer(File.OpenRead(Preferences.Get(KeyPath, "")));
            _player.Loop = true;
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Music] {ex}");
            _player = null;
            return false;
        }
    }

    static void DisposePlayer()
    {
        try { _player?.Dispose(); } catch { }
        _player = null;
    }
}
