using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using DataAccessFakes;
using DataAccessInterfaces;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/09/2026
    /// Summary: This class contains the unit tests for the RequestSignUpManager.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository.
    /// </summary>
    [TestClass]
    public sealed class RequestSignUpManagerTests
    {
        private IRequestSignUpManager _manager;
        private RequestSignUpAccessorFake _requestSignUpAccessorFake;
        private TaskAccessorFake _taskAccessorFake;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Initializes fake dependencies for each unit test.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _requestSignUpAccessorFake = new RequestSignUpAccessorFake();
            _taskAccessorFake = new TaskAccessorFake();
            _manager = new RequestSignUpManager(_requestSignUpAccessorFake, _taskAccessorFake);
        }

        // ========================================
        // SIGN UP TESTS
        // ========================================

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: SignUpVolunteer returns true for valid volunteer and valid active task.
        /// </summary>
        [TestMethod]
        public void TestSignUpVolunteer_ReturnsTrueForValidInputs()
        {
            // Arrange
            int volunteerID = 1000002;
            int taskID = 100000;

            // Act
            bool result = _manager.SignUpVolunteer(volunteerID, taskID);

            // Assert
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: SignUpVolunteer throws ValidationException for invalid volunteer ID.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestSignUpVolunteer_ThrowsOnInvalidVolunteerID()
        {
            // Act
            _manager.SignUpVolunteer(0, 100000);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: SignUpVolunteer throws ValidationException for invalid task ID.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestSignUpVolunteer_ThrowsOnInvalidTaskID()
        {
            // Act
            _manager.SignUpVolunteer(1000002, 0);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: SignUpVolunteer throws InvalidOperationException if task does not exist.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestSignUpVolunteer_ThrowsWhenTaskNotFound()
        {
            // Act
            _manager.SignUpVolunteer(1000002, 999999);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: SignUpVolunteer throws InvalidOperationException if task is not active.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestSignUpVolunteer_ThrowsWhenTaskIsClosed()
        {
            // Act
            _manager.SignUpVolunteer(1000002, 100002);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: SignUpVolunteer throws InvalidOperationException for duplicate active signup.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestSignUpVolunteer_ThrowsForDuplicateSignUp()
        {
            // Arrange - this combination already exists in RequestSignUpAccessorFake
            int volunteerID = 1000000;
            int taskID = 100000;

            // Act
            _manager.SignUpVolunteer(volunteerID, taskID);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: SignUpVolunteer throws InvalidOperationException for schedule conflict.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestSignUpVolunteer_ThrowsForScheduleConflict()
        {
            // Arrange
            int volunteerID = 999999;
            int taskID = 100001;

            // Act
            _manager.SignUpVolunteer(volunteerID, taskID);
        }

        // ========================================
        // UPDATE STATUS TESTS
        // ========================================

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: UpdateSignUpStatus returns true for valid approved update.
        /// </summary>
        [TestMethod]
        public void TestUpdateSignUpStatus_ReturnsTrueForValidApprovedUpdate()
        {
            // Arrange
            int volunteerID = 1000000;
            int taskID = 100000;
            string status = "Approved";
            string approvedBy = "manager@test.com";

            // Act
            bool result = _manager.UpdateSignUpStatus(volunteerID, taskID, status, approvedBy);

            // Assert
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: UpdateSignUpStatus throws ValidationException for invalid status.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestUpdateSignUpStatus_ThrowsOnInvalidStatus()
        {
            // Act
            _manager.UpdateSignUpStatus(1000000, 100000, "WrongStatus", "manager@test.com");
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: UpdateSignUpStatus throws ValidationException when ApprovedBy is missing for Approved status.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestUpdateSignUpStatus_ThrowsWhenApprovedByMissing()
        {
            // Act
            _manager.UpdateSignUpStatus(1000000, 100000, "Approved", "");
        }

        // ========================================
        // CANCEL TESTS
        // ========================================

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: CancelSignUp returns true for valid existing active signup.
        /// </summary>
        [TestMethod]
        public void TestCancelSignUp_ReturnsTrueForExistingSignUp()
        {
            // Arrange
            int volunteerID = 1000000;
            int taskID = 100000;

            // Act
            bool result = _manager.CancelSignUp(volunteerID, taskID);

            // Assert
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: CancelSignUp throws InvalidOperationException when no active signup exists.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestCancelSignUp_ThrowsWhenSignUpNotFound()
        {
            // Act
            _manager.CancelSignUp(555555, 999999);
        }

        // ========================================
        // RETRIEVAL TESTS
        // ========================================

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: GetVolunteerSignUpsByTask returns signups for valid task.
        /// </summary>
        [TestMethod]
        public void TestGetVolunteerSignUpsByTask_ReturnsResults()
        {
            // Arrange
            int taskID = 100000;

            // Act
            List<RequestSignUp> result = _manager.GetVolunteerSignUpsByTask(taskID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: GetRequestSignUpsByVolunteer returns signups for valid volunteer.
        /// </summary>
        [TestMethod]
        public void TestGetRequestSignUpsByVolunteer_ReturnsResults()
        {
            // Arrange
            int volunteerID = 1000000;

            // Act
            List<RequestSignUp> result = _manager.GetRequestSignUpsByVolunteer(volunteerID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: GetRequestSignUpByVolunteerAndTask returns matching signup.
        /// </summary>
        [TestMethod]
        public void TestGetRequestSignUpByVolunteerAndTask_ReturnsMatchingRecord()
        {
            // Arrange
            int volunteerID = 1000000;
            int taskID = 100000;

            // Act
            RequestSignUp? result = _manager.GetRequestSignUpByVolunteerAndTask(volunteerID, taskID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(volunteerID, result.VolunteerID);
            Assert.AreEqual(taskID, result.TaskID);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: GetRequestSignUpByVolunteerAndTask returns null when no signup exists.
        /// </summary>
        [TestMethod]
        public void TestGetRequestSignUpByVolunteerAndTask_ReturnsNullWhenNotFound()
        {
            // Arrange
            int volunteerID = 777777;
            int taskID = 888888;

            // Act
            RequestSignUp? result = _manager.GetRequestSignUpByVolunteerAndTask(volunteerID, taskID);

            // Assert
            Assert.IsNull(result);
        }
    }
}
