using StoreLayoutTemplate.ViewModels;
using StoreLayoutTemplate.Infrastructure;

using Microsoft.UI.Xaml.Controls;

namespace StoreLayoutTemplate.Views
{
  public sealed partial class Settings : Page
  {
    public SettingsViewModel ViewModel { get; }

    public Settings()
    {
      ViewModel = ServiceContainer.Instance.GetService<SettingsViewModel>();
      DataContext = ViewModel;
      
      InitializeComponent();
    }
  }
}
