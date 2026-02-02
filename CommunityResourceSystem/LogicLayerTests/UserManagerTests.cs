using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using DataAccessFakes;
using DataDomain;
using LogicLayer;


namespace LogicLayerTests
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 01/29/2026
    /// Summary: This class contains unit tests for the UserManager class.
    /// Last updated by:
    /// Last updated: 
    /// Changes: UserManagerTests Initial Creation.
    /// </summary>
    [TestClass]
    public sealed class UserManagerTests
    {
        private UserManager _manager = null;
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method initializes test dependencies before any test is 
        ///          executed and Configures the UserManager with a fake user accessor.
        /// Last updated by:
        /// Last updated: 
        /// Changes: TestSetup Initial Creation.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _manager = new UserManager(new UserAccessorFake());
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method Verifies that HashSha256 returns the expected SHA-256 hash
        ///          for a known text password.
        /// Last updated by:
        /// Last updated: 
        /// Changes: TestHashSha256ReturnsCorrectHashValue Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestHashSha256ReturnsCorrectHashValue()
        {
            // arrange
            const string password = "password";
            const string expectedValue =
                "5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8";
            string actualValue = null;
            // act
            actualValue = _manager.HashSha256(password);

            // assert
            Assert.AreEqual(expectedValue, actualValue);
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method verifies that HashSha256 throws an ArgumentNullException
        ///          when the input password is null.
        /// Last updated by:
        /// Last updated: 
        /// Changes: TestHashSha256ThrowsNullArgumentExceptionForMissingInput Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestHashSha256ThrowsNullArgumentExceptionForMissingInput()
        {
            // arrange
            const string password = null;
            string actualValue = null;
            // act
            actualValue = _manager.HashSha256(password);
            // assert
            // nothing to do
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method verifies that HashSha256 throws an ArgumentOutOfRangeException
        ///          when the input password is an empty string.
        /// Last updated by:
        /// Last updated: 
        /// Changes: TestHashSha256ThrowsOutOfRangeExceptionForEmptyString Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void TestHashSha256ThrowsOutOfRangeExceptionForEmptyString()
        {
            // arrange
            const string password = "";
            string acualValue = null;
            // act
            acualValue = _manager.HashSha256(password);
            // assert
            // nothing to do
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method verifies that AuthenticateUser returns true
        ///          when valid credentials are provided.
        /// Last updated by:
        /// Last updated: 
        /// Changes: TestAuthenticateUserSucceedsWithValidCredentials Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestAuthenticateUserSucceedsWithValidCredentials()
        {
            // arrange
            const string email = "testuser1@CommunityResource.com";
            const string password = "password";
            const bool expectedResult = true;
            bool actualResult = false;
            // act
            actualResult = _manager.AuthenticateUser(email, password);
            // assert
            Assert.AreEqual(expectedResult, actualResult);
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method verifies that AuthenticateUser returns false
        ///          when an invalid email address is provided.
        /// Last updated by:
        /// Last updated: 
        /// Changes: TestAuthenticateUserFailsWithBadEmail Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestAuthenticateUserFailsWithBadEmail()
        {
            // arrange
            const string email = "baduser@CommunityResource.com";
            const string password = "password";
            const bool expectedResult = false;
            bool actualResult = true;
            // act
            actualResult = _manager.AuthenticateUser(email, password);
            // assert
            Assert.AreEqual(expectedResult, actualResult);
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method verifies that AuthenticateUser returns false
        ///          when an incorrect password is provided.
        /// Last updated by:
        /// Last updated: 
        /// Changes: TestAuthenticateUserFailsWithBadPassword Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestAuthenticateUserFailsWithBadPassword()
        {
            // arrange
            const string email = "user1@CommunityResource.com";
            const string password = "wrongpassword";
            const bool expectedResult = false;
            bool actualResult = true;
            // act
            actualResult = _manager.AuthenticateUser(email, password);
            // assert
            Assert.AreEqual(expectedResult, actualResult);
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method verifies that AuthenticateUser returns false
        ///          when the user account is inactive.
        /// Last updated by:
        /// Last updated: 
        /// Changes: TestAuthenticateUserFailsWhenUserIsInactive Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestAuthenticateUserFailsWhenUserIsInactive()
        {
            // arrange
            const string email = "inactive@CommunityResource.com";
            const string password = "password";
            const bool expectedResult = false;
            // act
            bool actualResult = _manager.AuthenticateUser(email, password);
            // assert
            Assert.AreEqual(expectedResult, actualResult);
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method verifies that GetUserByEmail returns the correct
        ///          User object for a valid email address.
        /// Last updated by:
        /// Last updated: 
        /// Changes: TestGetUserByEmailReturnsCorrectUser Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetUserByEmailReturnsCorrectUser()
        {
            // arrange
            const string email = "testuser1@CommunityResource.com";
            const string expectedUserID =
                "11111111-1111-1111-1111-111111111111";
            string actualUserID = "00000000-0000-0000-0000-000000000000";
            // act
            actualUserID = _manager.GetUserByEmail(email).UserID;
            // assert
            Assert.AreEqual(expectedUserID, actualUserID);
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method verifies that GetUserRoles returns the correct
        ///          list of roles for a valid user email.
        /// Last updated by:
        /// Last updated: 
        /// Changes: TestGetRolesForUserReturnsCorrectListForEmail Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetRolesForUserReturnsCorrectListForEmail()
        {
            // arrange
            const string email = "testuser1@CommunityResource.com";
            const int expectedRoleCount = 2;
            List<string> actualRoles = null;
            // act
            actualRoles = _manager.GetUserRoles(email);
            // assert
            Assert.AreEqual(expectedRoleCount, actualRoles.Count);
            Assert.AreEqual("Admin", actualRoles[0]);
            Assert.AreEqual("User", actualRoles[1]);
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: This method verifies that LoginUser returns a populated UserVM containing 
        ///          user details and assigned roles when valid credentials are provided.
        /// Last updated by:
        /// Last updated: 
        /// Changes: TestLoginUserReturnsCorrectUserVM Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestLoginUserReturnsCorrectUserVM()
        {
            // arrange
            const string email = "testuser1@CommunityResource.com";
            const string password = "password";
            const string expectedUserID =
                "11111111-1111-1111-1111-111111111111";
            UserVM actualUserVM = null;
            // act
            actualUserVM = _manager.LoginUser(email, password);
            // assert
            Assert.AreEqual(expectedUserID, actualUserVM.UserID);
            Assert.AreEqual(2, actualUserVM.Roles.Count);
            Assert.AreEqual("Admin", actualUserVM.Roles[0]);
            Assert.AreEqual("User", actualUserVM.Roles[1]);
        }
    }
}