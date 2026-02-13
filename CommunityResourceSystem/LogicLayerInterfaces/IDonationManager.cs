using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/08/2026
    /// Summary: Interface for Donation logic manager. Defines contract for donation-related operations.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/08/2026
    /// What Was Changed: Enhanced documentation for all methods.
    /// </summary>
    public interface IDonationManager
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Adds a new donation to the system.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donation">The donation object to add</param>
        /// <returns>The ID of the newly created donation</returns>
        string AddDonation(Donation donation);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Adds a new donation to the system with basic parameters.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="userId">The ID of the user making the donation</param>
        /// <param name="description">Description of the donation</param>
        /// <param name="donationDate">Date of the donation</param>
        /// <param name="providerID">ID of the service provider receiving the donation</param>
        /// <returns>The ID of the newly created donation</returns>
        string AddDonationV2(string userId, string description, DateTime donationDate, string providerID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Adds a new donation to the system with email parameter.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="userId">The ID of the user making the donation</param>
        /// <param name="Email">The email of the user making the donation</param>
        /// <param name="description">Description of the donation</param>
        /// <param name="donationDate">Date of the donation</param>
        /// <param name="providerID">ID of the service provider receiving the donation</param>
        /// <returns>The ID of the newly created donation</returns>
        string AddDonationV2(string userId, string Email, string description, DateTime donationDate, string providerID);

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
        /// Summary: Gets statistical information about a user's donations.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="userID">The ID of the user to get stats for</param>
        /// <returns>User donation statistics object with aggregated information</returns>
        UserDonationStats GetUserDonationStats(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Gets statistical information about a user's donations by email.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="userID">The ID of the user to get stats for</param>
        /// <param name="Email">The email of the user to get stats for</param>
        /// <returns>User donation statistics object with aggregated information</returns>
        UserDonationStats GetUserDonationStats(string userID, string Email);
    }
}
