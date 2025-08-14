using StoreLayoutTemplate.ViewModels;
using StoreLayoutTemplate.Infrastructure;

using Microsoft.UI.Xaml.Controls;

namespace StoreLayoutTemplate.Views
{
  public sealed partial class Page1 : Page
  {
    public Page1ViewModel ViewModel { get; }

    public Page1()
    {
      InitializeComponent();
      
      ViewModel = ServiceContainer.Instance.GetService<Page1ViewModel>();
      DataContext = ViewModel;
    }
  }
}
