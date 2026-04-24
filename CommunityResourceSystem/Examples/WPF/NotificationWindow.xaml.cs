using System;
using System.Windows;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace Examples.WPF
{
    public partial class NotificationWindow : Window
    {
        private readonly NotificationViewModel _viewModel;

        public NotificationWindow(IDonationNotificationService notificationService, 
                                INotificationManager notificationManager, 
                                string userID)
        {
            InitializeComponent();
            _viewModel = new NotificationViewModel(notificationService, notificationManager, userID);
            DataContext = _viewModel;
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await _viewModel.RefreshNotificationsAsync();
        }

        private async void MarkAsRead_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && 
                button.Tag is string notificationID)
            {
                await _viewModel.MarkAsReadAsync(notificationID);
            }
        }

        private async void MarkAllAsRead_Click(object sender, RoutedEventArgs e)
        {
            foreach (var notification in _viewModel.UnreadNotifications)
            {
                await _viewModel.MarkAsReadAsync(notification.NotificationID);
            }
        }

        private async void SavePreferences_Click(object sender, RoutedEventArgs e)
        {
            await _viewModel.UpdatePreferencesAsync(_viewModel.UserPreferences);
            MessageBox.Show("Preferences saved successfully!", "Success", 
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
