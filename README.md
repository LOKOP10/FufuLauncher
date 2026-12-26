# [FufuLauncher-Lite](https://github.com/LOKOP10/FufuLauncher-Lite)

![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-brightgreen)
![License](https://img.shields.io/badge/License-MIT-orange)
![Stars](https://img.shields.io/github/stars/LOKOP10/FufuLauncher-Lite?style=flat&color=yellow)

### A lightweight, official-upstream-only fork of FufuLauncher for Genshin Impact — with unofficial remote dependencies, telemetry, and unavailable modules removed.

- [简体中文](./README-CN.md)
- [Upstream Repository (FufuLauncher/FufuLauncher)](https://github.com/FufuLauncher/FufuLauncher)
- [Injection Module Open Source Repository](https://github.com/CodeCubist/FufuLauncher.UnlockerIsland)

> **Download Notice**: This repository maintains a single rolling Release (fixed tag `latest`). Overwriting attachments does not change the Release publish date — **ignore the Release publish date and check each asset's updated timestamp instead**.

---

## What's Changed in Lite

Compared with upstream FufuLauncher, this fork focuses on clean local usage and official endpoints only:

* **Official-Upstream-Only Network Guard**: Removed BanCheck and unofficial third-party backend requests; `UpstreamNetworkGuard` restricts outbound traffic to official game/community domains and loopback addresses.
* **Removed Unavailable & Non-Essential Modules**: Removed Plugin Store / Get Plugins, telemetry audit reporting (`PluginAuditReporter`), remote constraints (`ConstraintService`), built-in app auto-updater (`UpdateFufuLauncher`) & remote announcements, online developer authorization helpers, Fufu/Hutao cloud sync, Data Center, external character lookup, online achievement sync, redeem codes, service status monitor, online random/Bing wallpapers, and Star/feedback/sponsor/community/easter-egg popups & dead links.
* **Retained All Official Core & Local Features**: Kept full official game/account features and all working local utilities (local plugin management & injection, local MCP service, PC diagnostics, FreeCam help, auto-clicker, FPS overlay, screenshot gallery, and custom local backgrounds).

## Main Features

* **Account Management**: Quick switching between multiple accounts without re-entering passwords, supporting QR, password, and SMS login
* **Auto Check-in**: One-click game, community, and cloud-game check-ins, batch mode, and reward calendar
* **Game Management**: Auto-detect game paths, official version announcements, and server switching
* **Download & Update**: In-app game download, diff update, pre-download, file verification, and repair
* **Launch Parameters**: Custom resolution, window mode, monitor, and other launch settings
* **Daily Note**: Resin, commissions, home coins, expeditions, and transformer status at a glance
* **Gacha Analysis**: Import wish history and view pity and rarity statistics
* **Achievements**: Browse local achievement records and progress
* **Backpack**: Inspect in-game weapons, artifacts, and materials
* **Calculator**: Built-in character progression calculator
* **Local Plugins & Injection**: Optional local plugin loading and injection module with PC diagnostics and FreeCam usage guide
* **Local Utilities**: Built-in MCP service, keyboard/mouse auto-clicker, FPS overlay, screenshot gallery, and external program launch
* **Personalization**: Light/dark themes, acrylic/mica backdrop, custom colors, card layout, official backgrounds, and custom local image/video backgrounds & slideshow

## How to Use

* **Upon opening for the first time**, a user agreement will be displayed. Read and agree to proceed.
* Go to the **Settings** page to select the game installation path (the auto-detected path is recommended).
* Log in to your Miyoushe / HoYoLAB account on the **Account** page, then return to the home page to use check-in and daily tools.
* Click **Start Game** on the main interface to launch the game.

## Notes

* Switching accounts requires **administrator privileges**.
* **Avoid selecting the game path while running as administrator**; configure the path first, then run as administrator when needed.
* The injection feature requires **running the program as an administrator**.
* Custom local backgrounds support both image and video files (**dynamic video backgrounds may be less stable than static images**).

## Requirements & Disclaimer

* Requires **.NET 8.0** (or higher) desktop runtime and **WebView2** runtime on Windows 10/11 (x64).
* This project is for learning and communication purposes only; please support the official game.

## Supported Languages

![Deutsch](https://img.shields.io/badge/Deutsch-de--DE-informational)
![English](https://img.shields.io/badge/English-en--US-informational)
![Español](https://img.shields.io/badge/Espa%C3%B1ol-es--ES-informational)
![Español (México)](https://img.shields.io/badge/Espa%C3%B1ol_(M%C3%A9xico)-es--MX-informational)
![Français](https://img.shields.io/badge/Fran%C3%A7ais-fr--FR-informational)
![Bahasa Indonesia](https://img.shields.io/badge/Bahasa_Indonesia-id--ID-informational)
![हिन्दी](https://img.shields.io/badge/%E0%A4%B9%E0%A4%BF%E0%A4%A8%E0%A5%8D%E0%A4%A6%E0%A5%80-hi--IN-informational)
![Italiano](https://img.shields.io/badge/Italiano-it--IT-informational)
![日本語](https://img.shields.io/badge/%E6%97%A5%E6%9C%AC%E8%AA%9E-ja--JP-informational)
![한국어](https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%E6%96%87-ko--KR-informational)
![Português (Brasil)](https://img.shields.io/badge/Portugu%C3%AAs_(Brasil)-pt--BR-informational)
![Русский](https://img.shields.io/badge/%D0%A0%D1%83%D1%81%D1%81%D0%BA%D0%B8%D0%B9-ru--RU-informational)
![简体中文](https://img.shields.io/badge/%E7%AE%80%E4%BD%93%E4%B8%AD%E6%96%87-zh--CN-informational)
![繁體中文](https://img.shields.io/badge/%E7%B9%81%E9%AB%94%E4%B8%AD%E6%96%87-zh--TW-informational)

## Credits

This project is a lightweight fork based on [FufuLauncher/FufuLauncher](https://github.com/FufuLauncher/FufuLauncher). Thanks to all upstream authors and contributors.
