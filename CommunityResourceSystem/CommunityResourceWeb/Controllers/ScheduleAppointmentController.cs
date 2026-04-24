// Creator:        Mouftaou Orou Dramani
// Created:        04/22/2026
// Summary:        MVC controller for the Schedule Appointment feature. Allows
//                 authenticated users to browse available appointment slots and book
//                 one. Booking increments BookedCount on the AppointmentService record
//                 via IAppointmentServiceManager.EditAppointmentService.

using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommunityResourceWeb.Controllers
{
    [Authorize]
    public class ScheduleAppointmentController : Controller
    {
        private readonly IAppointmentServiceManager _appointmentServiceManager;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Injects the appointment service manager via DI.
        /// </summary>
        public ScheduleAppointmentController(IAppointmentServiceManager appointmentServiceManager)
        {
            _appointmentServiceManager = appointmentServiceManager;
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
                    ? _appointmentServiceManager.GetAppointmentServicePaginated("Available", serviceType, page, 12)
                    : _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(providerID, "Available", serviceType, page, 12);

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
        /// Summary: Processes the booking by incrementing BookedCount on the appointment
        ///          record. Sets Status to "Full" when capacity is reached. Redirects
        ///          to the Appointment Details page on success so the user can see the
        ///          updated slot information.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Book(int appointmentSlotID, string? notes)
        {
            try
            {
                var old = _appointmentServiceManager.GetAppointmentServiceByID(appointmentSlotID);
                if (old == null || !old.Active)
                {
                    TempData["ErrorMessage"] = "The selected appointment slot is not available.";
                    return RedirectToAction(nameof(Index));
                }

                if (old.BookedCount >= old.Capacity)
                {
                    TempData["ErrorMessage"] = "This appointment slot is now fully booked.";
                    return RedirectToAction(nameof(Index));
                }

                // Build an updated copy — increment BookedCount, update Status if now full
                var updated = BuildUpdatedAppointment(old);
                updated.BookedCount = old.BookedCount + 1;
                if (updated.BookedCount >= updated.Capacity)
                {
                    updated.Status = "Full";
                }

                _appointmentServiceManager.EditAppointmentService(updated, old);

                TempData["SuccessMessage"] =
                    $"Your appointment for \"{old.ServiceName}\" on {old.SlotDate:MMMM d, yyyy} has been booked successfully.";

                return RedirectToAction("Details", "Appointment", new { appointmentID = appointmentSlotID });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Could not complete your booking: " + ex.Message;
                return RedirectToAction(nameof(Book), new { appointmentSlotID });
            }
        }

        // Copies all properties from source into a new AppointmentService instance so
        // the old and new objects are separate references for the manager's comparison.
        private static AppointmentService BuildUpdatedAppointment(AppointmentService src)
        {
            return new AppointmentService
            {
                AppointmentSlotID    = src.AppointmentSlotID,
                ProviderID           = src.ProviderID,
                ServiceName          = src.ServiceName,
                ServiceDescription   = src.ServiceDescription,
                SlotDate             = src.SlotDate,
                SlotTime             = src.SlotTime,
                DurationMinutes      = src.DurationMinutes,
                ServiceType          = src.ServiceType,
                Capacity             = src.Capacity,
                BookedCount          = src.BookedCount,
                Status               = src.Status,
                Active               = src.Active,
                StreetAddress        = src.StreetAddress,
                City                 = src.City,
                State                = src.State,
                ZipCode              = src.ZipCode,
                Phone                = src.Phone,
                Email                = src.Email,
                Website              = src.Website,
                ServiceSpecialties   = src.ServiceSpecialties,
                Requirements         = src.Requirements,
                BeforeInstructions   = src.BeforeInstructions,
                DuringInstructions   = src.DuringInstructions,
                AfterInstructions    = src.AfterInstructions,
                OnlineBooking        = src.OnlineBooking,
                PhoneCheckIn         = src.PhoneCheckIn,
                OnlineQueueSystem    = src.OnlineQueueSystem,
                AdvanceNotice        = src.AdvanceNotice,
                SpecialRequirements  = src.SpecialRequirements,
            };
        }
    }
}
