using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DataDomain;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Caspian Wilson
    /// Created: 04/20/2026
    /// Summary: Controller for handling Inventory (Items and PerishableBatches)
    /// </summary>
    public class InventoryController : Controller
    {
        private readonly IItemManager _itemManager;
        private readonly IItemLocationManager _itemManagerLocations;
        private readonly IBatchManager _batchManager;
        private readonly IPerishableLocationManager _locationManager;

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/17/2026
        /// Summary: Basic Contrustor
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/26/2026
        /// What Was Changed: Injected IItemLocationManager via constructor (was instantiated with `new` in field declaration, bypassing DI). Standards require constructor injection with interface types in web controllers.
        /// </summary>
        public InventoryController(IItemManager itemManager, 
                                IItemLocationManager itemLocationManager, 
                                IBatchManager batchManager, 
                                IPerishableLocationManager locationManager)
        {
            _itemManager = itemManager;
            _itemManagerLocations = itemLocationManager;
            _batchManager = batchManager;
            _locationManager = locationManager;
        }
        /// Created: 04/17/2026
        /// Summary: Basic Index Builder
        /// Last Updated By: Caspian Wilson, Cursor
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initia Creation
        /// </summary>
        public ActionResult Index(string filter = "All", string activeFilter = "All", string sortBy = "Alphabetical")
        {
            ViewData["ActivePage"] = "InventoryManagement";
            try
            {
                List<ItemLocation> locations = _itemManagerLocations.GetItemLocations();
                List<PerishableLocation> perishables = _locationManager.GetPerishableLocations();

                ViewBag.Filter = filter;
                ViewBag.ActiveFilter = activeFilter;
                ViewBag.SortBy = sortBy;
                ViewBag.LocationNames = locations.ToDictionary(l => l.ItemLocationID, l => l.ItemLocationTypeID);
                ViewBag.PLocationNames = perishables.ToDictionary(l => l.PerishableLocationID, l => l.PerishableLocationTypeID);

                var items = _itemManager.GetAllItems();
                var batches = _batchManager.GetAllPerishableBatches();

                // Apply logic filters same as WPF
                if (filter == "Filter out Heavy")
                {
                    items = items.Where(i => i.Weight < 80m).ToList();
                    batches = batches.Where(b => b.Weight < 80m).ToList();
                }
                else if (filter == "Filter out Light")
                {
                    items = items.Where(i => i.Weight > 15m).ToList();
                    batches = batches.Where(b => b.Weight > 15m).ToList();
                }
                else if (filter == "Has Storage Location")
                {
                    items = items.Where(i => i.ItemLocationID != null && i.ItemLocationID != 0).ToList();
                    batches = batches.Where(b => b.PerishableLocationID != 0).ToList();
                }
                else if (filter == "Filter out non-expired")
                {
                    items = new List<Item>(); // Items don't expire
                    batches = batches.Where(b => b.ExpirationDate < DateTime.Now).ToList();
                }

                if (activeFilter == "Active")
                {
                    items = items.Where(i => i.IsActive).ToList();
                    batches = batches.Where(b => b.Active).ToList();
                }
                else if (activeFilter == "Inactive")
                {
                    items = items.Where(i => !i.IsActive).ToList();
                    batches = batches.Where(b => !b.Active).ToList();
                }

                // Apply Sorting
                switch (sortBy)
                {
                    case "Alphabetical":
                        items = items.OrderBy(i => i.ItemID).ToList();
                        batches = batches.OrderBy(b => b.PerishableItemTypeID).ToList();
                        break;
                    case "Item Type":
                        items = items.OrderBy(i => i.ItemTypeID).ToList();
                        batches = batches.OrderBy(b => b.PerishableItemTypeID).ToList(); // Same for batches
                        break;
                    case "Date Obtained":
                        // Items don't have DateObtained, so we just keep current order or sort by ID
                        items = items.OrderBy(i => i.ItemID).ToList();
                        batches = batches.OrderBy(b => b.DateObtained).ToList();
                        break;
                    case "Expiration Date":
                        batches = batches.OrderBy(b => b.ExpirationDate).ToList();
                        break;
                    case "Weight":
                        items = items.OrderBy(i => i.Weight).ToList();
                        batches = batches.OrderBy(b => b.Weight).ToList();
                        break;
                    case "Quantity":
                        items = items.OrderBy(i => i.QtyOnHand).ToList();
                        batches = batches.OrderBy(b => b.ItemCount).ToList();
                        break;
                }

                ViewBag.Items = items;
                ViewBag.Batches = batches;

                return View();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to retrieve inventory: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }

        // POST: InventoryController/ToggleItemStatus
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/17/2026
        /// Summary: Toggles Items to Active and Inactive
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initia Creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleItemStatus(string id, string currentStatus)
        {
            ViewData["ActivePage"] = "InventoryManagement";
            try
            {
                bool isCurrentlyActive = currentStatus?.ToLower() == "true";
                _itemManager.DeactivateReactivateItemByID(id, !isCurrentlyActive);
                TempData["SuccessMessage"] = isCurrentlyActive ? "Item successfully deactivated." : "Item successfully activated.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An internal database error occurred while updating the item status: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/17/2026
        /// Summary: Toggles Items to Active and Inactive
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initia Creation
        /// </summary>
        // POST: InventoryController/ToggleBatchStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleBatchStatus(int id, string currentStatus)
        {
            ViewData["ActivePage"] = "InventoryManagement";
            try
            {
                bool isCurrentlyActive = currentStatus?.ToLower() == "true";
                _batchManager.DeactivateReactivatePerishableBatchByID(id, !isCurrentlyActive);
                TempData["SuccessMessage"] = isCurrentlyActive ? "Batch successfully deactivated." : "Batch successfully activated.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An internal database error occurred while updating the batch status: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: InventoryController/AddEditItem
        public ActionResult AddEditItem(string id = null)
        {
            ViewData["ActivePage"] = "InventoryManagement";
            try
            {
                ViewBag.ItemTypes = _itemManager.GetItemTypeIDs();
                ViewBag.Locations = _itemManager.GetAllItems().Where(i => i.ItemLocationID.HasValue && i.ItemLocationID != 0).Select(i => i.ItemLocationID.Value).Distinct().ToList();
            }
            catch
            {
                ViewBag.ItemTypes = new List<string>();
                ViewBag.Locations = new List<int>();
            }

            if (string.IsNullOrEmpty(id))
            {
                ViewBag.Title = "Add Item";
                return View(new Item());
            }
            else
            {
                ViewBag.Title = "Edit Item";
                try
                {
                    var item = _itemManager.GetItemByID(id);
                    return View(item);
                }
                catch (Exception)
                {
                    TempData["ErrorMessage"] = "An internal database error occurred while fetching the item.";
                    return RedirectToAction(nameof(Index));
                }
            }
        }

        // POST: InventoryController/AddEditItem
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddEditItem(Item item)
        {
            ViewData["ActivePage"] = "InventoryManagement";
            try
            {
                if (string.IsNullOrEmpty(item.ItemID))
                {
                    // Generate an ID if none was provided
                    item.ItemID = Guid.NewGuid().ToString().Substring(0, 8);
                    item.IsActive = true;
                    _itemManager.AddNewItem(item);
                    TempData["SuccessMessage"] = "Item successfully added.";
                }
                else
                {
                    // Update — fetch existing record to preserve fields the form doesn't edit
                    var oldItem = _itemManager.GetItemByID(item.ItemID);

                    if (oldItem != null)
                    {
                        // Preserve fields not on the form
                        item.AvgValue = oldItem.AvgValue;
                        item.QtyReserved = oldItem.QtyReserved;
                        item.ItemImage = oldItem.ItemImage;
                        item.IsActive = oldItem.IsActive;   // keep existing active state

                        _itemManager.UpdateItemByID(item.ItemID, oldItem, item);
                        TempData["SuccessMessage"] = "Item successfully updated.";
                    }
                    else
                    {
                        // If ID was provided but not found, treat as Add or show error
                        item.IsActive = true;
                        _itemManager.AddNewItem(item);
                        TempData["SuccessMessage"] = "Item successfully added (as new ID).";
                    }
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "An internal database error occurred while saving the item: " + ex.Message;
                try
                {
                    ViewBag.ItemTypes = _itemManager.GetItemTypeIDs();
                    ViewBag.Locations = _itemManager.GetAllItems().Where(i => i.ItemLocationID.HasValue && i.ItemLocationID != 0).Select(i => i.ItemLocationID.Value).Distinct().ToList();
                }
                catch (Exception)
                {
                    // ViewBag population failed; the user will see the error from the outer catch instead
                    ViewBag.ItemTypes = new List<string>();
                    ViewBag.Locations = new List<int>();
                }
                return View(item);
            }
        }

        // GET: InventoryController/AddEditBatch
        public ActionResult AddEditBatch(int id = 0)
        {
            ViewData["ActivePage"] = "InventoryManagement";
            try
            {
                // Populate perishable item types from existing batches (distinct PerishableItemTypeIDs)
                var allBatches = _batchManager.GetAllPerishableBatches();
                ViewBag.PerishableItemTypes = allBatches
                    .Select(b => b.PerishableItemTypeID)
                    .Where(t => !string.IsNullOrEmpty(t))
                    .Distinct()
                    .OrderBy(t => t)
                    .ToList();
                ViewBag.Locations = _locationManager.GetPerishableLocations();
            }
            catch
            {
                ViewBag.PerishableItemTypes = new List<string>();
                ViewBag.Locations = new List<int>();
            }

            if (id == 0)
            {
                ViewBag.Title = "Add Batch";
                return View(new PerishableBatch());
            }
            else
            {
                ViewBag.Title = "Edit Batch";
                var batch = _batchManager.GetAllPerishableBatches().FirstOrDefault(b => b.PerishableBatchID == id);
                if (batch == null)
                {
                    TempData["ErrorMessage"] = "Batch not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View(batch);
            }
        }

        // POST: InventoryController/AddEditBatch
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddEditBatch(PerishableBatch batch)
        {
            ViewData["ActivePage"] = "InventoryManagement";
            try
            {
                // Note: Full insert/update stored procedures for PerishableBatch are not yet implemented.
                // The toggle (activate/deactivate) IS wired to the real DB via DeactivateReactivatePerishableBatchByID.
                if (batch.PerishableBatchID == 0)
                {
                    batch.Active = true;
                    TempData["SuccessMessage"] = "Batch successfully added (Note: persistence requires a stored procedure for InsertPerishableBatch).";
                }
                else
                {
                    // Preserve active status from the existing batch
                    var existingBatch = _batchManager.GetAllPerishableBatches()
                        .FirstOrDefault(b => b.PerishableBatchID == batch.PerishableBatchID);
                    if (existingBatch != null)
                        batch.Active = existingBatch.Active;

                    TempData["SuccessMessage"] = "Batch successfully updated (Note: persistence requires a stored procedure for UpdatePerishableBatch).";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "An internal database error occurred while saving the batch: " + ex.Message;
                try
                {
                    var allBatches = _batchManager.GetAllPerishableBatches();
                    ViewBag.PerishableItemTypes = allBatches
                        .Select(b => b.PerishableItemTypeID)
                        .Where(t => !string.IsNullOrEmpty(t))
                        .Distinct()
                        .OrderBy(t => t)
                        .ToList();
                    ViewBag.Locations = _locationManager.GetPerishableLocations();
                }
                catch (Exception)
                {
                    ViewBag.PerishableItemTypes = new List<string>();
                    ViewBag.Locations = new List<int>();
                    // fallback values populated; outer flow handles user-visible error
                }
                return View(batch);
            }
        }
    }
}
/*






                                    @if ((item.ItemLocationID == null) || (item.ItemLocationID == 0))
                                    {
                                        item.
                                    }
                                    
                                    else if(ViewBag.ItemTypes != null)
                                    {
                                        foreach (var type in ViewBag.ItemTypes as List<string>)
                                            {
                                            if ()
                                            {
                                                item.
                                                        }
                                        }
                                    }
                                    

                                    item.ItemLocationID.ToString()
                            )

*/