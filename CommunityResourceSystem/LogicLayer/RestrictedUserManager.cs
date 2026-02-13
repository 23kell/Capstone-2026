using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayerInterfaces;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;

namespace LogicLayer
{
    public class RestrictedUserManager : IRestrictedUserManager
    {
        private readonly IRestrictedUserAccessor _restrictedUserAccessor;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Default constructor using the standard accessor.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public RestrictedUserManager()
        {
            _restrictedUserAccessor = new RestrictedUserAccessor();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Parameterized constructor for dependency injection (tests).
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public RestrictedUserManager(IRestrictedUserAccessor restrictedUserAccessor)
        {
            _restrictedUserAccessor = restrictedUserAccessor;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Bans a user by inserting a restriction record.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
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
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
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
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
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
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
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

        public List<User> GetUsersForBan()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Checks if a user is currently restricted.
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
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
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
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
        /// Last Updated By: 
        /// Last Updated: 02/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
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
    }
}
