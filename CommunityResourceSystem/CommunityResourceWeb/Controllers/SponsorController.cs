using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DataDomain;
using LogicLayerInterfaces;
using LogicLayer;
using Microsoft.AspNetCore.Authorization;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Ryan VandenBerg
    /// Created: 04/02/2026
    /// Summary: MVC Controller for Sponsor pages. Handles Index, Details, Create, Edit, Deactivate, and Activate actions.
    /// Last updated by: Ryan VandenBerg
    /// Last updated: 04/02/2026
    /// Changes: SponsorController Initial Creation.
    /// </summary>
    public class SponsorController : Controller
    {
        private ISponsorManager _sponsorManager;

        public SponsorController(ISponsorManager sponsorManager)
        {
            _sponsorManager = sponsorManager;
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/02/2026
        /// Summary: Returns the Index view displaying a list of all sponsors.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/02/2026
        /// Changes: Index Initial Creation.
        /// </summary>
        [HttpGet]
        public ActionResult Index()
        {
            List<Sponsor> sponsor = null;
            try
            {
                sponsor = _sponsorManager.GetAllSponsors();
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Sponsor list not available, try again.";
                return RedirectToAction("Error", "Home");
            }
            return View("~/Views/Pages/Sponsor/Index.cshtml", sponsor);
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/02/2026
        /// Summary: Returns the Details view for a specific sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/02/2026
        /// Changes: Details Initial Creation.
        /// </summary>
        [HttpGet]
        public ActionResult Details(string sponsorid)
        {
            Sponsor sponsor = new Sponsor();
            try
            {
                sponsor = _sponsorManager.GetSponsorByID(sponsorid);
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Sponsor not available, try again.";
                return RedirectToAction("Error", "Home");
            }
            return View("~/Views/Pages/Sponsor/Details.cshtml", sponsor);
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/02/2026
        /// Summary: Returns the Create view for adding a new sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/02/2026
        /// Changes: Create [GET] Initial Creation.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin, Manager")]
        public ActionResult Create()
        {
            return View("~/Views/Pages/Sponsor/Create.cshtml");
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/02/2026
        /// Summary: Processes the creation of a new sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/02/2026
        /// Changes: Create [POST] Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Sponsor sponsor)
        {
            try
            {
                sponsor.UserID = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                                ?? "SYSTEM";
                if (string.IsNullOrWhiteSpace(sponsor.Description)) sponsor.Description = "";
                if (string.IsNullOrWhiteSpace(sponsor.Notes)) sponsor.Notes = "";
                if (ModelState.IsValid)
                {
                    _sponsorManager.CreateSponsor(sponsor);
                    TempData["SuccessMessage"] = "Sponsor created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return View("~/Views/Pages/Sponsor/Create.cshtml", sponsor);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Unable to save sponsor. Please try again later.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/02/2026
        /// Summary: Returns the Edit view for a specific sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/02/2026
        /// Changes: Edit [GET] Initial Creation.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin, Manager")]
        public ActionResult Edit(string sponsorid)
        {
            try
            {
                var sponsor = _sponsorManager.GetSponsorByID(sponsorid);
                return View("~/Views/Pages/Sponsor/Edit.cshtml", sponsor);
            }
            catch (Exception)
            {

                throw;
            }
            
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/02/2026
        /// Summary: Processes the edits made to a sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/02/2026
        /// Changes: Edit [POST] Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(string sponsorid, Sponsor sponsor)
        {
            bool success = false;
            
             if (ModelState.IsValid)
             {
                 try
                 {
                     Sponsor oldSponsor = _sponsorManager.GetSponsorByID(sponsorid);
                     success = _sponsorManager.UpdateSponsor(oldSponsor,  sponsor);
                     if (success)
                     {
                         TempData["SuccessMessage"] = $"Sponsor edited successfully!";
                         return RedirectToAction(nameof(Index));
                     }
                     else
                     {
                         TempData["SuccessMessage"] = $"Unable to update.";
                         return View("~/Views/Pages/Sponsor/Edit.cshtml", sponsor);
                     }
                 }
                 catch (Exception ex)
                 {
                     ViewBag.Exception = ex;
                     ViewBag.FriendlyMessage = "Unable to save sponsor. Please try again later.";
                     return RedirectToAction("Error", "Home");
                 }
             }
             TempData["ErrorMessage"] = "Failed to edit sponsor. Please try again.";
            return View("~/Views/Pages/Sponsor/Edit.cshtml", sponsor);
            
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/06/2026
        /// Summary: Deactivates a sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/06/2026
        /// Changes: Deactivate [POST] Initial Creation.
        /// </summary>
        [HttpPost]
        [Route("Sponsor/Deactivate/{sponsorid}")]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public ActionResult Deactivate(string sponsorid)
        {
            try
            {
                _sponsorManager.DeactivateSponsor(sponsorid);
                TempData["SuccessMessage"] = "Sponsor has been deactivated.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Could not deactivate sponsorr: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/06/2026
        /// Summary: Activates a sponsor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/06/2026
        /// Changes: Activate [POST] Initial Creation.
        /// </summary>
        [HttpPost]
        [Route("Sponsor/Activate/{sponsorid}")]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public ActionResult Activate(string sponsorid)
        {
            try
            {
                _sponsorManager.ActivateSponsor(sponsorid);
                TempData["SuccessMessage"] = "Sponsor has been activated.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Could not activate sponsor: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
