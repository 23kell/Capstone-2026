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
    [TestClass]
    public sealed class RoleManagerTests
    {
        private RoleManager _roleManager = null;

        [TestInitialize]
        public void TestSetup()
        {
            _roleManager = new RoleManager(new RoleAccessorFakes());
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for checking add user assignment succeeds
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        public void AddUserAssignmentRoleSucceeds()
        {
            // Arrange
            var expected = true;
            var actual = false;
            var roleID = "Manager";
            var userID = "1";

            // Act
            actual = _roleManager.AddUserRoleAssignment(userID, roleID);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to duplicate record existing
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "Role addition unsuccessful")]
        public void AddUserAssignmentRoleFailsWithDuplicateRecordExisting()
        {
            // Arrange
            var actual = false;
            var roleID = "Admin";
            var userID = "1";

            // Act
            actual = _roleManager.AddUserRoleAssignment(userID, roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to nonexisting user ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "Role addition unsuccessful")]
        public void AddUserAssignmentRoleFailsWithNonexistingUserID()
        {
            // Arrange
            var actual = false;
            var roleID = "Manager";
            var userID = "NOT A USER ID";

            // Act
            actual = _roleManager.AddUserRoleAssignment(userID, roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to Null user ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for add user role assignment is invalid")]
        public void AddUserAssignmentRoleFailsWithNullUserID()
        {
            // Arrange
            var actual = false;
            var roleID = "Manager";

            // Act
            actual = _roleManager.AddUserRoleAssignment(null, roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail of empty user ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for add user role assignment is invalid")]
        public void AddUserAssignmentRoleFailsWithEmptyUserID()
        {
            // Arrange
            var actual = false;
            var roleID = "Manager";
            var userID = "";

            // Act
            actual = _roleManager.AddUserRoleAssignment(userID, roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail of Too long user ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for add user role assignment is invalid")]
        public void AddUserAssignmentRoleFailsWithTooLongUserID()
        {
            // Arrange
            var actual = false;
            var roleID = "Manager";
            var userID = "ddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";

            // Act
            actual = _roleManager.AddUserRoleAssignment(userID, roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail of nonexisting role ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "Role addition unsuccessful")]
        public void AddUserAssignmentRoleFailsWithNonexistingRoleID()
        {
            // Arrange
            var actual = false;
            var roleID = "NOT A ROLE ID";
            var userID = "1";

            // Act
            actual = _roleManager.AddUserRoleAssignment(userID, roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail of null role ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Role ID argument for add user role assignment is invalid")]
        public void AddUserAssignmentRoleFailsWithNullRoleID()
        {
            // Arrange
            var actual = false;
            var userID = "1";

            // Act
            actual = _roleManager.AddUserRoleAssignment(userID, null);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail of empty role ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Role ID argument for add user role assignment is invalid")]
        public void AddUserAssignmentRoleFailsWithEmptyRoleID()
        {
            // Arrange
            var actual = false;
            var roleID = "";
            var userID = "1";

            // Act
            actual = _roleManager.AddUserRoleAssignment(userID, roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method of method fail for too long role ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Role ID argument for add user role assignment is invalid")]
        public void AddUserAssignmentRoleFailsWithTooLongRoleID()
        {
            // Arrange
            var actual = false;
            var roleID = "dddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";
            var userID = "1";

            // Act
            actual = _roleManager.AddUserRoleAssignment(userID, roleID);

            // Assert
            // Not needed
        }



        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/12/2026
        /// Summary:			Test method to check for getting correct procedure result
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/12/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        public void UpdateUserRoleSucceeds()
        {
            // arrange
            var userID = "4";
            var oldRoleID = "Donator";
            var newRoleID = "Admin";
            bool result = false;

            // act
            result = _roleManager.UpdateUserRole(userID, oldRoleID, newRoleID);

            // assert
            Assert.IsTrue(result);
        }


        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/12/2026
        /// Summary:			Test method to check for ge
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/12/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "An argument in UpdateUserRole cannot be null")]
        public void UpdateUserRoleFailsWithEmptyRoleID()
        {
            // arrange
            var userID = "11111111-1111-1111-1111-111111111111";
            var newRoleID = "Staff";
            bool result = false;

            // act
            result = _roleManager.UpdateUserRole(userID, "", newRoleID);

            // assert
            // Nothing needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/12/2026
        /// Summary:			Test method to check for ge
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/12/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "An argument in UpdateUserRole cannot be null")]
        public void UpdateUserRoleFailsWithNullRoleID()
        {
            // arrange
            var userID = "11111111-1111-1111-1111-111111111111";
            var newRoleID = "Staff";
            bool result = false;

            // act
            result = _roleManager.UpdateUserRole(userID, null, newRoleID);

            // assert
            // Nothing needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/12/2026
        /// Summary:			Test method to check for ge
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/12/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "An argument in UpdateUserRole cannot be null")]
        public void UpdateUserRoleFailsWithNullUserID()
        {
            // arrange
            var roleID = "User";
            var newRoleID = "Staff";
            bool result = false;

            // act
            result = _roleManager.UpdateUserRole(null, roleID, newRoleID);

            // assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/12/2026
        /// Summary:			Test method to check for invalid userID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/12/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "An argument in UpdateUserRole cannot be null")]
        public void UpdateUserRoleFailsWithEmptyUserID()
        {
            // arrange
            var roleID = "User";
            var newRoleID = "Staff";
            bool result = false;

            // act
            result = _roleManager.UpdateUserRole("", roleID, newRoleID);

            // assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/12/2026
        /// Summary:			Test method to check for invalid new Role ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/12/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "An argument in UpdateUserRole cannot be null")]
        public void UpdateUserRoleFailsWithEmptyNewRoleID()
        {
            // arrange
            var userID = "11111111-1111-1111-1111-111111111111";
            var roleID = "User";
            bool result = false;

            // act
            result = _roleManager.UpdateUserRole(userID, roleID, "");

            // assert
            // Not needed
        }


        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/12/2026
        /// Summary:			Test method to check for null new user ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/12/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "An argument in UpdateUserRole cannot be null")]
        public void UpdateUserRoleFailsWithNullNewRollID()
        {
            // arrange
            var userID = "11111111-1111-1111-1111-111111111111";
            var roleID = "User";
            bool result = false;

            // act
            result = _roleManager.UpdateUserRole(userID, roleID, null);

            // assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/12/2026
        /// Summary:			Test method to check for invalid role name for role ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/12/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "Role change unsuccessful")]
        public void UpdateUserRoleFailsWithNonexistingRoleIDValue()
        {
            // arrange
            var userID = "11111111-1111-1111-1111-111111111111";
            var newRoleID = "Staff";
            bool result = false;

            // act
            result = _roleManager.UpdateUserRole(userID, "Not a role", newRoleID);

            // assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/12/2026
        /// Summary:			Test method to check for invalid role name for newRoleID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/12/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "Role change unsuccessful")]
        public void UpdateUserRoleFailsWithNonexistingNewRoleIDValue()
        {
            // arrange
            var userID = "11111111-1111-1111-1111-111111111111";
            var roleID = "User";
            bool result = false;

            // act
            result = _roleManager.UpdateUserRole(userID, roleID, "Not a Role");

            // assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/12/2026
        /// Summary:			Test method to check for invalid role name for newRoleID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/12/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "Role change unsuccessful")]
        public void UpdateUserRoleFailsWithNonexistingUserIDValue()
        {
            // arrange
            var newRoleID = "Admin";
            var roleID = "User";
            bool result = false;

            // act
            result = _roleManager.UpdateUserRole("Not a userID", roleID, newRoleID);

            // assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/12/2026
        /// Summary:			Test method to check for invalid role name for newRoleID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/12/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "An argument in UpdateUserRole is too large")]
        public void UpdateUserRoleFailsWithTooLongUserID()
        {
            // arrange
            var newRoleID = "Admin";
            var roleID = "User";
            var userID = "ddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";
            bool result = false;

            // act
            result = _roleManager.UpdateUserRole(userID, roleID, newRoleID);

            // assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/12/2026
        /// Summary:			Test method to check for invalid role name for newRoleID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/12/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "An argument in UpdateUserRole is too large")]
        public void UpdateUserRoleFailsWithTooLongRoleID()
        {
            // arrange
            var newRoleID = "Admin";
            var userID = "1";
            var roleID = "ddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";
            bool result = false;

            // act
            result = _roleManager.UpdateUserRole(userID, roleID, newRoleID);

            // assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/12/2026
        /// Summary:			Test method to check for invalid role name for newRoleID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/12/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "An argument in UpdateUserRole is too large")]
        public void UpdateUserRoleFailsWithTooLongNewRoleID()
        {
            // arrange
            var userID = "1";
            var roleID = "User";
            var newRoleID = "ddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";
            bool result = false;

            // act
            result = _roleManager.UpdateUserRole(userID, roleID, newRoleID);

            // assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for Deleting User Role Assignment succeeding
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        public void DeleteUserAssignmentRoleSucceeds()
        {
            // Arrange
            var expected = true;
            var actual = false;
            var userID = "1";
            var roleID = "Admin";

            // Act
            actual = _roleManager.RemoveUserRoleAssignment(userID, roleID);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to nonexisting record to delete
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "Role removal unsuccessful")]
        public void DeleteUserAssignmentRoleFailsWithNoExistingRecord()
        {
            // Arrange
            var actual = false;
            var roleID = "NOT A RECORD";
            var userID = "NOT A RECORD";

            // Act
            actual = _roleManager.RemoveUserRoleAssignment(userID, roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to nonexisting user ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "Role removal unsuccessful")]
        public void DeleteUserAssignmentRoleFailsWithNonexistingUserID()
        {
            // Arrange
            var actual = false;
            var roleID = "Manager";
            var userID = "NOT A USER ID";

            // Act
            actual = _roleManager.RemoveUserRoleAssignment(userID, roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to null user ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for remove user role assignment is invalid")]
        public void DeleteUserAssignmentRoleFailsWithNullUserID()
        {
            // Arrange
            var actual = false;
            var roleID = "Manager";

            // Act
            actual = _roleManager.RemoveUserRoleAssignment(null, roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to empty user ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for remove user role assignment is invalid")]
        public void DeleteUserAssignmentRoleFailsWithEmptyUserID()
        {
            // Arrange
            var actual = false;
            var roleID = "Manager";
            var userID = "";

            // Act
            actual = _roleManager.RemoveUserRoleAssignment(userID, roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to too long user ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for remove user role assignment is invalid")]
        public void DeleteUserAssignmentRoleFailsWithTooLongUserID()
        {
            // Arrange
            var actual = false;
            var roleID = "Manager";
            var userID = "ssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssss";

            // Act
            actual = _roleManager.RemoveUserRoleAssignment(userID, roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to nonexisting role ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "Role removal unsuccessful")]
        public void DeleteUserAssignmentRoleFailsWithNonexistingRoleID()
        {
            // Arrange
            var actual = false;
            var roleID = "NOT A REAL ROLE";
            var userID = "1";

            // Act
            actual = _roleManager.RemoveUserRoleAssignment(userID, roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to null role ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Role ID argument for remove user role assignment is invalid")]
        public void DeleteUserAssignmentRoleFailsWithNullRoleID()
        {
            // Arrange
            var actual = false;
            var userID = "1";

            // Act
            actual = _roleManager.RemoveUserRoleAssignment(userID, null);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to empty role ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Role ID argument for remove user role assignment is invalid")]
        public void DeleteUserAssignmentRoleFailsWithEmptyRoleID()
        {
            // Arrange
            var actual = false;
            var roleID = "";
            var userID = "1";

            // Act
            actual = _roleManager.RemoveUserRoleAssignment(userID, roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to too long role ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Role ID argument for remove user role assignment is invalid")]
        public void DeleteUserAssignmentRoleFailsWithTooLongRoleID()
        {
            // Arrange
            var actual = false;
            var roleID = "Manager";
            var userID = "sssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssss";

            // Act
            actual = _roleManager.RemoveUserRoleAssignment(userID, roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for adding new system role method succeeding
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        public void AddNewSystemRoleSucceeds()
        {
            // Arrange
            var expected = true;
            var actual = false;
            var roleID = "GenericUser";
            var roleDescription = "Description";
            var IsAdmin = false;

            // Act
            actual = _roleManager.AddNewSystemRole(roleID, roleDescription, IsAdmin);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to roleID record name already existing
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "System Role addition unsuccessful")]
        public void AddNewSystemRoleFailsWithRoleNameAlreadyExistingRecord()
        {
            // Arrange
            var actual = false;
            var roleID = "Admin";
            var roleDescription = "Description";
            var IsAdmin = false;

            // Act
            actual = _roleManager.AddNewSystemRole(roleID, roleDescription, IsAdmin);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to null role ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Argument in AddNewSystemRole cannot be null or empty")]
        public void AddNewSystemRoleFailsWithNullRoleID()
        {
            // Arrange
            var actual = false;
            var roleDescription = "Description";
            var IsAdmin = false;

            // Act
            actual = _roleManager.AddNewSystemRole(null, roleDescription, IsAdmin);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to empty role ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Argument in AddNewSystemRole cannot be null or empty")]
        public void AddNewSystemRoleFailsWithEmptyRoleID()
        {
            // Arrange
            var actual = false;
            var roleID = "";
            var roleDescription = "Description";
            var IsAdmin = false;

            // Act
            actual = _roleManager.AddNewSystemRole(roleID, roleDescription, IsAdmin);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to too long role ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "roleID in AddNewSystemRole is too large")]
        public void AddNewSystemRoleFailsWithTooLongRoleID()
        {
            // Arrange
            var actual = false;
            var roleID = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
            var roleDescription = "Description";
            var IsAdmin = false;

            // Act
            actual = _roleManager.AddNewSystemRole(roleID, roleDescription, IsAdmin);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to null role description
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Argument in AddNewSystemRole cannot be null or empty")]
        public void AddNewSystemRoleFailsWithNullRoleDescription()
        {
            // Arrange
            var actual = false;
            var roleID = "Donator";
            var IsAdmin = false;

            // Act
            actual = _roleManager.AddNewSystemRole(roleID, null, IsAdmin);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to empty role description
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Argument in AddNewSystemRole cannot be null or empty")]
        public void AddNewSystemRoleFailsWithEmptyRoleDescription()
        {
            // Arrange
            var actual = false;
            var roleID = "Donator";
            var roleDescription = "";
            var IsAdmin = false;

            // Act
            actual = _roleManager.AddNewSystemRole(roleID, roleDescription, IsAdmin);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to too long description
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "roleDescription in AddNewSystemRole is too large")]
        public void AddNewSystemRoleFailsWithTooLongRoleDescription()
        {
            // Arrange
            var actual = false;
            var roleID = "Donator";
            var roleDescription = "dddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";
            var IsAdmin = false;

            // Act
            actual = _roleManager.AddNewSystemRole(roleID, roleDescription, IsAdmin);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for deactivating system role succeeds
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        public void DeactivateSystemRoleSucceeds()
        {
            // Arrange
            var expected = true;
            var actual = false;
            var roleID = "Manager";

            // Act
            actual = _roleManager.DeactivateSystemRole(roleID);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to no record with role ID existing
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "System Role deactivation unsuccessful")]
        public void DeactivateSystemRoleFailsWithNoRoleIdRecordExisting()
        {
            // Arrange
            var actual = false;
            var roleID = "NOT A REAL ROLE";

            // Act
            actual = _roleManager.DeactivateSystemRole(roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to empty role id
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Role ID argument for deactivate is invalid")]
        public void DeactivateSystemRoleFailsWithEmptyRoleIdParameter()
        {
            // Arrange
            var actual = false;
            var roleID = "";

            // Act
            actual = _roleManager.DeactivateSystemRole(roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to null role id
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Role ID argument for deactivate is invalid")]
        public void DeactivateSystemRoleFailsWithNullRoleIdParameter()
        {
            // Arrange
            var actual = false;

            // Act
            actual = _roleManager.DeactivateSystemRole(null);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Test method for method fail due to too long role ID
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Role ID argument for deactivate is invalid")]
        public void DeactivateSystemRoleFailsWithTooLongRoleIdParameter()
        {
            // Arrange
            var actual = false;
            string roleID = "ddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";

            // Act
            actual = _roleManager.DeactivateSystemRole(roleID);

            // Assert
            // Not needed
        }


        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/20/2026
        /// Summary:			
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/20/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        public void GetRoleDetailsSucceeds()
        {

            // Arrange
            var roleID = "Admin";

            Role gottenRole = null;

            // Act
            gottenRole = _roleManager.GetRoleDetails(roleID);

            // Assert
            Assert.AreEqual(gottenRole.RoleID, "Admin");
            Assert.AreEqual(gottenRole.RoleDescription, "Admin role with all permissions");
            Assert.AreEqual(gottenRole.IsAdmin, true);
            Assert.AreEqual(gottenRole.Active, true);
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/20/2026
        /// Summary:			
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/20/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Role ID argument for GetRoleDetails is invalid")]
        public void GetRoleDetailsFaillsWithEmptyParameterString()
        {
            // Arrange
            var roleID = "";
            Role gottenRole = null;

            // Act
            gottenRole = _roleManager.GetRoleDetails(roleID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/20/2026
        /// Summary:			
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/20/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Role ID argument for GetRoleDetails is invalid")]
        public void GetRoleDetailsFailsWithNullparameterString()
        {
            // Arrange
            Role gottenRole = null;

            // Act
            gottenRole = _roleManager.GetRoleDetails(null);

            // Assert
            // Not Needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/20/2026
        /// Summary:			
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/20/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Role ID argument for GetRoleDetails is invalid")]
        public void GetRoleDetailsFailsWithTooLongRoleIDParameter()
        {
            // Arrange
            var roleID = "ssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssssss";
            Role gottenRole = null;

            // Act
            gottenRole = _roleManager.GetRoleDetails(roleID);

            // Assert
            // Not Needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/20/2026
        /// Summary:			
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/20/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "GetRoleDetails procedure failed")]
        public void GetRoleDetailsFailsWithNotAValidRoleID()
        {
            // Arrange
            var roleID = "NOT A REAL ROLE";
            Role gottenRole = null;

            // Act
            gottenRole = _roleManager.GetRoleDetails(roleID);

            // Assert
            // Not Needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/20/2026
        /// Summary:			
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/20/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        public void GetUsersByRoleSucceeds()
        {

            // Arrange
            var roleID = "Admin";
            List<User> users = new List<User>();

            // Act
            users = _roleManager.GetUsersByRole(roleID);

            // Assert
            Assert.AreEqual(users.Count, 1);
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/20/2026
        /// Summary:			
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/20/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        public void GetUsersByRoleSucceedsWithEmptyList()
        {

            // Arrange
            var roleID = "Unassigned";
            List<User> users = new List<User>();

            // Act
            users = _roleManager.GetUsersByRole(roleID);

            // Assert
            Assert.AreEqual(users.Count, 0);
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/20/2026
        /// Summary:			
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/20/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Role ID argument for GetUsersByRole is invalid")]
        public void GetUsersByRoleFailsWithNullRoleIDParameter()
        {

            // Arrange
            List<User> users = new List<User>();

            // Act
            users = _roleManager.GetUsersByRole(null);

            // Assert
            // NOT NEEDED
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/20/2026
        /// Summary:			
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/20/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Role ID argument for GetUsersByRole is invalid")]
        public void GetUsersByRoleFailsWithEmptyRoleIDParameter()
        {

            // Arrange
            var roleID = "";
            List<User> users = new List<User>();

            // Act
            users = _roleManager.GetUsersByRole(roleID);

            // Assert
            // NOT NEEDED
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/20/2026
        /// Summary:			
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/20/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "Role ID argument for GetUsersByRole is invalid")]
        public void GetUsersByRoleFailsWithTooLongRoleIDParameter()
        {

            // Arrange
            var roleID = "admiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiin";
            List<User> users = new List<User>();

            // Act
            users = _roleManager.GetUsersByRole(roleID);

            // Assert
            // NOT NEEDED
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/20/2026
        /// Summary:			
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/20/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "GetUsersWithRole procedure failed")]
        public void GetUsersByRoleFailsWithANotValidRoleID()
        {

            // Arrange
            var roleID = "NOT A REAL ROLE";
            List<User> users = new List<User>();

            // Act
            users = _roleManager.GetUsersByRole(roleID);

            // Assert
            // NOT NEEDED
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for checking insert default user assignment succeeds
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        public void InsertDefaultUserRoleSucceeds()
        {
            // Arrange
            var expected = true;
            var actual = false;
            var userID = "5";

            // Act
            actual = _roleManager.InsertDefaultUserRole(userID);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for checking failure for Duplicate Record for insert default user id
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "InsertDefaultUserRole procedure failed")]
        public void InsertDefaultUserRoleFailsWithDuplicateRecord()
        {
            // Arrange
            var actual = false;
            var userID = "1";

            // Act
            actual = _roleManager.InsertDefaultUserRole(userID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for checking failure for nonexisting user id for insert default user id
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException), "InsertDefaultUserRole procedure failed")]
        public void InsertDefaultUserRoleFailsWithNonexistingUserID()
        {
            // Arrange
            var actual = false;
            var userID = "NOT A USER ID";

            // Act
            actual = _roleManager.InsertDefaultUserRole(userID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for checking insert default user assignment null user id
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for insert default user role is invalid")]
        public void InsertDefaultUserRoleFailsWithNullUserID()
        {
            // Arrange
            var actual = false;

            // Act
            actual = _roleManager.InsertDefaultUserRole(null);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for checking insert default user assignment fails for empty user id
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for insert default user role is invalid")]
        public void InsertDefaultUserRoleFailsWithEmptyUserID()
        {
            // Arrange
            var actual = false;
            var userID = "";

            // Act
            actual = _roleManager.InsertDefaultUserRole(userID);

            // Assert
            // Not needed
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Test method for checking insert default user assignment fails with too long user id
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		03/07/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException), "User ID argument for insert default user role is invalid")]
        public void InsertDefaultUserRoleFailsWithTooLongUserID()
        {
            // Arrange
            var actual = false;
            var userID = "ddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd";

            // Act
            actual = _roleManager.InsertDefaultUserRole(userID);

            // Assert
            // Not needed
        }
    }
}
