// Creator:        Cooper Wilson
// Created:        04/17/2026
// Summary:        Initial Creation
// Last Updated By: Edward McKeown
// Last Updated:   04/22/2026
// What Was Changed: MVC Controller for UC-GRP-39 (Create a Donation Request).
//                 Handles Create GET (blank form) and Create POST (submit).
//                 On POST: (1) creates a PickupDeliveryDetail record using the
//                 address from the form, (2) creates the DonationRequest header
//                 referencing that new ID, (3) inserts each line item.
//                 Views live in Views/Pages/DonationRequest/.

using System.Security.Claims;
using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 04/17/2026
    /// Summary: The controller for donation requests
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 04/05/2026
    /// Summary: MVC Controller for the Create Donation Request feature
    ///          (UC-GRP-39). Requires authentication — any logged-in user
    ///          (individual / recipient) may submit a request.
    ///          Views live in Views/Pages/DonationRequest/.
    /// </summary>
    public class DonationRequestController : Controller
    {
        private readonly IDonationRequestManager _donationRequestManager;
        private readonly ILogger<DonationRequestController> _logger;

        public DonationRequestController(
            IDonationRequestManager donationRequestManager,
            ILogger<DonationRequestController> logger)
        {
            _donationRequestManager = donationRequestManager;
            _logger = logger;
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
                donationRequests = _donationRequestManager.GetUserDonationRequests(userID) ?? new List<DonationRequest>();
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
                DonationRequest donationRequest = _donationRequestManager.GetDonationRequestByID(donationRequestID) ?? new DonationRequest();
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
                    DonationRequest oldDonationRequest = _donationRequestManager.GetDonationRequestByID(donationRequest.DonationRequestID);

                    _donationRequestManager.DeleteDonationRequestLines(oldDonationRequest.RequestLines);

                    // Insert each pending line item as the new donation request lines
                    foreach (DonationRequestLine line in donationRequest.RequestLines)
                    {
                        _donationRequestManager.InsertDonationRequestLine(
                            oldDonationRequest.DonationRequestID,
                            line.ItemID,
                            line.Quantity,
                            line.Perishable,
                            "Pending"
                        );
                    }

                    bool updated = _donationRequestManager.UpdateDonationRequest(donationRequest, oldDonationRequest);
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
                bool cancelled = _donationRequestManager.CancelDonationRequestByID(id);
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
		
		// =====================================================================
        // UC-GRP-39  —  Create: GET (blank form)
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: GET — Returns the blank Create Donation Request form.
        ///          Route: /DonationRequest/Create
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            return View("~/Views/Pages/DonationRequest/Create.cshtml",
                new DonationRequestCreateViewModel());
        }

        // =====================================================================
        // UC-GRP-39  —  Create: POST (submit form)
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: POST — Parses the raw line-item string from the hidden
        ///          field, validates the model, then:
        ///          1. Calls InsertPickupDeliveryDetail with the address fields.
        ///          2. Calls InsertDonationRequest referencing the new detail ID.
        ///          3. Calls InsertDonationRequestLine for each parsed line item.
        ///          On success redirects to the Confirmation action.
        ///          On failure redisplays the form with model errors.
        ///          Route: POST /DonationRequest/Create
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DonationRequestCreateViewModel vm)
        {
            // Parse the hidden line-items field before model validation so
            // we can report an error if the list is empty.
            var lineItems = ParseLineItems(vm.LineItemsRaw);

            if (lineItems.Count == 0)
            {
                ModelState.AddModelError("LineItemsRaw",
                    "At least one item is required.");
            }

            if (!ModelState.IsValid)
            {
                vm.LineItems = lineItems;
                return View("~/Views/Pages/DonationRequest/Create.cshtml", vm);
            }

            string userID = User.FindFirstValue(ClaimTypes.NameIdentifier)
                            ?? string.Empty;

            try
            {
                // Step 1: create the PickupDeliveryDetail row first.
                int pickupDeliveryDetailID = _donationRequestManager.InsertPickupDeliveryDetail(
                    userID,
                    vm.StreetAddress.Trim(),
                    vm.City.Trim(),
                    vm.State.Trim(),
                    vm.ZipCode.Trim(),
                    vm.SpecialInstruction?.Trim() ?? string.Empty
                );

                // Step 2: insert the DonationRequest header.
                int newRequestID = _donationRequestManager.InsertDonationRequest(
                    userID,
                    vm.StreetAddress.Trim(),
                    vm.City.Trim(),
                    vm.State.Trim(),
                    vm.ZipCode.Trim(),
                    "Pending",
                    pickupDeliveryDetailID
                );

                // Step 3: insert each line item.
                foreach (var line in lineItems)
                {
                    _donationRequestManager.InsertDonationRequestLine(
                        newRequestID,
                        line.ItemID.Trim(),
                        line.Quantity,
                        line.Perishable,
                        "Pending"
                    );
                }

                return RedirectToAction(nameof(Confirmation), new
                {
                    id = newRequestID,
                    streetAddress = vm.StreetAddress,
                    city = vm.City,
                    state = vm.State,
                    zipCode = vm.ZipCode,
                    lineItemCount = lineItems.Count
                });
            }
            catch (ApplicationException ex)
            {
                _logger.LogWarning(ex, "Business rule violation creating donation request.");
                ModelState.AddModelError(string.Empty, ex.Message);
                vm.LineItems = lineItems;
                return View("~/Views/Pages/DonationRequest/Create.cshtml", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating donation request.");
                ModelState.AddModelError(string.Empty,
                    "An unexpected error occurred. Please try again.");
                vm.LineItems = lineItems;
                return View("~/Views/Pages/DonationRequest/Create.cshtml", vm);
            }
        }

        // =====================================================================
        // Confirmation (GET — after successful submission)
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: GET — Displays a confirmation summary after a successful
        ///          donation request submission.
        ///          Route: /DonationRequest/Confirmation
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpGet]
        public IActionResult Confirmation(int id, string streetAddress, string city,
            string state, string zipCode, int lineItemCount)
        {
            var vm = new DonationRequestConfirmationViewModel
            {
                DonationRequestID = id,
                StreetAddress = streetAddress,
                City = city,
                State = state,
                ZipCode = zipCode,
                LineItemCount = lineItemCount
            };

            return View("~/Views/Pages/DonationRequest/Confirmation.cshtml", vm);
        }

        // =====================================================================
        // Private helpers
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Parses the hidden LineItemsRaw field. Each entry is
        ///          pipe-delimited: "ItemID|Quantity|Perishable".
        ///          Entries that cannot be parsed are silently skipped.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private List<DonationRequestLineInput> ParseLineItems(string raw)
        {
            var result = new List<DonationRequestLineInput>();

            if (string.IsNullOrWhiteSpace(raw))
            {
                return result;
            }

            foreach (string entry in raw.Split(',',
                System.StringSplitOptions.RemoveEmptyEntries))
            {
                string[] parts = entry.Trim().Split('|');

                if (parts.Length < 3)
                {
                    continue;
                }

                if (!int.TryParse(parts[1], out int qty) || qty < 1)
                {
                    continue;
                }

                bool.TryParse(parts[2], out bool perishable);

                result.Add(new DonationRequestLineInput
                {
                    ItemID = parts[0].Trim(),
                    Quantity = qty,
                    Perishable = perishable
                });
            }

            return result;
        }
    }
}
