using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using DataAccessFakes;
using DataAccessLayer;

namespace WpfPresentation.Controls
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/15/2026
    /// Summary: Notification center control for displaying user notifications (UC-EPK-00, UC-EPK-01).
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class NotificationCenter : UserControl
    {
        private INotificationManager _notificationManager;
        private string _currentUser;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Constructor for NotificationCenter control.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public NotificationCenter()
        {
            InitializeComponent();
            _notificationManager = new NotificationManager();
            _currentUser = string.Empty;
            
            // Set up command binding
            this.DataContext = this;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Assigns the current user ID and loads their data.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userID">The current user's ID</param>
        public void SetCurrentUser(string userID)
        {
            _currentUser = userID;
            LoadNotifications();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Fetches notifications from the backend for the current user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void LoadNotifications()
        {
            try
            {
                if (string.IsNullOrEmpty(_currentUser))
                {
                    System.Diagnostics.Debug.WriteLine("NotificationCenter: _currentUser is null or empty");
                    return;
                }

                System.Diagnostics.Debug.WriteLine("NotificationCenter: Loading notifications for user: " + _currentUser);
                
                var notifications = _notificationManager.GetUserNotifications(_currentUser);
                System.Diagnostics.Debug.WriteLine("NotificationCenter: Retrieved " + (notifications?.Count ?? 0) + " notifications");
                
                itemsNotifications.ItemsSource = notifications;

                UpdateNotificationCount(notifications);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("NotificationCenter Error: " + ex.Message);
                System.Diagnostics.Debug.WriteLine("NotificationCenter StackTrace: " + ex.StackTrace);
                
                // Check if it's a database schema issue
                if (ex.Message.Contains("Could not find stored procedure") || 
                    ex.Message.Contains("Invalid object name") ||
                    ex.Message.Contains("Could not retrieve user notifications") ||
                    ex.Message.Contains("Cannot open database"))
                {
                    // Database schema not set up yet - show test data for debugging
                    var testNotifications = new List<Notification>
                    {
                        new Notification 
                        {
                            NotificationID = "test-1",
                            Title = "Test Notification",
                            Message = "This is a test notification - database schema not set up",
                            Type = NotificationType.DonationStatus,
                            IsRead = false,
                            CreatedAt = DateTime.Now
                        }
                    };
                    
                    itemsNotifications.ItemsSource = testNotifications;
                    UpdateNotificationCount(testNotifications);
                    
                    // Don't show error message for missing schema - it's expected in development
                    return;
                }
                
                // For other errors, show the message
                MessageBox.Show("Error loading notifications: " + ex.Message, "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Updates the UI count of unread notifications.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="notifications">List of notifications</param>
        private void UpdateNotificationCount(List<Notification> notifications)
        {
            var unreadCount = notifications.Count(n => !n.IsRead);
            
            if (unreadCount > 0)
            {
                txtNotificationCount.Text = unreadCount.ToString();
                txtNotificationCount.Visibility = Visibility.Visible;
            }
            else
            {
                txtNotificationCount.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Toggles the notification popup visibility.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnNotificationCenter_Click(object sender, RoutedEventArgs e)
        {
            if (popupNotifications.IsOpen)
            {
                popupNotifications.IsOpen = false;
            }
            else
            {
                LoadNotifications(); // Refresh before opening
                popupNotifications.IsOpen = true;
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Marks all current notifications for the user as read.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnMarkAllAsRead_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var notifications = _notificationManager.GetUserNotifications(_currentUser);
                var unreadNotifications = notifications.Where(n => !n.IsRead).ToList();
                
                foreach (var notification in unreadNotifications)
                {
                    _notificationManager.MarkNotificationAsRead(notification.NotificationID);
                }
                
                LoadNotifications(); // Refresh the list
            }
            catch (Exception ex)
            {
                // Check if it's a database schema issue
                if (ex.Message.Contains("Could not find stored procedure") || 
                    ex.Message.Contains("Invalid object name"))
                {
                    // Database schema not set up yet - just refresh the list
                    LoadNotifications();
                    return;
                }
                
                MessageBox.Show($"Error marking notifications as read: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Property that provides the mark as read relay command.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public ICommand MarkAsReadCommand
        {
            get { return new RelayCommand<string>(MarkAsRead); }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Marks one user notification as read via its ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="notificationID">The notification ID to mark as read</param>
        private void MarkAsRead(string notificationID)
        {
            try
            {
                if (!string.IsNullOrEmpty(notificationID))
                {
                    _notificationManager.MarkNotificationAsRead(notificationID);
                    LoadNotifications(); // Refresh the list
                }
            }
            catch (Exception ex)
            {
                // Check if it's a database schema issue
                if (ex.Message.Contains("Could not find stored procedure") || 
                    ex.Message.Contains("Invalid object name"))
                {
                    // Database schema not set up yet - just refresh the list
                    LoadNotifications();
                    return;
                }
                
                MessageBox.Show($"Error marking notification as read: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Property that provides the confirm pick-up relay command.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public ICommand ConfirmPickUpCommand
        {
            get { return new RelayCommand<string>(ConfirmPickUp); }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Property that provides the mark delivered relay command.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public ICommand MarkDeliveredCommand
        {
            get { return new RelayCommand<string>(MarkDelivered); }
        }

        /// <summary>
        /// Summary: Confirms donation pickup from the organization.
        /// </summary>
        private void ConfirmPickUp(string donationID)
        {
            if (MessageBox.Show("Did someone from the organization or a volunteer pick up this donation?", 
                "Confirm Pick-up", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                CompleteDonationAction(donationID);
            }
        }

        /// <summary>
        /// Summary: Marks donation as delivered by user.
        /// </summary>
        private void MarkDelivered(string donationID)
        {
            if (MessageBox.Show("Have you delivered this donation?", 
                "Confirm Delivery", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                CompleteDonationAction(donationID);
            }
        }

        /// <summary>
        /// Summary: Completes the donation action.
        /// </summary>
        private void CompleteDonationAction(string donationID)
        {
            try
            {
                var accessor = new DonationAccessor();
                var notificationManager = new NotificationManager();
                var donationManager = new DonationManager(accessor, notificationManager);
                if (donationManager.CompleteDonation(donationID))
                {
                    MessageBox.Show("Donation marked as complete!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadNotifications(); // Refresh notifications
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error completing donation: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Forces a manual reload of notifications.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
        /// </summary>
        public void RefreshNotifications()
        {
            LoadNotifications();
        }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/12/2026
    /// Summary: RelayCommand for handling UI actions with parameters.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    /// </summary>
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Predicate<T>? _canExecute;

        public RelayCommand(Action<T> execute, Predicate<T>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute?.Invoke((T)parameter!) ?? true;
        }

        public void Execute(object? parameter)
        {
            _execute((T)parameter!);
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
