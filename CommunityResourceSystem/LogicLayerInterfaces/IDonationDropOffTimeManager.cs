
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/14/2026
    /// Summary: Interface for Donation Drop-Off Time logic manager. Defines contract for drop-off time operations for UC-CCW-05.
    /// Last Updated By: 
    /// Last Updated: 
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public interface IDonationDropOffTimeManager
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Gets all active drop-off times for a specific user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userID">The ID of the user to get drop-off times for</param>
        /// <returns>A list of active drop-off times for the specified user</returns>
        List<DonationDropOffTime> GetDropOffTimesByUser(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Gets a specific drop-off time by ID and user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="dropOffTimeID">The ID of the drop-off time to retrieve</param>
        /// <param name="userID">The ID of the user who owns the drop-off time</param>
        /// <returns>The drop-off time object, or null if not found</returns>
        DonationDropOffTime? GetDropOffTimeByID(string dropOffTimeID, string userID);
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Gets a specific drop-off time by ID and user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="dropOffTimeID">The ID of the drop-off time to retrieve</param>
        /// <param name="userID">The ID of the user who owns the drop-off time</param>
        /// <returns>The drop-off time object, or null if not found</returns>
        DonationDropOffTime? GetDropOffTimeByDonationID(string donationID, string userID);
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Gets a specific drop-off time by ID and user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="dropOffTimeID">The ID of the drop-off time to retrieve</param>
        /// <param name="userID">The ID of the user who owns the drop-off time</param>
        /// <returns>The drop-off time object, or null if not found</returns>
        bool UpdateDropOffTimeStatus(string dropOffTimeID, string userID, string status);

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
        /// <returns>True if the deletion was successful, false otherwise</returns>
        bool DeleteDropOffTime(string dropOffTimeID, string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/14/2026
        /// Summary: Adds a new drop-off time.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="dropOffTime">The drop-off time object to add</param>
        /// <returns>True if the addition was successful, false otherwise</returns>
        bool AddDropOffTime(DonationDropOffTime dropOffTime);
    }
}
