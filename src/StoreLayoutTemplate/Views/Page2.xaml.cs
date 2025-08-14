using StoreLayoutTemplate.ViewModels;
using StoreLayoutTemplate.Infrastructure;

using Microsoft.UI.Xaml.Controls;

namespace StoreLayoutTemplate.Views
{
  public sealed partial class Page2 : Page
  {
    public Page2ViewModel ViewModel { get; }

    public Page2()
    {
      ViewModel = ServiceContainer.Instance.GetService<Page2ViewModel>();
      DataContext = ViewModel;
      
      InitializeComponent();
    }
  }
}
