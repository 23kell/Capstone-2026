using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/10/2026
    /// Summary: Interface for appointment business logic methods.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Added CancelAppointment and GetUpcomingAppointmentsByUserID
    ///                   for SR-UC-22 and SR-UC-23.
    /// </summary>
    public interface IAppointmentManager
    {
        List<AppointmentService> GetAvailableAppointmentServicesByProvider(string providerID);

        AppointmentService? GetAppointmentServiceByID(int appointmentSlotID);

        bool CreateAppointment(
            int appointmentSlotID,
            string userID,
            string? notes,
            string contactName,
            string phoneNumber,
            string email);

        List<AppointmentSlot> GetAppointmentsByUserID(string userID);

        List<AppointmentSlot> GetAppointmentsByProviderID(string providerID);

        bool CancelAppointment(int bookingID, string userID, string? cancelReason);

        List<AppointmentSlotVM> GetUpcomingAppointmentsByUserID(string userID);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/24/2026
        /// Summary: Returns a paginated list of bookable appointment service slots,
        ///          restricted to providers whose ServiceType = 'Appointment'. Used by
        ///          ScheduleAppointmentController so Walk-in and other provider types
        ///          are never shown on the booking page.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        PaginatedResult<AppointmentServiceVM> GetAppointmentServicesForBookingPaginated(
            string status, string serviceType, int pageNumber, int pageSize);

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/24/2026
        /// Summary: Returns a paginated list of bookable appointment service slots for a
        ///          specific provider, restricted to Appointment-type providers. Used by
        ///          ScheduleAppointmentController when navigating from a provider detail page.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        PaginatedResult<AppointmentServiceVM> GetAppointmentServicesForBookingByProviderPaginated(
            string providerID, string status, string serviceType, int pageNumber, int pageSize);
    }
}
