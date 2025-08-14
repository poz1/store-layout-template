using System;

using StoreLayoutTemplate.Helpers;
using StoreLayoutTemplate.Services;
using StoreLayoutTemplate.Views;
using StoreLayoutTemplate.Infrastructure;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace StoreLayoutTemplate
{
  sealed partial class App : Application
  {
    public Window MainWindow { get; private set; }

    public App()
    {
      InitializeComponent();

      SettingsHelper.CreateSettings();
      
      // Initialize MVVM infrastructure
      ServiceContainer.Initialize();
    }

    public ThemeService ThemeService { get; private set; }

    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs e)
    {
      MainWindow = new MainWindow();
      MainWindow.Activate();
    }

    void OnNavigationFailed(object sender, NavigationFailedEventArgs e)
    {
      throw new Exception("Failed to load Page " + e.SourcePageType.FullName);
    }
  }
}