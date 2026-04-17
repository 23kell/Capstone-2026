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
    /// Created: 04/17/2026
    /// Summary: MVC Controller for SectionUser pages. Handles Index, Details, Create, Edit actions.
    /// Last updated by: Ryan VandenBerg
    /// Last updated: 04/17/2026
    /// Changes: SectionUserController Initial Creation. Updated for consistent UI rendering mappings.
    /// </summary>
    public class SectionUserController : Controller
    {
        private readonly ISectionUserManager _sectionUserManager;
        private readonly IUserManager _userManager;

        public SectionUserController(ISectionUserManager sectionUserManager, IUserManager userManager)
        {
            _sectionUserManager = sectionUserManager;
            _userManager = userManager;
        }


        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/17/2026
        /// Summary: Returns the Index view displaying a list of all section users.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/17/2026
        /// Changes: Index Initial Creation.
        /// </summary>
        [HttpGet]
        public ActionResult Index()
        {
            List<SectionUser> sectionUsers = null;
            try
            {
                sectionUsers = _sectionUserManager.GetSectionUsers();
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Section user list not available, try again.";
                return RedirectToAction("Error", "Home");
            }
            return View("~/Views/Pages/SectionUser/Index.cshtml", sectionUsers);
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/17/2026
        /// Summary: Returns the Details view displaying information for a specific section user.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/17/2026
        /// Changes: Details Initial Creation.
        /// </summary>
        [Authorize(Roles = "Admin, Service Provider")]
        [HttpGet]
        public ActionResult Details(string sectionid, string userid)
        {
            SectionUser sectionUser = new SectionUser();
            User userDetails = new User();
            try
            {
                // Fetch Section User
                sectionUser = _sectionUserManager.GetSectionUserById(sectionid, userid);
                
                // Fetch the corresponding User Profile
                if(sectionUser != null && !string.IsNullOrWhiteSpace(sectionUser.UserID))
                {
                    userDetails = _userManager.GetUser(sectionUser.UserID);
                }
                
                ViewBag.UserProfile = userDetails;
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Section User not available, try again.";
                return RedirectToAction("Error", "Home");
            }
            return View("~/Views/Pages/SectionUser/Details.cshtml", sectionUser);
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/17/2026
        /// Summary: Returns the Create view for adding a new section user.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/17/2026
        /// Changes: Create Initial Creation.
        /// </summary>
        [Authorize(Roles = "Admin, Service Provider")]
        [HttpGet]
        public ActionResult Create()
        {
            return View("~/Views/Pages/SectionUser/Create.cshtml");
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/17/2026
        /// Summary: Handles the POST request for creating a new section user.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/17/2026
        /// Changes: Post Create Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SectionUser sectionUser)
        {
            try
            {
                if(!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Please correct the errors in the form.";
                }
                if (ModelState.IsValid)
                {
                    _sectionUserManager.CreateSectionUsers(sectionUser);
                    TempData["SuccessMessage"] = "Section user created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return View("~/Views/Pages/SectionUser/Create.cshtml", sectionUser);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Unable to save section user. Please try again later.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/17/2026
        /// Summary: Returns the Edit view for modifying an existing section user.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/17/2026
        /// Changes: Edit Initial Creation.
        /// </summary>
        [Authorize(Roles = "Admin, Service Provider")]
        [HttpGet]
        public ActionResult Edit(string sectionid, string userid)
        {
            try
            {
                var sectionUser = _sectionUserManager.GetSectionUserById(sectionid, userid);
                return View("~/Views/Pages/SectionUser/Edit.cshtml", sectionUser);
            }
            catch (Exception)
            {
                throw;
            }
            
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/17/2026
        /// Summary: Handles the POST request for editing an existing section user.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/17/2026
        /// Changes: Post Edit Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(string sectionid, string userid, SectionUser sectionUser)
        {
            bool success = false;

            if (ModelState.IsValid)
            {
                try
                {
                    SectionUser oldSectionUser = _sectionUserManager.GetSectionUserById(sectionid, userid);
                    oldSectionUser.SectionID = sectionUser.SectionID;
                    oldSectionUser.UserID = sectionUser.UserID;
                    oldSectionUser.UpdatedAt = DateTime.Now;
                    oldSectionUser.LetterGrade = sectionUser.LetterGrade;
                    oldSectionUser.Active = sectionUser.Active;
                    success = _sectionUserManager.UpdateSectionUsers(oldSectionUser);
                    if (success)
                    {
                        TempData["SuccessMessage"] = $"Section user edited successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["ErrorMessage"] = $"Unable to update section user.";
                        return View("~/Views/Pages/SectionUser/Edit.cshtml", sectionUser);
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Exception = ex;
                    ViewBag.FriendlyMessage = "Unable to save section user. Please try again later.";
                    return RedirectToAction("Error", "Home");
                }
            }
            TempData["ErrorMessage"] = "Failed to edit section user. Please try again.";
            return View("~/Views/Pages/SectionUser/Edit.cshtml", sectionUser);
        }
    }
}
