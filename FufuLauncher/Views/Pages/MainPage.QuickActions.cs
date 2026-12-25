/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Diagnostics;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;
using FufuLauncher.Services.Background;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FufuLauncher.Views;

public sealed partial class MainPage
{
    #region 令牌刷新与弹层选择

    private async void RefreshTokenButton_Click(object sender, RoutedEventArgs e)
    {
        await App.GetService<AccountManager>().RefreshActiveCookiesAsync();
    }

    private double GetIconOpacity(bool isEnabled)
    {
        return isEnabled ? 1.0 : 0.4;
    }

    private void BackgroundGridView_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is BackgroundUrlInfo info)
        {
            ViewModel.SelectSpecificBackgroundCommand.Execute(info);

            BackgroundFlyout.Hide();
        }
    }

    private void OnOpenOfficialBackgroundWindowClick(object sender, RoutedEventArgs e)
    {
        BackgroundFlyout.Hide();
        OfficialBackgroundWindow.ShowOrActivate();
    }

    private void InjectionModuleListView_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is InjectionModuleInfo module)
        {
            ViewModel.SelectInjectionModuleCommand.Execute(module);

            InjectionModuleFlyout.Hide();
        }
    }

    #endregion
}
