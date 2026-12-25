/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace FufuLauncher.ViewModels;

public partial class PluginSettingsViewModel
{
    private static Task<bool> CheckHwidAuthorizationAsync() => Task.FromResult(false);

    public Task TriggerBackgroundAuthCheckAsync() => Task.CompletedTask;

    private Task InitializeAuthAndReloadAsync() => Task.CompletedTask;

    public Task StartAsynchronousAuthAsync() => Task.CompletedTask;

    private Task VerifyAndApplyDevFeaturesAsync()
    {
        _isDevFeaturesEnabled = false;
        OnPropertyChanged(nameof(IsDevFeaturesEnabled));
        SaveDevFeaturesSetting(false);
        return Task.CompletedTask;
    }

    private Task VerifyAndApplyDevFeaturesOnStartupAsync()
    {
        _isDevFeaturesEnabled = false;
        OnPropertyChanged(nameof(IsDevFeaturesEnabled));
        SaveDevFeaturesSetting(false);
        return Task.CompletedTask;
    }

    private void SaveDevFeaturesSetting(bool isEnabled)
    {
        var localSettings = App.GetService<FufuLauncher.Contracts.Services.ILocalSettingsService>();
        if (localSettings != null)
        {
            _ = localSettings.SaveSettingAsync("IsDevFeaturesEnabled", isEnabled);
        }
    }
}
