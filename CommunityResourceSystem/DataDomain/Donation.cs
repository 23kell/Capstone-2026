namespace DataDomain
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: This class represents a donation made by a user.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/15/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class Donation
    {
        public string DonationID { get; set; } = string.Empty;
        public string UserID { get; set; } = string.Empty;
        public string? ProviderID { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? GivenName { get; set; }
        public string? FamilyName { get; set; }
        public string? DonationDescription { get; set; }
        public DateTime DonationDate { get; set; }
        public bool Active { get; set; } = true;
        public string Status { get; set; } = "Pending"; // Pending, Approved, Declined, Paused, Completed
        public string HandoffType { get; set; } = "Drop-off"; // Drop-off, Pick-up
        public string? Notes { get; set; }
        public List<DonationLine> DonationLines { get; set; } = new List<DonationLine>();
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: This class represents a single line item within a donation.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/15/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationLine
    {
        public int DonationLineID { get; set; }
        public required string DonationID { get; set; }
        public int ItemQuantity { get; set; }
        public string? LineDescription { get; set; }
        public bool Perishable { get; set; }
        public bool Active { get; set; } = true;
        public string? Notes { get; set; }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/02/2026
    /// Summary: This class represents the result of donation operations like pause/reschedule.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/02/2026
    /// What Was Changed: Initial Creation - Pause/Reschedule Feature
    /// </summary>
    public class DonationOperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int RowsAffected { get; set; }

        public static DonationOperationResult Successful(string message, int rowsAffected = 1)
        {
            return new DonationOperationResult
            {
                Success = true,
                Message = message,
                RowsAffected = rowsAffected
            };
        }

        public static DonationOperationResult Failed(string message, int rowsAffected = 0)
        {
            return new DonationOperationResult
            {
                Success = false,
                Message = message,
                RowsAffected = rowsAffected
            };
        }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: This class holds aggregated statistics for a user's donations.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/15/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class UserDonationStats
    {
        public int TotalDonations { get; set; }
        public int TotalItems { get; set; }
        public int TotalQuantity { get; set; }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/04/2026
    /// Summary: This class represents a donation receipt for UC-DON-19.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/04/2026
    /// What Was Changed: Initial Creation - Donation Receipt Feature
    /// </summary>
    public class DonationReceipt
    {
        public string ReceiptID { get; set; } = string.Empty;
        public string DonationID { get; set; } = string.Empty;
        public string UserID { get; set; } = string.Empty;
        public ReceiptType ReceiptType { get; set; } = ReceiptType.Digital;
        public DeliveryMethod DeliveryMethod { get; set; } = DeliveryMethod.Email;
        public string? RecipientEmail { get; set; }
        public string? RecipientPhone { get; set; }
        public string ReceiptContent { get; set; } = string.Empty;
        public string? ThankYouMessage { get; set; }
        public DeliveryStatus DeliveryStatus { get; set; } = DeliveryStatus.Pending;
        public DateTime? SentAt { get; set; }
        public int DeliveryAttempts { get; set; } = 0;
        public int MaxRetries { get; set; } = 3;
        public DateTime? LastDeliveryAttempt { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? Notes { get; set; }

        // Navigation properties
        public Donation? Donation { get; set; }
        public User? User { get; set; }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/04/2026
    /// Summary: Enum for receipt types.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/04/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public enum ReceiptType
    {
        Digital = 0,
        Print = 1
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/04/2026
    /// Summary: Enum for delivery methods.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/04/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public enum DeliveryMethod
    {
        Email = 0,
        SMS = 1,
        Portal = 2,
        Print = 3
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/04/2026
    /// Summary: Enum for delivery status.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/04/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public enum DeliveryStatus
    {
        Pending = 0,
        Sent = 1,
        Failed = 2,
        Retrying = 3
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/04/2026
    /// Summary: This class represents the result of receipt operations.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/04/2026
    /// What Was Changed: Initial Creation - Donation Receipt Feature
    /// </summary>
    public class ReceiptOperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? ReceiptID { get; set; }
        public int RowsAffected { get; set; }

        public static ReceiptOperationResult Successful(string message, string? receiptID = null, int rowsAffected = 1)
        {
            return new ReceiptOperationResult
            {
                Success = true,
                Message = message,
                ReceiptID = receiptID,
                RowsAffected = rowsAffected
            };
        }

        public static ReceiptOperationResult Failed(string message, int rowsAffected = 0)
        {
            return new ReceiptOperationResult
            {
                Success = false,
                Message = message,
                RowsAffected = rowsAffected
            };
        }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: This class represents a donation requirement for different categories of items.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation - Added for UC-REQ-25 See Requirements for Donation
    /// </summary>
    public class DonationRequirement
    {
        public string RequirementID { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // Quickly Perishable, Non-Perishable, etc.
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Guidelines { get; set; }
        public string? Requirements { get; set; }
        public string? ProhibitedItems { get; set; }
        public string? StorageRequirements { get; set; }
        public string? ExpirationInfo { get; set; }
        public string? ContactInfo { get; set; }
        public string? DownloadURL { get; set; }
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: This class represents the result of a donation requirement operation.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationRequirementOperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? RequirementID { get; set; }
        public int RowsAffected { get; set; }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: This class represents a filtered view of donation requirements for display purposes.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationRequirementFilter
    {
        public string? Category { get; set; }
        public string? SearchTerm { get; set; }
        public bool? IsActive { get; set; } = true;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: This class represents paginated results for donation requirements.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationRequirementPaginatedResult
    {
        public List<DonationRequirement> Requirements { get; set; } = new List<DonationRequirement>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
