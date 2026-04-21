using DataAccessFakes;
using DataDomain;
using LogicLayer;


namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/12/2026
    /// Summary: Unit tests for the BanManager class using RestrictedUserAccessorFake.
    ///          Tests user ban/restriction functionality including soft deletes,
    ///          expiration handling, and the new "Banned" role system.
    
    /// </summary>
    [TestClass]
    public sealed class BanManagerTests
    {
        private BanManager _manager;
        private RestrictedUserAccessorFake _fakeAccessor;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Initializes test dependencies before each test.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _fakeAccessor = new RestrictedUserAccessorFake();
            _manager = new BanManager(_fakeAccessor);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that BanUser successfully adds a valid restriction.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/12/2026
        /// What Was Changed: Updated test summary to specified format
        
    /// </summary>
        [TestMethod]
        public void TestBanUser_ValidRestriction_ReturnsRestrictionID()
        {
            // Arrange
            var restrictedUser = new RestrictedUser
            {
                UserID = "newuser@example.com",
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "Violating terms of service",
                RestrictedAt = DateTime.Now,
                ExpirationDate = DateTime.Now.AddDays(30),
                RestrictionScope = "All",
                Active = true
            };

            // Act
            var result = _manager.BanUser(restrictedUser);

            // Assert
            Assert.IsTrue(result > 0);

            // Verify the restriction was added
            var addedRestriction = _manager.GetRestrictionDetails(result);
            Assert.IsNotNull(addedRestriction);
            Assert.AreEqual("newuser@example.com", addedRestriction.UserID);
            Assert.AreEqual("Violating terms of service", addedRestriction.RestrictionReason);
            Assert.IsTrue(addedRestriction.Active);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that BanUser throws ApplicationException when restriction is null.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestBanUser_NullRestriction_ThrowsApplicationException()
        {
            // Arrange
            RestrictedUser restrictedUser = null;

            // Act
            _manager.BanUser(restrictedUser);

            // Assert - ExpectedException handles the assertion
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetRestrictionDetails returns correct restriction for valid ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestGetRestrictionDetails_ValidID_ReturnsRestriction()
        {
            // Arrange
            int restrictedUserID = 100000;

            // Act
            var result = _manager.GetRestrictionDetails(restrictedUserID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(restrictedUserID, result.RestrictedUserID);
            Assert.AreEqual("baduser@example.com", result.UserID);
            Assert.AreEqual("admin@example.com", result.RestrictedByUserID);
            Assert.AreEqual("Ban", result.RestrictionType);
            Assert.AreEqual("Spamming", result.RestrictionReason);
            Assert.IsTrue(result.Active);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetRestrictionDetails returns null for invalid ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestGetRestrictionDetails_InvalidID_ReturnsNull()
        {
            // Arrange
            int restrictedUserID = 999999;

            // Act
            var result = _manager.GetRestrictionDetails(restrictedUserID);

            // Assert
            Assert.IsNull(result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetUserRestrictions returns all restrictions for a user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestGetUserRestrictions_ValidUserID_ReturnsAllRestrictions()
        {
            // Arrange
            string userID = "baduser@example.com";

            // Act
            var result = _manager.GetUserRestrictions(userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count > 0);
            Assert.IsTrue(result.All(r => r.UserID == userID));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetUserRestrictions returns empty list for user with no restrictions.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestGetUserRestrictions_UserWithNoRestrictions_ReturnsEmptyList()
        {
            // Arrange
            string userID = "neverbanned@example.com";

            // Act
            var result = _manager.GetUserRestrictions(userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetActiveRestrictions returns only active, non-expired restrictions.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestGetActiveRestrictions_ValidUserID_ReturnsActiveRestrictions()
        {
            // Arrange
            string userID = "testuser@example.com";

            // Add an expired restriction
            var expiredRestriction = new RestrictedUser
            {
                UserID = userID,
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "Expired ban",
                RestrictedAt = DateTime.Now.AddDays(-60),
                ExpirationDate = DateTime.Now.AddDays(-30),
                RestrictionScope = "All",
                Active = true
            };
            _manager.BanUser(expiredRestriction);

            // Act
            var result = _manager.GetActiveRestrictions(userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.All(r => r.Active));
            Assert.IsTrue(result.All(r => r.ExpirationDate == null || r.ExpirationDate > DateTime.Now));
            Assert.IsFalse(result.Any(r => r.RestrictionReason == "Expired ban"));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that IsUserRestricted returns true for user with active restriction.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestIsUserRestricted_UserWithActiveRestriction_ReturnsTrue()
        {
            // Arrange
            string userID = "baduser@example.com";

            // Act
            var result = _manager.IsUserRestricted(userID);

            // Assert
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that IsUserRestricted returns false for user with no restrictions.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestIsUserRestricted_UserWithNoRestrictions_ReturnsFalse()
        {
            // Arrange
            string userID = "cleanuser@example.com";

            // Act
            var result = _manager.IsUserRestricted(userID);

            // Assert
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that IsUserRestricted returns false for user with expired restriction.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestIsUserRestricted_UserWithExpiredRestriction_ReturnsFalse()
        {
            // Arrange
            string userID = "expireduser@example.com";

            // Add an expired restriction
            var expiredRestriction = new RestrictedUser
            {
                UserID = userID,
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "Old ban",
                RestrictedAt = DateTime.Now.AddDays(-60),
                ExpirationDate = DateTime.Now.AddDays(-30),
                RestrictionScope = "All",
                Active = true
            };
            _manager.BanUser(expiredRestriction);

            // Act
            var result = _manager.IsUserRestricted(userID);

            // Assert
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that IsUserRestricted returns false for user with soft-deleted restriction.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestIsUserRestricted_UserWithSoftDeletedRestriction_ReturnsFalse()
        {
            // Arrange
            string userID = "deleteduser@example.com";

            // Add a restriction then soft delete it
            var restriction = new RestrictedUser
            {
                UserID = userID,
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "Temporary ban",
                RestrictedAt = DateTime.Now,
                ExpirationDate = DateTime.Now.AddDays(30),
                RestrictionScope = "All",
                Active = true
            };
            var id = _manager.BanUser(restriction);
            _manager.LiftRestriction(id);

            // Act
            var result = _manager.IsUserRestricted(userID);

            // Assert
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that LiftRestriction performs soft delete on valid restriction.
        
    /// </summary>
        [TestMethod]
        public void TestLiftRestriction_ValidID_ReturnsTrue()
        {
            // Arrange
            int restrictedUserID = 100000;

            // Act
            var result = _manager.LiftRestriction(restrictedUserID);

            // Assert
            Assert.IsTrue(result);

            // Verify soft delete - restriction should be inactive
            var liftedRestriction = _manager.GetRestrictionDetails(restrictedUserID);
            Assert.IsNotNull(liftedRestriction);
            Assert.IsFalse(liftedRestriction.Active);

            // Should not appear in active restrictions
            var activeRestrictions = _manager.GetActiveRestrictions("baduser@example.com");
            Assert.IsFalse(activeRestrictions.Any(r => r.RestrictedUserID == restrictedUserID));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that LiftRestriction returns false for invalid restriction ID.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestLiftRestriction_InvalidID_ReturnsFalse()
        {
            // Arrange
            int restrictedUserID = 999999;

            // Act
            var result = false;
            try
            {
                result = _manager.LiftRestriction(restrictedUserID);
            }
            catch (ApplicationException ex)
            {
                // Check if the inner exception is InvalidOperationException
                Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidOperationException));
                Assert.AreEqual("Restriction not found.", ex.InnerException.Message);
            }

            // Assert
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that UpdateRestriction successfully updates an existing restriction.
        
    /// </summary>
        [TestMethod]
        public void TestUpdateRestriction_ValidUpdate_ReturnsTrue()
        {
            // Arrange
            var oldRestriction = new RestrictedUser
            {
                RestrictedUserID = 100000,
                RestrictionType = "Ban",
                RestrictionReason = "Spamming",
                RestrictionScope = "All",
                ExpirationDate = DateTime.Now.AddDays(30)
            };

            var newRestriction = new RestrictedUser
            {
                RestrictedUserID = 100000,
                RestrictionType = "Temporary Ban",
                RestrictionReason = "Updated: Spamming and harassment",
                RestrictionScope = "Forum Only",
                ExpirationDate = DateTime.Now.AddDays(60)
            };

            // Act
            var result = _manager.UpdateRestriction(oldRestriction, newRestriction);

            // Assert
            Assert.IsTrue(result);

            // Verify the update
            var updatedRestriction = _manager.GetRestrictionDetails(100000);
            Assert.AreEqual("Temporary Ban", updatedRestriction.RestrictionType);
            Assert.AreEqual("Updated: Spamming and harassment", updatedRestriction.RestrictionReason);
            Assert.AreEqual("Forum Only", updatedRestriction.RestrictionScope);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that UpdateRestriction returns false for non-existent restriction.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestUpdateRestriction_InvalidID_ReturnsFalse()
        {
            // Arrange
            var oldRestriction = new RestrictedUser
            {
                RestrictedUserID = 999999,
                RestrictionType = "Ban"
            };

            var newRestriction = new RestrictedUser
            {
                RestrictedUserID = 999999,
                RestrictionType = "Temporary Ban"
            };

            // Act
            var result = _manager.UpdateRestriction(oldRestriction, newRestriction);

            // Assert
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that permanent bans (null expiration) are always active.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestPermanentBan_NeverExpires_AlwaysActive()
        {
            // Arrange
            string userID = "permanent@example.com";

            var permanentBan = new RestrictedUser
            {
                UserID = userID,
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Permanent Ban",
                RestrictionReason = "Severe violation",
                RestrictedAt = DateTime.Now.AddDays(-100),
                ExpirationDate = null, // Permanent ban
                RestrictionScope = "All",
                Active = true
            };

            // Act
            _manager.BanUser(permanentBan);

            // Assert - Should still be active even after 100 days
            var isRestricted = _manager.IsUserRestricted(userID);
            Assert.IsTrue(isRestricted);

            var activeRestrictions = _manager.GetActiveRestrictions(userID);
            Assert.IsTrue(activeRestrictions.Any(r => r.RestrictionReason == "Severe violation"));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that GetAllRestrictions returns all restrictions regardless of status.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestGetAllRestrictions_ReturnsAllRestrictions()
        {
            // Arrange
            // Add several restrictions with different statuses
            _manager.BanUser(new RestrictedUser
            {
                UserID = "user1@example.com",
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "Test ban 1",
                RestrictedAt = DateTime.Now,
                ExpirationDate = DateTime.Now.AddDays(30),
                Active = true
            });

            var ban2 = new RestrictedUser
            {
                UserID = "user2@example.com",
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "Test ban 2",
                RestrictedAt = DateTime.Now,
                ExpirationDate = DateTime.Now.AddDays(30),
                Active = true
            };
            var id = _manager.BanUser(ban2);
            _manager.LiftRestriction(id); // Soft delete

            // Act
            var result = _manager.GetAllRestrictions();

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count >= 3); // Original + 2 new ones
            Assert.IsTrue(result.Any(r => r.Active));
            Assert.IsTrue(result.Any(r => !r.Active));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests that a user can have multiple active restrictions.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestMultipleActiveRestrictions_AllAreActive()
        {
            // Arrange
            string userID = "multiban@example.com";

            // Add multiple restrictions for same user with different types
            _manager.BanUser(new RestrictedUser
            {
                UserID = userID,
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "First ban",
                RestrictedAt = DateTime.Now,
                ExpirationDate = DateTime.Now.AddDays(10),
                RestrictionScope = "Forum",
                Active = true
            });

            _manager.BanUser(new RestrictedUser
            {
                UserID = userID,
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Suspension", // Different type to avoid duplicate prevention
                RestrictionReason = "Second restriction",
                RestrictedAt = DateTime.Now,
                ExpirationDate = DateTime.Now.AddDays(20),
                RestrictionScope = "Chat",
                Active = true
            });

            // Act
            var activeRestrictions = _manager.GetActiveRestrictions(userID);
            var isRestricted = _manager.IsUserRestricted(userID);

            // Assert
            Assert.IsTrue(isRestricted);
            Assert.AreEqual(2, activeRestrictions.Count);
            Assert.IsTrue(activeRestrictions.Any(r => r.RestrictionReason == "First ban"));
            Assert.IsTrue(activeRestrictions.Any(r => r.RestrictionReason == "Second restriction"));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests legacy AddBan method for backward compatibility.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestAddBan_LegacyMethod_WorksCorrectly()
        {
            // Arrange
            var restriction = new RestrictedUser
            {
                UserID = "legacy@example.com",
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "Legacy ban",
                RestrictedAt = DateTime.Now,
                ExpirationDate = DateTime.Now.AddDays(30),
                Active = true
            };

            // Act
            var result = _manager.AddBan(restriction);

            // Assert
            Assert.IsTrue(result > 0);

            var addedRestriction = _manager.GetRestrictionDetails(result);
            Assert.IsNotNull(addedRestriction);
            Assert.AreEqual("Legacy ban", addedRestriction.RestrictionReason);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests legacy UpdateBan method for backward compatibility.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestUpdateBan_LegacyMethod_WorksCorrectly()
        {
            // Arrange
            var restriction = new RestrictedUser
            {
                RestrictedUserID = 100000,
                RestrictionType = "Updated Ban Type",
                RestrictionReason = "Updated reason",
                ExpirationDate = DateTime.Now.AddDays(45),
                RestrictionScope = "Updated Scope"
            };

            // Act
            _manager.UpdateBan(restriction);

            // Assert
            var updatedRestriction = _manager.GetRestrictionDetails(100000);
            Assert.AreEqual("Updated Ban Type", updatedRestriction.RestrictionType);
            Assert.AreEqual("Updated reason", updatedRestriction.RestrictionReason);
            Assert.AreEqual("Updated Scope", updatedRestriction.RestrictionScope);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Tests legacy CheckUserRestricted method for backward compatibility.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestCheckUserRestricted_LegacyMethod_ReturnsCorrectCount()
        {
            // Arrange
            string userID = "baduser@example.com";

            // Act
            var result = _manager.CheckUserRestricted(userID);

            // Assert
            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Tests that BanUser prevents duplicate bans of the same type for a user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestBanUser_DuplicateBanType_ThrowsInvalidOperationException()
        {
            // Arrange
            string userID = "duplicate@example.com";
            var firstBan = new RestrictedUser
            {
                UserID = userID,
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "First ban",
                RestrictedAt = DateTime.Now,
                ExpirationDate = DateTime.Now.AddDays(30),
                RestrictionScope = "All",
                Active = true
            };

            // Add first ban
            _manager.BanUser(firstBan);

            // Try to add duplicate ban of same type
            var duplicateBan = new RestrictedUser
            {
                UserID = userID,
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "Duplicate ban",
                RestrictedAt = DateTime.Now,
                ExpirationDate = DateTime.Now.AddDays(60),
                RestrictionScope = "All",
                Active = true
            };

            // Act
            _manager.BanUser(duplicateBan);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Tests that BanUser allows different restriction types for same user.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestBanUser_DifferentRestrictionTypes_AllowsBoth()
        {
            // Arrange
            string userID = "multirestriction@example.com";
            var banRestriction = new RestrictedUser
            {
                UserID = userID,
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "Ban restriction",
                RestrictedAt = DateTime.Now,
                ExpirationDate = DateTime.Now.AddDays(30),
                RestrictionScope = "All",
                Active = true
            };

            var suspensionRestriction = new RestrictedUser
            {
                UserID = userID,
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Suspension",
                RestrictionReason = "Suspension restriction",
                RestrictedAt = DateTime.Now,
                ExpirationDate = DateTime.Now.AddDays(15),
                RestrictionScope = "Forum",
                Active = true
            };

            // Act
            var banId = _manager.BanUser(banRestriction);
            var suspensionId = _manager.BanUser(suspensionRestriction);

            // Assert
            Assert.IsTrue(banId > 0);
            Assert.IsTrue(suspensionId > 0);
            Assert.AreNotEqual(banId, suspensionId);

            // Verify both restrictions exist
            var activeRestrictions = _manager.GetActiveRestrictions(userID);
            Assert.AreEqual(2, activeRestrictions.Count);
            Assert.IsTrue(activeRestrictions.Any(r => r.RestrictionType == "Ban"));
            Assert.IsTrue(activeRestrictions.Any(r => r.RestrictionType == "Suspension"));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/23/2026
        /// Summary: Tests that BanUser allows same restriction type after previous one is lifted.
        /// Last Updated By: 
        /// Last Updated: 
        /// What Was Changed: Initial Creation
        
    /// </summary>
        [TestMethod]
        public void TestBanUser_SameTypeAfterLift_AllowsNewBan()
        {
            // Arrange
            string userID = "reban@example.com";
            var firstBan = new RestrictedUser
            {
                UserID = userID,
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "First ban",
                RestrictedAt = DateTime.Now,
                ExpirationDate = DateTime.Now.AddDays(30),
                RestrictionScope = "All",
                Active = true
            };

            // Add first ban and then lift it
            var banId = _manager.BanUser(firstBan);
            _manager.LiftRestriction(banId);

            // Try to add new ban of same type after lifting
            var newBan = new RestrictedUser
            {
                UserID = userID,
                RestrictedByUserID = "admin@example.com",
                RestrictionType = "Ban",
                RestrictionReason = "New ban after lift",
                RestrictedAt = DateTime.Now,
                ExpirationDate = DateTime.Now.AddDays(60),
                RestrictionScope = "All",
                Active = true
            };

            // Act
            var newBanId = _manager.BanUser(newBan);

            // Assert
            Assert.IsTrue(newBanId > 0);
            Assert.AreNotEqual(banId, newBanId);

            // Verify new ban exists and old one is lifted
            var activeRestrictions = _manager.GetActiveRestrictions(userID);
            Assert.AreEqual(1, activeRestrictions.Count);
            Assert.AreEqual("New ban after lift", activeRestrictions[0].RestrictionReason);
        }
    }
}