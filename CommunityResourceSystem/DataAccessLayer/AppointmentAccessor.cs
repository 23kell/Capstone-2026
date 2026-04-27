using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/10/2026
    /// Summary: Data access implementation for appointment service and booking operations.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/10/2026
    /// What Was Changed:
    ///     Updated field mapping to match the shared AppointmentService table structure.
    /// </summary>
    public class AppointmentAccessor : IAppointmentAccessor
    {
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Retrieves all available appointment services for a provider.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/10/2026
        /// What Was Changed: Updated mapping to shared AppointmentService schema.
        /// </summary>
        public List<AppointmentService> SelectAvailableAppointmentServicesByProvider(string providerID)
        {
            List<AppointmentService> services = new List<AppointmentService>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_available_appointment_services_by_provider", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProviderID", providerID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    services.Add(new AppointmentService()
                    {
                        AppointmentSlotID = reader.GetInt32(0),
                        ProviderID = reader.GetString(1),
                        ServiceName = reader.GetString(2),
                        ServiceDescription = reader.GetString(3),
                        SlotDate = DateOnly.FromDateTime(reader.GetDateTime(4)),
                        SlotTime = TimeOnly.FromTimeSpan(reader.GetTimeSpan(5)),
                        DurationMinutes = reader.IsDBNull(6) ? null : reader.GetInt32(6),
                        ServiceType = reader.GetString(7),
                        Capacity = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                        BookedCount = reader.GetInt32(9),
                        Status = reader.GetString(10),
                        StreetAddress = reader.GetString(11),
                        City = reader.GetString(12),
                        State = reader.GetString(13),
                        ZipCode = reader.GetString(14),
                        Phone = reader.IsDBNull(15) ? null : reader.GetString(15),
                        Email = reader.IsDBNull(16) ? null : reader.GetString(16),
                        Website = reader.IsDBNull(17) ? null : reader.GetString(17),
                        ServiceSpecialties = reader.GetString(18),
                        Requirements = reader.IsDBNull(19) ? null : reader.GetString(19),
                        BeforeInstructions = reader.GetString(20),
                        DuringInstructions = reader.GetString(21),
                        AfterInstructions = reader.GetString(22),
                        OnlineBooking = reader.GetBoolean(23),
                        PhoneCheckIn = reader.GetBoolean(24),
                        OnlineQueueSystem = reader.GetBoolean(25),
                        AdvanceNotice = reader.GetString(26),
                        SpecialRequirements = reader.IsDBNull(27) ? null : reader.GetString(27),
                        DeactivationReason = reader.IsDBNull(28) ? null : reader.GetString(28),
                        DeactivationNotes = reader.IsDBNull(29) ? null : reader.GetString(29),
                        DeactivationTiming = reader.IsDBNull(30) ? null : reader.GetString(30),
                        ModificationReason = reader.IsDBNull(31) ? null : reader.GetString(31),
                        Active = reader.GetBoolean(32),
                        CreatedAt = reader.GetDateTime(33),
                        UpdatedAt = reader.GetDateTime(34),
                        DeactivatedAt = reader.IsDBNull(35) ? null : reader.GetDateTime(35)
                    });
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving available appointment services.", ex);
            }
            finally
            {
                conn.Close();
            }

            return services;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Retrieves one appointment service by appointment slot ID.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/10/2026
        /// What Was Changed: Updated mapping to shared AppointmentService schema.
        /// </summary>
        public AppointmentService? SelectAppointmentServiceByID(int appointmentSlotID)
        {
            AppointmentService? service = null;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_appointment_service_by_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AppointmentSlotID", appointmentSlotID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    service = new AppointmentService()
                    {
                        AppointmentSlotID = reader.GetInt32(0),
                        ProviderID = reader.GetString(1),
                        ServiceName = reader.GetString(2),
                        ServiceDescription = reader.GetString(3),
                        SlotDate = DateOnly.FromDateTime(reader.GetDateTime(4)),
                        SlotTime = TimeOnly.FromTimeSpan(reader.GetTimeSpan(5)),
                        DurationMinutes = reader.IsDBNull(6) ? null : reader.GetInt32(6),
                        ServiceType = reader.GetString(7),
                        Capacity = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                        BookedCount = reader.GetInt32(9),
                        Status = reader.GetString(10),
                        StreetAddress = reader.GetString(11),
                        City = reader.GetString(12),
                        State = reader.GetString(13),
                        ZipCode = reader.GetString(14),
                        Phone = reader.IsDBNull(15) ? null : reader.GetString(15),
                        Email = reader.IsDBNull(16) ? null : reader.GetString(16),
                        Website = reader.IsDBNull(17) ? null : reader.GetString(17),
                        ServiceSpecialties = reader.GetString(18),
                        Requirements = reader.IsDBNull(19) ? null : reader.GetString(19),
                        BeforeInstructions = reader.GetString(20),
                        DuringInstructions = reader.GetString(21),
                        AfterInstructions = reader.GetString(22),
                        OnlineBooking = reader.GetBoolean(23),
                        PhoneCheckIn = reader.GetBoolean(24),
                        OnlineQueueSystem = reader.GetBoolean(25),
                        AdvanceNotice = reader.GetString(26),
                        SpecialRequirements = reader.IsDBNull(27) ? null : reader.GetString(27),
                        DeactivationReason = reader.IsDBNull(28) ? null : reader.GetString(28),
                        DeactivationNotes = reader.IsDBNull(29) ? null : reader.GetString(29),
                        DeactivationTiming = reader.IsDBNull(30) ? null : reader.GetString(30),
                        ModificationReason = reader.IsDBNull(31) ? null : reader.GetString(31),
                        Active = reader.GetBoolean(32),
                        CreatedAt = reader.GetDateTime(33),
                        UpdatedAt = reader.GetDateTime(34),
                        DeactivatedAt = reader.IsDBNull(35) ? null : reader.GetDateTime(35)
                    };
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving the selected appointment service.", ex);
            }
            finally
            {
                conn.Close();
            }

            return service;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Checks whether a user already has an appointment at the same date and time.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public bool CheckUserAppointmentConflict(string userID, int appointmentSlotID)
        {
            bool hasConflict = false;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_check_user_appointment_conflict", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@AppointmentSlotID", appointmentSlotID);

            try
            {
                conn.Open();
                object? result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    hasConflict = Convert.ToBoolean(result);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem checking for user appointment conflicts.", ex);
            }
            finally
            {
                conn.Close();
            }

            return hasConflict;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Checks whether an appointment service still has available capacity.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public bool CheckAppointmentServiceCapacity(int appointmentSlotID)
        {
            bool hasCapacity = false;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_check_appointment_service_capacity", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AppointmentSlotID", appointmentSlotID);

            try
            {
                conn.Open();
                object? result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    hasCapacity = Convert.ToBoolean(result);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem checking appointment capacity.", ex);
            }
            finally
            {
                conn.Close();
            }

            return hasCapacity;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Inserts a new appointment booking for the selected appointment slot.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int InsertAppointmentSlot(
            int appointmentSlotID,
            string userID,
            string? notes,
            string contactName,
            string phoneNumber,
            string email)
        {
            int newBookingID = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_appointment_slot", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@AppointmentSlotID", appointmentSlotID);
            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@ContactName", contactName);
            cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
            cmd.Parameters.AddWithValue("@Email", email);

            if (string.IsNullOrWhiteSpace(notes))
            {
                cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = DBNull.Value;
            }
            else
            {
                cmd.Parameters.AddWithValue("@Notes", notes);
            }

            try
            {
                conn.Open();
                object? result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    newBookingID = Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem creating the appointment booking.", ex);
            }
            finally
            {
                conn.Close();
            }

            return newBookingID;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Retrieves all appointment bookings for a specific user.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<AppointmentSlot> SelectAppointmentsByUserID(string userID)
        {
            List<AppointmentSlot> bookings = new List<AppointmentSlot>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_appointments_by_user_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    bookings.Add(new AppointmentSlot()
                    {
                        BookingID = reader.GetInt32(0),
                        AppointmentSlotID = reader.GetInt32(1),
                        UserID = reader.GetString(2),
                        Status = reader.GetString(3),
                        BookedAt = reader.GetDateTime(4),
                        CancelledAt = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                        Notes = reader.IsDBNull(6) ? null : reader.GetString(6),
                        ContactName = reader.GetString(7),
                        PhoneNumber = reader.GetString(8),
                        Email = reader.GetString(9),
                        CreatedAt = reader.GetDateTime(10)
                    });
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving appointments by user.", ex);
            }
            finally
            {
                conn.Close();
            }

            return bookings;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Retrieves all appointment bookings for a specific provider.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<AppointmentSlot> SelectAppointmentsByProviderID(string providerID)
        {
            List<AppointmentSlot> bookings = new List<AppointmentSlot>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_appointments_by_provider_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProviderID", providerID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    bookings.Add(new AppointmentSlot()
                    {
                        BookingID = reader.GetInt32(0),
                        AppointmentSlotID = reader.GetInt32(1),
                        UserID = reader.GetString(2),
                        Status = reader.GetString(3),
                        BookedAt = reader.GetDateTime(4),
                        CancelledAt = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                        Notes = reader.IsDBNull(6) ? null : reader.GetString(6),
                        ContactName = reader.GetString(7),
                        PhoneNumber = reader.GetString(8),
                        Email = reader.GetString(9),
                        CreatedAt = reader.GetDateTime(10)
                    });
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving appointments by provider.", ex);
            }
            finally
            {
                conn.Close();
            }

            return bookings;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Sets a confirmed booking to Cancelled, records the cancellation timestamp
        ///          and reason, then decrements BookedCount on the AppointmentService and
        ///          resets its Status to Available if needed. Ownership is verified by
        ///          matching both BookingID and UserID so a user cannot cancel another
        ///          user's booking. Returns true when the cancel succeeds.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation — SR-UC-22.
        /// </summary>
        public bool CancelAppointmentSlot(int bookingID, string userID, string? cancelReason)
        {
            bool success = false;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_cancel_appointment_slot", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@BookingID", bookingID);
            cmd.Parameters.AddWithValue("@UserID", userID);

            if (string.IsNullOrWhiteSpace(cancelReason))
            {
                cmd.Parameters.Add("@CancelReason", SqlDbType.NVarChar, 500).Value = DBNull.Value;
            }
            else
            {
                cmd.Parameters.AddWithValue("@CancelReason", cancelReason);
            }

            try
            {
                conn.Open();
                object? result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    success = Convert.ToBoolean(result);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem cancelling the appointment.", ex);
            }
            finally
            {
                conn.Close();
            }

            return success;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Retrieves upcoming confirmed appointments for a user joined with
        ///          service details (date, time, location, provider contact). Only
        ///          appointments with SlotDate >= today and Status = Confirmed are returned.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation — SR-UC-23.
        /// </summary>
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/24/2026
        /// Summary: Returns a paginated list of appointment service slots for the
        ///          booking flow, scoped to Appointment-type providers only.
        ///          Passes @Status and @ServiceType only when they are not "all".
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> SelectAppointmentServicesForBookingPaginated(
            string status, string serviceType, int pageNumber, int pageSize)
        {
            var results = new PaginatedResult<AppointmentServiceVM>();
            results.Item = new List<AppointmentServiceVM>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_appointment_services_for_booking_paginated", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
            cmd.Parameters.AddWithValue("@PageSize", pageSize);

            if (!string.IsNullOrWhiteSpace(status) && status.ToLower() != "all")
                cmd.Parameters.AddWithValue("@Status", status);

            if (!string.IsNullOrWhiteSpace(serviceType) && serviceType.ToLower() != "all")
                cmd.Parameters.AddWithValue("@ServiceType", serviceType);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    results.Item.Add(new AppointmentServiceVM()
                    {
                        AppointmentSlotID = reader.GetInt32(0),
                        ProviderID        = reader.GetString(1),
                        ServiceName       = reader.GetString(2),
                        ProviderName      = reader.GetString(3),
                        ServiceDescription = reader.GetString(4),
                        SlotDate          = DateOnly.FromDateTime(reader.GetDateTime(5)),
                        SlotTime          = TimeOnly.FromTimeSpan(reader.GetTimeSpan(6)),
                        StreetAddress     = reader.GetString(7),
                        City              = reader.GetString(8),
                        State             = reader.GetString(9),
                        ZipCode           = reader.GetString(10),
                        DurationMinutes   = reader.IsDBNull(11) ? null : reader.GetInt32(11),
                        ServiceType       = reader.GetString(12),
                        Capacity          = reader.IsDBNull(13) ? null : reader.GetInt32(13),
                        BookedCount       = reader.GetInt32(14),
                        Status            = reader.GetString(15),
                        Active            = reader.GetBoolean(16)
                    });

                    results.TotalCount  = reader.GetInt32(17);
                    results.PageNumber  = reader.GetInt32(18);
                    results.PageSize    = reader.GetInt32(19);
                    results.TotalPages  = Convert.ToInt32(reader.GetDecimal(20));
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving appointment services for booking.", ex);
            }
            finally
            {
                conn.Close();
            }

            return results;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/24/2026
        /// Summary: Returns a paginated list of appointment service slots for a specific
        ///          provider in the booking flow, scoped to Appointment-type providers only.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> SelectAppointmentServicesForBookingByProviderPaginated(
            string providerID, string status, string serviceType, int pageNumber, int pageSize)
        {
            var results = new PaginatedResult<AppointmentServiceVM>();
            results.Item = new List<AppointmentServiceVM>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_appointment_services_for_booking_by_provider_paginated", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ProviderID", providerID);
            cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
            cmd.Parameters.AddWithValue("@PageSize", pageSize);

            if (!string.IsNullOrWhiteSpace(status) && status.ToLower() != "all")
                cmd.Parameters.AddWithValue("@Status", status);

            if (!string.IsNullOrWhiteSpace(serviceType) && serviceType.ToLower() != "all")
                cmd.Parameters.AddWithValue("@ServiceType", serviceType);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    results.Item.Add(new AppointmentServiceVM()
                    {
                        AppointmentSlotID = reader.GetInt32(0),
                        ProviderID        = reader.GetString(1),
                        ServiceName       = reader.GetString(2),
                        ProviderName      = reader.GetString(3),
                        ServiceDescription = reader.GetString(4),
                        SlotDate          = DateOnly.FromDateTime(reader.GetDateTime(5)),
                        SlotTime          = TimeOnly.FromTimeSpan(reader.GetTimeSpan(6)),
                        StreetAddress     = reader.GetString(7),
                        City              = reader.GetString(8),
                        State             = reader.GetString(9),
                        ZipCode           = reader.GetString(10),
                        DurationMinutes   = reader.IsDBNull(11) ? null : reader.GetInt32(11),
                        ServiceType       = reader.GetString(12),
                        Capacity          = reader.IsDBNull(13) ? null : reader.GetInt32(13),
                        BookedCount       = reader.GetInt32(14),
                        Status            = reader.GetString(15),
                        Active            = reader.GetBoolean(16)
                    });

                    results.TotalCount  = reader.GetInt32(17);
                    results.PageNumber  = reader.GetInt32(18);
                    results.PageSize    = reader.GetInt32(19);
                    results.TotalPages  = Convert.ToInt32(reader.GetDecimal(20));
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving appointment services for booking by provider.", ex);
            }
            finally
            {
                conn.Close();
            }

            return results;
        }

        public List<AppointmentSlotVM> SelectUpcomingAppointmentsByUserID(string userID)
        {
            List<AppointmentSlotVM> bookings = new List<AppointmentSlotVM>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_upcoming_appointments_by_user_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    bookings.Add(new AppointmentSlotVM()
                    {
                        BookingID         = reader.GetInt32(0),
                        AppointmentSlotID = reader.GetInt32(1),
                        UserID            = reader.GetString(2),
                        Status            = reader.GetString(3),
                        BookedAt          = reader.GetDateTime(4),
                        CancelledAt       = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                        Notes             = reader.IsDBNull(6) ? null : reader.GetString(6),
                        ContactName       = reader.GetString(7),
                        PhoneNumber       = reader.GetString(8),
                        Email             = reader.GetString(9),
                        CreatedAt         = reader.GetDateTime(10),
                        CancelReason      = reader.IsDBNull(11) ? null : reader.GetString(11),
                        ProviderID        = reader.GetString(12),
                        ServiceName       = reader.GetString(13),
                        SlotDate          = DateOnly.FromDateTime(reader.GetDateTime(14)),
                        SlotTime          = TimeOnly.FromTimeSpan(reader.GetTimeSpan(15)),
                        DurationMinutes   = reader.IsDBNull(16) ? null : reader.GetInt32(16),
                        ServiceType       = reader.GetString(17),
                        StreetAddress     = reader.GetString(18),
                        City              = reader.GetString(19),
                        State             = reader.GetString(20),
                        ZipCode           = reader.GetString(21),
                        ProviderPhone     = reader.IsDBNull(22) ? null : reader.GetString(22),
                        ProviderEmail     = reader.IsDBNull(23) ? null : reader.GetString(23)
                    });
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was a problem retrieving upcoming appointments.", ex);
            }
            finally
            {
                conn.Close();
            }

            return bookings;
        }
    }
}
