using System;

namespace DataDomain
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/10/2026
    /// Summary: Data class for Donation Check-in records (UC-GRP-64)
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/14/2026
    /// What Was Changed: Made Active, CreatedAt, UpdatedAt nullable for compatibility
    /// </summary>
    public class DonationCheckIn
    {
        public string DonationCheckInID { get; set; } = string.Empty;
        public string DonationID { get; set; } = string.Empty;
        public string ReceivingUserID { get; set; } = string.Empty;
        public string? ItemID { get; set; }
        public int ItemQuantity { get; set; }
        public string? Classification { get; set; }
        public decimal? Temperature { get; set; }
        public string StorageStatus { get; set; } = "Pending";
        public string? StorageLocation { get; set; }
        public DateTime CheckInDate { get; set; }
        public string? Notes { get; set; }
        public bool Active { get; set; } = true;
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}