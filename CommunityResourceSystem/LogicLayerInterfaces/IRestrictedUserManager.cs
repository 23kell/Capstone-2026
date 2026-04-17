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
    /// Summary: Interface for Restricted User logic manager. Defines contract for user ban and restriction operations.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/08/2026
    /// What Was Changed: Enhanced documentation for all methods.
    
    /// </summary>
    public interface IRestrictedUserManager
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Bans a user by adding a restriction record to the database and deactivating the user account.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="restrictedUser">The restricted user object containing ban details</param>
        /// <returns>The ID of the newly created restriction record</returns>
        int BanUser(RestrictedUser restrictedUser);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Gets details of a specific restriction by its ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="restrictedUserID">The ID of the restriction to retrieve</param>
        /// <returns>The restricted user object with details, or null if not found</returns>
        RestrictedUser? GetRestrictionDetails(int restrictedUserID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Gets all restrictions for a specific user, regardless of active status.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userID">The ID of the user to retrieve restrictions for</param>
        /// <returns>A list of all restrictions for the specified user</returns>
        List<RestrictedUser> GetUserRestrictions(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Updates an existing restriction record with new information.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="oldRestrictedUser">The original restricted user object before changes</param>
        /// <param name="newRestrictedUser">The updated restricted user object with new information</param>
        /// <returns>True if the update was successful, false otherwise</returns>
        bool UpdateRestriction(RestrictedUser oldRestrictedUser, RestrictedUser newRestrictedUser);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Lifts (removes) a restriction from a user and reactivates the user account if no other active restrictions exist.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="restrictedUserID">The ID of the restriction to lift/remove</param>
        /// <returns>True if the lift operation was successful, false otherwise</returns>
        bool LiftRestriction(int restrictedUserID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Gets all active restrictions for a specific user (restrictions that haven't expired).
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userID">The ID of the user to retrieve active restrictions for</param>
        /// <returns>A list of active restrictions for the specified user</returns>
        List<RestrictedUser> GetActiveRestrictions(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Checks if a user currently has any active restrictions/bans.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        /// <param name="userID">The ID of the user to check</param>
        /// <returns>True if the user has active restrictions, false otherwise</returns>
        bool IsUserRestricted(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        
    /// </summary>
        /// <returns>List of all restriction records</returns>
        List<RestrictedUser> GetAllRestrictions();

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Retrieves all active users for ban management dropdown.
        
    /// </summary>
        /// <returns>List of active users available for ban management</returns>
        List<User> GetUsersForBan();
    }
}
