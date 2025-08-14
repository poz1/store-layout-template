using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using StoreLayoutTemplate.Infrastructure;
using StoreLayoutTemplate.Models;
using StoreLayoutTemplate.Services;
using StoreLayoutTemplate.Views;
using Microsoft.UI.Xaml;

namespace StoreLayoutTemplate.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly INavigationService _navigationService;
        private readonly ThemeService _themeService;
        private double _titleBarOpacity = 1.0;
        private NavigationItem _selectedNavigationItem;

        public MainViewModel(INavigationService navigationService, ThemeService themeService)
        {
            _navigationService = navigationService;
            _themeService = themeService;
            
            NavigationCommand = new RelayCommand<NavigationViewItemInvokedEventArgs>(OnNavigationInvoked);
            WindowActivatedCommand = new RelayCommand<WindowActivationState>(OnWindowActivated);
            
            InitializeNavigationItems();
        }

        public ICommand NavigationCommand { get; }
        public ICommand WindowActivatedCommand { get; }

        public List<NavigationItem> NavigationItems { get; private set; }

        public NavigationItem SelectedNavigationItem
        {
            get => _selectedNavigationItem;
            set => SetProperty(ref _selectedNavigationItem, value);
        }

        public double TitleBarOpacity
        {
            get => _titleBarOpacity;
            set => SetProperty(ref _titleBarOpacity, value);
        }

        public string WindowTitle { get; } = "Store Layout Template";

        private void InitializeNavigationItems()
        {
            NavigationItems = new List<NavigationItem>
            {
                new NavigationItem { Title = "Page 1", Tag = "page1", PageType = typeof(Page1) },
                new NavigationItem { Title = "Page 2", Tag = "page2", PageType = typeof(Page2) }
            };

            // Set default selection
            SelectedNavigationItem = NavigationItems[0];
        }

        public void Initialize()
        {
            // Navigate to the first page by default
            _navigationService.Navigate(typeof(Page1));
        }

        private void OnNavigationInvoked(NavigationViewItemInvokedEventArgs args)
        {
            if (args.InvokedItemContainer?.Tag is string tag)
            {
                var navigationItem = NavigationItems.FirstOrDefault(item => item.Tag == tag);
                if (navigationItem != null)
                {
                    SelectedNavigationItem = navigationItem;
                    _navigationService.Navigate(navigationItem.PageType);
                }
            }
            else if (args.IsSettingsInvoked)
            {
                _navigationService.Navigate(typeof(Settings));
            }
        }

        private void OnWindowActivated(WindowActivationState activationState)
        {
            TitleBarOpacity = activationState != WindowActivationState.Deactivated ? 1.0 : 0.5;
        }
    }
}
