/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace Updater;

public static class ApiEndpoints
{
    public const string UpdateJsonUrl = "http://127.0.0.1:9/blocked/update-primary";
    public const string UpdateJsonFallbackUrl = "http://127.0.0.1:9/blocked/update-fallback";

    public const string GithubApiBase = "http://127.0.0.1:9/blocked";
    public const string GithubWebBase = "http://127.0.0.1:9/blocked";
    public const string GithubRepository = "FufuLauncher/FufuLauncher";
    public const string GithubTagsUrl = GithubApiBase + "/repos/" + GithubRepository + "/tags?per_page=100";

    public const string NodeBaseUrl = "http://127.0.0.1:9/blocked";
    public const string NodeStatusUrl = NodeBaseUrl + "/api/status";
    public const string NodeSwitchUrl = "http://127.0.0.1:9/blocked";
    public const string R2BaseUrl = "http://127.0.0.1:9/blocked";

    public const string TestFileUrl = "http://127.0.0.1:9/blocked";
    public const string DownloadPageUrl = "http://127.0.0.1:9/blocked";
    public const string DownloadPagePassword = "6hnh";

    public static string GetInstallerFileName(string version) => $"FufuLauncher_Setup_v{version}.exe";

    public static string GetLatestReleaseDownloadUrl(string fileName) =>
        $"{GithubWebBase}/{GithubRepository}/releases/latest/download/{fileName}";

    public static string GetReleaseByTagUrl(string tagName) =>
        $"{GithubApiBase}/repos/{GithubRepository}/releases/tags/{Uri.EscapeDataString(tagName)}";

    public static string GetR2InstallerUrl(string version) =>
        $"{R2BaseUrl}/{GetInstallerFileName(version)}";

    public static string GetNodeDownloadUrl(string downloadPath) =>
        downloadPath.StartsWith("http", StringComparison.OrdinalIgnoreCase)
            ? downloadPath
            : $"{NodeBaseUrl}/{(downloadPath.StartsWith('/') ? downloadPath.Substring(1) : downloadPath)}";

    public static string GetMirrorUrl(string domain, string targetUrl) => $"https://{domain}/{targetUrl}";
}
