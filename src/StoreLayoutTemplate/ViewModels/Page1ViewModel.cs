using System.Collections.ObjectModel;
using StoreLayoutTemplate.Models;

namespace StoreLayoutTemplate.ViewModels
{
    public class Page1ViewModel : BaseViewModel
    {
        private string _pageTitle = "Page title";
        private string _appTitle = "App title";
        private string _appDescription = "Some kind of content";

        public Page1ViewModel()
        {
            InitializeContentItems();
        }

        public string PageTitle
        {
            get => _pageTitle;
            set => SetProperty(ref _pageTitle, value);
        }

        public string AppTitle
        {
            get => _appTitle;
            set => SetProperty(ref _appTitle, value);
        }

        public string AppDescription
        {
            get => _appDescription;
            set => SetProperty(ref _appDescription, value);
        }

        public ObservableCollection<ContentItem> ContentItems { get; } = new ObservableCollection<ContentItem>();

        private void InitializeContentItems()
        {
            for (int i = 0; i < 10; i++)
            {
                ContentItems.Add(new ContentItem
                {
                    Id = i,
                    Title = $"Item {i}",
                    Description = $"Description for item {i}",
                    ImageSource = "ms-appx:///Assets/StoreLogo.png"
                });
            }
        }
    }
}
