using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using DataDomain;
using DataAccessLayer;
using DataAccessInterfaces;
using LogicLayerInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/10/2026
    /// Summary: This class provides business logic for appointment scheduling,
    ///          appointment retrieval, and appointment booking operations.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 03/10/2026
    /// What Was Changed: Updated to follow manager class pattern style and preserve
    ///                   ValidationException / InvalidOperationException behavior for unit tests.
    /// </summary>
    public class AppointmentManager : IAppointmentManager
    {
        private IAppointmentAccessor _appointmentAccessor;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Default constructor that creates an AppointmentAccessor object.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public AppointmentManager()
        {
            _appointmentAccessor = new AppointmentAccessor();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Constructor that accepts an appointment accessor dependency.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public AppointmentManager(IAppointmentAccessor appointmentAccessor)
        {
            _appointmentAccessor = appointmentAccessor;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Retrieves all available appointment services for a provider.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<AppointmentService> GetAvailableAppointmentServicesByProvider(string providerID)
        {
            List<AppointmentService> services = null;

            if (string.IsNullOrWhiteSpace(providerID))
            {
                throw new ValidationException("Provider ID is required.");
            }

            try
            {
                services = _appointmentAccessor.SelectAvailableAppointmentServicesByProvider(providerID);
            }
            catch (ValidationException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve available appointment services.", ex);
            }

            return services;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Retrieves a single appointment service by its slot ID.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public AppointmentService? GetAppointmentServiceByID(int appointmentSlotID)
        {
            AppointmentService? service = null;

            if (appointmentSlotID <= 0)
            {
                throw new ValidationException("Appointment slot ID must be a valid positive number.");
            }

            try
            {
                service = _appointmentAccessor.SelectAppointmentServiceByID(appointmentSlotID);
            }
            catch (ValidationException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve the appointment service.", ex);
            }

            return service;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Creates an appointment booking after validating input,
        ///          checking slot capacity, checking user conflicts, and inserting
        ///          the booking through the data access layer.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Updated to preserve expected exception types for tests.
        /// </summary>
        public bool CreateAppointment(
            int appointmentSlotID,
            string userID,
            string? notes,
            string contactName,
            string phoneNumber,
            string email)
        {
            bool result = false;

            if (appointmentSlotID <= 0)
            {
                throw new ValidationException("Appointment slot ID must be a valid positive number.");
            }

            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ValidationException("User ID is required.");
            }

            if (string.IsNullOrWhiteSpace(contactName))
            {
                throw new ValidationException("Contact name is required.");
            }

            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                throw new ValidationException("Phone number is required.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ValidationException("Email is required.");
            }

            try
            {
                bool hasCapacity = _appointmentAccessor.CheckAppointmentServiceCapacity(appointmentSlotID);
                if (!hasCapacity)
                {
                    throw new InvalidOperationException("The selected appointment slot is no longer available.");
                }

                bool hasConflict = _appointmentAccessor.CheckUserAppointmentConflict(userID, appointmentSlotID);
                if (hasConflict)
                {
                    throw new InvalidOperationException("You already have an appointment at the selected date and time.");
                }

                int newBookingID = _appointmentAccessor.InsertAppointmentSlot(
                    appointmentSlotID,
                    userID,
                    notes,
                    contactName,
                    phoneNumber,
                    email);

                if (newBookingID <= 0)
                {
                    throw new InvalidOperationException("The appointment could not be created.");
                }

                result = true;
            }
            catch (ValidationException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Appointment creation failed.", ex);
            }

            return result;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Retrieves all appointments associated with a specific user.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<AppointmentSlot> GetAppointmentsByUserID(string userID)
        {
            List<AppointmentSlot> appointments = null;

            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ValidationException("User ID is required.");
            }

            try
            {
                appointments = _appointmentAccessor.SelectAppointmentsByUserID(userID);
            }
            catch (ValidationException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve appointments by user ID.", ex);
            }

            return appointments;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Retrieves all appointments associated with a specific provider.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<AppointmentSlot> GetAppointmentsByProviderID(string providerID)
        {
            List<AppointmentSlot> appointments = null;

            if (string.IsNullOrWhiteSpace(providerID))
            {
                throw new ValidationException("Provider ID is required.");
            }

            try
            {
                appointments = _appointmentAccessor.SelectAppointmentsByProviderID(providerID);
            }
            catch (ValidationException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve appointments by provider ID.", ex);
            }

            return appointments;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Cancels a confirmed appointment booking owned by the specified user.
        ///          Validates that both bookingID and userID are supplied, then delegates
        ///          to the accessor which verifies ownership and sets the booking to Cancelled.
        ///          Returns true when the appointment is cancelled successfully.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation — SR-UC-22.
        /// </summary>
        public bool CancelAppointment(int bookingID, string userID, string? cancelReason)
        {
            bool result = false;

            if (bookingID <= 0)
            {
                throw new ValidationException("Booking ID must be a valid positive number.");
            }

            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ValidationException("User ID is required.");
            }

            try
            {
                result = _appointmentAccessor.CancelAppointmentSlot(bookingID, userID, cancelReason);

                if (!result)
                {
                    throw new InvalidOperationException("The appointment could not be cancelled. It may not exist, may not belong to you, or may already be cancelled.");
                }
            }
            catch (ValidationException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while cancelling the appointment.", ex);
            }

            return result;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Retrieves upcoming confirmed appointments for the specified user,
        ///          joined with service details (date, time, location, provider contact).
        ///          Only future appointments with status Confirmed are returned.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation — SR-UC-23.
        /// </summary>
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/24/2026
        /// Summary: Returns a paginated list of bookable appointment service slots,
        ///          restricted to Appointment-type providers. Delegates to the accessor
        ///          which calls sp_select_appointment_services_for_booking_paginated.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> GetAppointmentServicesForBookingPaginated(
            string status, string serviceType, int pageNumber, int pageSize)
        {
            try
            {
                return _appointmentAccessor.SelectAppointmentServicesForBookingPaginated(
                    status, serviceType, pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve appointment services for booking.", ex);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/24/2026
        /// Summary: Returns a paginated list of bookable appointment service slots for a
        ///          specific provider, restricted to Appointment-type providers. Delegates
        ///          to sp_select_appointment_services_for_booking_by_provider_paginated.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> GetAppointmentServicesForBookingByProviderPaginated(
            string providerID, string status, string serviceType, int pageNumber, int pageSize)
        {
            if (string.IsNullOrWhiteSpace(providerID))
                throw new ValidationException("Provider ID is required.");

            try
            {
                return _appointmentAccessor.SelectAppointmentServicesForBookingByProviderPaginated(
                    providerID, status, serviceType, pageNumber, pageSize);
            }
            catch (ValidationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve appointment services for booking by provider.", ex);
            }
        }

        public List<AppointmentSlotVM> GetUpcomingAppointmentsByUserID(string userID)
        {
            List<AppointmentSlotVM> appointments = null;

            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ValidationException("User ID is required.");
            }

            try
            {
                appointments = _appointmentAccessor.SelectUpcomingAppointmentsByUserID(userID);
            }
            catch (ValidationException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve upcoming appointments.", ex);
            }

            return appointments;
        }
    }
}
