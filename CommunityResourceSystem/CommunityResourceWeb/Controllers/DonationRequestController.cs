using System.Security.Claims;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 04/17/2026
    /// Summary: The controller for donation requests
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 04/17/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationRequestController : Controller
    {
        private IDonationRequestManager _requestManager;
        public DonationRequestController(IDonationRequestManager donationRequestManager)
        {
            _requestManager = donationRequestManager;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Shows a user the list of their active donation requests
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpGet]
        public ActionResult Index()
        {
            List<DonationRequest> donationRequests = new List<DonationRequest>();
            try
            {
                var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                donationRequests = _requestManager.GetUserDonationRequests(userID) ?? new List<DonationRequest>();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to load donation requests. Please try again later.\r" + ex.Message;
                return View("~/Views/Pages/DonationRequest/Index.cshtml", donationRequests);
            }
            return View("~/Views/Pages/DonationRequest/Index.cshtml", donationRequests);
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Displays the page for editing a donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ActionResult Edit(int donationRequestID)
        {
            try
            {
                DonationRequest donationRequest = _requestManager.GetDonationRequestByID(donationRequestID) ?? new DonationRequest();
                return View("~/Views/Pages/DonationRequest/Edit.cshtml", donationRequest);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to edit request, please try again later.\r" + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Validates any edits made by the user and then updates
        ///          the donation request and its line items
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, DonationRequest donationRequest)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View("~/Views/Pages/DonationRequest/Edit.cshtml", donationRequest);
                }
                else
                {
                    DonationRequest oldDonationRequest = _requestManager.GetDonationRequestByID(donationRequest.DonationRequestID);

                    _requestManager.DeleteDonationRequestLines(oldDonationRequest.RequestLines);

                    // Insert each pending line item as the new donation request lines
                    foreach (DonationRequestLine line in donationRequest.RequestLines)
                    {
                        _requestManager.InsertDonationRequestLine(
                            oldDonationRequest.DonationRequestID,
                            line.ItemID,
                            line.Quantity,
                            line.Perishable,
                            "Pending"
                        );
                    }

                    bool updated = _requestManager.UpdateDonationRequest(donationRequest, oldDonationRequest);
                    if (!updated)
                    {
                        TempData["ErrorMessage"] = "Donation request failed to update. Please try again later";
                    }
                    return RedirectToAction(nameof(Index));
                }
            }
            catch
            {
                return View();
            }
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Cancels a users donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cancel(int id)
        {
            try
            {
                bool cancelled = _requestManager.CancelDonationRequestByID(id);
                if (cancelled)
                {
                    TempData["SuccessMessage"] = "Successfully cancelled request!";

                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to cancel request, please try again later.";
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to cancel request, please try again later.\r" + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
