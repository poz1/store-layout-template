using System.Collections.ObjectModel;
using System.Windows.Input;
using StoreLayoutTemplate.Infrastructure;
using StoreLayoutTemplate.Models;

namespace StoreLayoutTemplate.ViewModels
{
    public class Page2ViewModel : BaseViewModel
    {
        private ContentItem _selectedItem;
        private string _statusMessage = "Ready";

        public Page2ViewModel()
        {
            InitializeContentItems();
            SelectItemCommand = new RelayCommand<ContentItem>(OnSelectItem);
        }

        public ICommand SelectItemCommand { get; }

        public ObservableCollection<ContentItem> ContentItems { get; } = new ObservableCollection<ContentItem>();

        public ContentItem SelectedItem
        {
            get => _selectedItem;
            set => SetProperty(ref _selectedItem, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        private void InitializeContentItems()
        {
            for (int i = 0; i < 15; i++)
            {
                ContentItems.Add(new ContentItem
                {
                    Id = i,
                    Title = $"Page 2 Item {i}",
                    Description = $"This is a detailed description for item {i} on page 2",
                    ImageSource = "ms-appx:///Assets/StoreLogo.png"
                });
            }
        }

        private void OnSelectItem(ContentItem item)
        {
            SelectedItem = item;
            StatusMessage = $"Selected: {item?.Title ?? "None"}";
        }
    }
}
