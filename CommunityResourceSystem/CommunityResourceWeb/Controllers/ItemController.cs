using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Nicole Shireman
    /// Created: 03/19/2026
    /// Summary: Controller for handling Accepted Items
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 04/03/2026
    /// What Was Changed: Added summary comment (not sure who originally made the file)
    ///                   Added functionality for View, Search, Sort, Filter Item list
    /// </summary>
    public class ItemController : Controller
    {
        IItemManager _itemManager;
        public ItemController(IItemManager itemManager)
        {
            _itemManager = itemManager;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/03/2026
        /// Summary: Shows a list of items matching provided filters. If no
        ///          filters are provided, will show all items
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/13/2026
        /// What Was Changed: Removed Staff,Admin requirements to view the page. 
        ///         We want everyone to be able to see what items can be donated
        /// </summary>
        [HttpGet]
        public ActionResult Index(string searchText, string itemTypeFilter, string sortBy = "ascending")
        {
            try
            {
                ViewBag.SortBy = sortBy;
                var items = _itemManager.GetAllItems();
                
                // Calculate incoming quantities from approved donations
                LogicLayer.DonationManager donationManager = new LogicLayer.DonationManager();
                var incomingQuantities = new Dictionary<string, int>();
                var approvedDonations = donationManager.GetDonationsByStatus("Approved");
                
                foreach (var donation in approvedDonations)
                {
                    var lines = donationManager.GetDonationLines(donation.DonationID);
                    foreach (var line in lines)
                    {
                        string targetItemID = !string.IsNullOrEmpty(line.ItemID) ? line.ItemID : line.LineDescription;
                        if (!string.IsNullOrEmpty(targetItemID))
                        {
                            if (!incomingQuantities.ContainsKey(targetItemID))
                                incomingQuantities[targetItemID] = 0;
                            incomingQuantities[targetItemID] += line.ItemQuantity;
                        }
                    }
                }
                ViewBag.IncomingQuantities = incomingQuantities;

                // Calculate received quantities from already completed check-ins
                LogicLayer.DonationCheckInManager checkInManager = new LogicLayer.DonationCheckInManager();
                var receivedQuantities = new Dictionary<string, int>();
                try
                {
                    var allCheckIns = checkInManager.GetAllDonationCheckIns();
                    var completedCheckIns = allCheckIns?.Where(c => c.StorageStatus == "In Storage" && c.Active).ToList() ?? new List<DataDomain.DonationCheckIn>();
                    
                    foreach (var checkIn in completedCheckIns)
                    {
                        if (!string.IsNullOrEmpty(checkIn.ItemID))
                        {
                            if (!receivedQuantities.ContainsKey(checkIn.ItemID))
                                receivedQuantities[checkIn.ItemID] = 0;
                            receivedQuantities[checkIn.ItemID] += checkIn.ItemQuantity;
                        }
                    }
                }
                catch { }
                ViewBag.ReceivedQuantities = receivedQuantities;

                // populate item filter
                List<string> itemTypes = new List<string>();
                foreach (var item in items)
                {
                    if (!itemTypes.Contains(item.ItemTypeID))
                    {
                        itemTypes.Add(item.ItemTypeID);
                    }
                }
                ViewBag.ItemTypes = itemTypes;
                
                // search if search string is present
                if (!String.IsNullOrWhiteSpace(searchText))
                {
                    ViewBag.SearchText = searchText;
                    items = _itemManager.SearchAcceptedDonationsByName(searchText, items);
                }
                // filter by item type if filter is present
                if (!String.IsNullOrWhiteSpace(itemTypeFilter))
                {
                    ViewBag.ItemTypeFilter = itemTypeFilter;
                    items = _itemManager.FilterAcceptedDonationsByItemType(itemTypeFilter, items);
                }
                // sort
                if (sortBy.Equals("descending"))
                {
                    items = _itemManager.SortAcceptedDonationsByName(items, false);
                }
                else
                {
                    items = _itemManager.SortAcceptedDonationsByName(items);
                }
                return View(items);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to retrieve items";
                return RedirectToAction("Index", "Home");
            }
        }

        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ItemController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ItemController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ItemController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ItemController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ItemController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ItemController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
