
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: Fake implementation of IRestrictedUserAccessor for testing ban functionality.
    ///          Implements soft deletes by setting Active = false instead of removing records.
    /// </summary>
    public class RestrictedUserAccessorFake : IRestrictedUserAccessor
    {
        private List<RestrictedUser> _restrictedUsers = new List<RestrictedUser>();

        public RestrictedUserAccessorFake()
        {
            _restrictedUsers.Add(new RestrictedUser
            {
                RestrictedUserID = 100000,
                UserID = "baduser@example.com",
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "Spamming",
                RestrictedAt = DateTime.Now.AddDays(-5),
                ExpirationDate = DateTime.Now.AddDays(30),
                RestrictionScope = "All",
                Active = true
            });
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Checks if a user has active restrictions (Active = true and not expired).
        /// </summary>
        public int CheckUserRestricted(string userID)
        {
            return _restrictedUsers.Count(r =>
                r.UserID == userID
                && r.Active
                && (r.ExpirationDate == null || r.ExpirationDate > DateTime.Now));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Deactivates a restriction by setting Active = false (soft delete).
        /// </summary>
        public int DeleteRestrictedUser(int restrictedUserID)
        {
            var restriction = _restrictedUsers.FirstOrDefault(r => r.RestrictedUserID == restrictedUserID && r.Active);
            if (restriction != null)
            {
                restriction.Active = false;
                return 1;
            }
            return 0;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Inserts a new restriction.
        /// </summary>
        public int InsertRestrictedUser(RestrictedUser restrictedUser)
        {
            restrictedUser.RestrictedUserID = _restrictedUsers.Count + 100000;
            restrictedUser.Active = true;
            _restrictedUsers.Add(restrictedUser);
            return restrictedUser.RestrictedUserID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves active restrictions for a user (Active = true and not expired).
        /// </summary>
        public List<RestrictedUser> SelectActiveRestrictions(string userID)
        {
            return _restrictedUsers.Where(r =>
                r.UserID == userID
                && r.Active
                && (r.ExpirationDate == null || r.ExpirationDate > DateTime.Now))
                .ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves all active restrictions across all users (Active = true and not expired).
        /// </summary>
        public List<RestrictedUser> SelectActiveRestrictions()
        {
            return _restrictedUsers.Where(r =>
                r.Active
                && (r.ExpirationDate == null || r.ExpirationDate > DateTime.Now))
                .ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves a specific restriction by ID (regardless of Active status).
        /// </summary>
        public RestrictedUser? SelectRestrictedUserByID(int restrictedUserID)
        {
            return _restrictedUsers.FirstOrDefault(r => r.RestrictedUserID == restrictedUserID);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves all restrictions for a user (regardless of Active status).
        /// </summary>
        public List<RestrictedUser> SelectRestrictedUsersByUserID(string userID)
        {
            return _restrictedUsers.Where(r => r.UserID == userID).ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves all restrictions across all users (regardless of Active status).
        /// </summary>
        public List<RestrictedUser> SelectAllRestrictions()
        {
            return _restrictedUsers.ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Updates a restriction using optimistic concurrency pattern.
        /// </summary>
        public int UpdateRestrictedUser(RestrictedUser oldRestrictedUser, RestrictedUser newRestrictedUser)
        {
            var restriction = _restrictedUsers.FirstOrDefault(r => r.RestrictedUserID == oldRestrictedUser.RestrictedUserID);
            if (restriction != null)
            {
                restriction.RestrictionType = newRestrictedUser.RestrictionType;
                restriction.RestrictionReason = newRestrictedUser.RestrictionReason;
                restriction.ExpirationDate = newRestrictedUser.ExpirationDate;
                restriction.RestrictionScope = newRestrictedUser.RestrictionScope;
                return 1;
            }
            return 0;
        }

        public List<User> SelectUsersForBan()
        {
            throw new NotImplementedException();
        }
    }
}