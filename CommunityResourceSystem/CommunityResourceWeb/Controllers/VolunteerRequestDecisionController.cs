// Creator:        Mouftaou Orou Dramani
// Created:        04/22/2026
// Summary:        MVC controller for the Volunteer Request Decisions feature. Allows
//                 volunteers (and admins) to browse all open requests and accept or
//                 decline them. Delegates business logic to IRequestManager and
//                 IRequestDecisionManager.

using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    [Authorize(Roles = "Admin,Volunteer")]
    public class VolunteerRequestDecisionController : Controller
    {
        private readonly IRequestManager _requestManager;
        private readonly IRequestDecisionManager _requestDecisionManager;
        private readonly IVolunteerManager _volunteerManager;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Injects all three required managers via DI.
        /// </summary>
        public VolunteerRequestDecisionController(
            IRequestManager requestManager,
            IRequestDecisionManager requestDecisionManager,
            IVolunteerManager volunteerManager)
        {
            _requestManager = requestManager;
            _requestDecisionManager = requestDecisionManager;
            _volunteerManager = volunteerManager;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Lists open requests the current volunteer has not yet responded to.
        ///          Resolves the volunteer from the logged-in user's claims; if the user
        ///          has no volunteer profile (e.g. admin), falls back to all active requests
        ///          so the page always loads. When a volunteer is resolved, per-volunteer
        ///          filtering hides accepted (status flip) and declined (NOT EXISTS on
        ///          VolunteerRequestResponse) requests via inline SQL in the DAL.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Removed redirect-to-Home on volunteer lookup failure;
        ///                   falls back to GetAllActiveRequests so the page always loads.
        ///                   SelectOpenRequestsForVolunteer now uses inline SQL so no
        ///                   batch re-run is required.
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            try
            {
                Volunteer? volunteer = null;
                try { volunteer = _volunteerManager.GetVolunteerByUserID(userID); }
                catch { }

                var requests = volunteer != null
                    ? _requestManager.GetOpenRequestsForVolunteer(volunteer.VolunteerID)
                    : _requestManager.GetAllActiveRequests();

                return View("~/Views/Pages/VolunteerRequestDecision/Index.cshtml", requests);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Could not load open requests. Please try again.";
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Shows the full details of a single open request with Accept and Decline options.
        /// </summary>
        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                var request = _requestManager.GetRequestDetails(id);
                if (request == null)
                {
                    TempData["ErrorMessage"] = "Request not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View("~/Views/Pages/VolunteerRequestDecision/Details.cshtml", request);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Could not load the request details.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Accepts the given request for the current volunteer. Resolves the
        ///          VolunteerID from the session user, then calls AcceptRequest on the
        ///          decision manager with any optional notes from the form.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Accept(int id, string? notes)
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            try
            {
                Volunteer? volunteer = null;
                try { volunteer = _volunteerManager.GetVolunteerByUserID(userID); }
                catch { }

                if (volunteer == null)
                {
                    TempData["ErrorMessage"] = "A volunteer profile is required to accept requests.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                bool accepted = _requestDecisionManager.AcceptRequest(id, volunteer.VolunteerID, null, notes);
                TempData[accepted ? "SuccessMessage" : "ErrorMessage"] =
                    accepted ? "Request accepted successfully." : "The request could not be accepted.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Declines the given request for the current volunteer. Resolves the
        ///          VolunteerID from the session user, then calls DeclineRequest on the
        ///          decision manager with any optional notes from the form.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Decline(int id, string? notes)
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            try
            {
                Volunteer? volunteer = null;
                try { volunteer = _volunteerManager.GetVolunteerByUserID(userID); }
                catch { }

                if (volunteer == null)
                {
                    TempData["ErrorMessage"] = "A volunteer profile is required to decline requests.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                bool declined = _requestDecisionManager.DeclineRequest(id, volunteer.VolunteerID, notes);
                TempData[declined ? "SuccessMessage" : "ErrorMessage"] =
                    declined ? "Request declined." : "The request could not be declined.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id });
            }
        }
    }
}
