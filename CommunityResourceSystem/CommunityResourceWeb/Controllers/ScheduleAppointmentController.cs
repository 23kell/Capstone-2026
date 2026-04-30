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
// Last Updated By: Edward McKeown
// Last Updated:   04/27/2026
// What Was Changed: Injected IUserManager into constructor. Book GET now fetches the
//                   logged-in user's profile and passes GivenName+FamilyName, PhoneNumber,
//                   and Email to the view via ViewBag so the booking form pre-fills.
//                   Registered IUserManager/UserManager in Program.cs required.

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
        private readonly IUserManager _userManager;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Injects the appointment service manager and appointment manager via DI.
        /// Last Updated By: Edward McKeown
        /// Last Updated:   04/27/2026
        /// What Was Changed: Added IUserManager injection for user contact pre-fill on
        ///                   the booking confirmation page.
        /// </summary>
        public ScheduleAppointmentController(
            IAppointmentServiceManager appointmentServiceManager,
            IAppointmentManager appointmentManager,
            IUserManager userManager)
        {
            _appointmentServiceManager = appointmentServiceManager;
            _appointmentManager = appointmentManager;
            _userManager = userManager;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Shows a paginated list of all available appointment slots so a user
        ///          can find and book one. Accepts optional providerID and serviceType
        ///          filters that come from the service provider detail page URL.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated:   04/24/2026
        /// What Was Changed: Initial Creation.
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
        ///          Fetches the logged-in user's profile and passes contact info to
        ///          ViewBag so the form fields are pre-filled on load.
        /// Last Updated By: Edward McKeown
        /// Last Updated:   04/27/2026
        /// What Was Changed: Added user profile fetch via IUserManager and set
        ///                   ViewBag.ContactName, ViewBag.PhoneNumber, ViewBag.Email
        ///                   so Book.cshtml can pre-fill the contact form fields.
        ///                   Falls back to empty strings if the profile cannot be loaded
        ///                   so the page still renders and the user can type manually.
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

                // Pre-fill contact info from the logged-in user's profile
                string userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
                try
                {
                    var user = _userManager.GetUser(userID);
                    ViewBag.ContactName = $"{user.GivenName ?? ""} {user.FamilyName ?? ""}".Trim();
                    ViewBag.PhoneNumber = user.PhoneNumber ?? "";
                    ViewBag.Email = user.Email ?? "";
                }
                catch
                {
                    // Profile fetch failed — form will be blank; user types manually
                    ViewBag.ContactName = "";
                    ViewBag.PhoneNumber = "";
                    ViewBag.Email = "";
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
        /// Last Updated:   04/24/2026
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