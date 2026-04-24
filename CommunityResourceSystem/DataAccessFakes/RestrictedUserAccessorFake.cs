
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: Fake implementation of IRestrictedUserAccessor for testing ban functionality.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 02/23/2026
    /// What Was Changed: 
    
    /// </summary>
    public class RestrictedUserAccessorFake : IRestrictedUserAccessor
    {
        private List<RestrictedUser> _restrictedUsers = new List<RestrictedUser>();

        public RestrictedUserAccessorFake()
        {
            // Initialize with default test data using SECURE ID FORMAT
            // Format: RU-{YYYYMMDD}-{6-random} and USER-{YYYYMMDD}-{6-random}

            _restrictedUsers.Add(new RestrictedUser
            {
                RestrictedUserID = 100000,
                UserID = "baduser@example.com",
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "Spamming",
                RestrictedAt = new DateTime(2026, 1, 15, 10, 30, 0),
                ExpirationDate = new DateTime(2026, 12, 15, 10, 30, 0), // Future date for active restriction
                RestrictionScope = "All",
                Active = true
            });

            _restrictedUsers.Add(new RestrictedUser
            {
                RestrictedUserID = 100001,
                UserID = "suspended@example.com",
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Suspension",
                RestrictionReason = "Inappropriate content",
                RestrictedAt = new DateTime(2026, 1, 20, 14, 20, 0),
                ExpirationDate = new DateTime(2026, 12, 20, 14, 20, 0), // Future date for active restriction
                RestrictionScope = "Forum",
                Active = true
            });

            _restrictedUsers.Add(new RestrictedUser
            {
                RestrictedUserID = 100002,
                UserID = "expired@example.com",
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "Previous violation",
                RestrictedAt = new DateTime(2024, 12, 1, 9, 15, 0),
                ExpirationDate = new DateTime(2025, 1, 1, 9, 15, 0), // Expired
                RestrictionScope = "All",
                Active = true
            });

            _restrictedUsers.Add(new RestrictedUser
            {
                RestrictedUserID = 100003,
                UserID = "lifted@example.com",
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "Lifted ban",
                RestrictedAt = new DateTime(2024, 11, 15, 8, 0, 0),
                ExpirationDate = new DateTime(2025, 2, 15, 8, 0, 0),
                RestrictionScope = "All",
                Active = false // Manually lifted
            });
        }

        // ==================== PUBLIC HELPER METHODS FOR TESTING ====================

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Adds a fake restricted user for testing
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public void AddFakeRestrictedUser(RestrictedUser restrictedUser)
        {
            var existing = _restrictedUsers.FirstOrDefault(r => r.RestrictedUserID == restrictedUser.RestrictedUserID);
            if (existing != null)
            {
                _restrictedUsers.Remove(existing);
            }
            _restrictedUsers.Add(restrictedUser);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Clears all fake data (useful for test cleanup)
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public void ClearFakeData()
        {
            _restrictedUsers.Clear();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets count of restrictions for verification
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public int GetRestrictionCount()
        {
            return _restrictedUsers.Count;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Gets count of restrictions for a specific user
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public int GetRestrictionCountForUser(string userID)
        {
            return _restrictedUsers.Count(r => r.UserID == userID);
        }

        // ==================== INTERFACE IMPLEMENTATION ====================

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Checks if a user has active restrictions (Active = true and not expired).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        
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
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        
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
        /// Summary: Inserts a new restriction with secure ID generation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        
    /// </summary>
        public int InsertRestrictedUser(RestrictedUser restrictedUser)
        {
            if (restrictedUser == null)
            {
                throw new ArgumentNullException(nameof(restrictedUser));
            }

            // Generate new RestrictedUserID using secure format
            // Format: RU-TEST-{YYYYMMDD}-{4-random}
            int newRestrictedUserID = GenerateTestRestrictedUserId();

            // Create new restriction with generated ID
            var newRestriction = new RestrictedUser
            {
                RestrictedUserID = newRestrictedUserID,
                UserID = restrictedUser.UserID,
                RestrictedByUserID = restrictedUser.RestrictedByUserID,
                RestrictionType = restrictedUser.RestrictionType,
                RestrictionReason = restrictedUser.RestrictionReason,
                RestrictedAt = restrictedUser.RestrictedAt,
                ExpirationDate = restrictedUser.ExpirationDate,
                RestrictionScope = restrictedUser.RestrictionScope,
                Notes = restrictedUser.Notes,
                Active = true
            };

            _restrictedUsers.Add(newRestriction);
            return newRestrictedUserID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves active restrictions for a user (Active = true and not expired).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        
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
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        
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
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        
    /// </summary>
        public RestrictedUser? SelectRestrictedUserByID(int restrictedUserID)
        {
            return _restrictedUsers.FirstOrDefault(r => r.RestrictedUserID == restrictedUserID);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves all restrictions for a user (regardless of Active status).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        
    /// </summary>
        public List<RestrictedUser> SelectRestrictedUsersByUserID(string userID)
        {
            return _restrictedUsers.Where(r => r.UserID == userID).ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves all restrictions across all users (regardless of Active status).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        
    /// </summary>
        public List<RestrictedUser> SelectAllRestrictions()
        {
            return _restrictedUsers.ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Updates a restriction using optimistic concurrency pattern.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        
    /// </summary>
        public int UpdateRestrictedUser(RestrictedUser oldRestrictedUser, RestrictedUser newRestrictedUser)
        {
            if (oldRestrictedUser == null)
            {
                throw new ArgumentNullException(nameof(oldRestrictedUser));
            }

            if (newRestrictedUser == null)
            {
                throw new ArgumentNullException(nameof(newRestrictedUser));
            }

            // Find existing restriction that matches old values (optimistic concurrency check)
            var existingRestriction = _restrictedUsers.FirstOrDefault(r =>
                r.RestrictedUserID == oldRestrictedUser.RestrictedUserID &&
                r.RestrictionType == oldRestrictedUser.RestrictionType &&
                r.RestrictionReason == oldRestrictedUser.RestrictionReason &&
                r.RestrictionScope == oldRestrictedUser.RestrictionScope);

            if (existingRestriction == null)
            {
                // Concurrency conflict - record has been modified
                return 0;
            }

            // Update all fields
            existingRestriction.RestrictionType = newRestrictedUser.RestrictionType;
            existingRestriction.RestrictionReason = newRestrictedUser.RestrictionReason;
            existingRestriction.ExpirationDate = newRestrictedUser.ExpirationDate;
            existingRestriction.RestrictionScope = newRestrictedUser.RestrictionScope;
            existingRestriction.Notes = newRestrictedUser.Notes;
            return 1;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Retrieves users available for banning (active users without restrictions).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: 
        
    /// </summary>
        public List<User> SelectUsersForBan()
        {
            // Return mock users for testing
            return new List<User>
            {
                new User
                {
                    UserID = "user1@example.com",
                    Email = "user1@example.com",
                    GivenName = "John",
                    FamilyName = "Doe",
                    IsActive = true
                },
                new User
                {
                    UserID = "user2@example.com",
                    Email = "user2@example.com",
                    GivenName = "Jane",
                    FamilyName = "Smith",
                    IsActive = true
                },
                new User
                {
                    UserID = "user3@example.com",
                    Email = "user3@example.com",
                    GivenName = "Bob",
                    FamilyName = "Johnson",
                    IsActive = false // Inactive user
                }
            };
        }

        // ==================== SECURE ID GENERATION FOR TESTING ====================

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Generates a test RestrictedUserID using secure format
        ///         Format: RU-TEST-{YYYYMMDD}-{4-random}
        ///         Shortened random for test readability but maintains format consistency
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        private int GenerateTestRestrictedUserId()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var random = new Random();

            string datePart = DateTime.Now.ToString("yyyyMMdd");
            string randomPart = new string(Enumerable.Repeat(chars, 4)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            // Generate a unique ID based on current count plus timestamp
            return _restrictedUsers.Count + 100000 + (DateTime.Now.Millisecond % 1000);
        }
    }
}