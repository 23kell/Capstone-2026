using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace Examples.WPF
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/17/2026
    /// Summary: WPF ViewModel for displaying real-time notifications.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Initial Creation - CRS-VT-48 WPF Integration
    /// </summary>
    public class NotificationViewModel : INotifyPropertyChanged
    {
        private readonly IDonationNotificationService _notificationService;
        private readonly INotificationManager _notificationManager;
        private readonly string _currentUserID;

        public event PropertyChangedEventHandler PropertyChanged;

        #region Properties

        private ObservableCollection<Notification> _notifications;
        public ObservableCollection<Notification> Notifications
        {
            get => _notifications;
            set
            {
                _notifications = value;
                OnPropertyChanged(nameof(Notifications));
            }
        }

        private ObservableCollection<Notification> _unreadNotifications;
        public ObservableCollection<Notification> UnreadNotifications
        {
            get => _unreadNotifications;
            set
            {
                _unreadNotifications = value;
                OnPropertyChanged(nameof(UnreadNotifications));
            }
        }

        private int _unreadCount;
        public int UnreadCount
        {
            get => _unreadCount;
            set
            {
                _unreadCount = value;
                OnPropertyChanged(nameof(UnreadCount));
            }
        }

        private NotificationPreferences _userPreferences;
        public NotificationPreferences UserPreferences
        {
            get => _userPreferences;
            set
            {
                _userPreferences = value;
                OnPropertyChanged(nameof(UserPreferences));
            }
        }

        #endregion

        #region Constructor

        public NotificationViewModel(IDonationNotificationService notificationService, 
                                INotificationManager notificationManager, 
                                string userID)
        {
            _notificationService = notificationService;
            _notificationManager = notificationManager;
            _currentUserID = userID;

            Notifications = new ObservableCollection<Notification>();
            UnreadNotifications = new ObservableCollection<Notification>();

            LoadNotifications();
            LoadUserPreferences();
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Shows a real-time alert in WPF
        /// </summary>
        public async Task ShowRealTimeAlertAsync(Notification notification)
        {
            try
            {
                // Check if we're on the UI thread
                if (Application.Current.Dispatcher.CheckAccess())
                {
                    // We're on the UI thread, update directly
                    AddRealTimeAlert(notification);
                }
                else
                {
                    // We're on a background thread, invoke on UI thread
                    await Application.Current.Dispatcher.InvokeAsync(() => 
                        AddRealTimeAlert(notification));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error showing real-time alert: {ex.Message}", 
                    "Notification Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Refreshes notifications from the service
        /// </summary>
        public async Task RefreshNotificationsAsync()
        {
            try
            {
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    LoadNotifications();
                    UpdateUnreadCount();
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error refreshing notifications: {ex.Message}", 
                    "Notification Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Marks a notification as read
        /// </summary>
        public async Task MarkAsReadAsync(string notificationID)
        {
            try
            {
                bool success = _notificationManager.MarkNotificationAsRead(notificationID);
                if (success)
                {
                    await Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        var notification = Notifications.FirstOrDefault(n => n.NotificationID == notificationID);
                        if (notification != null)
                        {
                            notification.IsRead = true;
                            OnPropertyChanged(nameof(Notifications));
                            UpdateUnreadCount();
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error marking notification as read: {ex.Message}", 
                    "Notification Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Updates user notification preferences
        /// </summary>
        public async Task UpdatePreferencesAsync(NotificationPreferences preferences)
        {
            try
            {
                bool success = _notificationManager.UpdateUserNotificationPreferences(preferences);
                if (success)
                {
                    await Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        UserPreferences = preferences;
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating preferences: {ex.Message}", 
                    "Notification Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Private Methods

        private void LoadNotifications()
        {
            try
            {
                var allNotifications = _notificationManager.GetUserNotifications(_currentUserID);
                var unreadNotifications = _notificationManager.GetUnreadNotifications(_currentUserID);

                Notifications.Clear();
                foreach (var notification in allNotifications.OrderByDescending(n => n.CreatedAt))
                {
                    Notifications.Add(notification);
                }

                UnreadNotifications.Clear();
                foreach (var notification in unreadNotifications.OrderByDescending(n => n.CreatedAt))
                {
                    UnreadNotifications.Add(notification);
                }

                UpdateUnreadCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading notifications: {ex.Message}", 
                    "Notification Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadUserPreferences()
        {
            try
            {
                UserPreferences = _notificationManager.GetUserNotificationPreferences(_currentUserID);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading user preferences: {ex.Message}", 
                    "Notification Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddRealTimeAlert(Notification notification)
        {
            // Add to the top of the notifications list
            Notifications.Insert(0, notification);
            
            // Add to unread if not read
            if (!notification.IsRead)
            {
                UnreadNotifications.Insert(0, notification);
                UpdateUnreadCount();
            }

            // Show WPF notification popup
            ShowNotificationPopup(notification);
        }

        private void ShowNotificationPopup(Notification notification)
        {
            // Create a custom WPF notification window or use MessageBox
            string message = $"{notification.Title}\n\n{notification.Message}";
            
            if (notification.Priority == NotificationPriority.High)
            {
                MessageBox.Show(message, "High Priority Notification", 
                    MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
            else if (notification.Priority == NotificationPriority.Medium)
            {
                MessageBox.Show(message, "Notification", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                // For low priority, you might want to show a subtle toast notification
                // This is where you could integrate with Windows Toast Notifications
                MessageBox.Show(message, "Notification", 
                    MessageBoxButton.OK, MessageBoxImage.Asterisk);
            }
        }

        private void UpdateUnreadCount()
        {
            UnreadCount = UnreadNotifications.Count;
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}
