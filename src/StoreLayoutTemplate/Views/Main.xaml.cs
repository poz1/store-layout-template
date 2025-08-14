using System;
using System.Linq;

using Microsoft.UI.Xaml.Controls;
using StoreLayoutTemplate.ViewModels;
using StoreLayoutTemplate.Infrastructure;
using StoreLayoutTemplate.Services;

using Microsoft.UI.Xaml;

namespace StoreLayoutTemplate.Views
{
  public sealed partial class Main : Page
  {
    public MainViewModel ViewModel { get; }

    public Main()
    {
      ViewModel = ServiceContainer.Instance.GetService<MainViewModel>();
      DataContext = ViewModel;
      
      InitializeComponent();

      // Set up navigation service
      var navigationService = ServiceContainer.Instance.GetService<INavigationService>();
      navigationService.SetFrame(ContentFrame);
      
      // Initialize the ViewModel
      ViewModel.Initialize();
    }

    private void Navigate(Microsoft.UI.Xaml.Controls.NavigationView sender, Microsoft.UI.Xaml.Controls.NavigationViewItemInvokedEventArgs args)
    {
      ViewModel.NavigationCommand.Execute(args);
    }
  }
}