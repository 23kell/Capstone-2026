using LogicLayerInterfaces;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: Manager class for handling restricted user operations.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Added comprehensive documentation and fixed formatting
    /// </summary>
    public class RestrictedUserManager : IRestrictedUserManager
    {
        private readonly IRestrictedUserAccessor _restrictedUserAccessor;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Default constructor using the standard accessor.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        public RestrictedUserManager()
        {
            _restrictedUserAccessor = new RestrictedUserAccessor();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Parameterized constructor for dependency injection (tests).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="restrictedUserAccessor">The restricted user accessor for data operations</param>
        public RestrictedUserManager(IRestrictedUserAccessor restrictedUserAccessor)
        {
            _restrictedUserAccessor = restrictedUserAccessor;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Bans a user by inserting a restriction record.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="restrictedUser">The restricted user object containing ban details</param>
        /// <returns>Number of rows affected (should be 1 if successful)</returns>
        public int BanUser(RestrictedUser restrictedUser)
        {
            try
            {
                return _restrictedUserAccessor.InsertRestrictedUser(restrictedUser);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not ban user.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves active restrictions for a user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="userID">The ID of the user to check</param>
        /// <returns>List of active restrictions for the specified user</returns>
        public List<RestrictedUser> GetActiveRestrictions(string userID)
        {
            try
            {
                return _restrictedUserAccessor.SelectActiveRestrictions(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not get active restrictions.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Gets details for a specific restriction record.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="restrictedUserID">The ID of the restriction record</param>
        /// <returns>The restricted user details if found, null otherwise</returns>
        public RestrictedUser? GetRestrictionDetails(int restrictedUserID)
        {
            try
            {
                return _restrictedUserAccessor.SelectRestrictedUserByID(restrictedUserID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not get restriction details.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Gets all restrictions (active and expired) for a user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="userID">The ID of the user to check</param>
        /// <returns>List of all restrictions for the specified user</returns>
        public List<RestrictedUser> GetUserRestrictions(string userID)
        {
            try
            {
                return _restrictedUserAccessor.SelectRestrictedUsersByUserID(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not get user restrictions.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves a list of users that can be banned.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <returns>List of users available for banning</returns>
        public List<User> GetUsersForBan()
        {
            try
            {
                return _restrictedUserAccessor.SelectUsersForBan();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not get users for ban.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Checks if a user is currently restricted.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="userID">The ID of the user to check</param>
        /// <returns>True if the user has active restrictions, false otherwise</returns>
        public bool IsUserRestricted(string userID)
        {
            try
            {
                return _restrictedUserAccessor.CheckUserRestricted(userID) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not check restriction status.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Lifts a restriction (deletes the record).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="restrictedUserID">The ID of the restriction to lift</param>
        /// <returns>True if the restriction was successfully lifted, false otherwise</returns>
        public bool LiftRestriction(int restrictedUserID)
        {
            try
            {
                return _restrictedUserAccessor.DeleteRestrictedUser(restrictedUserID) == 1;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not lift restriction.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Updates an existing restriction record.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="oldRestrictedUser">The original restriction record</param>
        /// <param name="newRestrictedUser">The updated restriction record</param>
        /// <returns>True if the update was successful, false otherwise</returns>
        public bool UpdateRestriction(RestrictedUser oldRestrictedUser, RestrictedUser newRestrictedUser)
        {
            try
            {
                return _restrictedUserAccessor.UpdateRestrictedUser(oldRestrictedUser, newRestrictedUser) == 1;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not update restriction.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves all restriction records from the system.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <returns>List of all restrictions in the system</returns>
        public List<RestrictedUser> GetAllRestrictions()
        {
            try
            {
                return _restrictedUserAccessor.SelectAllRestrictions();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not get all restrictions.", ex);
            }
        }
    }
}