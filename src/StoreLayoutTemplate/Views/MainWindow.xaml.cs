using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using StoreLayoutTemplate.ViewModels;
using StoreLayoutTemplate.Infrastructure;
using StoreLayoutTemplate.Services;
using WinRT.Interop;

namespace StoreLayoutTemplate.Views
{
    public sealed partial class MainWindow : Window
    {
        public MainViewModel ViewModel { get; }

        public MainWindow()
        {
            ViewModel = ServiceContainer.Instance.GetService<MainViewModel>();
            
            InitializeComponent();
            
            SetupTitleBar();
            SetupNavigation();
            
            // Initialize the ViewModel
            ViewModel.Initialize();
        }

        private void SetupTitleBar()
        {
            ExtendsContentIntoTitleBar = true;
            SetTitleBar(TitleBarGrid);
            
            // Set up theme service with the new window
            var themeService = new ThemeService(this);
            ServiceContainer.Instance.RegisterSingleton<ThemeService>(themeService);
            themeService.SetTheme();
            
            Activated += OnWindowActivated;
        }

        private void SetupNavigation()
        {
            var navigationService = ServiceContainer.Instance.GetService<INavigationService>();
            navigationService.SetFrame(ContentFrame);
        }

        private void OnWindowActivated(object sender, WindowActivatedEventArgs e)
        {
            ViewModel.WindowActivatedCommand.Execute(e.WindowActivationState);
        }

        private void Navigate(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            ViewModel.NavigationCommand.Execute(args);
        }
    }
}
