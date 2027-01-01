/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Services;
using Microsoft.UI.Xaml;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace FufuLauncher.ViewModels
{
    public partial class AgreementViewModel : ObservableObject
    {
        private readonly ILocalSettingsService _localSettingsService;
        public AgreementDocument Agreement { get; } = new();

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AgreementVisibility))]
        [NotifyPropertyChangedFor(nameof(IconCheckVisibility))]
        [NotifyPropertyChangedFor(nameof(DataDirVisibility))]
        [NotifyPropertyChangedFor(nameof(CompleteVisibility))]
        private bool _isIconCheckMode;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AgreementVisibility))]
        [NotifyPropertyChangedFor(nameof(IconCheckVisibility))]
        [NotifyPropertyChangedFor(nameof(DataDirVisibility))]
        [NotifyPropertyChangedFor(nameof(TrustVisibility))]
        [NotifyPropertyChangedFor(nameof(CompleteVisibility))]
        private bool _isDataDirMode;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AgreementVisibility))]
        [NotifyPropertyChangedFor(nameof(IconCheckVisibility))]
        [NotifyPropertyChangedFor(nameof(DataDirVisibility))]
        [NotifyPropertyChangedFor(nameof(TrustVisibility))]
        [NotifyPropertyChangedFor(nameof(CompleteVisibility))]
        private bool _isTrustMode;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AgreementVisibility))]
        [NotifyPropertyChangedFor(nameof(IconCheckVisibility))]
        [NotifyPropertyChangedFor(nameof(DataDirVisibility))]
        [NotifyPropertyChangedFor(nameof(TrustVisibility))]
        [NotifyPropertyChangedFor(nameof(CompleteVisibility))]
        private bool _isCompleteMode;

        [ObservableProperty] private string _dataPath = Helpers.AppPaths.DataDir;

        [ObservableProperty] private string _cachePath = Helpers.AppPaths.CacheDir;

        [ObservableProperty] private bool _isTelemetryEnabled;

        public Visibility AgreementVisibility =>
            (!IsIconCheckMode && !IsDataDirMode && !IsTrustMode && !IsCompleteMode)
                ? Visibility.Visible
                : Visibility.Collapsed;

        public Visibility IconCheckVisibility =>
            (IsIconCheckMode && !IsDataDirMode && !IsTrustMode && !IsCompleteMode)
                ? Visibility.Visible
                : Visibility.Collapsed;

        public Visibility DataDirVisibility =>
            (IsDataDirMode && !IsTrustMode && !IsCompleteMode) ? Visibility.Visible : Visibility.Collapsed;

        public Visibility TrustVisibility =>
            (IsTrustMode && !IsCompleteMode) ? Visibility.Visible : Visibility.Collapsed;

        public Visibility CompleteVisibility => IsCompleteMode ? Visibility.Visible : Visibility.Collapsed;

        public Visibility HintVisibility =>
            (Agreement.HasRead || HasAgreementLoadFailed || IsAgreementLoading)
                ? Visibility.Collapsed
                : Visibility.Visible;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(LoadingVisibility))]
        [NotifyPropertyChangedFor(nameof(HintVisibility))]
        private bool _isAgreementLoading;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AgreementErrorVisibility))]
        [NotifyPropertyChangedFor(nameof(HintVisibility))]
        [NotifyPropertyChangedFor(nameof(SkipHintVisibility))]
        [NotifyPropertyChangedFor(nameof(CanAcceptAgreement))]
        private bool _hasAgreementLoadFailed;

        public Visibility LoadingVisibility => IsAgreementLoading ? Visibility.Visible : Visibility.Collapsed;

        public Visibility AgreementErrorVisibility =>
            HasAgreementLoadFailed ? Visibility.Visible : Visibility.Collapsed;

        public Visibility SkipHintVisibility =>
            HasAgreementLoadFailed ? Visibility.Visible : Visibility.Collapsed;

        public bool CanAcceptAgreement => Agreement.HasRead || HasAgreementLoadFailed;

        private static bool IsSimplifiedChinese
        {
            get
            {
                var culture = ResourceExtensions.CurrentCulture;
                if (string.IsNullOrWhiteSpace(culture))
                {
                    culture = Windows.System.UserProfile.GlobalizationPreferences.Languages.FirstOrDefault();
                }

                return culture != null && culture.StartsWith("zh", StringComparison.OrdinalIgnoreCase);
            }
        }

        public Task InitializeAgreementTextAsync()
        {
            if (IsAgreementLoading || Agreement.Text.Length > 0) return Task.CompletedTask;

            Agreement.IsChecked = false;
            IsAgreementLoading = false;
            HasAgreementLoadFailed = false;

            Agreement.ShowOriginal(GetOfflineAgreementText());
            return Task.CompletedTask;
        }

        private static string GetOfflineAgreementText()
        {
            if (IsSimplifiedChinese)
            {
                return """
                    FufuLauncher-Lite 本地使用说明

                    1. 本软件为轻量化本地分支，不收集遥测数据，不上报崩溃日志，也不包含第三方云同步服务。
                    2. 联网请求仅限于 miHoYo / HoYoVerse 官方域名及本地回环地址（localhost / 127.0.0.1），第三方镜像、推广页与在线协议拉取均已移除或禁用。
                    3. 账号凭据（Cookie / Token）、偏好设置、祈愿记录与插件配置均仅保存在你的本地设备中。在社区反馈问题时，请勿公开上传凭据或未脱敏日志。
                    4. 本软件并非米哈游 / HoYoVerse 官方产品。使用游戏、社区及相关账号服务时，请遵守对应官方的用户协议与服务条款。
                    5. 本软件按 MIT 许可协议“原样”提供，使用风险由使用者自行承担。
                    """.Replace("\r\n", "\n").Trim();
            }

            return """
                FufuLauncher-Lite Local Usage Notice

                1. This build is a lightweight local fork. It does not collect telemetry, upload crash reports, or include third-party cloud sync services.
                2. Outbound network requests are limited to official miHoYo / HoYoVerse domains and local loopback addresses (localhost / 127.0.0.1). Third-party mirrors, promotional links, and remote agreement fetching have been removed or disabled.
                3. Account credentials (cookies / tokens), preferences, wish records, and plugin settings are stored strictly on your local device. Never share credentials or unredacted logs publicly.
                4. This application is not an official miHoYo / HoYoVerse product. Your use of official games, communities, and accounts remains subject to their respective Terms of Service.
                5. This software is provided "as is" under the MIT License, and you use it at your own risk.
                """.Replace("\r\n", "\n").Trim();
        }

        public IAsyncRelayCommand TroubleshootIconsCommand
        {
            get;
        }

        public IAsyncRelayCommand BrowseDataPathCommand
        {
            get;
        }

        public IAsyncRelayCommand BrowseCachePathCommand
        {
            get;
        }

        [ObservableProperty] [NotifyPropertyChangedFor(nameof(IconTroubleshootHintVisibility))]
        private string _iconTroubleshootHint = string.Empty;

        public Visibility IconTroubleshootHintVisibility =>
            string.IsNullOrEmpty(IconTroubleshootHint) ? Visibility.Collapsed : Visibility.Visible;

        [ObservableProperty] [NotifyPropertyChangedFor(nameof(PathErrorVisibility))]
        private string _pathError = string.Empty;

        public Visibility PathErrorVisibility =>
            string.IsNullOrEmpty(PathError) ? Visibility.Collapsed : Visibility.Visible;

        public AgreementViewModel(ILocalSettingsService localSettingsService)
        {
            _localSettingsService = localSettingsService;
            Agreement.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName != nameof(AgreementDocument.HasRead)) return;
                OnPropertyChanged(nameof(HintVisibility));
                OnPropertyChanged(nameof(CanAcceptAgreement));
            };

            TroubleshootIconsCommand = new AsyncRelayCommand(OnIconsMissingAsync);
            BrowseDataPathCommand = new AsyncRelayCommand(PickDataPathAsync);
            BrowseCachePathCommand = new AsyncRelayCommand(PickCachePathAsync);
        }

        public void EnterIconCheckStep()
        {
            IsIconCheckMode = true;
        }

        public void EnterDataDirStep()
        {
            IsDataDirMode = true;
        }

        public async Task InitTelemetryChoiceAsync()
        {
            IsTelemetryEnabled = await TelemetryOptIn.ResolveEnabledAsync(_localSettingsService);
        }

        public async Task<bool> TryPrepareDataDirStepAsync()
        {
            try
            {
                var validationError = Helpers.AppPaths.ValidateCustomPaths(DataPath, CachePath);
                if (validationError != null)
                {
                    PathError = validationError;
                    return false;
                }

                Helpers.AppPaths.SaveCustomPaths(DataPath, CachePath);
                Helpers.AppPaths.FinalizeFirstRun();

                await TelemetryOptIn.SaveUserChoiceAsync(_localSettingsService, IsTelemetryEnabled);

                PathError = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                PathError = string.Format("StoragePath_Error_SaveFailed".GetLocalized(), ex.Message);
                DebugLog.Info("AgreementViewModel", $"[Agreement] TryPrepareDataDirStep failed: {ex}");
                return false;
            }
        }

        public void EnterTrustStep()
        {
            IsTrustMode = true;
        }

        public void EnterCompleteStep()
        {
            IsCompleteMode = true;
        }

        public async Task<bool> SaveAgreementAcceptedAsync()
        {
            try
            {
                if (await _localSettingsService.TrySaveSettingAsync("UserAgreementAccepted", true))
                {
                    return true;
                }

                PathError = string.Format("StoragePath_Error_SaveFailed".GetLocalized(), "UserAgreementAccepted");
                return false;
            }
            catch (Exception ex)
            {
                PathError = string.Format("StoragePath_Error_SaveFailed".GetLocalized(), ex.Message);
                DebugLog.Info("AgreementViewModel", $"[Agreement] SaveAgreementAcceptedAsync failed: {ex}");
                return false;
            }
        }

        public bool TryRestart()
        {
            if (AppRestartHelper.TryRestart())
            {
                return true;
            }

            DebugLog.Info("AgreementViewModel", "[Agreement] Manual restart failed");
            return false;
        }

        private Task OnIconsMissingAsync()
        {
            IconTroubleshootHint = IsSimplifiedChinese
                ? "离线排查建议：请确认系统已安装 Segoe Fluent Icons（Windows 11 默认自带）或 Segoe MDL2 Assets（Windows 10 默认自带）字体，必要时重启应用或检查系统字体设置。也可直接点击「显示正常」继续完成向导。"
                : "Offline troubleshooting: Make sure Segoe Fluent Icons (built into Windows 11) or Segoe MDL2 Assets (built into Windows 10) is installed in Windows Fonts, then restart the app if needed. You can also select \"Display Normal\" to continue.";
            return Task.CompletedTask;
        }

        private async Task PickDataPathAsync()
        {
            var folder = await PickFolderAsync();
            if (folder != null)
            {
                PathError = string.Empty;
                DataPath = folder;
            }
        }

        private async Task PickCachePathAsync()
        {
            var folder = await PickFolderAsync();
            if (folder != null)
            {
                PathError = string.Empty;
                CachePath = folder;
            }
        }

        private static async Task<string?> PickFolderAsync()
            => await FilePickerService.PickFolderAsync(null, PickerLocationId.ComputerFolder);
    }
}