using DataAccessFakes;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LogicLayerTests
{

    ///<summary>
    /// Creator:            Gabriel Dillon
    /// Created:            03/07/2026
    /// Summary:            Test class for checking the dependency group functions
    /// Last updated by:    Gabriel Dillon
    /// Last updated:       03/07/2026
    /// Changes:            Initial Creation.
    /// </summary>
    [TestClass()]
    public sealed class DependencyGroupManagerTests
    {
        private DependencyGroupManager _dependencyGroupManager = null;

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test initializer for dependency groups
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _dependencyGroupManager = new DependencyGroupManager(new DependencyGroupAccessorFakes());
        }


        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test Method for AddUserClaimRole Successful Run Through
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        public void AddUserClaimRoleSucceeds()
        {
            // Arrange
            string userID = "5";
            string dependencyGroupID = "Mental Health Assistance";
            bool expected = true;
            bool result = false;
            // Act
            result = _dependencyGroupManager.CreateUserClaim(userID, dependencyGroupID);
            // Assert
            Assert.AreEqual(expected, result);
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test Method for AddUserClaimRole failure run due to Duplicate Record existing
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "User Claim addition unsuccessful")]
        public void AddUserClaimFailsWithDuplicateRecordExisting()
        {
            // Arrange
            string userID = "3";
            string dependencyGroupID = "Mental Health Assistance";
            bool result = false;
            // Act
            result = _dependencyGroupManager.CreateUserClaim(userID, dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test Method for AddUserClaimRole failure run due to too long Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for create user claim assignment is invalid")]
        public void AddUserClaimFailsWithRooLongDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            string dependencyGroupID = "cccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccc";
            bool result = false;
            // Act
            result = _dependencyGroupManager.CreateUserClaim(userID, dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test Method for AddUserClaimRole failure due to Null Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for create user claim assignment is invalid")]
        public void AddUserClaimFailsWithNullDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            bool result = false;
            // Act
            result = _dependencyGroupManager.CreateUserClaim(userID, null);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test Method for AddUserClaimRole failure due to empty Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for create user claim assignment is invalid")]
        public void AddUserClaimFailsWithEmptyDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            string dependencyGroupID = "";
            bool result = false;
            // Act
            result = _dependencyGroupManager.CreateUserClaim(userID, dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test Method for AddUserClaimRole failure due to nonexisting Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "User Claim addition unsuccessful")]
        public void AddUserClaimFailsWithNotValidDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            string dependencyGroupID = "Not A Valid Role";
            bool result = false;
            // Act
            result = _dependencyGroupManager.CreateUserClaim(userID, dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test Method for AddUserClaimRole failure due to empty User ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for create user claim assignment is invalid")]
        public void AddUserClaimFailsWithEmptyUserID()
        {
            // Arrange
            string userID = "";
            string dependencyGroupID = "Veteran";
            bool result = false;
            // Act
            result = _dependencyGroupManager.CreateUserClaim(userID, dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test Method for AddUserClaimRole failure due to null User ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for create user claim assignment is invalid")]
        public void AddUserClaimFailsWithNullUserID()
        {
            // Arrange
            string dependencyGroupID = "Veteran";
            bool result = false;
            // Act
            result = _dependencyGroupManager.CreateUserClaim(null, dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test Method for AddUserClaimRole failure due to Too Long User ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for create user claim assignment is invalid")]
        public void AddUserClaimFailsWithTooLongUserID()
        {
            // Arrange
            string userID = "dddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";
            string dependencyGroupID = "Veteran";
            bool result = false;
            // Act
            result = _dependencyGroupManager.CreateUserClaim(userID, dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test Method for AddUserClaimRole failure to nonexisting User ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "User Claim addition unsuccessful")]
        public void AddUserClaimFailsWithNonExistingUserID()
        {
            // Arrange
            string userID = "9999999999";
            string dependencyGroupID = "Veteran";
            bool result = false;
            // Act
            result = _dependencyGroupManager.CreateUserClaim(userID, dependencyGroupID);
            // Assert
            // Not needed
        }


        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for checking if the updateUserClaim procedure succeeds with valid input
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        [TestMethod]
        public void UpdateUserClaimSucceeds()
        {
            // Arrange
            string userID = "1";
            string oldDependencyGroupID = "Mental Health Assistance";
            string newDependencyGroupID = "Elderly";
            bool expected = true;
            bool actual = false;

            // Act
            actual = _dependencyGroupManager.UpdateUserClaim(userID, oldDependencyGroupID, newDependencyGroupID);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for UpdateUserClaim failure due to nonexisting record
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "User Claim Update unsuccessful")]
        public void UpdateUserClaimFailsWithNonexistingRecord()
        {
            // Arrange
            string userID = "1";
            string oldDependencyGroupID = "Elderly";
            string newDependencyGroupID = "Mental Health Assistance";
            bool result = false;
            // Act
            result = _dependencyGroupManager.UpdateUserClaim(userID, oldDependencyGroupID, newDependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for UpdateUserClaim failure due to nonexisting User ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "User Claim Update unsuccessful")]
        public void UpdateUserClaimFailsWithNonexistingUserID()
        {
            // Arrange
            string userID = "NOT A USER ID";
            string oldDependencyGroupID = "Veteran";
            string newDependencyGroupID = "Mental Health Assistance";
            bool result = false;
            // Act
            result = _dependencyGroupManager.UpdateUserClaim(userID, oldDependencyGroupID, newDependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for UpdateUserClaim failure due to empty User ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for update user claim assignment is invalid")]
        public void UpdateUserClaimFailsWithEmptyUserID()
        {
            // Arrange
            string userID = "";
            string oldDependencyGroupID = "Veteran";
            string newDependencyGroupID = "Mental Health Assistance";
            bool result = false;
            // Act
            result = _dependencyGroupManager.UpdateUserClaim(userID, oldDependencyGroupID, newDependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for UpdateUserClaim failure due to null User ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for update user claim assignment is invalid")]
        public void UpdateUserClaimFailsWithNullUserID()
        {
            // Arrange
            string oldDependencyGroupID = "Veteran";
            string newDependencyGroupID = "Mental Health Assistance";
            bool result = false;
            // Act
            result = _dependencyGroupManager.UpdateUserClaim(null, oldDependencyGroupID, newDependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for UpdateUserClaim failure due to Too Long User ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for update user claim assignment is invalid")]
        public void UpdateUserClaimFailsWithTooLongUserID()
        {
            // Arrange
            string userID = "dddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";
            string oldDependencyGroupID = "Elderly";
            string newDependencyGroupID = "Veteran";
            bool result = false;
            // Act
            result = _dependencyGroupManager.UpdateUserClaim(userID, oldDependencyGroupID, newDependencyGroupID);
            // Assert
            // Not needed
        }


        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for UpdateUserClaim failure due to Nonexisting Old Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), ("User Claim Update unsuccessful"))]
        public void UpdateUserClaimFailsWithNonExistingOldDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            string oldDependencyGroupID = "NOT A ROLE";
            string newDependencyGroupID = "Veteran";
            bool result = false;
            // Act
            result = _dependencyGroupManager.UpdateUserClaim(userID, oldDependencyGroupID, newDependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for UpdateUserClaim failure due to Empty Old Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Old Dependency Group ID argument for update user claim assignment is invalid")]
        public void UpdateUserClaimFailsWithEmptyOldDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            string oldDependencyGroupID = "";
            string newDependencyGroupID = "Veteran";
            bool result = false;
            // Act
            result = _dependencyGroupManager.UpdateUserClaim(userID, oldDependencyGroupID, newDependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for UpdateUserClaim failure due to Null Old Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Old Dependency Group ID argument for update user claim assignment is invalid")]
        public void UpdateUserClaimFailsWithNullOldDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            string newDependencyGroupID = "Veteran";
            bool result = false;
            // Act
            result = _dependencyGroupManager.UpdateUserClaim(userID, null, newDependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for UpdateUserClaim failure due to Too Long Old Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Old Dependency Group ID argument for update user claim assignment is invalid")]
        public void UpdateUserClaimFailsWithTooLongOldDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            string oldDependencyGroupID = "dddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";
            string newDependencyGroupID = "Veteran";
            bool result = false;
            // Act
            result = _dependencyGroupManager.UpdateUserClaim(userID, oldDependencyGroupID, newDependencyGroupID);
            // Assert
            // Not needed
        }


        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for UpdateUserClaim failure due to nonexisting New Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "User Claim Update unsuccessful")]
        public void UpdateUserClaimFailsWithNonExistingNewDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            string oldDependencyGroupID = "Veteran";
            string newDependencyGroupID = "NOT A REAL DEPENDENCY GROUP";
            bool result = false;
            // Act
            result = _dependencyGroupManager.UpdateUserClaim(userID, oldDependencyGroupID, newDependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for UpdateUserClaim failure due to empty New Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "New Dependency Group ID argument for update user claim assignment is invalid")]
        public void UpdateUserClaimFailsWithEmptyNewDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            string oldDependencyGroupID = "Veteran";
            string newDependencyGroupID = "";
            bool result = false;
            // Act
            result = _dependencyGroupManager.UpdateUserClaim(userID, oldDependencyGroupID, newDependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for UpdateUserClaim failure due to null New Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "New Dependency Group ID argument for update user claim assignment is invalid")]
        public void UpdateUserClaimFailsWithNullNewDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            string oldDependencyGroupID = "Veteran";
            bool result = false;
            // Act
            result = _dependencyGroupManager.UpdateUserClaim(userID, oldDependencyGroupID, null);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for UpdateUserClaim failure due to Too Long New Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "New Dependency Group ID argument for update user claim assignment is invalid")]
        public void UpdateUserClaimFailsWithTooLongNewDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            string oldDependencyGroupID = "Veteran";
            string newDependencyGroupID = "dddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";
            bool result = false;
            // Act
            result = _dependencyGroupManager.UpdateUserClaim(userID, oldDependencyGroupID, newDependencyGroupID);
            // Assert
            // Not needed
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for checking if the removeUserClaim procedure succeeds with valid input
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        [TestMethod]
        public void RemoveUserClaimSucceeds()
        {
            // Arrange
            string userID = "5";
            string dependencyGroupID = "Veteran";
            bool expected = true;
            bool actual = false;
            // Act
            actual = _dependencyGroupManager.RemoveUserClaim(userID, dependencyGroupID);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for RemoveUserClaim failure due to 
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "User Claim Deletion unsuccessful")]
        public void RemoveUserClaimFailsWithNonExistingUserID()
        {
            // Arrange
            string userID = "NOT A USER ID";
            string dependencyGroupID = "Veteran";
            bool result = false;
            // Act
            result = _dependencyGroupManager.RemoveUserClaim(userID, dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for RemoveUserClaim failure due to Null User ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for remove user claim assignment is invalid")]
        public void RemoveUserClaimFailsWithNullUserID()
        {
            // Arrange
            string dependencyGroupID = "Veteran";
            bool result = false;
            // Act
            result = _dependencyGroupManager.RemoveUserClaim(null, dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for RemoveUserClaim failure due to Empty User ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for remove user claim assignment is invalid")]
        public void RemoveUserClaimFailsWithEmptyUserID()
        {
            // Arrange
            string userID = "";
            string dependencyGroupID = "Veteran";
            bool result = false;
            // Act
            result = _dependencyGroupManager.RemoveUserClaim(userID, dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for RemoveUserClaim failure due to Too Long User ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for remove user claim assignment is invalid")]
        public void RemoveUserClaimFailsWithTooLongUserID()
        {
            // Arrange
            string userID = "sssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssss";
            string dependencyGroupID = "Veteran";
            bool result = false;
            // Act
            result = _dependencyGroupManager.RemoveUserClaim(userID, dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for RemoveUserClaim failure due to Nonexisting Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "User Claim Deletion unsuccessful")]
        public void RemoveUserClaimFailsWithNonExistingDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            string dependencyGroupID = "NOT A REAL DEPENDENCY GROUP";
            bool result = false;
            // Act
            result = _dependencyGroupManager.RemoveUserClaim(userID, dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for RemoveUserClaim failure due to Null Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for remove user claim assignment is invalid")]
        public void RemoveUserClaimFailsWithNullDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            bool result = false;
            // Act
            result = _dependencyGroupManager.RemoveUserClaim(userID, null);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for RemoveUserClaim failure due to Empty Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for remove user claim assignment is invalid")]
        public void RemoveUserClaimFailsWithEmptyDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            string dependencyGroupID = "";
            bool result = false;
            // Act
            result = _dependencyGroupManager.RemoveUserClaim(userID, dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for RemoveUserClaim failure due to Too Long Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for remove user claim assignment is invalid")]
        public void RemoveUserClaimFailsWithTooLongDependencyGroupID()
        {
            // Arrange
            string userID = "1";
            string dependencyGroupID = "dddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";
            bool result = false;
            // Act
            result = _dependencyGroupManager.RemoveUserClaim(userID, dependencyGroupID);
            // Assert
            // Not needed
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for checking if the deactivateDependencyGroup procedure succeeds with valid input
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        [TestMethod]
        public void DeactivateDependencyGroupSucceeds()
        {
            // Arrange
            string dependencyGroupID = "Homeless";
            bool expected = true;
            bool actual = false;
            // Act
            actual = _dependencyGroupManager.DeactivateDependencyGroup(dependencyGroupID);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for DeactivateDependencyGroup failure due to Nonexisting Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "Dependency Group Deactivation unsuccessful")]
        public void DeactivateDependencyGroupFailsWithNonExistingDependencyGroupID()
        {
            // Arrange
            string dependencyGroupID = "NOT A DEPENDENCY GROUP";
            bool result = false;
            // Act
            result = _dependencyGroupManager.DeactivateDependencyGroup(dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for DeactivateDependencyGroup failure due to Null Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for deactivate dependency group is invalid")]
        public void DeactivateDependencyGroupFailsWithNullDependencyGroupID()
        {
            // Arrange
            bool result = false;
            // Act
            result = _dependencyGroupManager.DeactivateDependencyGroup(null);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for DeactivateDependencyGroup failure due to Empty Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for deactivate dependency group is invalid")]
        public void DeactivateDependencyGroupFailsWithEmptyDependencyGroupID()
        {
            // Arrange
            string dependencyGroupID = "";
            bool result = false;
            // Act
            result = _dependencyGroupManager.DeactivateDependencyGroup(dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for DeactivateDependencyGroup failure due to Too Long Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for deactivate dependency group is invalid")]
        public void DeactivateDependencyGroupFailsWithTooLongDependencyGroupID()
        {
            // Arrange
            string dependencyGroupID = "dddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";
            bool result = false;
            // Act
            result = _dependencyGroupManager.DeactivateDependencyGroup(dependencyGroupID);
            // Assert
            // Not needed
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for checking if the reactivateDependencyGroup procedure succeeds with valid input
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        [TestMethod]
        public void ReactivateDependencyGroupSucceeds()
        {
            // Arrange
            string dependencyGroupID = "Immigrant";
            bool expected = true;
            bool actual = false;
            // Act
            actual = _dependencyGroupManager.ReactivateDependencyGroup(dependencyGroupID);
            // Assert
            Assert.AreEqual(expected, actual);
        }


        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for reactivateDependencyGroup failure due to Nonexisting Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "Dependency Group Reactivation Unsuccessful")]
        public void ReactivateDependencyGroupFailsWithNonexistingDependencyGroupID()
        {
            // Arrange
            string dependencyGroupID = "NOT A REAL DEPENDECY GROUP";
            bool result = false;
            // Act
            result = _dependencyGroupManager.ReactivateDependencyGroup(dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for reactivateDependencyGroup failure due to Null Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for dependency group reactivation is invalid")]
        public void ReactivateDependencyGroupFailsWithNullDependencyGroupID()
        {
            // Arrange
            bool result = false;
            // Act
            result = _dependencyGroupManager.ReactivateDependencyGroup(null);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for reactivateDependencyGroup failure due to Empty Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for dependency group reactivation is invalid")]
        public void ReactivateDependencyGroupFailsWithEmptyDependencyGroupID()
        {
            // Arrange
            string dependencyGroupID = "";
            bool result = false;
            // Act
            result = _dependencyGroupManager.ReactivateDependencyGroup(dependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for reactivateDependencyGroup failure due to Too Long Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for dependency group reactivation is invalid")]
        public void ReactivateDependencyGroupFailsWithTooLongDependencyGroupID()
        {
            // Arrange
            string dependencyGroupID = "ddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";
            bool result = false;
            // Act
            result = _dependencyGroupManager.ReactivateDependencyGroup(dependencyGroupID);
            // Assert
            // Not needed
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for checking if the getAllUserClaims procedure succeeds with valid input
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetAllUserClaimsSucceeds()
        {
            // Arrange
            List<UserClaim> usersClaims = null;
            // Act
            usersClaims = _dependencyGroupManager.GetAllUserClaims();
            // Assert
            Assert.IsFalse(!usersClaims.Any());
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for checking if the getSingleUserClaims procedure succeeds with valid input
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetSingleUserClaimsSucceeds()
        {
            // Arrange
            List<UserClaim> userClaims = new List<UserClaim>();
            string userID = "1";
            // Act
            userClaims = _dependencyGroupManager.GetSingleUserClaims(userID);
            // Assert
            Assert.IsFalse(!userClaims.Any());
        }


        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for getSingleUserClaims failure due to Nonexisting User ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "GetSingleUserClaims procedure failed")]
        public void GetSingleUserClaimsFailsWithNonexistingUserID()
        {
            // Arrange
            List<UserClaim> userClaims = new List<UserClaim>();
            string userID = "NOT A USER ID";
            // Act
            userClaims = _dependencyGroupManager.GetSingleUserClaims(userID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for getSingleUserClaims failure due to Null User ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for get single user claims is invalid")]
        public void GetSingleUserClaimsFailsWithNullUserID()
        {
            // Arrange
            List<UserClaim> userClaims = new List<UserClaim>();
            // Act
            userClaims = _dependencyGroupManager.GetSingleUserClaims(null);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for getSingleUserClaims failure due to Empty User ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for get single user claims is invalid")]
        public void GetSingleUserClaimsFailsWithEmptyUserID()
        {
            // Arrange
            List<UserClaim> userClaims = new List<UserClaim>();
            string userID = "";
            // Act
            userClaims = _dependencyGroupManager.GetSingleUserClaims(userID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for getSingleUserClaims failure due to Too Long User ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for get single user claims is invalid")]
        public void GetSingleUserClaimsFailsWithTooLongUserID()
        {
            // Arrange
            List<UserClaim> userClaims = new List<UserClaim>();
            string userID = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
            // Act
            userClaims = _dependencyGroupManager.GetSingleUserClaims(userID);
            // Assert
            // Not needed
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for checking if the getDependencyGroupDetails procedure succeeds with valid input
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetDependencyGroupDetailsSucceeds()
        {
            // Arrange
            DependencyGroup dependencyGroup = null;
            string DependencyGroupID = "Veteran";
            // Act
            dependencyGroup = _dependencyGroupManager.GetDependencyGroupDetails(DependencyGroupID);
            // Assert
            Assert.AreEqual(dependencyGroup.DependencyGroupID, "Veteran");
            Assert.AreEqual(dependencyGroup.DependencyDescription, "Veteran dependency group");
            Assert.AreEqual(dependencyGroup.Active, true);
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for getDependencyGroupDetails failure due to Nonexisting Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "GetDependencyGroupDetails procedure failed")]
        public void GetDependencyGroupDetailsFailsWithNonexistingDependencyGroupID()
        {
            // Arrange
            DependencyGroup dependencyGroup = null;
            string DependencyGroupID = "NOT A REAL DEPENDENCY GROUP";
            // Act
            dependencyGroup = _dependencyGroupManager.GetDependencyGroupDetails(DependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for getDependencyGroupDetails failure due to Null Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for get dependency group details is invalid")]
        public void GetDependencyGroupDetailsFailsWithNullDependencyGroupID()
        {
            // Arrange
            DependencyGroup dependencyGroup = null;
            // Act
            dependencyGroup = _dependencyGroupManager.GetDependencyGroupDetails(null);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for getDependencyGroupDetails failure due to Empty Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for get dependency group details is invalid")]
        public void GetDependencyGroupDetailsFailsWithEmptyDependencyGroupID()
        {
            // Arrange
            DependencyGroup dependencyGroup = null;
            string DependencyGroupID = "";
            // Act
            dependencyGroup = _dependencyGroupManager.GetDependencyGroupDetails(DependencyGroupID);
            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for getDependencyGroupDetails failure due to Too Long Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for get dependency group details is invalid")]
        public void GetDependencyGroupDetailsFailsWithTooLongDependencyGroupID()
        {
            // Arrange
            DependencyGroup dependencyGroup = null;
            string DependencyGroupID = "dddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";
            // Act
            dependencyGroup = _dependencyGroupManager.GetDependencyGroupDetails(DependencyGroupID);
            // Assert
            // Not needed
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for checking if the getAllDependencyGroups procedure succeeds with valid input
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetAllDependencyGroupsSucceeds()
        {
            // Arrange
            List<DependencyGroup> dependencyGroups = null;
            // Act
            dependencyGroups = _dependencyGroupManager.GetAllDependencyGroups();
            // Assert
            Assert.IsFalse(!dependencyGroups.Any());
            Assert.AreEqual(7, dependencyGroups.Count());
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for checking if the getUsersByDependencyGroup procedure succeeds with valid input
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetUsersByDependencyGroupSucceeds()
        {
            // Arrange
            List<User> users = null;
            string dependencyGroupID = "Veteran";
            // Act
            users = _dependencyGroupManager.GetUsersByDependencyGroup(dependencyGroupID);
            // Assert
            Assert.IsFalse(!users.Any());
            Assert.AreEqual(2, users.Count());
        }


        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for getUsersByDependencyGroup failure due to Nonexisting Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "GetUsersByDependencyGroup procedure failed")]
        public void GetUsersByDependencyGroupFailsWithNonexistingDependencyGroupID()
        {
            // Arrange
            List<User> users = null;
            string dependencyGroupID = "NOT A REAL DEPENDENCY GROUP";
            // Act
            users = _dependencyGroupManager.GetUsersByDependencyGroup(dependencyGroupID);
            // Assert
            // Not needed
        }

        // <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for getUsersByDependencyGroup failure due to Null Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for dependency group reactivation is invalid")]
        public void GetUsersByDependencyGroupFailsWithNullDependencyGroupID()
        {
            // Arrange
            List<User> users = null;
            // Act
            users = _dependencyGroupManager.GetUsersByDependencyGroup(null);
            // Assert
            // Not needed
        }

        // <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for getUsersByDependencyGroup failure due to Empty Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for dependency group reactivation is invalid")]
        public void GetUsersByDependencyGroupFailsWithEmptyDependencyGroupID()
        {
            // Arrange
            List<User> users = null;
            string dependencyGroupID = "";
            // Act
            users = _dependencyGroupManager.GetUsersByDependencyGroup(dependencyGroupID);
            // Assert
            // Not needed
        }

        // <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for getUsersByDependencyGroup failure due to Too Long Dependency Group ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Dependency Group ID for dependency group reactivation is invalid")]
        public void GetUsersByDependencyGroupFailsWithTooLongDependencyGroupID()
        {
            // Arrange
            List<User> users = null;
            string dependencyGroupID = "dddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";
            // Act
            users = _dependencyGroupManager.GetUsersByDependencyGroup(dependencyGroupID);
            // Assert
            // Not needed
        }
    }
}

