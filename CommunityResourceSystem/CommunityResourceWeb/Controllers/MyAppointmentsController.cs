// Creator:        Mouftaou Orou Dramani
// Created:        04/23/2026
// Summary:        MVC controller for SR-UC-22 (Cancel an Appointment) and SR-UC-23
//                 (View Upcoming Appointment Details). Requires authentication.
//                 Index lists the authenticated user's upcoming confirmed appointments.
//                 Details shows the full detail for a single booking. Cancel (GET)
//                 shows a confirmation form; Cancel (POST) calls CancelAppointment and
//                 redirects back to the list.
// Last Updated By: Mouftaou Orou Dramani
// Last Updated:   04/23/2026
// What Was Changed: Initial Creation

using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    [Authorize]
    public class MyAppointmentsController : Controller
    {
        private readonly IAppointmentManager _appointmentManager;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Injects the appointment manager for upcoming list and cancel operations.
        /// </summary>
        public MyAppointmentsController(IAppointmentManager appointmentManager)
        {
            _appointmentManager = appointmentManager;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Displays the authenticated user's upcoming confirmed appointments (SR-UC-23).
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            string userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            try
            {
                List<AppointmentSlotVM> appointments =
                    _appointmentManager.GetUpcomingAppointmentsByUserID(userID);

                ViewData["ActivePage"] = "MyAppointments";
                return View("~/Views/Pages/MyAppointments/Index.cshtml", appointments);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Could not load your appointments: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Shows full details for a single upcoming appointment (SR-UC-23).
        ///          Redirects back to Index if the booking does not belong to the user
        ///          or is not upcoming.
        /// </summary>
        [HttpGet]
        public IActionResult Details(int bookingID)
        {
            string userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            try
            {
                List<AppointmentSlotVM> appointments =
                    _appointmentManager.GetUpcomingAppointmentsByUserID(userID);

                AppointmentSlotVM? appointment =
                    appointments.FirstOrDefault(a => a.BookingID == bookingID);

                if (appointment == null)
                {
                    TempData["ErrorMessage"] = "Appointment not found or is no longer upcoming.";
                    return RedirectToAction(nameof(Index));
                }

                ViewData["ActivePage"] = "MyAppointments";
                return View("~/Views/Pages/MyAppointments/Details.cshtml", appointment);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Could not load appointment details: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Shows the cancellation confirmation form for a specific booking (SR-UC-22).
        ///          Only the booking owner can reach this page — ownership is verified by
        ///          pulling from the user's own upcoming appointments list.
        /// </summary>
        [HttpGet]
        public IActionResult Cancel(int bookingID)
        {
            string userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            try
            {
                List<AppointmentSlotVM> appointments =
                    _appointmentManager.GetUpcomingAppointmentsByUserID(userID);

                AppointmentSlotVM? appointment =
                    appointments.FirstOrDefault(a => a.BookingID == bookingID);

                if (appointment == null)
                {
                    TempData["ErrorMessage"] = "Appointment not found or is no longer upcoming.";
                    return RedirectToAction(nameof(Index));
                }

                ViewData["ActivePage"] = "MyAppointments";
                return View("~/Views/Pages/MyAppointments/Cancel.cshtml", appointment);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Could not load the appointment: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Processes the cancellation request (SR-UC-22). Calls
        ///          IAppointmentManager.CancelAppointment with the booking ID, the
        ///          authenticated user's ID, and an optional cancel reason. Redirects to
        ///          Index on success with a flash message.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int bookingID, string? cancelReason)
        {
            string userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            try
            {
                _appointmentManager.CancelAppointment(bookingID, userID, cancelReason);

                TempData["SuccessMessage"] = "Your appointment has been cancelled successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Could not cancel the appointment: " + ex.Message;
                return RedirectToAction(nameof(Cancel), new { bookingID });
            }
        }
    }
}
