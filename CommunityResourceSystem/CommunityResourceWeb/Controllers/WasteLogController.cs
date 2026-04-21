using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CommunityResourceWeb.Controllers
{
    // Creator:        Camren Munn
    // Created:        04/10/2026
    // Summary:        MVC Controller for WasteLog pages. Handles Index (list),
    //                 Detail, Create, Edit, and Deactivate actions.
    //                 Uses IWalkInPeriodManager and IServiceProviderManager from the
    //                 logic layer. Views live in Views/Pages/WalkIn/.
    // Last Updated By: Camren Munn
    // Last Updated:    04/13/2026
    // What Was Changed: Create feature added
    public class WasteLogController : Controller
    {
        private IWasteLogManager _wasteLogManager;
        private ILogger<WasteLogController> _logger;

        public WasteLogController(ILogger<WasteLogController> logger)
        {
            _wasteLogManager = new WasteLogManager();
            _logger = logger;
        }


        // Creator:        Camren Munn
        // Created:        04/10/2026
        // Summary:        Retrieves all active waste logs and passes them to the
        //                 Index view. Redirects back to Index with an error message
        //                 in TempData if retrieval fails.
        // Last Updated By: Camren Munn
        // Last Updated:    04/10/2026
        // What Was Changed: Initial creation
        // GET: WasteLogController
        public ActionResult Index()
        {
            try
            {
                List<WasteLog> wasteLogs = _wasteLogManager.RetrieveAllActiveWasteLogs();
                return View(wasteLogs);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error loading Manage WasteLog Page");
                TempData["ErrorMessage"] = $"Failed to Load Manage WasteLogs Page: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // Creator:        Camren Munn
        // Created:        04/10/2026
        // Summary:        Retrieves a single waste log by its ID and passes it to
        //                 the Details view. Redirects to Index with an error message
        //                 in TempData if the log cannot be found or retrieval fails.
        // Last Updated By: Camren Munn
        // Last Updated:    04/10/2026
        // What Was Changed: Initial creation
        // GET: WasteLogController/Details/5
        public ActionResult Details(int id)
        {
            try
            {
                WasteLog selectedWasteLog = _wasteLogManager.RetrieveWasteLogByID(id);
                return View(selectedWasteLog);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error loading WasteLog of Id: ", id);
                TempData["ErrorMessage"] = $"Failed to load WasteLog: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }

        }

        // Creator:        Camren Munn
        // Created:        04/13/2026
        // Summary:        Loads the Create form by retrieving all available items
        //                 and populating a SelectList in ViewBag for the item dropdown.
        //                 Redirects to Index with an error message if items cannot
        //                 be loaded.
        // Last Updated By: Camren Munn
        // Last Updated:    04/13/2026
        // What Was Changed: Initial creation
        // GET: WasteLogController/Create
        public ActionResult Create()
        {
            try
            {
                var itemList = _wasteLogManager.RetrieveAllItems();
                ViewBag.itemList = new SelectList(itemList, "ItemID", "ItemID");

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Could not load Items.";
                _logger.LogError(ex, "Error loading Create WasteLog ");
                TempData["ErrorMessage"] = $"Failed to load WasteLog Creator: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }

        }

        // Creator:        Camren Munn
        // Created:        04/13/2026
        // Summary:        Accepts the submitted Create form, validates the model,
        //                 and calls the manager to persist the new waste log using
        //                 the provided ItemID, ItemCount, and WasteReason. Redirects
        //                 to Index on success or failure.
        // Last Updated By: Camren Munn
        // Last Updated:    04/13/2026
        // What Was Changed: Initial creation
        // POST: WasteLogController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(WasteLog newWasteLog)
        {
            if (ModelState.IsValid)
            {

                try
                {
                    _wasteLogManager.CreateWasteLog(newWasteLog.ItemID, newWasteLog.ItemCount, newWasteLog.WasteReason);
                    return RedirectToAction("Index");
                }
                catch
                {
                    return RedirectToAction("Index");
                }
            }
            ViewBag.Items = new SelectList(_wasteLogManager.RetrieveAllItems(), "ItemID", "ItemID");
            return RedirectToAction("Index");


        }

        // Creator:        Camren Munn
        // Created:        04/10/2026
        // Summary:        Retrieves an existing waste log by ID and passes it to
        //                 the Edit view for modification. Redirects to Index with
        //                 an error message in TempData if retrieval fails.
        // Last Updated By: Camren Munn
        // Last Updated:    04/10/2026
        // What Was Changed: Initial creation
        // GET: WasteLogController/Edit/5
        public ActionResult Edit(int id)
        {
            try
            {
                WasteLog selectedWasteLog = _wasteLogManager.RetrieveWasteLogByID(id);
                return View(selectedWasteLog);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error loading WasteLog of Id: ", id);
                TempData["ErrorMessage"] = $"Failed to load WasteLog: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // Creator:        Camren Munn
        // Created:        04/10/2026
        // Summary:        Accepts the submitted Edit form, retrieves the current
        //                 waste log by ID, and calls the manager to apply the
        //                 changes from the updated model. Redirects to Index on
        //                 success or with an error message in TempData on failure.
        // Last Updated By: Camren Munn
        // Last Updated:    04/10/2026
        // What Was Changed: Initial creation
        // POST: WasteLogController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, WasteLog newWasteLog)
        {
            try
            {
                WasteLog currentWasteLog = _wasteLogManager.RetrieveWasteLogByID(id);
                _wasteLogManager.EditWasteLog(currentWasteLog, newWasteLog);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading WasteLog of Id: ", id);
                TempData["ErrorMessage"] = $"Failed to load WasteLog: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // Creator:        Camren Munn
        // Created:        04/10/2026
        // Summary:        Retrieves a waste log by ID and passes it to the Deactivate
        //                 confirmation view. Redirects to Index with an error message
        //                 in TempData if the log cannot be found or retrieval fails.
        // Last Updated By: Camren Munn
        // Last Updated:    04/10/2026
        // What Was Changed: Initial creation
        // GET: WasteLogController/Delete/5
        public ActionResult Deactivate(int id)
        {

            try
            {
                WasteLog selectedWasteLog = _wasteLogManager.RetrieveWasteLogByID(id);
                return View(selectedWasteLog);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error loading WasteLog of Id: ", id);
                TempData["ErrorMessage"] = $"Failed to load WasteLog: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // Creator:        Camren Munn
        // Created:        04/10/2026
        // Summary:        Accepts the Deactivate confirmation form, retrieves the
        //                 target waste log by ID, and calls the manager to soft-delete
        //                 it. Redirects to Index on success or with an error message
        //                 in TempData on failure.
        // Last Updated By: Camren Munn
        // Last Updated:    04/10/2026
        // What Was Changed: Initial creation
        // POST: WasteLogController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Deactivate(int id, IFormCollection collection)
        {
            try
            {

                WasteLog selectedWasteLog = _wasteLogManager.RetrieveWasteLogByID(id);
                _wasteLogManager.DeleteWasteLog(selectedWasteLog);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)

            {
                _logger.LogError(ex, "Error loading WasteLog of Id: {id]", id);
                TempData["ErrorMessage"] = $"Failed to load WasteLog: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}