using System;

using StoreLayoutTemplate.Consts;
using StoreLayoutTemplate.Helpers;

using Microsoft.UI;
using Microsoft.UI.Xaml;
using WinRT.Interop;

namespace StoreLayoutTemplate.Services
{
  public class ThemeService
  {
    private readonly Window _currentWindow;

    public ThemeService(Window currentWindow)
    {
      _currentWindow = currentWindow;
    }

    public void SetTheme()
    {
      if (_currentWindow == null)
      {
        return;
      }

      var themeSetting = (int)SettingsHelper.GetValue(Settings.Theme);

      if (themeSetting == 0)
      {
        (_currentWindow.Content as FrameworkElement).RequestedTheme = ElementTheme.Default;
      }
      else
      {
        var isLightTheme = themeSetting == 1;

        (_currentWindow.Content as FrameworkElement).RequestedTheme = isLightTheme ? ElementTheme.Light : ElementTheme.Dark;
      }
    }
  }
}