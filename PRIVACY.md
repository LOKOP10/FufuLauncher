# Privacy Policy

FufuLauncher-Lite is an official-upstream-only lightweight fork of FufuLauncher designed to minimize external network traffic and avoid third-party data collection.

## No Telemetry or Third-Party Cloud Sync

- **No telemetry / analytics**: Telemetry reporting (`PluginAuditReporter`), remote constraints (`ConstraintService`), and third-party status/update services have been removed.
- **No crash uploads**: Sentry SDK is not initialized and no crash reports are sent off your machine. Local crash logs are written only to your local disk (`CrashLog.txt`).
- **No third-party cloud sync**: Fufu Cloud Sync and Hutao Cloud Sync have been removed.

## Network Boundaries

- Outbound `.NET HttpClient` traffic is restricted by `UpstreamNetworkGuard` to official miHoYo / HoYoVerse domains (`mihoyo.com`, `hoyoverse.com`, `hoyolab.com`, `miyoushe.com`, `yuanshen.com`) and local loopback addresses (`localhost` / `127.0.0.1` / `::1`).
- Features such as login, check-in, daily notes, wish history, and game downloads communicate directly with the official game/community servers.

## Local Data Storage

- Account credentials (cookies / tokens), preferences, wish records, and plugin settings are stored **locally** on your device.
- When reporting issues on GitHub, **never** paste your cookies, tokens, `uids.json`, or unredacted logs.
