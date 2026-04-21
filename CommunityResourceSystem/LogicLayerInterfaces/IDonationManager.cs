
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/08/2026
    /// Summary: Interface for Donation logic manager. Defines contract for donation-related operations.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public interface IDonationManager
    {
        

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Adds a new donation to the system with basic parameters.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="providerID">ID of the service provider receiving the donation</param>
        /// <param name="handoffType">Type of handoff (Drop-off, Pick-up)</param>
        /// <returns>The ID of the newly created donation</returns>
        string AddDonation(string userId, string Email,string description, DateTime donationDate, string providerID, string handoffType);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Adds a new donation to the system with email parameter.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="providerID">ID of the service provider receiving the donation</param>
        /// <param name="handoffType">Type of handoff (Drop-off, Pick-up)</param>
        /// <returns>The ID of the newly created donation</returns>
        string AddDonationV2(string userId, string Email, string description, DateTime donationDate, string providerID, string handoffType);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Adds a new donation line item to an existing donation.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationLine">The donation line object to add</param>
        /// <returns>The ID of the newly created donation line</returns>
        int AddDonationLine(DonationLine donationLine);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Gets a specific donation by its ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to retrieve</param>
        /// <returns>The donation object with details, or null if not found</returns>
        Donation? GetDonationByDonationID(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Gets all donation lines for a specific donation.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to get lines for</param>
        /// <returns>A list of donation lines for the specified donation</returns>
        List<DonationLine> GetDonationLines(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Gets all donations for a specific user by user ID only.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userID">The ID of the user to get donations for</param>
        /// <returns>A list of donations made by the specified user</returns>
        List<Donation> GetDonationsByUser(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Gets all donations for a specific user by user ID and email.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userID">The ID of the user to get donations for</param>
        /// <param name="Email">The email of the user to get donations for</param>
        /// <returns>A list of donations made by the specified user</returns>
        List<Donation> GetDonationsByUser(string userID, string Email);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Edits an existing donation's information.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to edit</param>
        /// <param name="Email">The email associated with the donation</param>
        /// <param name="userID">The ID of the user who made the donation</param>
        /// <param name="oldDescription">The original description of the donation</param>
        /// <param name="newDescription">The new description for the donation</param>
        /// <returns>True if the edit was successful, false otherwise</returns>
        bool EditDonation(string donationID, string Email, string userID, string oldDescription, string newDescription);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Edits an existing donation line's information.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="oldLine">The original donation line object before changes</param>
        /// <param name="newLine">The updated donation line object with new information</param>
        /// <returns>True if the edit was successful, false otherwise</returns>
        bool EditDonationLine(DonationLine oldLine, DonationLine newLine);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Approves a pending donation and notifies the user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to approve</param>
        /// <returns>True if the donation was successfully approved</returns>
        bool ApproveDonation(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Declines a pending donation and notifies the user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to decline</param>
        /// <returns>True if the donation was successfully declined</returns>
        bool DeclineDonation(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Removes (deactivates) a donation from the system.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to remove</param>
        /// <returns>True if the removal was successful, false otherwise</returns>
        bool RemoveDonation(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Removes (deactivates) a donation line from the system.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationLineID">The ID of the donation line to remove</param>
        /// <returns>True if the removal was successful, false otherwise</returns>
        bool RemoveDonationLine(int donationLineID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Retrieves aggregated donation stats for a user by ID and email.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userID">The ID of the user to get stats for</param>
        /// <param name="Email">The email of the user to get stats for</param>
        /// <returns>User donation statistics object with aggregated information</returns>
        UserDonationStats GetUserDonationStats(string userID, string Email);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: Gets all donations in the system.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <returns>A list of all donations</returns>
        List<Donation> GetAllDonations();

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/17/2026
        /// Summary: Completes a donation when it has been delivered or picked up.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to complete</param>
        /// <returns>True if the donation was successfully completed</returns>
        bool CompleteDonation(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets all pending donations that need manager approval.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <returns>A list of all pending donations awaiting approval</returns>
        List<Donation> GetPendingDonations();

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets donations by status for filtering and management.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="status">The status to filter donations by (Pending, Approved, Declined, Completed)</param>
        /// <returns>A list of donations with the specified status</returns>
        List<Donation> GetDonationsByStatus(string status);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets detailed donation information including lines for review.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">The ID of the donation to get details for</param>
        /// <returns>A detailed donation object with all associated lines</returns>
        DonationDetail GetDonationDetail(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Approves multiple donations in batch for efficiency.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationIDs">List of donation IDs to approve</param>
        /// <returns>Dictionary mapping donation IDs to approval results</returns>
        Dictionary<string, bool> ApproveMultipleDonations(List<string> donationIDs);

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
        List<Donation> GetReschedulableDonationsByUser(string userID);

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
        List<Donation> GetPausedDonationsByUser(string userID);

        // Receipt-related methods for UC-DON-19

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Automatically generates and sends a donation receipt when a donation is completed.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="donationID">The ID of the completed donation</param>
        /// <returns>Result object with success status and receipt ID</returns>
        ReceiptOperationResult GenerateAndSendDonationReceipt(string donationID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Processes pending receipts for automated delivery.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <returns>Number of receipts processed</returns>
        int ProcessPendingReceipts();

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
        /// Summary: Retrieves detailed information about a donation receipt.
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
        /// Summary: Updates the delivery status of a donation receipt.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/04/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        
    /// </summary>
        /// <param name="receiptID">The ID of the receipt to update</param>
        /// <param name="deliveryStatus">New delivery status</param>
        /// <param name="errorMessage">Optional error message if delivery failed</param>
        /// <returns>Result object with success status and message</returns>
        ReceiptOperationResult UpdateReceiptDeliveryStatus(string receiptID, DeliveryStatus deliveryStatus, string? errorMessage = null);

        /// <summary>
        /// Creator: Yahya Halim
        
/// </summary>
/// <param name="donationID">The donation ID to get receipt for</param>
/// <returns>Donation receipt if found, null otherwise</returns>
DonationReceipt? GetDonationReceiptByDonationID(string donationID);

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
/// <param name="requestReason">The reason for the deactivation request</param>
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
