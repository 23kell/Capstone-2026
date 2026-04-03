

namespace DataDomain
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/15/2026
    /// Summary: This class represents a notification for the notification center.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Enhanced for CRS-VT-48 - Added notification preferences, business announcements, and real-time alert support
    /// </summary>
    public class Notification
    {
        public string NotificationID { get; set; } = string.Empty;
        public string UserID { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; } = NotificationType.TransactionUpdate;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? Notes { get; set; }
        public bool IsRead { get; set; } = false;
        public string? DonationID { get; set; }
        public string? BusinessID { get; set; }
        public bool RealTimeAlertSent { get; set; } = false;
        public DateTime? RealTimeAlertSentAt { get; set; }
        public NotificationPriority Priority { get; set; } = NotificationPriority.Medium;
        public string? ActionURL { get; set; }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/17/2026
    /// Summary: Enumeration for different types of notifications.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public enum NotificationType
    {
        TransactionUpdate = 0,
        BusinessAnnouncement = 1,
        DonationStatus = 2,
        ReceiptGenerated = 3,
        DeliveryReminder = 4,
        SystemAlert = 5,
        PickUpConfirmation = 6,
        Completion = 7,
        Cancellation = 8
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/17/2026
    /// Summary: Enumeration for notification priority levels.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public enum NotificationPriority
    {
        Low = 0,
        Medium = 1,
        High = 2,
        Critical = 3
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/17/2026
    /// Summary: Class representing user notification preferences.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class NotificationPreferences
    {
        public string UserID { get; set; } = string.Empty;
        public bool EnableRealTimeAlerts { get; set; } = true;
        public bool EnableTransactionNotifications { get; set; } = true;
        public bool EnableBusinessAnnouncements { get; set; } = true;
        public bool EnableSystemAlerts { get; set; } = true;
        public bool EnableEmailNotifications { get; set; } = false;
        public bool EnableSMSNotifications { get; set; } = false;
        public NotificationPriority MinimumAlertPriority { get; set; } = NotificationPriority.Medium;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/17/2026
    /// Summary: Class representing a business announcement to be sent to donors.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class BusinessAnnouncement
    {
        public string AnnouncementID { get; set; } = string.Empty;
        public string BusinessID { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? ActionURL { get; set; }
        public NotificationPriority Priority { get; set; } = NotificationPriority.Medium;
        public bool IsActive { get; set; } = true;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/17/2026
    /// Summary: Result class for notification operations.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class NotificationOperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? NotificationID { get; set; }
        public int RowsAffected { get; set; }
        public bool RealTimeAlertSent { get; set; } = false;

        public static NotificationOperationResult Successful(string message, string? notificationID = null, int rowsAffected = 1, bool realTimeAlertSent = false)
        {
            return new NotificationOperationResult
            {
                Success = true,
                Message = message,
                NotificationID = notificationID,
                RowsAffected = rowsAffected,
                RealTimeAlertSent = realTimeAlertSent
            };
        }

        public static NotificationOperationResult Failed(string message, int rowsAffected = 0)
        {
            return new NotificationOperationResult
            {
                Success = false,
                Message = message,
                RowsAffected = rowsAffected
            };
        }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/17/2026
    /// Summary: Class for real-time alert data sent to UI.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/17/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class RealTimeAlert
    {
        public string NotificationID { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public NotificationPriority Priority { get; set; }
        public string? ActionURL { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? DonationID { get; set; }
        public string? BusinessID { get; set; }
    }
}
