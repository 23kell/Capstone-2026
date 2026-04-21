using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessFakes;
using DataDomain;
using LogicLayer;

namespace LogicLayerTests
{
    ///<summary>
    /// Creator: Ryan VandenBerg
    /// Created: 04/15/2026
    /// Summary: This class contains unit tests for the SectionUserManager class.
    /// Last updated by: Cooper Wilson
    /// Last updated: 04/17/2026
    /// Changes: Added tests for deactivating a section user
    /// </summary>
    [TestClass]
    public sealed class SectionUserManagerTests
    {
        private SectionUserManager _sectionUserManager = null;

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This method initializes test dependencies before any test is 
        ///          executed and Configures the SectionUserManager with a fake accessor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: TestSetup Initial Creation.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _sectionUserManager = new SectionUserManager(new SectionUserAccessorFakes());
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This method tests that all section users get returned.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: TestGetSectionUsers Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetSectionUsers()
        {
            const int expectedResult = 4;
            int actualResult = _sectionUserManager.GetSectionUsers().Count;
            
            Assert.AreEqual(expectedResult, actualResult);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This method tests that a specified section user gets returned by their UserID.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: TestGetSectionUserById Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetSectionUserById()
        {
            const string userId = "user1@test.com";
            const string sectionId = "SEC100";
            const string expectedResult = "SEC100";
            
            string actualResult = _sectionUserManager.GetSectionUserById(sectionId, userId).SectionID;
            
            Assert.AreEqual(expectedResult, actualResult);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This method tests that section users are correctly filtered by their active status.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: TestGetSectionUsersByActive Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetSectionUsersByActive()
        {
            const int expectedActiveResult = 3;
            const int expectedInactiveResult = 1;
            
            int actualActiveResult = _sectionUserManager.GetSectionUsersByActive(true).Count;
            int actualInactiveResult = _sectionUserManager.GetSectionUsersByActive(false).Count;
            
            Assert.AreEqual(expectedActiveResult, actualActiveResult);
            Assert.AreEqual(expectedInactiveResult, actualInactiveResult);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This method tests that section users are correctly filtered by their letter grade.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: TestGetSectionUsersByGrade Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetSectionUsersByGrade()
        {
            const int expectedResult = 1;
            
            int actualResult = _sectionUserManager.GetSectionUsersByGrade('B').Count; // 'user2@test.com'
            
            Assert.AreEqual(expectedResult, actualResult);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This method tests that a new section user can be successfully added.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: TestCreateSectionUsers Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestCreateSectionUsers()
        {
            SectionUser newSectionUser = new SectionUser()
            {
                SectionID = "SEC999",
                UserID = "newuser@test.com",
                LetterGrade = 'A',
                Active = true
            };

            bool result = _sectionUserManager.CreateSectionUsers(newSectionUser);
            int newCount = _sectionUserManager.GetSectionUsers().Count;

            Assert.IsTrue(result);
            Assert.AreEqual(5, newCount);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This method tests that creating a section user with a missing grade throws an exception.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: TestCreateSectionUsersMissingGrade Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestCreateSectionUsersMissingGrade()
        {
            SectionUser badSectionUser = new SectionUser()
            {
                SectionID = "SEC999",
                UserID = "baduser@test.com",
                LetterGrade = ' ', // Missing grade
                Active = true
            };

            _sectionUserManager.CreateSectionUsers(badSectionUser);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This method tests that an existing section user can be successfully updated.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: TestUpdateSectionUsers Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestUpdateSectionUsers()
        {
            string targetUserId = "user1@test.com";
            const string sectionId = "SEC100";
            SectionUser existingSectionUser = _sectionUserManager.GetSectionUserById(sectionId, targetUserId);
            
            // Alter a property
            existingSectionUser.LetterGrade = 'C';
            
            bool result = _sectionUserManager.UpdateSectionUsers(existingSectionUser);
            SectionUser verifyingUser = _sectionUserManager.GetSectionUserById(sectionId,  targetUserId);

            Assert.IsTrue(result);
            Assert.AreEqual('C', verifyingUser.LetterGrade);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This method tests that updating a non-existent section user correctly throws an exception.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: TestUpdateSectionUsersNotFoundThrowsException Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestUpdateSectionUsersNotFoundThrowsException()
        {
            SectionUser unknownSectionUser = new SectionUser()
            {
                SectionID = "INVALID",
                UserID = "nobody@test.com",
                LetterGrade = 'A',
                Active = true
            };

            _sectionUserManager.UpdateSectionUsers(unknownSectionUser);
        }


        [TestMethod]
        public void TestDeactivateSectionUserSucceedsWithValidInput()
        {
            // Act
            SectionUser user = new SectionUser()
            {
                SectionID = "SEC100",
                UserID = "user1@test.com",
                LetterGrade = 'A',
                CreatedAt = DateTime.Now.AddDays(-30),
                UpdatedAt = DateTime.Now.AddDays(-10),
                Active = true
            };
            bool expected = true;
            bool actual = false;
            // Arrange
            actual = _sectionUserManager.DeactivateSectionUser(user);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestDeactivateSectionUserThrowsErrorWithInvalidInput()
        {
            // Act
            SectionUser user = new SectionUser()
            {
                SectionID = "SEC100",
                UserID = "nonexistent@test.com",
                LetterGrade = 'A',
                CreatedAt = DateTime.Now.AddDays(-30),
                UpdatedAt = DateTime.Now.AddDays(-10),
                Active = true
            };
            bool expected = false;
            bool actual = true;
            // Arrange
            actual = _sectionUserManager.DeactivateSectionUser(user);
            // Assert
            Assert.AreEqual(expected, actual);
        }
    }
}
