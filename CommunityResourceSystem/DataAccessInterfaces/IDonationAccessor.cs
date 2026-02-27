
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
    }
}
