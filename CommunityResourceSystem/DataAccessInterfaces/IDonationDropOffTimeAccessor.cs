
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/14/2026
    /// Summary: Interface for Donation Drop-Off Time data access. Defines contract for database operations related to donation drop-off times.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public interface IDonationDropOffTimeAccessor
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Selects all active drop-off times for a specific user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userID">The ID of the user to retrieve drop-off times for</param>
        /// <returns>A list of active drop-off times for the specified user</returns>
        List<DonationDropOffTime> SelectDropOffTimesByUserID(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Selects a specific drop-off time by ID and user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="dropOffTimeID">The ID of the drop-off time to retrieve</param>
        /// <param name="userID">The ID of the user who owns the drop-off time</param>
        /// <returns>The drop-off time object, or null if not found</returns>
        DonationDropOffTime? SelectDropOffTimeByID(string dropOffTimeID, string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Deletes (deactivates) a drop-off time for UC-CCW-05.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="dropOffTimeID">The ID of the drop-off time to delete</param>
        /// <param name="userID">The ID of the user who owns the drop-off time</param>
        /// <returns>The number of rows affected by the delete operation</returns>
        int DeleteDropOffTime(string dropOffTimeID, string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Inserts a new drop-off time record.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="dropOffTime">The drop-off time object to insert</param>
        /// <returns>The number of rows affected by the insert operation</returns>
        int InsertDropOffTime(DonationDropOffTime dropOffTime);
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Inserts a new drop-off time record.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="donationID">Select DropOff Time By DonationID</param>
        /// <returns>The number of rows affected by the insert operation</returns>
        DonationDropOffTime? SelectDropOffTimeByDonationID(string donationID, string userID);
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Inserts a new drop-off time record.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="dropOffTimeID">Select DropOff Time By DonationID</param>
        /// <returns>The number of rows affected by the insert operation</returns>
        int UpdateDropOffTimeStatus(string dropOffTimeID, string userID, string status);
    }
}
