using System;
using Microsoft.UI.Xaml.Controls;

namespace StoreLayoutTemplate.Services
{
    public interface INavigationService
    {
        void Navigate(Type pageType);
        void Navigate(Type pageType, object parameter);
        bool CanGoBack { get; }
        void GoBack();
        void SetFrame(Frame frame);
    }

    public class NavigationService : INavigationService
    {
        private Frame _frame;

        public bool CanGoBack => _frame?.CanGoBack ?? false;

        public void SetFrame(Frame frame)
        {
            _frame = frame;
        }

        public void Navigate(Type pageType)
        {
            Navigate(pageType, null);
        }

        public void Navigate(Type pageType, object parameter)
        {
            if (_frame == null)
                throw new InvalidOperationException("Frame not set. Call SetFrame first.");

            _frame.Navigate(pageType, parameter);
        }

        public void GoBack()
        {
            if (CanGoBack)
                _frame.GoBack();
        }
    }
}
