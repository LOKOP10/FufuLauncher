/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Text.Json;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.Background;

public class BingWallpaperItem
{
    public string Url
    {
        get;
        init;
    } = string.Empty;

    public string ThumbnailUrl
    {
        get;
        init;
    } = string.Empty;

    public string Copyright
    {
        get;
        init;
    } = string.Empty;

    public string Title
    {
        get;
        init;
    } = string.Empty;

    public string StartDate
    {
        get;
        init;
    } = string.Empty;

    public string EndDate
    {
        get;
        init;
    } = string.Empty;

    public string Hash
    {
        get;
        init;
    } = string.Empty;

    public string Market
    {
        get;
        init;
    } = string.Empty;
}

public sealed class BingWallpaperLoadResult
{
    public BingWallpaperItem Wallpaper
    {
        get;
        init;
    } = new();

    public BackgroundRenderResult Result
    {
        get;
        init;
    } = new();
}

public class BingWallpaperService
{
    private static string CacheDirectory => Path.Combine(AppPaths.CacheDir, "BingBackground");
    private static string CacheImagePath => Path.Combine(CacheDirectory, "next.img");
    private static string CacheMetadataPath => Path.Combine(CacheDirectory, "next.json");

    private readonly object _cacheLock = new();
    private IReadOnlyList<BingWallpaperItem> _cachedWallpapers = Array.Empty<BingWallpaperItem>();

    public Task<IReadOnlyList<BingWallpaperItem>> GetWallpapersAsync(bool forceRefresh = false)
    {
        DebugLog.Info("BingWallpaperService", "[BingWallpaper] Online Bing wallpaper service is disabled; returning local cache only.");
        lock (_cacheLock)
        {
            return Task.FromResult(_cachedWallpapers);
        }
    }

    public Task<BingWallpaperItem?> GetRandomWallpaperAsync(
        string? excludedUrl = null,
        int year = 0,
        bool officialOnly = false)
    {
        DebugLog.Info("BingWallpaperService", "[BingWallpaper] Online Bing wallpaper service is disabled; returning null.");
        return Task.FromResult<BingWallpaperItem?>(null);
    }

    public async Task<BingWallpaperLoadResult?> LoadCachedAsync()
    {
        try
        {
            if (!File.Exists(CacheImagePath) || !File.Exists(CacheMetadataPath))
                return null;

            var json = await File.ReadAllTextAsync(CacheMetadataPath);
            var wallpaper = JsonSerializer.Deserialize<BingWallpaperItem>(json);
            if (wallpaper == null || string.IsNullOrWhiteSpace(wallpaper.Url))
                return null;

            var image = await BackgroundImageLoader.LoadFileAsync(CacheImagePath);
            return new BingWallpaperLoadResult
            {
                Wallpaper = wallpaper,
                Result = new BackgroundRenderResult { ImageSource = image, IsVideo = false }
            };
        }
        catch (Exception ex)
        {
            DebugLog.Info("BingWallpaperService", $"[BingWallpaper] Failed to load cache: {ex.Message}");
            TryDelete(CacheImagePath);
            TryDelete(CacheMetadataPath);
            return null;
        }
    }

    public Task<BingWallpaperLoadResult?> FetchAndCacheAsync(
        string? excludedUrl = null,
        int year = 0,
        bool officialOnly = false)
    {
        DebugLog.Info("BingWallpaperService", "[BingWallpaper] Online Bing wallpaper fetching is disabled; returning null.");
        return Task.FromResult<BingWallpaperLoadResult?>(null);
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path)) File.Delete(path);
        }
        catch
        {
        }
    }
}