// Creator:        Mouftaou Orou Dramani
// Created:        04/22/2026
// Summary:        MVC controller for the Schedule Appointment feature. Allows
//                 authenticated users to browse available appointment slots and book
//                 one. Booking inserts an AppointmentSlot row via IAppointmentManager
//                 which also handles the BookedCount increment atomically.
// Last Updated By: Mouftaou Orou Dramani
// Last Updated:   04/24/2026
// What Was Changed: Book POST now calls IAppointmentManager.CreateAppointment so the
//                   booking row is persisted in AppointmentSlot and appears in My Appointments.

using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    [Authorize]
    public class ScheduleAppointmentController : Controller
    {
        private readonly IAppointmentServiceManager _appointmentServiceManager;
        private readonly IAppointmentManager _appointmentManager;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Injects the appointment service manager and appointment manager via DI.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Added IAppointmentManager for booking insertion.
        /// </summary>
        public ScheduleAppointmentController(
            IAppointmentServiceManager appointmentServiceManager,
            IAppointmentManager appointmentManager)
        {
            _appointmentServiceManager = appointmentServiceManager;
            _appointmentManager = appointmentManager;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Shows a paginated list of all available appointment slots so a user
        ///          can find and book one. Accepts optional providerID and serviceType
        ///          filters that come from the service provider detail page URL.
        /// </summary>
        [HttpGet]
        public IActionResult Index(string? providerID, string serviceType = "All", int page = 1)
        {
            try
            {
                var paged = string.IsNullOrWhiteSpace(providerID)
                    ? _appointmentManager.GetAppointmentServicesForBookingPaginated("Available", serviceType, page, 12)
                    : _appointmentManager.GetAppointmentServicesForBookingByProviderPaginated(providerID, "Available", serviceType, page, 12);

                ViewBag.FilterProviderID = providerID;
                ViewBag.FilterServiceType = serviceType;
                ViewBag.CurrentPage = page;

                return View("~/Views/Pages/ScheduleAppointment/Index.cshtml", paged);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Could not load available appointment slots. Please try again.";
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Shows a booking confirmation page for a specific appointment slot.
        /// </summary>
        [HttpGet]
        public IActionResult Book(int appointmentSlotID)
        {
            try
            {
                var appointment = _appointmentServiceManager.GetAppointmentServiceByID(appointmentSlotID);
                if (appointment == null || !appointment.Active)
                {
                    TempData["ErrorMessage"] = "The selected appointment slot is not available.";
                    return RedirectToAction(nameof(Index));
                }

                if (appointment.BookedCount >= appointment.Capacity)
                {
                    TempData["ErrorMessage"] = "This appointment slot is fully booked.";
                    return RedirectToAction(nameof(Index));
                }

                return View("~/Views/Pages/ScheduleAppointment/Book.cshtml", appointment);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Could not load the appointment details.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Processes the booking by calling IAppointmentManager.CreateAppointment,
        ///          which inserts the AppointmentSlot row and increments BookedCount atomically
        ///          via sp_insert_appointment_slot. Redirects to My Appointments on success.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Replaced EditAppointmentService with CreateAppointment so the
        ///                   booking is persisted in AppointmentSlot and visible in My Appointments.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Book(int appointmentSlotID, string contactName,
                                  string phoneNumber, string email, string? notes)
        {
            string userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            try
            {
                _appointmentManager.CreateAppointment(
                    appointmentSlotID, userID, notes, contactName, phoneNumber, email);

                var slot = _appointmentServiceManager.GetAppointmentServiceByID(appointmentSlotID);
                string serviceName = slot?.ServiceName ?? "the appointment";
                string slotDate = slot?.SlotDate.ToString("MMMM d, yyyy") ?? "";

                TempData["SuccessMessage"] =
                    $"Your appointment for \"{serviceName}\" on {slotDate} has been booked successfully.";

                return RedirectToAction("Index", "MyAppointments");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Could not complete your booking: " + ex.Message;
                return RedirectToAction(nameof(Book), new { appointmentSlotID });
            }
        }
    }
}
