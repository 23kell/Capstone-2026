using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/08/2026
    /// Summary: Interface for Restricted User data access. Defines contract for database operations related to user bans and restrictions.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/08/2026
    /// What Was Changed: Enhanced documentation for all methods.
    /// </summary>
    public interface IRestrictedUserAccessor
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Inserts a new restricted user record into the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="restrictedUser">The restricted user object to insert</param>
        /// <returns>The ID of the newly inserted restriction record</returns>
        int InsertRestrictedUser(RestrictedUser restrictedUser);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Selects a restricted user record by its ID from the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="restrictedUserID">The ID of the restriction to retrieve</param>
        /// <returns>The restricted user object with details, or null if not found</returns>
        RestrictedUser? SelectRestrictedUserByID(int restrictedUserID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Selects all restricted user records for a specific user from the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="userID">The ID of the user to retrieve restrictions for</param>
        /// <returns>A list of all restrictions for the specified user</returns>
        List<RestrictedUser> SelectRestrictedUsersByUserID(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Updates an existing restricted user record in the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="oldRestrictedUser">The original restricted user object before changes</param>
        /// <param name="newRestrictedUser">The updated restricted user object with new information</param>
        /// <returns>The number of rows affected by the update operation</returns>
        int UpdateRestrictedUser(RestrictedUser oldRestrictedUser, RestrictedUser newRestrictedUser);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Deletes (deactivates) a restricted user record from the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="restrictedUserID">The ID of the restriction to delete/deactivate</param>
        /// <returns>The number of rows affected by the delete operation</returns>
        int DeleteRestrictedUser(int restrictedUserID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Selects all active restrictions for a specific user from the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="userID">The ID of the user to retrieve active restrictions for</param>
        /// <returns>A list of active restrictions for the specified user</returns>
        List<RestrictedUser> SelectActiveRestrictions(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Checks if a user has any active restrictions in the database.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="userID">The ID of the user to check</param>
        /// <returns>The count of active restrictions for the user (0 if none)</returns>
        int CheckUserRestricted(string userID);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Selects all restriction records from the database across all users.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>A list of all restrictions in the database</returns>
        List<RestrictedUser> SelectAllRestrictions();

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Selects all active restriction records from the database across all users.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>A list of all active restrictions in the database</returns>
        List<RestrictedUser> SelectActiveRestrictions();

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Selects all active users for ban management dropdown.
        /// </summary>
        /// <returns>List of active users</returns>
        List<User> SelectUsersForBan();
    }
}
