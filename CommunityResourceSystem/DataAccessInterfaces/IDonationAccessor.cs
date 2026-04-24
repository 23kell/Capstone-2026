
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/08/2026
    /// Summary: Interface for Donation data access. Defines contract for database operations related to donations.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public interface IDonationAccessor
    {
        

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Inserts a new donation record into the database using user parameters.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userId">The ID of the user making the donation</param>
        /// <param name="Email">The email of the user making the donation</param>
        /// <param name="description">Description of the donation</param>
        /// <param name="donationDate">Date of the donation</param>
        /// <param name="providerID">ID of the service provider receiving the donation</param>
        /// <param name="handoffType">Type of handoff (Drop-off, Pick-up)</param>
        /// <returns>The ID of the newly inserted donation</returns>
        string InsertDonationByUserID(string userId, string Email, string description, DateTime donationDate, string providerID, string handoffType);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Inserts a new donation line item record into the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationLine">The donation line object to insert</param>
        /// <returns>The ID of the newly inserted donation line</returns>
        int InsertDonationByUserIDLine(DonationLine donationLine);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Selects a donation record by its ID from the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to retrieve</param>
        /// <returns>The donation object with details, or null if not found</returns>
        Donation? SelectDonationByDonationID(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Selects all donation line records for a specific donation from the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to get lines for</param>
        /// <returns>A list of donation lines for the specified donation</returns>
        List<DonationLine> SelectDonationLinesByDonationID(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Selects all donations for a specific user from the database by user ID only.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userID">The ID of the user to retrieve donations for</param>
        /// <returns>A list of donations made by the specified user</returns>
        List<Donation> SelectDonationsByUserID(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Selects all donations for a specific user from the database by user ID and email.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userID">The ID of the user to retrieve donations for</param>
        /// <param name="Email">The email of the user to retrieve donations for</param>
        /// <returns>A list of donations made by the specified user</returns>
        List<Donation> SelectDonationsByUserID(string userID, string Email);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Updates an existing donation record in the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to update</param>
        /// <param name="Email">The email associated with the donation</param>
        /// <param name="userID">The ID of the user who made the donation</param>
        /// <param name="oldDescription">The original description of the donation</param>
        /// <param name="newDescription">The new description for the donation</param>
        /// <returns>The number of rows affected by the update operation</returns>
        int UpdateDonation(string donationID, string Email, string userID, string oldDescription, string newDescription);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Updates an existing donation line record in the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="oldLine">The original donation line object before changes</param>
        /// <param name="newLine">The updated donation line object with new information</param>
        /// <returns>The number of rows affected by the update operation</returns>
        int UpdateDonationLine(DonationLine oldLine, DonationLine newLine);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Updates the status of a donation in the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to update</param>
        /// <param name="status">The new status for the donation (Pending, Approved, Declined)</param>
        /// <returns>The number of rows affected by the update operation</returns>
        int UpdateDonationStatus(string donationID, string status);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/13/2026
        /// Summary: Approves a donation and creates an approval notification.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Added donation approval functionality
        /// </summary>
        /// <param name="donationID">The ID of the donation to approve</param>
        /// <returns>Result object with success status and message</returns>
        DonationOperationResult ApproveDonation(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Deletes (deactivates) a donation record from the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to delete/deactivate</param>
        /// <returns>The number of rows affected by the delete operation</returns>
        int DeleteDonation(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Deletes (deactivates) all donation line records for a specific donation from the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation whose lines to delete/deactivate</param>
        /// <returns>The number of rows affected by the delete operation</returns>
        int DeleteDonationLines(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Deletes (deactivates) a specific donation line record from the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationLineID">The ID of the donation line to delete/deactivate</param>
        /// <returns>The number of rows affected by the delete operation</returns>
        int DeleteDonationLine(int donationLineID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Selects aggregated donation statistics for a specific user from the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userID">The ID of the user to retrieve donation statistics for</param>
        /// <returns>User donation statistics object with aggregated information</returns>
        UserDonationStats SelectAggregatedDonationValueByUserID(string userID);
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Updated: 02/15/2026
        /// Summary: Selects all active donations from the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <returns>A list of all active donations</returns>
        List<Donation> SelectAllDonations();

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Selects donations by status for filtering and management.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="status">The status to filter donations by</param>
        /// <returns>A list of donations with the specified status</returns>
        List<Donation> SelectDonationsByStatus(string status);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Reschedules a donation to a new date with validation and audit trail.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to reschedule</param>
        /// <param name="userID">The ID of the user requesting the reschedule</param>
        /// <param name="newDonationDate">The new scheduled date for the donation</param>
        /// <param name="reason">Optional reason for rescheduling</param>
        /// <returns>Result object with success status and message</returns>
        DonationOperationResult RescheduleDonation(string donationID, string userID, DateTime newDonationDate, string? reason = null);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Pauses a donation by changing status to 'Paused'.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to pause</param>
        /// <param name="userID">The ID of the user requesting the pause</param>
        /// <param name="reason">Optional reason for pausing</param>
        /// <returns>Result object with success status and message</returns>
        DonationOperationResult PauseDonation(string donationID, string userID, string? reason = null);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Resumes a paused donation by changing status back to 'Pending'.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to resume</param>
        /// <param name="userID">The ID of the user requesting the resume</param>
        /// <param name="reason">Optional reason for resuming</param>
        /// <returns>Result object with success status and message</returns>
        DonationOperationResult ResumeDonation(string donationID, string userID, string? reason = null);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Gets donations that can be rescheduled (Pending/Approved status and future dates).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        /// <param name="userID">The ID of the user to get donations for</param>
        /// <returns>A list of reschedulable donations for the specified user</returns>
        List<Donation> SelectReschedulableDonationsByUser(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Gets paused donations for a user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        
    /// </summary>
        /// <param name="userID">The ID of the user to get paused donations for</param>
        /// <returns>A list of paused donations for the specified user</returns>
        List<Donation> SelectPausedDonationsByUser(string userID);

        // Receipt-related methods for UC-DON-19

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Creates a donation receipt record for UC-DON-19.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="donationID">The ID of the completed donation</param>
        /// <param name="receiptType">Type of receipt ('Digital', 'Print')</param>
        /// <param name="deliveryMethod">Preferred delivery method ('Email', 'SMS', 'Portal', 'Print')</param>
        /// <param name="receiptContent">Generated receipt content</param>
        /// <param name="thankYouMessage">Thank you message content</param>
        /// <returns>Result object with success status and receipt ID</returns>
        ReceiptOperationResult CreateDonationReceipt(string donationID, ReceiptType receiptType, DeliveryMethod deliveryMethod, string receiptContent, string? thankYouMessage = null);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Updates the delivery status of a donation receipt.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="receiptID">The ID of the receipt to update</param>
        /// <param name="deliveryStatus">New delivery status ('Pending', 'Sent', 'Failed', 'Retrying')</param>
        /// <param name="errorMessage">Error message if delivery failed</param>
        /// <returns>Result object with success status and message</returns>
        ReceiptOperationResult UpdateReceiptDeliveryStatus(string receiptID, DeliveryStatus deliveryStatus, string? errorMessage = null);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Retrieves detailed information about a donation receipt including donation details.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="receiptID">The ID of the receipt to retrieve</param>
        /// <returns>Receipt details with donation information, or null if not found</returns>
        DonationReceipt? GetReceiptDetails(string receiptID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Retrieves all donation receipts for a specific user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="userID">The ID of the user to retrieve receipts for</param>
        /// <returns>List of receipts for the user</returns>
        List<DonationReceipt> GetUserReceipts(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Retrieves all pending receipts that need to be delivered (for automated processing).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <returns>List of pending receipts that haven't exceeded max retry attempts</returns>
        List<DonationReceipt> GetPendingReceipts();

        // CRS-VT-48 Enhanced Notification Methods

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Retrieves a donation by its ID for notification purposes.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Added for CRS-VT-48 notification service
        /// </summary>
        /// <param name="donationID">The ID of donation to retrieve</param>
        /// <returns>The donation object or null if not found</returns>
        Donation? GetDonationById(string donationID);

        // Admin-only donation deactivation methods

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Creates a new donation deactivation request from a user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="deactivationRequestID">The ID for the new deactivation request</param>
        /// <param name="donationID">The ID of the donation to deactivate</param>
        /// <param name="userID">The ID of the user requesting deactivation</param>
        /// <param name="requestReason">The reason for deactivation request</param>
        /// <returns>Result object with success status and message</returns>
        DeactivationRequestResult RequestDonationDeactivation(string deactivationRequestID, string donationID, string userID, string requestReason);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Retrieves all pending deactivation requests for admin review.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <returns>List of pending deactivation requests with user and donation details</returns>
        List<DeactivationRequestDetail> GetPendingDeactivationRequests();

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Admin approves and processes a deactivation request.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="deactivationRequestID">The ID of the deactivation request to approve</param>
        /// <param name="adminID">The ID of the admin approving the request</param>
        /// <param name="adminNotes">Admin notes for the approval</param>
        /// <returns>Result object with success status and message</returns>
        DeactivationRequestResult AdminApproveDeactivation(string deactivationRequestID, string adminID, string adminNotes);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Admin rejects a deactivation request.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="deactivationRequestID">The ID of the deactivation request to reject</param>
        /// <param name="adminID">The ID of the admin rejecting the request</param>
        /// <param name="adminNotes">Admin notes for the rejection</param>
        /// <returns>Result object with success status and message</returns>
        DeactivationRequestResult AdminRejectDeactivation(string deactivationRequestID, string adminID, string adminNotes);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Retrieves deactivation requests for a specific user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <param name="userID">The ID of the user to get requests for</param>
        /// <returns>List of deactivation requests for the user</returns>
        List<DeactivationRequestDetail> GetUserDeactivationRequests(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/03/2026
        /// Summary: Retrieves all deactivation requests for admin reporting.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
        /// </summary>
        /// <returns>List of all deactivation requests with full details</returns>
        List<DeactivationRequestDetail> GetAllDeactivationRequests();

        
    }
}
