using Microsoft.AspNetCore.Mvc;
using LogicLayerInterfaces;
using DataDomain;
using Microsoft.AspNetCore.Authorization;

namespace CommunityResourceWeb.Controllers
{
    // [Authorize]
    public class DonationDriveController : Controller
    {
        private readonly IDonationDriveManager _driveManager;

        public DonationDriveController(IDonationDriveManager driveManager)
        {
            _driveManager = driveManager;
        }

        public IActionResult Index()
        {
            ViewData["ActivePage"] = "DonationDrives";
            var drives = _driveManager.GetAllDonationDrives();
            return View(drives);
        }

        [HttpGet]
        public IActionResult EditTotal(int id)
        {
            ViewData["ActivePage"] = "DonationDrives";
            var drive = _driveManager.GetAllDonationDrives().FirstOrDefault(d => d.DriveID == id);
            if (drive == null) return NotFound();
            return View(drive);
        }

        [HttpPost]
        public IActionResult EditTotal(int id, decimal oldTotal, decimal newTotal)
        {
            try
            {
                if (_driveManager.UpdateDriveTotal(id, oldTotal, newTotal))
                {
                    TempData["SuccessMessage"] = "Drive total updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to update drive total. This could be due to a concurrent update or invalid data.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error updating drive total: " + ex.Message;
            }
            var drive = _driveManager.GetAllDonationDrives().FirstOrDefault(d => d.DriveID == id);
            return View(drive);
        }
    }
}
