using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/10/2026
    /// Summary: This class contains the unit tests for the appointment scheduling system.
    /// Last updated by: Mouftaou Orou Dramani
    /// Last updated: 04/10/2026
    /// Changes:
    ///     Cleaned and aligned tests with the current AppointmentManager behavior.
    /// </summary>
    [TestClass]
    public sealed class AppointmentManagerTests
    {
        private IAppointmentManager _manager = null!;
        private AppointmentAccessorFake _accessorFake = null!;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Initializes the fake accessor and appointment manager before each test.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _accessorFake = new AppointmentAccessorFake();
            _manager = new AppointmentManager(_accessorFake);
        }

        // ========================================
        // GET AVAILABLE APPOINTMENT SERVICES TESTS
        // ========================================

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that available appointment services are returned for a valid provider.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        public void TestGetAvailableAppointmentServicesByProvider_ReturnsAvailableSlots()
        {
            // Arrange
            string providerID = "47474747-4747-4747-4747-474747474747";

            // Act
            var result = _manager.GetAvailableAppointmentServicesByProvider(providerID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            Assert.IsTrue(result.All(s => s.ProviderID == providerID));
            Assert.IsTrue(result.All(s => s.Status == "Available"));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that a ValidationException is thrown when provider ID is invalid.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestGetAvailableAppointmentServicesByProvider_ThrowsOnInvalidProviderID()
        {
            _manager.GetAvailableAppointmentServicesByProvider("");
        }

        // ========================================
        // GET APPOINTMENT SERVICE BY ID TESTS
        // ========================================

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that the correct appointment service is returned for a valid slot ID.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        public void TestGetAppointmentServiceByID_ReturnsCorrectService()
        {
            // Arrange
            int appointmentSlotID = 100000;

            // Act
            AppointmentService? result = _manager.GetAppointmentServiceByID(appointmentSlotID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(appointmentSlotID, result.AppointmentSlotID);
            Assert.AreEqual("Initial Consultation", result.ServiceName);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that null is returned when the appointment service does not exist.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        public void TestGetAppointmentServiceByID_ReturnsNullWhenNotFound()
        {
            // Arrange
            int appointmentSlotID = 999999;

            // Act
            AppointmentService? result = _manager.GetAppointmentServiceByID(appointmentSlotID);

            // Assert
            Assert.IsNull(result);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that a ValidationException is thrown for an invalid slot ID.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestGetAppointmentServiceByID_ThrowsOnInvalidSlotID()
        {
            _manager.GetAppointmentServiceByID(0);
        }

        // ========================================
        // CREATE APPOINTMENT TESTS
        // ========================================

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that CreateAppointment returns true for a valid booking.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        public void TestCreateAppointment_ReturnsTrueForValidBooking()
        {
            // Arrange
            int appointmentSlotID = 100000;
            string userID = "22222222-2222-2222-2222-222222222222";
            string notes = "Need help with scheduling.";
            string contactName = "Jane Doe";
            string phoneNumber = "3195552222";
            string email = "jane@example.com";

            // Act
            bool result = _manager.CreateAppointment(
                appointmentSlotID,
                userID,
                notes,
                contactName,
                phoneNumber,
                email);

            // Assert
            Assert.IsTrue(result);

            var bookings = _manager.GetAppointmentsByUserID(userID);
            Assert.AreEqual(1, bookings.Count);
            Assert.AreEqual(contactName, bookings[0].ContactName);
            Assert.AreEqual(email, bookings[0].Email);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that CreateAppointment throws ValidationException for invalid appointment slot ID.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCreateAppointment_ThrowsOnInvalidAppointmentSlotID()
        {
            _manager.CreateAppointment(
                0,
                "22222222-2222-2222-2222-222222222222",
                "Test",
                "Jane Doe",
                "3195552222",
                "jane@example.com");
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that CreateAppointment throws ValidationException when user ID is missing.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCreateAppointment_ThrowsOnMissingUserID()
        {
            _manager.CreateAppointment(
                100000,
                "",
                "Test",
                "Jane Doe",
                "3195552222",
                "jane@example.com");
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that CreateAppointment throws ValidationException when contact name is missing.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCreateAppointment_ThrowsOnMissingContactName()
        {
            _manager.CreateAppointment(
                100000,
                "22222222-2222-2222-2222-222222222222",
                "Test",
                "",
                "3195552222",
                "jane@example.com");
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that CreateAppointment throws ValidationException when phone number is missing.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCreateAppointment_ThrowsOnMissingPhoneNumber()
        {
            _manager.CreateAppointment(
                100000,
                "22222222-2222-2222-2222-222222222222",
                "Test",
                "Jane Doe",
                "",
                "jane@example.com");
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that CreateAppointment throws ValidationException when email is missing.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCreateAppointment_ThrowsOnMissingEmail()
        {
            _manager.CreateAppointment(
                100000,
                "22222222-2222-2222-2222-222222222222",
                "Test",
                "Jane Doe",
                "3195552222",
                "");
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that CreateAppointment throws InvalidOperationException when the slot has no remaining capacity.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestCreateAppointment_ThrowsWhenSlotHasNoCapacity()
        {
            _manager.CreateAppointment(
                100001,
                "22222222-2222-2222-2222-222222222222",
                "Test",
                "Jane Doe",
                "3195552222",
                "jane@example.com");
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that CreateAppointment throws InvalidOperationException when the user already has a conflicting appointment.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestCreateAppointment_ThrowsWhenUserHasConflict()
        {
            _manager.CreateAppointment(
                100002,
                "11111111-1111-1111-1111-111111111111",
                "Conflict test",
                "John Doe",
                "3195551111",
                "john@example.com");
        }

        // ========================================
        // GET APPOINTMENTS BY USER TESTS
        // ========================================

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that appointments are returned for the specified user.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        public void TestGetAppointmentsByUserID_ReturnsAppointmentsForUser()
        {
            // Arrange
            string userID = "11111111-1111-1111-1111-111111111111";

            // Act
            var result = _manager.GetAppointmentsByUserID(userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(userID, result[0].UserID);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that GetAppointmentsByUserID throws ValidationException for invalid user ID.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestGetAppointmentsByUserID_ThrowsOnInvalidUserID()
        {
            _manager.GetAppointmentsByUserID("");
        }

        // ========================================
        // GET APPOINTMENTS BY PROVIDER TESTS
        // ========================================

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that appointments are returned for the specified provider.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        public void TestGetAppointmentsByProviderID_ReturnsAppointmentsForProvider()
        {
            // Arrange
            string providerID = "47474747-4747-4747-4747-474747474747";

            // Act
            var result = _manager.GetAppointmentsByProviderID(providerID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Verifies that GetAppointmentsByProviderID throws ValidationException for invalid provider ID.
        /// Last updated by: Mouftaou Orou Dramani
        /// Last updated: 04/10/2026
        /// Changes: Updated wording only.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestGetAppointmentsByProviderID_ThrowsOnInvalidProviderID()
        {
            _manager.GetAppointmentsByProviderID("");
        }

        // ========================================
        // CANCEL APPOINTMENT TESTS (SR-UC-22)
        // ========================================

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Verifies that CancelAppointment returns true for a valid confirmed booking.
        /// </summary>
        [TestMethod]
        public void TestCancelAppointment_ReturnsTrueForValidBooking()
        {
            // Arrange — the seed data has BookingID 100000, UserID "11111111-...", Status "Confirmed"
            int bookingID = 100000;
            string userID = "11111111-1111-1111-1111-111111111111";
            string reason = "Schedule conflict";

            // Act
            bool result = _manager.CancelAppointment(bookingID, userID, reason);

            // Assert
            Assert.IsTrue(result);

            // Booking should now be gone from upcoming list
            var upcoming = _manager.GetUpcomingAppointmentsByUserID(userID);
            Assert.IsFalse(upcoming.Any(b => b.BookingID == bookingID));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Verifies that CancelAppointment throws InvalidOperationException when the
        ///          booking does not exist or does not belong to the requesting user.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestCancelAppointment_ThrowsWhenBookingNotFound()
        {
            _manager.CancelAppointment(999999, "11111111-1111-1111-1111-111111111111", null);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Verifies that CancelAppointment throws InvalidOperationException when
        ///          the userID does not match the booking owner.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestCancelAppointment_ThrowsWhenUserDoesNotOwnBooking()
        {
            _manager.CancelAppointment(100000, "99999999-9999-9999-9999-999999999999", null);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Verifies that CancelAppointment throws ValidationException for invalid booking ID.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCancelAppointment_ThrowsOnInvalidBookingID()
        {
            _manager.CancelAppointment(0, "11111111-1111-1111-1111-111111111111", null);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Verifies that CancelAppointment throws ValidationException when user ID is empty.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestCancelAppointment_ThrowsOnEmptyUserID()
        {
            _manager.CancelAppointment(100000, "", null);
        }

        // ========================================
        // GET UPCOMING APPOINTMENTS TESTS (SR-UC-23)
        // ========================================

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Verifies that upcoming appointments are returned for a user who has a
        ///          confirmed future booking (seed data: BookingID 100000, AppointmentSlotID 100001,
        ///          SlotDate = Today+3, Status = Confirmed).
        /// </summary>
        [TestMethod]
        public void TestGetUpcomingAppointmentsByUserID_ReturnsUpcomingAppointments()
        {
            // Arrange
            string userID = "11111111-1111-1111-1111-111111111111";

            // Act
            var result = _manager.GetUpcomingAppointmentsByUserID(userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(userID, result[0].UserID);
            Assert.AreEqual("Follow-Up Visit", result[0].ServiceName);
            Assert.IsTrue(result[0].SlotDate >= DateOnly.FromDateTime(DateTime.Today));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Verifies that an empty list is returned for a user with no upcoming appointments.
        /// </summary>
        [TestMethod]
        public void TestGetUpcomingAppointmentsByUserID_ReturnsEmptyForUserWithNoAppointments()
        {
            // Arrange
            string userID = "33333333-3333-3333-3333-333333333333";

            // Act
            var result = _manager.GetUpcomingAppointmentsByUserID(userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Verifies that GetUpcomingAppointmentsByUserID throws ValidationException for empty user ID.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void TestGetUpcomingAppointmentsByUserID_ThrowsOnEmptyUserID()
        {
            _manager.GetUpcomingAppointmentsByUserID("");
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Verifies that a cancelled booking is excluded from upcoming appointments.
        /// </summary>
        [TestMethod]
        public void TestGetUpcomingAppointmentsByUserID_ExcludesCancelledBookings()
        {
            // Arrange — cancel the seed booking first
            string userID = "11111111-1111-1111-1111-111111111111";
            _manager.CancelAppointment(100000, userID, "Test cancellation");

            // Act
            var result = _manager.GetUpcomingAppointmentsByUserID(userID);

            // Assert
            Assert.AreEqual(0, result.Count);
        }
    }
}