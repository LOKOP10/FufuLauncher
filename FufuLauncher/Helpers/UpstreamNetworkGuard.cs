/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Net;

namespace FufuLauncher.Helpers;

/// <summary>
/// Global outbound HTTP policy: only official miHoYo/HoYoVerse domains (and loopback) may be reached.
/// Any other destination is redirected to a closed loopback port so no request leaves the machine.
/// </summary>
public static class UpstreamNetworkGuard
{
    private static readonly string[] OfficialDomainSuffixes =
    {
        "mihoyo.com",
        "hoyoverse.com",
        "hoyolab.com",
        "miyoushe.com",
        "yuanshen.com"
    };

    public static bool IsOfficialHost(string? host)
    {
        if (string.IsNullOrWhiteSpace(host)) return false;
        var normalized = host.TrimEnd('.').ToLowerInvariant();
        if (normalized == "localhost" || normalized == "127.0.0.1" || normalized == "::1") return true;
        foreach (var suffix in OfficialDomainSuffixes)
        {
            if (normalized == suffix || normalized.EndsWith("." + suffix, StringComparison.Ordinal)) return true;
        }
        return false;
    }

    public static void Install()
    {
        HttpClient.DefaultProxy = new OfficialOnlyProxy();
    }

    private sealed class OfficialOnlyProxy : IWebProxy
    {
        private static readonly Uri BlockedProxy = new("http://127.0.0.1:9/");

        public ICredentials? Credentials { get; set; }

        public Uri GetProxy(Uri destination) => IsOfficialHost(destination.Host) ? destination : BlockedProxy;

        public bool IsBypassed(Uri host) => IsOfficialHost(host.Host);
    }
}
