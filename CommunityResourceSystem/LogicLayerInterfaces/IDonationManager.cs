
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
    }
}
