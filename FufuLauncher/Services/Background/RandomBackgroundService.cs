using FufuLauncher.Helpers;

namespace FufuLauncher.Services.Background;

public enum RandomBackgroundType
{
    All,
    Home,
    Cg
}

public static class RandomBackgroundService
{
    public const string PinnedSettingKey = "IsRandomBackgroundPinned";

    private static readonly object DisplayedImageLock = new();
    private static byte[]? _lastDisplayedBytes;
    private static string? _lastDisplayedPath;

    public static string CacheDirectory => Path.Combine(AppPaths.CacheDir, "RandomBackground");

    public static string PinnedImagePath =>
        Path.Combine(AppPaths.DataDir, "RandomBackgroundPinned", "pinned.img");

    public static bool HasPinnedImage => File.Exists(PinnedImagePath);

    public static RandomBackgroundType ParseType(string? value) =>
        Enum.TryParse<RandomBackgroundType>(value, true, out var type) &&
        Enum.IsDefined(typeof(RandomBackgroundType), type)
            ? type
            : RandomBackgroundType.All;

    private static string GetCacheFilePath(RandomBackgroundType type)
    {
        var fileName = type switch
        {
            RandomBackgroundType.Home => "next_home.img",
            RandomBackgroundType.Cg => "next_cg.img",
            _ => "next_all.img"
        };
        return Path.Combine(CacheDirectory, fileName);
    }

    public static async Task<BackgroundRenderResult?> LoadCachedAsync(RandomBackgroundType type)
    {
        var path = GetCacheFilePath(type);
        if (!File.Exists(path)) return null;

        try
        {
            var image = await BackgroundImageLoader.LoadFileAsync(path);
            lock (DisplayedImageLock)
            {
                _lastDisplayedPath = path;
                _lastDisplayedBytes = null;
            }

            return new BackgroundRenderResult { ImageSource = image, IsVideo = false };
        }
        catch (Exception ex)
        {
            DebugLog.Info("RandomBackgroundService", $"[RandomBackground] Failed to load cache: {ex.Message}");
            TryDelete(path);
            return null;
        }
    }

    public static async Task<BackgroundRenderResult?> LoadPinnedAsync()
    {
        var path = PinnedImagePath;
        if (!File.Exists(path)) return null;

        try
        {
            var image = await BackgroundImageLoader.LoadFileAsync(path);
            lock (DisplayedImageLock)
            {
                _lastDisplayedPath = path;
                _lastDisplayedBytes = null;
            }

            return new BackgroundRenderResult { ImageSource = image, IsVideo = false };
        }
        catch (Exception ex)
        {
            DebugLog.Info("RandomBackgroundService", $"[RandomBackground] Failed to load pinned image: {ex.Message}");
            return null;
        }
    }

    public static async Task<bool> PinCurrentImageAsync()
    {
        byte[]? bytes;
        string? sourcePath;
        lock (DisplayedImageLock)
        {
            bytes = _lastDisplayedBytes;
            sourcePath = _lastDisplayedPath;
        }

        if (bytes == null && (sourcePath == null || !File.Exists(sourcePath)))
            return false;

        var directory = Path.GetDirectoryName(PinnedImagePath);
        if (string.IsNullOrEmpty(directory))
            return false;

        var temp = PinnedImagePath + ".tmp";
        try
        {
            Directory.CreateDirectory(directory);
            if (bytes != null)
                await File.WriteAllBytesAsync(temp, bytes);
            else
                File.Copy(sourcePath!, temp, true);

            File.Move(temp, PinnedImagePath, true);
            lock (DisplayedImageLock)
            {
                _lastDisplayedPath = PinnedImagePath;
                _lastDisplayedBytes = null;
            }

            return true;
        }
        catch (Exception ex)
        {
            DebugLog.Info("RandomBackgroundService", $"[RandomBackground] Failed to pin current image: {ex.Message}");
            TryDelete(temp);
            return false;
        }
    }

    public static Task<BackgroundRenderResult?> FetchAndCacheAsync(RandomBackgroundType type)
    {
        DebugLog.Info("RandomBackgroundService", "[RandomBackground] Online random background service is disabled; returning null.");
        return Task.FromResult<BackgroundRenderResult?>(null);
    }

    public static void ClearCache()
    {
        try
        {
            if (Directory.Exists(CacheDirectory))
                Directory.Delete(CacheDirectory, true);
        }
        catch (Exception ex)
        {
            DebugLog.Info("RandomBackgroundService", $"[RandomBackground] Failed to clean cache: {ex.Message}");
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch
        {
        }
    }
}