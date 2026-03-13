using Microsoft.AspNetCore.Mvc;
using LogicLayerInterfaces;
using DataDomain;
using CommunityResourceWeb.Models;
using Microsoft.AspNetCore.Authorization;

namespace CommunityResourceWeb.Controllers
{
    public class ReceivingController : Controller
    {
        private readonly IReceivingRecordManager _receivingRecordManager;
        private readonly IBatchManager _batchManager;
        private readonly IItemManager _itemManager;
        private readonly IUserManager _userManager;

        public ReceivingController(
            IReceivingRecordManager receivingRecordManager,
            IBatchManager batchManager,
            IItemManager itemManager,
            IUserManager userManager)
        {
            _receivingRecordManager = receivingRecordManager;
            _batchManager = batchManager;
            _itemManager = itemManager;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            ViewData["ActivePage"] = "Receiving";
            var records = _receivingRecordManager.RetriveAllReceivingRecords();
            return View(records);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewData["ActivePage"] = "Receiving";
            
            try
            {
                ViewBag.Batches = _batchManager.GetAllPerishableBatches();
                ViewBag.Items = _itemManager.GetAllItemIDs();
                ViewBag.Users = _userManager.GetUsers();
            }
            catch
            {
                ViewBag.Batches = new List<PerishableBatch>();
                ViewBag.Items = new List<string>();
                ViewBag.Users = new List<User>();
            }

            return View(new ReceivingRecord { DateReceived = DateTime.Now });
        }

        [HttpPost]
        public IActionResult Create(ReceivingRecord record)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    bool result = _receivingRecordManager.AddReceivingRecord(
                        record.PerishableBatchID,
                        record.ItemID,
                        record.ReceivingUserID,
                        record.DonorID,
                        record.DateReceived,
                        record.Notes,
                        record.Unit,
                        record.Category
                    );

                    if (result)
                    {
                        TempData["SuccessMessage"] = "Receiving record created successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", "Failed to create record.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error: " + ex.Message);
                }
            }

            // Re-populate view bags if validation fails
            try
            {
                ViewBag.Batches = _batchManager.GetAllPerishableBatches();
                ViewBag.Items = _itemManager.GetAllItemIDs();
                ViewBag.Users = _userManager.GetUsers();
            }
            catch { }

            return View(record);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewData["ActivePage"] = "Receiving";
            var record = _receivingRecordManager.RetriveReceivingRecord(id);
            if (record == null) return NotFound();

            try
            {
                ViewBag.Batches = _batchManager.GetAllPerishableBatches();
                ViewBag.Items = _itemManager.GetAllItemIDs();
                ViewBag.Users = _userManager.GetUsers();
            }
            catch { }

            return View(record);
        }

        [HttpPost]
        public IActionResult Edit(ReceivingRecord record)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int result = _receivingRecordManager.EditReceivingRecord(
                        record.ReceivingRecordID,
                        record.PerishableBatchID,
                        record.ItemID,
                        record.ReceivingUserID,
                        record.DonorID,
                        record.DateReceived,
                        record.Notes,
                        record.Unit,
                        record.Category
                    );

                    if (result > 0)
                    {
                        TempData["SuccessMessage"] = "Receiving record updated!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", "No changes made or record not found.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error: " + ex.Message);
                }
            }

            try
            {
                ViewBag.Batches = _batchManager.GetAllPerishableBatches();
                ViewBag.Items = _itemManager.GetAllItemIDs();
                ViewBag.Users = _userManager.GetUsers();
            }
            catch { }

            return View(record);
        }
    }
}
