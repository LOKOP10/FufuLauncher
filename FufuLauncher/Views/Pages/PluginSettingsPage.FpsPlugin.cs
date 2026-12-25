/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using FufuLauncher.Helpers;

namespace FufuLauncher.Views;

public sealed partial class PluginSettingsPage
{
    private static string FpsPluginDirectory => Path.Combine(AppContext.BaseDirectory, "Plugins", "FPS");
    private static string FpsPluginDllPath => Path.Combine(FpsPluginDirectory, "FPS.dll");

    private bool _hasShownFpsWarning = false;
    private bool _isEnforcingFpsDisable = false;

    private async Task CheckAndShowFpsWarningAsync()
    {
        if (ViewModel.SelectedPluginIndex == 1 && !_hasShownFpsWarning && XamlRoot != null)
        {
            _hasShownFpsWarning = true;

            var localSettings = App.GetService<FufuLauncher.Contracts.Services.ILocalSettingsService>();
            if (localSettings != null)
            {
                var hasDismissedObj = await localSettings.ReadSettingAsync("HasDismissedFpsWarning");
                bool hasDismissed = hasDismissedObj != null && Convert.ToBoolean(hasDismissedObj);

                if (hasDismissed)
                {
                    return;
                }

                var dialog = new ContentDialog
                {
                    Title = "Fps_CompatWarning_Title".GetLocalized(),
                    Content = "Fps_CompatWarning_Content".GetLocalized(),
                    PrimaryButtonText = "GotItBtn".GetLocalized(),
                    DefaultButton = ContentDialogButton.Primary,
                    XamlRoot = XamlRoot
                };

                var checkBox = new CheckBox
                {
                    Content = "Fps_CompatWarning_DontShow".GetLocalized(),
                    Margin = new Thickness(0, 16, 0, 0)
                };

                var stackPanel = new StackPanel();
                stackPanel.Children.Add(new TextBlock
                {
                    Text = dialog.Content.ToString(),
                    TextWrapping = TextWrapping.Wrap
                });
                stackPanel.Children.Add(checkBox);

                dialog.Content = stackPanel;

                await dialog.ShowAsync();

                if (checkBox.IsChecked == true)
                {
                    await localSettings.SaveSettingAsync("HasDismissedFpsWarning", true);
                }
            }
        }
    }

    private async Task EnforceFpsPluginDisableAsync()
    {
        _isEnforcingFpsDisable = true;
        try
        {
            await Task.Delay(500);

            if (File.Exists(FpsPluginDllPath))
            {
                try
                {
                    File.Delete(FpsPluginDllPath);
                }
                catch (Exception ex)
                {
                    DebugLog.Info("PluginSettingsPage.FpsPlugin",
                        $"Failed to force-remove FPS plugin files: {ex.Message}");
                }

                ViewModel.IsFpsPluginEnabled = true;
                await Task.Delay(100);
                ViewModel.IsFpsPluginEnabled = false;
            }
        }
        finally
        {
            _isEnforcingFpsDisable = false;
        }
    }
}
