using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Caspian Wilson, Cursor
    /// Created: 04/17/2026
    /// Summary: MVC controller for Receiving Records pages in CommunityResourceWeb.
    /// Last Updated By: Caspian Wilson, Cursor
    /// Last Updated: 04/17/2026
    /// What Was Changed: Added attribution summary indicating this was written by Caspian Wilson and Cursor.
    /// </summary>
    public class ReceivingRecordController : Controller
    {
        private readonly IReceivingRecordManager _receivingRecordManager;
        private readonly IBatchManager _batchManager;
        private readonly IItemManager _itemManager;
        private readonly IUserManager _userManager;
        private readonly ILogger<ReceivingRecordController> _logger;


        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/17/2026
        /// Summary: Basic Constructor
        /// Last Updated By: Caspian Wilson, Cursor
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initia Creation
        /// </summary>
        public ReceivingRecordController(
            IReceivingRecordManager receivingRecordManager,
            IBatchManager batchManager,
            IItemManager itemManager,
            IUserManager userManager,
            ILogger<ReceivingRecordController> logger)
        {
            _receivingRecordManager = receivingRecordManager;
            _batchManager = batchManager;
            _itemManager = itemManager;
            _userManager = userManager;
            _logger = logger;
        }


        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/17/2026
        /// Summary: Populates Lists
        /// Last Updated By: Caspian Wilson, Cursor
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initia Creation
        /// </summary>
        private void PopulateCreateEditDropdowns()
        {
            ViewBag.PerishableBatches = _batchManager.GetAllPerishableBatches();
            ViewBag.ItemIDs = _itemManager.GetAllItemIDs();
            ViewBag.Users = _userManager.GetUsers();
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/17/2026
        /// Summary: Attempts to validate the receiving Record
        /// Last Updated By: Caspian Wilson, Cursor
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initia Creation
        /// </summary>
        private bool TryValidateReceivingRecord(ReceivingRecord model, out List<string> errors)
        {
            errors = new List<string>();

            if (string.IsNullOrWhiteSpace(model.DonorID))
                errors.Add("Donor is required.");

            if (string.IsNullOrWhiteSpace(model.ReceivingUserID))
                errors.Add("Receiver is required.");

            if (!string.IsNullOrWhiteSpace(model.DonorID) &&
                !string.IsNullOrWhiteSpace(model.ReceivingUserID) &&
                string.Equals(model.DonorID, model.ReceivingUserID, StringComparison.OrdinalIgnoreCase))
            {
                errors.Add("Donor and receiver cannot be the same user.");
            }

            if (model.DateReceived == default)
                errors.Add("Date received is required.");

            if (string.IsNullOrWhiteSpace(model.Unit))
                errors.Add("Unit is required.");

            return errors.Count == 0;
        }

        // =====================================================================
        // CRS-RR-01 — Receiving Records List
        // =====================================================================
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/17/2026
        /// Summary: Interface for Index
        /// Last Updated By: Caspian Wilson, Cursor
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initia Creation
        /// </summary>
        [HttpGet]
        public IActionResult Index(
            string recordId,
            string donorId,
            string receivingUserEmail,
            string receivingUserID,
            string sortBy = "date_desc",
            string statusFilter = "active")
        {
            var all = _receivingRecordManager.RetriveAllReceivingRecordsVM() ?? new List<ReceivingRecordVM>();
            IEnumerable<ReceivingRecordVM> records = all;

            if (string.Equals(statusFilter, "active", StringComparison.OrdinalIgnoreCase))
                records = records.Where(r => r.Active);
            else if (string.Equals(statusFilter, "inactive", StringComparison.OrdinalIgnoreCase))
                records = records.Where(r => !r.Active);

            if (!string.IsNullOrWhiteSpace(receivingUserEmail))
            {
                var q = receivingUserEmail.Trim();
                records = records.Where(r => !string.IsNullOrWhiteSpace(r.Email) &&
                                               r.Email.Contains(q, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(donorId))
                records = records.Where(r => r.DonorID == donorId);

            if (int.TryParse(recordId, out var rid))
                records = records.Where(r => r.ReceivingRecordID == rid);

            if (!string.IsNullOrWhiteSpace(receivingUserID))
                records = records.Where(r => r.ReceivingUserID == receivingUserID);

            records = sortBy switch
            {
                "id_desc" => records.OrderByDescending(r => r.ReceivingRecordID),
                _ => records.OrderByDescending(r => r.DateReceived).ThenByDescending(r => r.ReceivingRecordID)
            };

            ViewBag.RecordId = recordId;
            ViewBag.DonorId = donorId;
            ViewBag.ReceivingUserEmail = receivingUserEmail;
            ViewBag.ReceivingUserID = receivingUserID;
            ViewBag.SortBy = sortBy;
            ViewBag.StatusFilter = statusFilter;

            ViewData["Title"] = "Receiving Records";
            ViewData["ActivePage"] = "Receiving Records";

            return View("~/Views/Pages/ReceivingRecord/ReceivingRecordList.cshtml", records.ToList());
        }

        // =====================================================================
        // CRS-RR-02 — Receiver List (grouped by ReceivingUserID)
        // =====================================================================
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/17/2026
        /// Summary: Interface for ReceiverList
        /// Last Updated By: Caspian Wilson, Cursor
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initia Creation
        /// </summary>
        [HttpGet]
        public IActionResult ReceiverList(
            string searchRecordId,
            string searchEmail,
            string filterOutRecordId,
            string filterOutEmail,
            string sortBy = "record_desc")
        {
            var records = _receivingRecordManager.RetriveAllReceivingRecordsVM()
                ?.Where(r => r.Active)
                .ToList() ?? new List<ReceivingRecordVM>();

            IEnumerable<ReceiverListRowViewModel> rows = records
                .Where(r => !string.IsNullOrWhiteSpace(r.ReceivingUserID))
                .GroupBy(r => r.ReceivingUserID)
                .Select(g => new ReceiverListRowViewModel
                {
                    ReceivingUserID = g.Key!,
                    Email = g.Select(x => x.Email).FirstOrDefault(e => !string.IsNullOrWhiteSpace(e)),
                    LatestReceivingRecordID = g.Max(x => x.ReceivingRecordID)
                });

            if (int.TryParse(searchRecordId, out var searchRid))
                rows = rows.Where(r => r.LatestReceivingRecordID == searchRid);

            if (!string.IsNullOrWhiteSpace(searchEmail))
            {
                var q = searchEmail.Trim();
                rows = rows.Where(r => !string.IsNullOrWhiteSpace(r.Email) &&
                                       r.Email.Contains(q, StringComparison.OrdinalIgnoreCase));
            }

            if (int.TryParse(filterOutRecordId, out var filterRid))
                rows = rows.Where(r => r.LatestReceivingRecordID != filterRid);

            if (!string.IsNullOrWhiteSpace(filterOutEmail))
            {
                var q = filterOutEmail.Trim();
                rows = rows.Where(r => string.IsNullOrWhiteSpace(r.Email) ||
                                       !r.Email.Contains(q, StringComparison.OrdinalIgnoreCase));
            }

            rows = sortBy switch
            {
                "receiver_id" => rows.OrderBy(r => r.ReceivingUserID),
                "email" => rows.OrderBy(r => r.Email),
                _ => rows.OrderByDescending(r => r.LatestReceivingRecordID)
            };

            ViewBag.SearchRecordId = searchRecordId;
            ViewBag.SearchEmail = searchEmail;
            ViewBag.FilterOutRecordId = filterOutRecordId;
            ViewBag.FilterOutEmail = filterOutEmail;
            ViewBag.SortBy = sortBy;

            ViewData["Title"] = "Receiver List";
            ViewData["ActivePage"] = "Receiving Records";

            return View("~/Views/Pages/ReceivingRecord/ReceiverList.cshtml", rows.ToList());
        }

        // =====================================================================
        // CRS-RR-03 — Create/Edit
        // =====================================================================
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/17/2026
        /// Summary: Interface for Creation
        /// Last Updated By: Caspian Wilson, Cursor
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initia Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        public IActionResult Create()
        {
            var model = new ReceivingRecord
            {
                DateReceived = DateTime.Today,
                Notes = string.Empty,
                Unit = string.Empty,
                Active = true
            };

            PopulateCreateEditDropdowns();
            ViewData["IsEditMode"] = false;
            ViewData["Title"] = "Create Receiving Record";
            ViewData["ActivePage"] = "Receiving Records";

            return View("~/Views/Pages/ReceivingRecord/CreateEditReceivingRecord.cshtml", model);
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/17/2026
        /// Summary: Interface for Edit
        /// Last Updated By: Caspian Wilson, Cursor
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initia Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        public IActionResult Edit(int id)
        {
            try
            {
                var record = _receivingRecordManager.RetriveReceivingRecord(id);
                if (record == null)
                {
                    TempData["ErrorMessage"] = "Receiving record not found.";
                    return RedirectToAction(nameof(Index));
                }

                PopulateCreateEditDropdowns();
                ViewData["IsEditMode"] = true;
                ViewData["Title"] = $"Edit Receiving Record #{id}";
                ViewData["ActivePage"] = "Receiving Records";

                return View("~/Views/Pages/ReceivingRecord/CreateEditReceivingRecord.cshtml", record);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading receiving record {Id}", id);
                TempData["ErrorMessage"] = "Unable to load receiving record.";
                return RedirectToAction(nameof(Index));
            }
        }
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/17/2026
        /// Summary: Interface for ViewRecord
        /// Last Updated By: Caspian Wilson, Cursor
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initia Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        public IActionResult ViewRecord(int id)
        {
            try
            {
                var record = _receivingRecordManager.RetriveReceivingRecord(id);
                if (record == null)
                {
                    TempData["ErrorMessage"] = "Receiving record not found.";
                    return RedirectToAction(nameof(Index));
                }

                PopulateCreateEditDropdowns();
                ViewData["IsEditMode"] = false;
                ViewData["IsViewMode"] = true;
                ViewData["Title"] = $"View Receiving Record #{id}";
                ViewData["ActivePage"] = "Receiving Records";

                return View("~/Views/Pages/ReceivingRecord/CreateEditReceivingRecord.cshtml", record);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading receiving record {Id} for view", id);
                TempData["ErrorMessage"] = "Unable to load receiving record.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/17/2026
        /// Summary: Interface for Create that Accepts a Record
        /// Last Updated By: Caspian Wilson, Cursor
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initia Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ReceivingRecord model)
        {
            PopulateCreateEditDropdowns();
            ViewData["IsEditMode"] = false;
            ViewData["Title"] = "Create Receiving Record";
            ViewData["ActivePage"] = "Receiving Records";

            if (!TryValidateReceivingRecord(model, out var errors))
            {
                foreach (var err in errors)
                    ModelState.AddModelError(string.Empty, err);

                return View("~/Views/Pages/ReceivingRecord/CreateEditReceivingRecord.cshtml", model);
            }

            try
            {
                var success = _receivingRecordManager.AddReceivingRecord(
                    model.PerishableBatchID,
                    model.ItemID,
                    model.ReceivingUserID!,
                    model.DonorID!,
                    model.DateReceived,
                    model.Notes ?? string.Empty,
                    model.Unit!, 
                    model.Category);

                TempData["SuccessMessage"] = success
                    ? "Receiving record created successfully."
                    : "Unable to create receiving record (possible duplicate).";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating receiving record");
                TempData["ErrorMessage"] = $"Unable to create receiving record: {ex.Message}";
                return View("~/Views/Pages/ReceivingRecord/CreateEditReceivingRecord.cshtml", model);
            }
        }
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/17/2026
        /// Summary: Interface for Edit that Accepts a Record
        /// Last Updated By: Caspian Wilson, Cursor
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initia Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ReceivingRecord model)
        {
            PopulateCreateEditDropdowns();
            ViewData["IsEditMode"] = true;
            ViewData["Title"] = $"Edit Receiving Record #{model.ReceivingRecordID}";
            ViewData["ActivePage"] = "Receiving Records";

            if (!TryValidateReceivingRecord(model, out var errors))
            {
                foreach (var err in errors)
                    ModelState.AddModelError(string.Empty, err);

                return View("~/Views/Pages/ReceivingRecord/CreateEditReceivingRecord.cshtml", model);
            }

            try
            {
                _receivingRecordManager.EditReceivingRecord(
                    model.ReceivingRecordID,
                    model.PerishableBatchID,
                    model.ItemID,
                    model.ReceivingUserID!,
                    model.DonorID!,
                    model.DateReceived,
                    model.Notes ?? string.Empty,
                    model.Unit!,
                    model.Category);

                TempData["SuccessMessage"] = "Receiving record updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error editing receiving record {Id}", model.ReceivingRecordID);
                TempData["ErrorMessage"] = $"Unable to update receiving record: {ex.Message}";
                return View("~/Views/Pages/ReceivingRecord/CreateEditReceivingRecord.cshtml", model);
            }
        }

        // =====================================================================
        // CRS-RR-04 — Deactivate/Reactivate
        // =====================================================================
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/17/2026
        /// Summary: Interface for Deactivation
        /// Last Updated By: Caspian Wilson, Cursor
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initia Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public IActionResult Deactivate(int id)
        {
            try
            {
                _receivingRecordManager.ToggleReceivingRecord(id, active: false);
                TempData["SuccessMessage"] = "Receiving record deactivated.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating receiving record {Id}", id);
                TempData["ErrorMessage"] = $"Unable to deactivate record: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/17/2026
        /// Summary: Interface for Reactivating
        /// Last Updated By: Caspian Wilson, Cursor
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initia Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public IActionResult Reactivate(int id)
        {
            try
            {
                _receivingRecordManager.ToggleReceivingRecord(id, active: true);
                TempData["SuccessMessage"] = "Receiving record reactivated.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reactivating receiving record {Id}", id);
                TempData["ErrorMessage"] = $"Unable to reactivate record: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

