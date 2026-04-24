using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 04/17/2026
    /// Summary: Tests for section user records
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 04/17/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestClass]
    public sealed class SectionUserRecordManagerTests
    {
        private ISectionUserRecordManager _manager;

        [TestInitialize]
        public void TestSetup()
        {
            // Re-initialize for every test to ensure a clean slate
            _manager = new SectionUserRecordManager(new SectionUserRecordAccessorFakes());
        }

        [TestMethod]
        public void TestSelectAllSectionUserRecordsReturnsInitialData()
        {
            // Arrange
            int expectedCount = 4;

            // Act
            var records = _manager.GetAllSectionUserRecords();

            // Assert
            Assert.AreEqual(expectedCount, records.Count);
        }

        [TestMethod]
        public void TestInsertSectionUserRecordSuccess()
        {
            // Arrange
            var newRecord = new SectionUserRecord()
            {
                SectionID = "SEC200",
                UserID = "newuser@test.com",
                LetterGrade = 'A',
                FinishedOn = DateOnly.FromDateTime(DateTime.Now),
                Result = "Passed"
            };
            bool expectedResult = true;
            int expectedCount = 5;

            // Act
            bool result = _manager.AddSectionUserRecord(newRecord);
            var records = _manager.GetAllSectionUserRecords();

            // Assert
            Assert.AreEqual(expectedResult, result);
            Assert.AreEqual(expectedCount, records.Count);
            Assert.AreEqual("newuser@test.com", records.Last().UserID);
        }

        [TestMethod]
        public void TestUnbanSectionUserRecordUpdatesCorrectly()
        {
            // Arrange
            string targetUser = "user1@test.com"; // This user is 'Banned' in the fake constructor
            bool expectedResult = true;

            // Act
            bool result = _manager.UnbanSectionUserRecord(targetUser);
            var record = _manager.GetAllSectionUserRecords()
                                  .FirstOrDefault(r => r.UserID == targetUser);

            // Assert
            Assert.AreEqual(expectedResult, result);
            Assert.IsNotNull(record);
            Assert.AreEqual("Withdrew", record.Result);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestUnbanSectionUserRecordFailsIfUserNotBanned()
        {
            // Arrange
            string targetUser = "user2@test.com"; // This user is 'Passed', not 'Banned'
            bool expectedResult = false;

            // Act
            bool result = _manager.UnbanSectionUserRecord(targetUser);

            // Assert
            Assert.AreEqual(expectedResult, result);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestUnbanSectionUserRecordFailsIfUserDoesNotExist()
        {
            // Arrange
            string targetUser = "nonexistent@test.com";
            bool expectedResult = false;

            // Act
            bool result = _manager.UnbanSectionUserRecord(targetUser);

            // Assert
            Assert.AreEqual(expectedResult, result);
        }
    }
}
