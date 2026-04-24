

namespace DataDomain
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/14/2026
    /// Summary: This class represents a donation drop-off time slot for UC-CCW-05.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public class DonationDropOffTime
    {
        public string DropOffTimeID { get; set; } = string.Empty;
        public string UserID { get; set; } = string.Empty;
        public string? DonationID { get; set; }
        public DateTime DropOffDate { get; set; }
        public TimeSpan DropOffStartTime { get; set; }
        public TimeSpan DropOffEndTime { get; set; }
        public string Status { get; set; } = "Available"; // Available, Booked, Completed, Cancelled
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool Active { get; set; } = true;
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/14/2026
    /// Summary: Enumeration for drop-off time status values.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public enum DropOffTimeStatus
    {
        Available,
        Booked,
        Completed,
        Cancelled
    }


}
