using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/10/2026
    /// Summary: Interface for appointment service and booking data access methods.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Added CancelAppointmentSlot and SelectUpcomingAppointmentsByUserID
    ///                   for SR-UC-22 and SR-UC-23.
    /// </summary>
    public interface IAppointmentAccessor
    {
        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Retrieves all available appointment services for a provider.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/10/2026
        /// What Was Changed: Updated mapping to shared AppointmentService schema.
        /// </summary>
        List<AppointmentService> SelectAvailableAppointmentServicesByProvider(string providerID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Retrieves one appointment service by appointment slot ID.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/10/2026
        /// What Was Changed: Updated mapping to shared AppointmentService schema.
        /// </summary>
        AppointmentService? SelectAppointmentServiceByID(int appointmentSlotID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Checks whether a user already has an appointment at the same date and time.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        bool CheckUserAppointmentConflict(string userID, int appointmentSlotID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Checks whether an appointment service still has available capacity.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        bool CheckAppointmentServiceCapacity(int appointmentSlotID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Inserts a new appointment booking for the selected appointment slot.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        int InsertAppointmentSlot(
            int appointmentSlotID,
            string userID,
            string? notes,
            string contactName,
            string phoneNumber,
            string email);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Retrieves all appointment bookings for a specific user.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<AppointmentSlot> SelectAppointmentsByUserID(string userID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/10/2026
        /// Summary: Retrieves all appointment bookings for a specific provider.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 03/10/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        List<AppointmentSlot> SelectAppointmentsByProviderID(string providerID);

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
        /// What Was Changed: Initial Creation � SR-UC-22.
        /// </summary>
        bool CancelAppointmentSlot(int bookingID, string userID, string? cancelReason);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Retrieves upcoming confirmed appointments for a user joined with
        ///          service details (date, time, location, provider contact). Only
        ///          appointments with SlotDate >= today and Status = Confirmed are returned.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation � SR-UC-23.
        /// </summary>
        List<AppointmentSlotVM> SelectUpcomingAppointmentsByUserID(string userID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/24/2026
        /// Summary: Returns a paginated list of appointment service slots for the
        ///          booking flow, limited to providers whose ServiceType = 'Appointment'.
        ///          Calls sp_select_appointment_services_for_booking_paginated.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        PaginatedResult<AppointmentServiceVM> SelectAppointmentServicesForBookingPaginated(
            string status, string serviceType, int pageNumber, int pageSize);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/24/2026
        /// Summary: Returns a paginated list of appointment service slots for a specific
        ///          provider in the booking flow, limited to Appointment-type providers.
        ///          Calls sp_select_appointment_services_for_booking_by_provider_paginated.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        PaginatedResult<AppointmentServiceVM> SelectAppointmentServicesForBookingByProviderPaginated(
            string providerID, string status, string serviceType, int pageNumber, int pageSize);
    }
}
