# [芙芙启动器精简版 (FufuLauncher-Lite)](https://github.com/LOKOP10/FufuLauncher-Lite)

![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-brightgreen)
![License](https://img.shields.io/badge/License-MIT-orange)
![Stars](https://img.shields.io/github/stars/LOKOP10/FufuLauncher-Lite?style=flat&color=yellow)

### 基于 FufuLauncher 的纯官方上游精简版原神第三方启动器——移除非官方远程依赖、遥测与不可访问模块，完整保留官方核心与本地实用功能。

- [English](./README.md)
- [上游原仓库 (FufuLauncher/FufuLauncher)](https://github.com/FufuLauncher/FufuLauncher)
- [注入模块开源地址](https://github.com/CodeCubist/FufuLauncher.UnlockerIsland)

> **下载提示**：本仓库仅维护单一常驻 Release（固定 Tag：`latest`），覆盖更新文件不会刷新 Release 发布时间，**请勿以 Release 发布时间为准，请以各资产（Assets）的更新时间为准**。

---

## 精简与改动说明

相较上游原版，本精简版专注于干净的本地运行体验与纯官方网络访问：

* **纯官方上游网络守卫**：移除 BanCheck 与非官方第三方服务请求，内置 `UpstreamNetworkGuard`，仅放行官方相关域名与本地回环地址。
* **移除已失效与多余的远程模块**：移除插件商店与「获取插件」下载入口、遥测上报（`PluginAuditReporter`）、远程限制（`ConstraintService`）、启动器自更新（`UpdateFufuLauncher`）与远程公告、开发者在线授权辅助、Fufu/胡桃云同步、数据中心、外部角色查询、成就在线更新、兑换码、服务状态监控、随机/必应在线壁纸，以及求 Star/反馈/赞助/社区/彩蛋等弹窗与失效外链。
* **保留全部官方核心与本地可用功能**：完整保留账号、签到、下载更新、启动参数、便笺、抽卡、背包、计算器等官方能力，以及本地插件管理与注入、内置 MCP 服务、电脑诊断、自由视角帮助、键鼠连点器、FPS 悬浮窗、截图相册和自定义本地背景。

## 主要功能

* **账号管理**：多账号快速切换，支持扫码、账号密码和短信验证码登录
* **自动签到**：一键完成游戏、社区和云游戏签到，支持批量签到与奖励日历
* **游戏管理**：自动识别游戏路径、官方版本公告与服务器切换
* **下载与更新**：游戏下载、增量更新、预下载、文件校验与修复
* **启动参数**：自定义分辨率、窗口模式、显示器等设置
* **实时便笺**：树脂、每日委托、洞天宝钱、探索派遣、参量质变仪状态一目了然
* **抽卡分析**：导入抽卡记录，查看保底与稀有度统计
* **成就系统**：浏览本地成就记录与进度
* **背包仓库**：浏览游戏内武器、圣遗物与材料
* **养成计算器**：内置角色养成计算器
* **本地插件与注入**：支持本地导入与管理插件、可选注入模块、电脑环境诊断及自由视角使用说明
* **本地实用工具**：内置 MCP 服务、键鼠连点器、FPS 悬浮窗、截图相册与外部程序联动
* **个性化与背景**：明暗主题、亚克力/云母背景、自定义颜色、卡片布局、官方背景、自定义本地图片/视频背景与本地轮播

## 怎么用

* **第一次打开**会显示用户协议，同意后才能用，请仔细阅读。
* 去 **设置** 页面选择游戏安装路径，**推荐采用自动识别的路径**。
* 在 **账号** 页面登录米游社账号，回到主页即可使用签到与便笺功能。
* 主界面点击 **点击启动游戏** 即可启动游戏。

## 注意事项

* 切换账号需要**管理员权限**。
* 游戏路径**尽量别在管理员模式下选**，选完后再以管理员身份运行。
* 注入功能需要以**管理员身份运行程序**。
* 自定义本地背景支持图片和视频文件，**动态视频背景相对不如静态图片稳定**。

## 运行环境与说明

* 请在使用前安装 **.NET 8.0** 或以上桌面运行时与 **WebView2** 运行时（Windows 10/11 x64）。
* 本项目仅供学习交流使用，请支持官方正版游戏。

## 支持的语言

![Deutsch](https://img.shields.io/badge/Deutsch-de--DE-informational)
![English](https://img.shields.io/badge/English-en--US-informational)
![Español](https://img.shields.io/badge/Espa%C3%B1ol-es--ES-informational)
![Español (México)](https://img.shields.io/badge/Espa%C3%B1ol_(M%C3%A9xico)-es--MX-informational)
![Français](https://img.shields.io/badge/Fran%C3%A7ais-fr--FR-informational)
![Bahasa Indonesia](https://img.shields.io/badge/Bahasa_Indonesia-id--ID-informational)
![हिन्दी](https://img.shields.io/badge/%E0%A4%B9%E0%A4%BF%E0%A4%A8%E0%A5%8D%E0%A4%A6%E0%A5%80-hi--IN-informational)
![Italiano](https://img.shields.io/badge/Italiano-it--IT-informational)
![日本語](https://img.shields.io/badge/%E6%97%A5%E6%9C%AC%E8%AA%9E-ja--JP-informational)
![한국어](https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-ko--KR-informational)
![Português (Brasil)](https://img.shields.io/badge/Portugu%C3%AAs_(Brasil)-pt--BR-informational)
![Русский](https://img.shields.io/badge/%D0%A0%D1%83%D1%81%D1%81%D0%BA%D0%B8%D0%B9-ru--RU-informational)
![简体中文](https://img.shields.io/badge/%E7%AE%80%E4%BD%93%E4%B8%AD%E6%96%87-zh--CN-informational)
![繁體中文](https://img.shields.io/badge/%E7%B9%81%E9%AB%94%E4%B8%AD%E6%96%87-zh--TW-informational)

## 致谢

本项目基于 [FufuLauncher/FufuLauncher](https://github.com/FufuLauncher/FufuLauncher) 精简维护，感谢原项目作者及所有贡献者。
