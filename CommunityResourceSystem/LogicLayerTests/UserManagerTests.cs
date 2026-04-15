using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogicLayerTests
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 01/29/2026
    /// Summary: This class contains unit tests for the UserManager class.
    /// Last updated by: Celeste Brammer
    /// Last updated: 02/06/2026
    /// Changes: Added tests for creating accounts and validating thos accounts
    /// Last updated by: Gabriel Dilloon
    /// Last updated: 02/20/2026
    /// Changes: Added Select User and Select users tests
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
            // assert throws exception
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
            // assert throws exception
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
        /// 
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

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Ensures that the account gets created when all info is valid
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestCreateAccountSucceedsWithValidInformation()
        {
            User user = new User() { Email = "TestEmail@test.com" };
            string password = "test";
            string expectedId = new UserAccessorFake().GetFakeAccountList().Count.ToString();

            string actualId = _manager.CreateAccount(user, password);

            Assert.AreEqual(expectedId, actualId);
        }


        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Ensures that the account fails to get created
        ///          with a duplicate email
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestCreateAccountFailsWithDuplicateEmail()
        {
            User user = new User()
            {
                Email = "Original@test.com"
            };
            string password = "test";
            _manager.CreateAccount(user, password);
            User dupeUser = new User()
            {
                Email = "Original@test.com"
            };
            _manager.CreateAccount(dupeUser, password);

        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Ensures that the account fails to get created
        ///          with an invalid email pattern
        /// Last updated by: Cameron Bredberg
        /// Last updated: 04/11/2026
        /// Changes: Updated to meet coding standards
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestCreateAccountFailsWithInvalidEmail()
        {
            User user = new User() 
            { 
                Email = "InvalidPattern" 
            };
            string password = "test";

            _manager.CreateAccount(user, password);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that an email is considered valid if it is a valid pattern
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestValidateEmailSucceedsWithValidEmailPattern()
        {
            string email = "XxDededepressionxX@gmail.com";
            bool expectedResult = true;

            bool actualResult = _manager.ValidateEmail(email);
            Assert.AreEqual(expectedResult, actualResult);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that an email is considered invalid if it is not a valid pattern
        ///          Specifically, it looks for an @ symbol, the domain name, and no spaces
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestValidateEmailFailsWithInvalidEmailPattern()
        {
            string email = "BadEmail";
            bool expectedResult = false;

            bool actualResult = _manager.ValidateEmail(email);
            Assert.AreEqual(expectedResult, actualResult);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that the CleanPhone method returns the correct output
        ///          of only numbers
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestCleanPhoneReturnsCorrectNumericValue()
        {
            string input = "(111) 111-1111";
            string expected = "1111111111";
            string actualResult = _manager.CleanPhone(input);
            Assert.AreEqual(expected, actualResult);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that the CleanPhone method returns the correct output
        ///          of only numbers, even when supplied with only numbers
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestCleanPhoneReturnsCorrectNumericValueWhenPassingOnlyNumbers()
        {
            string input = "1111111111";
            string expected = "1111111111";
            string actualResult = _manager.CleanPhone(input);
            Assert.AreEqual(expected, actualResult);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that the ValidateInputIsOnlyLetters method returns true
        ///          when supplied with only letters
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestLetterOnlyValidationReturnsTrueWithOnlyLetters()
        {
            const string input = "This should be valid";
            bool expected = true;
            bool actual = _manager.ValidateInputIsOnlyLetters(input);
            Assert.AreEqual(expected, actual);

        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that the ValidateInputIsOnlyLetters method returns false
        ///          when supplied with numbers included
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestLetterOnlyValidationReturnsFalseWithNumbers()
        {
            const string input = "This shouldn't be valid111";
            bool expected = false;
            bool actual = _manager.ValidateInputIsOnlyLetters(input);
            Assert.AreEqual(expected, actual);

        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that the ValidateInputIsOnlyLetters method returns true
        ///          when supplied with only letters and apostrophes
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestLetterOnlyValidationReturnsTrueWithPunctuationIncluded()
        {
            const string input = "This should be valid'''";
            bool expected = true;
            bool actual = _manager.ValidateInputIsOnlyLetters(input);
            Assert.AreEqual(expected, actual);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that the ValidateInputIsOnlyLetters method returns false
        ///          when supplied with emoji inputs
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestLetterOnlyValidationReturnsFlaseWithEmojis()
        {
            const string input = "InvalidLOL😂";
            bool expected = false;
            bool actual = _manager.ValidateInputIsOnlyLetters(input);
            Assert.AreEqual(expected, actual);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that the IsDuplicateEmail method returns true
        ///          if the email is found
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestIsDuplicateEmailReturnsTrueIfEmailIsInTheList()
        {
            const string input = "Test1";
            bool expected = true;
            bool actual = _manager.IsDuplicateEmail(input);
            Assert.AreEqual(expected, actual);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that the IsDuplicateEmail method returns false
        ///          if the email is not found
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestIsDuplicateEmailReturnsFalseIfEmailIsNotInTheList()
        {
            const string input = "TestNot";
            bool expected = false;
            bool actual = _manager.IsDuplicateEmail(input);
            Assert.AreEqual(expected, actual);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that IsValidZipCode returns true
        ///          if given input in the format 11111
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestIsValidZipCodeReturnsTrueIfGivenFiveDigitInput()
        {
            const string input = "12345";
            bool expected = true;
            bool actual = _manager.IsValidZipCode(input);
            Assert.AreEqual(expected, actual);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that IsValidZipCode returns true
        ///          if given input in the format 11111-1111
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestIsValidZipCodeReturnsTrueIfGivenNineDigitInputWithHyphenInTheCorrectSpot()
        {
            const string input = "12345-6789";
            bool expected = true;
            bool actual = _manager.IsValidZipCode(input);
            Assert.AreEqual(expected, actual);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that IsValidZipCode returns true
        ///          if input has hyphen in the wrong spot
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestIsValidZipCodeReturnsFalseIfGivenNineDigitInputWithHyphenInTheWrongSpot()
        {
            const string input = "1234-56789";
            bool expected = false;
            bool actual = _manager.IsValidZipCode(input);
            Assert.AreEqual(expected, actual);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that IsValidZipCode returns
        ///          false if input length is under 5
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestIsValidZipCodeReturnsFalseIfGivenLengthUnderFive()
        {
            const string input = "123";
            bool expected = false;
            bool actual = _manager.IsValidZipCode(input);
            Assert.AreEqual(expected, actual);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that IsValidZipCode returns
        ///          false if input length is over 10
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestIsValidZipCodeReturnsFalseIfGivenLengthOverTen()
        {
            const string input = "12345678901";
            bool expected = false;
            bool actual = _manager.IsValidZipCode(input);
            Assert.AreEqual(expected, actual);
        }
        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Tests that IsValidZipCode returns
        ///          false if input length is between 6 and 9
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        [TestMethod]
        public void TestIsValidZipCodeReturnsFalseIfGivenLengthBetweenSixAndNine()
        {
            const string input = "12345678";
            bool expected = false;
            bool actual = _manager.IsValidZipCode(input);
            Assert.AreEqual(expected, actual);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/11/2026
        /// Summary: Tests that IsValidStreetAddress returns
        ///          true with a valid street pattern "101 Test Lane"
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/11/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestIsValidStreetAddressReturnsTrueWithValidPattern()
        {
            const string input = "101 Test Lane";
            bool expected = true;
            bool actual = _manager.IsValidStreetAddress(input);
            Assert.AreEqual(expected, actual);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/11/2026
        /// Summary: Tests that IsValidStreetAddress returns
        ///          false with numbers in the wrong spot "Invalid 101 Pattern"
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/11/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestIsValidStreetAddressReturnsFalseWithoutLeadingNumbers()
        {
            const string input = "Invalid 101 Pattern";
            bool expected = false;
            bool actual = _manager.IsValidStreetAddress(input);
            Assert.AreEqual(expected, actual);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/11/2026
        /// Summary: Tests that IsValidStreetAddress returns
        ///          false when given empty string
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/11/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestIsValidStreetAddressReturnsFalseWithEmptyString()
        {
            const string input = "";
            bool expected = false;
            bool actual = _manager.IsValidStreetAddress(input);
            Assert.AreEqual(expected, actual);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/11/2026
        /// Summary: Tests that IsValidStreetAddress returns
        ///          false with an input of keyboard mashing
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/11/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestIsValidStreetAddressReturnsFalseWithGibberish()
        {
            const string input = "hiyuyhcvbjlikfjdcfjhjydhsxdg";
            bool expected = false;
            bool actual = _manager.IsValidStreetAddress(input);
            Assert.AreEqual(expected, actual);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/11/2026
        /// Summary: UpdateAccount should return true when supplied with valid info
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/11/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestUpdateAccountSucceedsWithValidInfo()
        {
            User existingUser = new UserAccessorFake().GetFakeAccountList()[0];
            User editedUser = new User()
            {
                UserID = existingUser.UserID,
                Email = "NewEmail@test.com"
            };
            bool expectedResult = true;
            bool actualResult = _manager.EditAccount(editedUser, existingUser.UserID);

            Assert.AreEqual(expectedResult, actualResult);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/11/2026
        /// Summary: UpdateAccount should return false when supplied with an incorrect id
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/11/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestUpdateAccountFailsWithIncorrectId()
        {
            User existingUser = new UserAccessorFake().GetFakeAccountList()[0];
            User editedUser = new User()
            {
                UserID = "Invalid Id",
                Email = "NewEmail@test.com"
            };
            bool expectedResult = false;
            bool actualResult = _manager.EditAccount(editedUser, existingUser.UserID);

            Assert.AreEqual(expectedResult, actualResult);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/11/2026
        /// Summary: UpdateAccount should throw an error when any supplied information is invalid
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/11/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestUpdateAccountThrowsArgumentExceptionWithInvalidEmail()
        {
            User existingUser = new UserAccessorFake().GetFakeAccountList()[0];
            User editedUser = new User()
            {
                UserID = "Invalid Id",
                Email = "Invalid"
            };
            bool expectedResult = false;
            bool actualResult = _manager.EditAccount(editedUser, existingUser.UserID);
		}

        ///<Summary>
        ///Creator:			Gabriel Dillon
        ///Created:			01/23/2026
        ///Summary:			Test method for success with logic layer select users method
        ///Last Updated By:	Gabriel Dillon
        ///Last Updated:		1/29/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        [TestMethod]
        public void GetUsersSucceedsWithCorrectList()
        {
            // arrage
            List<User> users = new List<User>();
            // act
            users = _manager.GetUsers();
            // assert
            Assert.IsNotNull(users);
            Assert.AreEqual(5, users.Count);
        }

        ///<Summary>
        ///Creator:			Gabriel Dillon
        ///Created:			01/29/2026
        ///Summary:			Test method for success with logic layer get user method
        ///Last Updated By:	Gabriel Dillon
        ///Last Updated:		1/29/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        [TestMethod]
        public void GetUserSucceedsWithCorrectUser()
        {
            // arrage
            string userID = "USER01CP2026";
            string Email = "testUser1@email.com";
            User users = new User();
            // act
            users = _manager.GetUser(userID);
            // assert
            Assert.AreEqual(Email, users.Email);
        }


        ///<Summary>
        ///Creator:			Gabriel Dillon
        ///Created:			01/29/2026
        ///Summary:			Test method to check for no user gotten
        ///Last Updated By:	Gabriel Dillon
        ///Last Updated:		1/29/2026	
        ///What Was Changed:	Initial Creation
        ///<Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void GetUserFailsWithNoUser()
        {
            // arrage
            string userID = "NONE";
            User users = new User();
            // act
            //users = _userManager.GetUser(userID);
            // assert
            // Not Needed Here
            try
            {
                var user = _manager.GetUser(userID);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetType().FullName); // see the real exception type
                Console.WriteLine(ex.Message);
                throw; // rethrow so MSTest still fails
            }
        }

        [TestMethod]
        public void TestUpdateUserPasswordSucceedsWithValidInfo()
        {
            // Arrange
            string userId = "11111111-1111-1111-1111-111111111111";
            string oldPassword = "password";
            string newPassword = "newpassword";
            bool actualResult = false;
            // Act
            actualResult = _manager.ResetPassword(userId, oldPassword, newPassword);
            // Assert
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestUpdateUserPasswordFailsWithInvalidId()
        {
            // Arrange
            string userId = "17";
            string oldPassword = "password";
            string newPassword = "newpassword";
            // Act
            _manager.ResetPassword(userId, oldPassword, newPassword);
            // Assert

        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestUpdateUserPasswordFailsWithInvalidOldPassword()
        {
            // Arrange
            string userId = "1";
            string oldPassword = "invalid";
            string newPassword = "newpassword";
            // Act
            _manager.ResetPassword(userId, oldPassword, newPassword);
            // Assert
        }
    }
}