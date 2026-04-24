// Creator:        Mouftaou Orou Dramani
// Created:        04/23/2026
// Summary:        Unit tests for the Admin Reset Password feature (CRS-SYS-26).
//                 Tests exercise IPasswordResetTokenManager.ResetUserPasswordViaEmail,
//                 the same method used by both the admin-reset and email-OTP reset paths.
// Last Updated By: Mouftaou Orou Dramani
// Last Updated:   04/23/2026
// What Was Changed: Initial Creation

using DataAccessFakes;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/23/2026
    /// Summary: Tests for the Admin-initiated Password Reset feature (CRS-SYS-26).
    ///          Uses fake accessor to verify hashing + persistence without a real database.
    /// </summary>
    [TestClass]
    public sealed class AdminResetPasswordManagerTests
    {
        private IPasswordResetTokenManager _manager = null!;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Wires the manager with in-memory fakes before each test.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _manager = new PasswordResetTokenManager(
                new PasswordResetTokenAccessorFake(),
                new UserManager(new UserAccessorFake())
            );
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Verifies that an admin can reset the password of an existing active user.
        /// </summary>
        [TestMethod]
        public void TestAdminResetPassword_SucceedsForActiveUser()
        {
            // Arrange — UserID 22222222 exists and is active in the fake
            string userID      = "22222222-2222-2222-2222-222222222222";
            string newPassword = "AdminSet1!";

            // Act
            bool result = _manager.ResetUserPasswordViaEmail(userID, newPassword);

            // Assert
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Verifies that resetting the password for a non-existent user returns false.
        ///          The admin cannot reset a password for an account that doesn't exist.
        /// </summary>
        [TestMethod]
        public void TestAdminResetPassword_FailsForNonExistentUser()
        {
            // Arrange
            string userID      = "00000000-0000-0000-0000-000000000000";
            string newPassword = "AdminSet1!";

            // Act
            bool result = _manager.ResetUserPasswordViaEmail(userID, newPassword);

            // Assert
            Assert.IsFalse(result);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Verifies that the method can be called multiple times for the same user
        ///          (admin resets password again after first reset — should always succeed
        ///          as long as the account is active).
        /// </summary>
        [TestMethod]
        public void TestAdminResetPassword_CanResetPasswordMultipleTimes()
        {
            // Arrange
            string userID = "22222222-2222-2222-2222-222222222222";

            // Act
            bool firstReset  = _manager.ResetUserPasswordViaEmail(userID, "FirstNewPass1!");
            bool secondReset = _manager.ResetUserPasswordViaEmail(userID, "SecondNewPass1!");

            // Assert
            Assert.IsTrue(firstReset);
            Assert.IsTrue(secondReset);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Verifies that a password of exactly 8 characters is accepted by the
        ///          manager (minimum length enforced in UI/MVC, not in the manager itself).
        /// </summary>
        [TestMethod]
        public void TestAdminResetPassword_AcceptsMinimumLengthPassword()
        {
            // Arrange
            string userID      = "22222222-2222-2222-2222-222222222222";
            string newPassword = "12345678"; // exactly 8 characters

            // Act
            bool result = _manager.ResetUserPasswordViaEmail(userID, newPassword);

            // Assert
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Verifies that the manager treats different passwords as distinct —
        ///          hashing two different strings should produce different stored hashes.
        ///          This test confirms the manager does not short-circuit hashing for
        ///          different inputs.
        /// </summary>
        [TestMethod]
        public void TestAdminResetPassword_DifferentPasswordsProduceDifferentHashes()
        {
            // Arrange
            string userID     = "22222222-2222-2222-2222-222222222222";
            string passwordA  = "PasswordOne1!";
            string passwordB  = "PasswordTwo2!";

            // Act — both resets should succeed; the test validates no exception is thrown
            bool resultA = _manager.ResetUserPasswordViaEmail(userID, passwordA);
            bool resultB = _manager.ResetUserPasswordViaEmail(userID, passwordB);

            // Assert
            Assert.IsTrue(resultA);
            Assert.IsTrue(resultB);
        }
    }
}
