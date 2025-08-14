using System.Collections.Generic;
using System.Windows.Input;
using StoreLayoutTemplate.Infrastructure;
using StoreLayoutTemplate.Services;
using StoreLayoutTemplate.Helpers;
using StoreLayoutTemplate.Consts;

namespace StoreLayoutTemplate.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private readonly ThemeService _themeService;
        private int _selectedThemeIndex;

        public SettingsViewModel(ThemeService themeService)
        {
            _themeService = themeService;
            
            ApplyThemeCommand = new RelayCommand(OnApplyTheme);
            
            InitializeThemeSettings();
        }

        public ICommand ApplyThemeCommand { get; }

        public List<string> ThemeOptions { get; } = new List<string>
        {
            "System Default",
            "Light",
            "Dark"
        };

        public int SelectedThemeIndex
        {
            get => _selectedThemeIndex;
            set
            {
                if (SetProperty(ref _selectedThemeIndex, value))
                {
                    SaveThemeSetting();
                }
            }
        }

        private void InitializeThemeSettings()
        {
            _selectedThemeIndex = (int)SettingsHelper.GetValue(Settings.Theme);
        }

        private void SaveThemeSetting()
        {
            SettingsHelper.SetValue(Settings.Theme, _selectedThemeIndex);
        }

        private void OnApplyTheme()
        {
            _themeService.SetTheme();
        }
    }
}
