using Microsoft.AspNetCore.Mvc;
using LogicLayerInterfaces;
using DataDomain;
using Microsoft.AspNetCore.Authorization;

namespace CommunityResourceWeb.Controllers
{
    // [Authorize(Roles = "Admin")]
    public class BanController : Controller
    {
        private readonly IRestrictedUserManager _banManager;

        public BanController(IRestrictedUserManager banManager)
        {
            _banManager = banManager;
        }

        public IActionResult Index()
        {
            ViewData["ActivePage"] = "AdminBans";
            var restrictions = _banManager.GetAllRestrictions();
            return View(restrictions);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewData["ActivePage"] = "AdminBans";
            ViewBag.Users = _banManager.GetUsersForBan();
            return View(new RestrictedUser { RestrictedAt = DateTime.Now, ExpirationDate = DateTime.Today.AddDays(7) });
        }

        [HttpPost]
        public IActionResult Create(RestrictedUser restriction)
        {
            if (ModelState.IsValid)
            {
                restriction.RestrictedByUserID = User.Identity?.Name ?? "11111111-1111-1111-1111-111111111111"; // Default to Admin (John S)
                try
                {
                    _banManager.BanUser(restriction);
                    TempData["SuccessMessage"] = "User has been banned successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error banning user: " + ex.Message;
                }
            }
            ViewBag.Users = _banManager.GetUsersForBan();
            return View(restriction);
        }

        [HttpPost]
        public IActionResult Lift(int id)
        {
            try
            {
                if (_banManager.LiftRestriction(id))
                {
                    TempData["SuccessMessage"] = "Restriction lifted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to lift restriction.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
