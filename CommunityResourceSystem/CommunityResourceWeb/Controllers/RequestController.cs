using LogicLayerInterfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using DataDomain;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Celeste Brammer
    /// Created: 03/24/2026
    /// Summary: Controller for handling Request objects
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 04/23/2026
    /// What Was Changed: Added logger for inner exception messages instead of showing them to the user
    /// </summary>
    [Authorize]
    public class RequestController : Controller
    {
        IRequestManager _requestManager;
        IVolunteerManager _volunteerManager;
        ILogger<RequestController> _logger;

        public RequestController(IRequestManager requestManager, IVolunteerManager volunteerManager, ILogger<RequestController> logger)
        {
            _requestManager = requestManager;
            _volunteerManager = volunteerManager;
            _logger = logger;
        }

        /// <summary>
        /// Creator: Lawosn Brandenburg
        /// Created: 04/13/2026
        /// Summary: Shows a list of all active requests, meant for use by a volunteer coordinator.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 04/13/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Volunteer,Coordinator")]
        public IActionResult ViewAllRequests()
        {
            List<RequestVM> requests;

            try
            {
                requests = _requestManager.GetListOfActiveRequests();
            }
            catch (Exception ex)
            {

                // ViewBag.Exception = ex;
                _logger.LogError(ex, "Error loading volunteer requests");
                ViewBag.Controller = "Request";
                ViewBag.Action = "ViewAllRequests";
                ViewBag.LinkText = "Return to Index";
                return RedirectToAction("Error", "Home");
            }

            return View("~/Views/Pages/Request/ViewAllRequests.cshtml", requests);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/24/2026
        /// Summary: Shows a list of requests a user has accepted
        ///          Route of request/acceptedrequest
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/24/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Volunteer")]
        public ActionResult AcceptedRequests()
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            try
            {
                var volunteer = _volunteerManager.GetVolunteerByUserID(userID);
                List<Request> requests = new List<Request>();
                if (volunteer != null)
                {
                    requests = _requestManager.GetRequestsByVolunteerID(volunteer.VolunteerID);
                }
                return View("~/Views/Pages/Request/AcceptedRequests.cshtml", requests);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Could not retrieve your accepted requests.";
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/26/2026
        /// Summary: Shows a filtered list based on search term
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Volunteer")]
        public ActionResult SearchAcceptedRequests(string searchText)
        {
            if (searchText.IsNullOrEmpty())
            {
                return RedirectToAction(nameof(AcceptedRequests));
            }
            var search = searchText.ToLower();
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            try
            {
                var volunteer = _volunteerManager.GetVolunteerByUserID(userID);
                List<Request> requests = new List<Request>();
                if (volunteer != null)
                {
                    requests = _requestManager.GetRequestsByVolunteerID(volunteer.VolunteerID);
                }
                var filteredRequests = requests.Where(r =>
                    (r.RequestDescription ?? "").ToLower().Contains(search) ||
                    (r.RequestTypeID ?? "").ToLower().Contains(search) ||
                    (r.StartAddress ?? "").ToLower().Contains(search)
                ).ToList();
                ViewBag.SearchText = searchText;
                return View("~/Views/Pages/Request/AcceptedRequests.cshtml", filteredRequests);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Could not retrieve your accepted requests.";
                return RedirectToAction("Index", "Home");
            }
        }


        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/24/2026
        /// Summary: Shows details of a user's accepted request
        ///          Route of request/acceptedrequestdetails/{requestId}
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/24/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Volunteer")]
        public ActionResult AcceptedRequestDetails(int id)
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            try
            {
                var request = _requestManager.GetRequestDetails(id);
                var volunteer = _volunteerManager.GetVolunteerByUserID(userID);
                // if user has not accepted this request, kick them back to the list
                if (request.VolunteerID != volunteer.VolunteerID)
                {
                    return RedirectToAction(nameof(AcceptedRequests));
                }
                return View("~/Views/Pages/Request/AcceptedRequestDetails.cshtml", request);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to get the request details";
                return RedirectToAction("AcceptedRequests");
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/24/2026
        /// Summary: Retracts a user's signup and sends them to the
        ///          AcceptedRequests controller
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/24/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Volunteer")]
        public ActionResult RetractSignup(int id)
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            try
            {
                var request = _requestManager.GetRequestDetails(id);
                var volunteer = _volunteerManager.GetVolunteerByUserID(userID);
                // if user has not accepted this request, don't let them cancel it
                if (request.VolunteerID != volunteer.VolunteerID)
                {
                    return RedirectToAction(nameof(AcceptedRequests));
                }

                if (_requestManager.CancelRequestSignup(id))
                {
                    TempData["SuccessMessage"] = "Successfully retracted your request assignment!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to retract your request assignment";
                }
                return RedirectToAction(nameof(AcceptedRequests));

            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to retract your request assignment";
                return RedirectToAction("AcceptedRequests");
            }
        }
    }
}
