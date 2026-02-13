using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayerInterfaces;
using DataAccessLayer;
using DataDomain;
using DataAccessInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/08/2026
    /// Summary: Logic layer class for managing user bans and restrictions. Implements IRestrictedUserManager interface.
    ///          Provides methods for adding, updating, retrieving, and lifting user restrictions/bans.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/08/2026
    /// What Was Changed: Updated to match donation manager style and implement IRestrictedUserManager interface.
    /// </summary>
    public class BanManager : IRestrictedUserManager
    {
        private IRestrictedUserAccessor _accessor;
        private UserManager _userManager;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Default constructor using the standard accessor.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public BanManager()
        {
            _accessor = new RestrictedUserAccessor();
            _userManager = new UserManager();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Parameterized constructor for dependency injection.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public BanManager(IRestrictedUserAccessor accessor)
        {
            _accessor = accessor;
            _userManager = new UserManager();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Parameterized constructor for dependency injection with user manager.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public BanManager(IRestrictedUserAccessor accessor, UserManager userManager)
        {
            _accessor = accessor;
            _userManager = userManager;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Bans a user by adding a restriction record. The new system uses "Banned" role instead of deactivating users.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/11/2026
        /// What Was Changed: Updated to work with new "Banned" role system instead of user deactivation.
        /// </summary>
        public int BanUser(RestrictedUser restrictedUser)
        {
            try
            {
                var id = _accessor.InsertRestrictedUser(restrictedUser);
                restrictedUser.RestrictedUserID = id;
                // In new system, stored procedure handles adding "Banned" role
                // No need to call DeactivateUser since users remain active with "Banned" role
                return id;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not add ban.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Gets details of a specific restriction by ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public RestrictedUser? GetRestrictionDetails(int restrictedUserID)
        {
            try
            {
                return _accessor.SelectRestrictedUserByID(restrictedUserID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not find restriction.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Gets all restrictions for a specific user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<RestrictedUser> GetUserRestrictions(string userID)
        {
            try
            {
                return _accessor.SelectRestrictedUsersByUserID(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not find user restrictions.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Updates an existing restriction record.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool UpdateRestriction(RestrictedUser oldRestrictedUser, RestrictedUser newRestrictedUser)
        {
            try
            {
                return _accessor.UpdateRestrictedUser(oldRestrictedUser, newRestrictedUser) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not update restriction.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Lifts (removes) a restriction. The new system uses "Banned" role instead of deactivating users.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Modified to return false for not found instead of throwing exception.
        /// </summary>
        public bool LiftRestriction(int restrictedUserID)
        {
            try
            {
                var restriction = _accessor.SelectRestrictedUserByID(restrictedUserID);
                if (restriction == null)
                    return false; // Changed from throwing exception

                var rows = _accessor.DeleteRestrictedUser(restrictedUserID);
                if (rows > 0)
                {
                    var otherRestrictions = _accessor.SelectActiveRestrictions(restriction.UserID);
                    if (otherRestrictions.Count == 0)
                    {
                        // In the new system, the stored procedure should handle removing the "Banned" role
                        // No need to call ReactivateUser since users remain active with "Banned" role
                    }
                }
                return rows > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not lift restriction.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Gets active restrictions for a specific user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<RestrictedUser> GetActiveRestrictions(string userID)
        {
            try
            {
                return _accessor.SelectActiveRestrictions(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not find active restrictions.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Checks if a user is currently restricted/banned.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool IsUserRestricted(string userID)
        {
            try
            {
                return _accessor.CheckUserRestricted(userID) > 0;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not check user restriction status.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Returns all restrictions known to this manager (for admin purposes).
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<RestrictedUser> GetAllRestrictions()
        {
            try
            {
                return _accessor.SelectAllRestrictions();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve all restrictions.", ex);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Legacy method to add a ban, kept for backward compatibility. Uses BanUser internally.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public int AddBan(RestrictedUser restriction)
        {
            return BanUser(restriction);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Legacy method to update a ban, kept for backward compatibility. Uses UpdateRestriction internally.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public void UpdateBan(RestrictedUser restriction)
        {
            var oldRestriction = GetRestrictionDetails(restriction.RestrictedUserID);
            if (oldRestriction != null)
            {
                UpdateRestriction(oldRestriction, restriction);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/08/2026
        /// Summary: Legacy method to check if user is restricted, kept for backward compatibility. Uses IsUserRestricted internally.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public int CheckUserRestricted(string userID)
        {
            return IsUserRestricted(userID) ? 1 : 0;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Retrieves all active users for ban management dropdown.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<User> GetUsersForBan()
        {
            try
            {
                return _accessor.SelectUsersForBan();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve users for ban management.", ex);
            }
        }
    }
}