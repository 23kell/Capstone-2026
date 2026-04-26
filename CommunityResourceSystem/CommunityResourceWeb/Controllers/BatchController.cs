using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-04-13
    /// Summary: Controller for Perishable Batches
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-13
    /// What Was Changed: Inital Creation
    /// </summary>
    public class BatchController : Controller
    {
        IBatchManager _batchManager;
        IPerishableLocationManager _locationManager;
        ILogger<BatchController> _logger;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: Constuctor used for dependency injection
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Inital Creation
        /// </summary>
        public BatchController(IBatchManager batchManager, IPerishableLocationManager locationManager,
            ILogger<BatchController> logger)
        {
            _batchManager = batchManager;
            _locationManager = locationManager;
            _logger = logger;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-17
        /// Summary: GET method for the list view.
        ///          With filter options for ItemType, ExpirationDate,
        ///          and DateObtained.
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-147
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles= "Admin,Staff")]
        public ActionResult Index(string itemType, string expirationDate = "descending",
                                  string obtainedDate = "descending")
        {
            IEnumerable<PerishableBatch> batches = new List<PerishableBatch>();
            try
            {
                // Load the all batches and Item Types
                batches = _batchManager.GetAllPerishableBatches();
                ViewBag.ItemTypes = _batchManager.GetPerishableItemTypeIDs();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting perishable batches.");
                TempData["ErrorMessage"] = $"Failed to get a list of perishable batches.";
                return RedirectToAction("Index", "Home");
            }

            ViewBag.ItemType = itemType;
            ViewBag.ExpirationDate = expirationDate;
            ViewBag.ObtainedDate = obtainedDate;


            if (!string.IsNullOrWhiteSpace(itemType))
            {
                batches = batches.Where(b => b.PerishableItemTypeID.Equals(itemType));
            }

            // Apply the expiration date filter
            if (expirationDate == "ascending")
            {
                batches = batches.OrderBy(b => b.ExpirationDate).ThenBy(b => b.PerishableItemTypeID);
            }
            else
            {
                batches = batches.OrderByDescending(b => b.ExpirationDate).ThenBy(b => b.PerishableItemTypeID);
            }

            // Apply the date obtained filter
            if (obtainedDate == "ascending")
            {
                batches = batches.OrderBy(b => b.DateObtained).ThenBy(b => b.PerishableItemTypeID);
            }
            else
            {
                batches = batches.OrderByDescending(b => b.DateObtained).ThenBy(b => b.PerishableItemTypeID);
            }

            return View("~/Views/Pages/Batch/Index.cshtml", batches);
        }


        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-13
        /// Summary: GET method for details view for a PerishableBatch
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-13
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Staff")]
        public ActionResult Details(int id)
        {
            try
            {
                PerishableBatchVM vm = _batchManager.GetPerishableBatchByID(id);

                if (vm.PerishableItemTypeImage != null)
                {
                    var base64 = Convert.ToBase64String(vm.PerishableItemTypeImage);
                    ViewBag.ItemTypeImageSrc = String.Format("data:image;base64,{0}", base64);
                }
                if (vm.NuritionLabelImage != null)
                {
                    var base64 = Convert.ToBase64String(vm.NuritionLabelImage);
                    ViewBag.NutritionLabelSrc = string.Format("data:image;base64,{0}", base64);
                }

                return View("~/Views/Pages/Batch/Details.cshtml", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting perishable batch by id.");
                TempData["ErrorMessage"] = $"Failed to get perishable batch {id} details";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-14
        /// Summary: GET method for the create page.
        ///          Also loads select box options.
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-14
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Staff")]
        public ActionResult Create()
        {
            try
            {
                BatchFormViewModel vm = new BatchFormViewModel();
                LoadFormSelectOptions(vm);
                return View("~/Views/Pages/Batch/Create.cshtml",vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading select boxes for create a perishable batch.");
                TempData["ErrorMessage"] = $"Failed to load create perishable batch page";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-14
        /// Summary: POST method for the create page.
        ///          Attempts to create the new Perishable Batch and add it to the database.
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-14
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Staff")]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BatchFormViewModel formBatch)
        {           
            // Removes the two lists from the ModelState
            // required for ModelState to pass validation
            ModelState.Remove("ItemTypeIDs");
            ModelState.Remove("LocationIDs");

            try
            {
                LoadFormSelectOptions(formBatch);

                if (!ModelState.IsValid)
                {
                    return View("~/Views/Pages/Batch/Create.cshtml", formBatch);
                }

                var newID = _batchManager.AddPerishableBatch(formBatch.Batch);
                return RedirectToAction(nameof(Details), new {id = newID});
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error creating perishable batch.");
                TempData["ErrorMessage"] = $"Failed to create your perishable batch";
                return View("~/Views/Pages/Batch/Create.cshtml", formBatch);
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-14
        /// Summary: GET method for the edit page. Loads the Model from the id
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-14
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Staff")]
        public ActionResult Edit(int id)
        {
            try
            {
                BatchFormViewModel model = new BatchFormViewModel();
                model.Batch = _batchManager.GetPerishableBatchByID(id);
                LoadFormSelectOptions(model);
                return View("~/Views/Pages/Batch/Edit.cshtml", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading edit a perishable batch.");
                TempData["ErrorMessage"] = $"Failed to get perishable batch {id} for an update";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-14
        /// Summary: POST method for the edit page.
        ///          Tries to validate and update the PerishableBatch in the database.
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-14
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Staff")]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, BatchFormViewModel batchFormVM)
        {
            // Removes the two lists from the ModelState
            // required for ModelState to pass validation
            ModelState.Remove("ItemTypeIDs");
            ModelState.Remove("LocationIDs");

            try
            {
                LoadFormSelectOptions(batchFormVM);

                if (!ModelState.IsValid)
                {
                    var originalBatch = _batchManager.GetPerishableBatchByID(batchFormVM.Batch.PerishableBatchID);

                    batchFormVM.Batch.PerishableLocationID = originalBatch.PerishableLocationID;
                    batchFormVM.LocationIDs.Insert(0, originalBatch.PerishableLocationID);

                    return View("~/Views/Pages/Batch/Edit.cshtml", batchFormVM);
                }

                bool wasUpdated = _batchManager.EditPerishableBatch(batchFormVM.Batch);

                if (wasUpdated)
                {
                    TempData["SuccessMessage"] = $"Perishable batch '{batchFormVM.Batch.PerishableBatchID}' updated successfully!";
                    return RedirectToAction(nameof(Details), new { id = batchFormVM.Batch.PerishableBatchID });
                }

                ModelState.AddModelError("", "Could not update your batch. Please try again.");
                return View("~/Views/Pages/Batch/Edit.cshtml", batchFormVM);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error editing a perishable batch.");
                TempData["ErrorMessage"] = $"Failed to update perishable batch {id}";
                return View("~/Views/Pages/Batch/Edit.cshtml", batchFormVM);
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/24/2026
        /// Summary: Deactivates a batch.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/24/2026
        /// Changes: Deactivate [POST] Initial Creation.
        /// </summary>
        [HttpPost]
        [Route("Batch/Deactivate/{batchID}")]
        [Authorize(Roles = "Admin,Service Provider")]
        [ValidateAntiForgeryToken]
        public ActionResult Deactivate(int batchID)
        {
            try
            {
                _batchManager.DeactivatePerishableBatch(batchID);
                TempData["SuccessMessage"] = $"Perishable batch '{batchID}' deactivated successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating a perishable batch.");
                TempData["ErrorMessage"] = $"Failed to deactivate perishable batch {batchID}. Please try again.";
            }
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/24/2026
        /// Summary: Reactivates a batch.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/24/2026
        /// Changes: Reactivate [POST] Initial Creation.
        /// </summary>
        [HttpPost]
        [Route("Batch/Activate/{batchID}")]
        [Authorize(Roles = "Admin,Service Provider")]
        [ValidateAntiForgeryToken]
        public ActionResult Reactivate(int batchID)
        {
            try
            {
                _batchManager.ReactivatePerishableBatch(batchID);
                TempData["SuccessMessage"] = $"Perishable batch '{batchID}' reactivated successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reactivating a perishable batch.");
                TempData["ErrorMessage"] = $"Failed to reactivate perishable batch {batchID}. Please try again.";
            }
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-14
        /// Summary: Loads what would go into select boxes for
        ///          Create and Edit. ItemTypeIDs, and not used LocationIDs
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-14
        /// What Was Changed: Inital Creation
        /// </summary>
        private void LoadFormSelectOptions(BatchFormViewModel batchFormVM)
        {
            batchFormVM.ItemTypeIDs = _batchManager.GetPerishableItemTypeIDs();
            var locations = _locationManager.GetPerishableLocationVMs();
            List<int> locationIDs = locations.Where(l => l.PerishableItemTypeID == null)
                                                    .Select(l => l.PerishableLocationID)
                                                    .OrderBy(l => l)
                                                    .ToList();

            // Required for this method to be used in the create form
            if (batchFormVM.Batch == null)
            {
                batchFormVM.LocationIDs = locationIDs;
                return;
            }

            int selectedLocationID = batchFormVM.Batch.PerishableLocationID;
            if (!locationIDs.Contains(selectedLocationID) && selectedLocationID != 0)
            {
                locationIDs.Insert(0, batchFormVM.Batch.PerishableLocationID);
            }

            batchFormVM.LocationIDs = locationIDs;
        }

    }
}
