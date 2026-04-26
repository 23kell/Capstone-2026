// Creator:        Mouftaou Orou Dramani
// Created:        04/22/2026
// Summary:        MVC controller for the My Requests feature. Allows authenticated
//                 users to view, create, and cancel their own submitted requests.
//                 Relies on IRequestManager from the logic layer.

using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    [Authorize]
    public class MyRequestsController : Controller
    {
        private readonly IRequestManager _requestManager;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Injects the request manager via constructor DI.
        /// </summary>
        public MyRequestsController(IRequestManager requestManager)
        {
            _requestManager = requestManager;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Displays all requests submitted by the current user.
        ///          Supports optional status filter (active=true/false).
        /// </summary>
        [HttpGet]
        public IActionResult Index(bool? active)
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            try
            {
                List<Request> requests;
                if (active.HasValue)
                {
                    requests = _requestManager.GetRequestsByUserAndStatus(userID, active.Value);
                    ViewBag.ActiveFilter = active.Value;
                }
                else
                {
                    requests = _requestManager.GetRequestsByUser(userID);
                }
                return View("~/Views/Pages/MyRequests/Index.cshtml", requests);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Could not load your requests. Please try again.";
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Shows the full details of a single request belonging to the current user.
        /// </summary>
        [HttpGet]
        public IActionResult Details(int id)
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            try
            {
                var request = _requestManager.GetRequestDetails(id);
                if (request == null)
                {
                    TempData["ErrorMessage"] = "Request not found.";
                    return RedirectToAction(nameof(Index));
                }
                if (request.UserID != userID && !User.IsInRole("Admin"))
                {
                    TempData["ErrorMessage"] = "You do not have access to that request.";
                    return RedirectToAction(nameof(Index));
                }
                return View("~/Views/Pages/MyRequests/Details.cshtml", request);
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
        /// Summary: Renders the create-request form.
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            return View("~/Views/Pages/MyRequests/Create.cshtml", new Request());
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Processes the new request form. Sets the UserID from the session
        ///          and marks the request active before persisting it.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Request request)
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            request.UserID = userID;
            request.Active = true;

            // Use the full type name — inside a Controller, bare "Request" resolves to
            // HttpRequest (the controller property), not DataDomain.Request.
            ModelState.Remove(nameof(DataDomain.Request.UserID));

            if (!ModelState.IsValid)
            {
                return View("~/Views/Pages/MyRequests/Create.cshtml", request);
            }

            try
            {
                int newID = _requestManager.CreateRequest(request);
                TempData["SuccessMessage"] = $"Request #{newID} submitted successfully. A volunteer will be in touch soon.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View("~/Views/Pages/MyRequests/Create.cshtml", request);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Cancels an active request after validating ownership and receiving
        ///          a non-empty cancellation reason from the submitted form.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int id, string cancellationReason)
        {
            if (string.IsNullOrWhiteSpace(cancellationReason))
            {
                TempData["ErrorMessage"] = "A cancellation reason is required.";
                return RedirectToAction(nameof(Details), new { id });
            }

            try
            {
                bool success = _requestManager.CancelRequest(id, cancellationReason.Trim());
                TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                    success ? "Request cancelled successfully." : "The request could not be cancelled.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
