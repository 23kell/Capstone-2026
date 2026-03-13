

namespace DataDomain
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/15/2026
    /// Summary: This class represents a simple notification for the notification center.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public class Notification
    {
        public string NotificationID { get; set; } = string.Empty;
        public string UserID { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // "Completion", "Cancellation"
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; } = false;
        public string? DonationID { get; set; }
    }
}
