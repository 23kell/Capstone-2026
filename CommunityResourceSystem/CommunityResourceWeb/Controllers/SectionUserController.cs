using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Collections.Specialized.BitVector32;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Ryan VandenBerg
    /// Created: 04/17/2026
    /// Summary: MVC Controller for SectionUser pages. Handles Index, Details, Create, Edit actions.
    /// Last updated by: Cooper Wilson
    /// Last updated: 04/17/2026
    /// Changes: Added functionality to submit a final grade (ie a section user record), banning a user,
    ///          and unbanning a banned user
    /// </summary>
    public class SectionUserController : Controller
    {
        private readonly ISectionUserManager _sectionUserManager;
        private readonly ISectionUserRecordManager _sectionUserRecordManager;
        private readonly IUserManager _userManager;

        public SectionUserController(ISectionUserManager sectionUserManager, ISectionUserRecordManager sectionUserRecordManager, IUserManager userManager)
        {
            _sectionUserManager = sectionUserManager;
            _sectionUserRecordManager = sectionUserRecordManager;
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
                if (sectionUser != null && !string.IsNullOrWhiteSpace(sectionUser.UserID))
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
        /// Last updated by: Cooper Wilson
        /// Last updated: 04/17/2026
        /// Changes: Added logic for checking if someone is banned
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SectionUser sectionUser)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Please correct the errors in the form.";
                }
                if (ModelState.IsValid)
                {
                    List<SectionUserRecord> records = _sectionUserRecordManager.GetAllSectionUserRecords();
                    bool banned = records.Any(record => 
                        record.Result.Trim().Equals("Banned", StringComparison.OrdinalIgnoreCase) 
                        && record.UserID.Equals(sectionUser.UserID.ToString().Trim(), StringComparison.OrdinalIgnoreCase));
                    if (banned)
                    {
                        TempData["ShowUnbanModal"] = true;
                        TempData["UserID"] = sectionUser.UserID;
                        return View("~/Views/Pages/SectionUser/Create.cshtml", sectionUser);
                    }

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
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Unbans a banned user
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        public IActionResult UnbanUser(string userID)
        {
            bool success = _sectionUserRecordManager.UnbanSectionUserRecord(userID);

            if (success)
            {
                TempData["SuccessMessage"] = "User successfully unbanned.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to unban user.";
            }

            return RedirectToAction(nameof(Index));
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


        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Displays page for submitting a final grade
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [Authorize(Roles = "Admin, Service Provider")]
        [HttpGet]
        public ActionResult SubmitFinalGrade(string sectionid, string userid, string createdat)
        {
            try
            {
                ViewBag.CreatedAt = DateTime.Parse(createdat);
                var sectionUser = _sectionUserManager.GetSectionUserById(sectionid, userid);
                SectionUserRecord record = new SectionUserRecord
                {
                    SectionID = sectionid,
                    UserID = userid,
                    FinishedOn = DateOnly.FromDateTime(DateTime.Now),
                    LetterGrade = sectionUser.LetterGrade,
                    Result = ""
                };
                return View("~/Views/Pages/SectionUser/SubmitFinalGrade.cshtml", record);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Validates the data and, if valid, submits a section user record,
        ///          as well as deactivating the associated section user.
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitFinalGrade(SectionUserRecord sectionUserRecord, DateTime createdAt)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    sectionUserRecord.FinishedOn = DateOnly.FromDateTime(DateTime.Now);
                    bool added = _sectionUserRecordManager.AddSectionUserRecord(sectionUserRecord);
                    if (!added)
                    {
                        TempData["ErrorMessage"] = "Failed to submit section user record.";
                        return View("~/Views/Pages/SectionUser/SubmitFinalGrade.cshtml", sectionUserRecord);
                    }
                    else
                    {
                        SectionUser sectionUser = new SectionUser
                        {
                            SectionID = sectionUserRecord.SectionID,
                            UserID = sectionUserRecord.UserID,
                            CreatedAt = createdAt,
                            UpdatedAt = createdAt,
                            LetterGrade = sectionUserRecord.LetterGrade,
                        };
                        bool deactivatedRelatedRecord = _sectionUserManager.DeactivateSectionUser(sectionUser);
                        if (!deactivatedRelatedRecord)
                        {
                            TempData["ErrorMessage"] = "Failed to deactivate related section user.";
                            return View("~/Views/Pages/SectionUser/SubmitFinalGrade.cshtml", sectionUserRecord);
                        }

                        List<SectionUser> sectionUsers = sectionUsers = _sectionUserManager.GetSectionUsers();
                        return View("~/Views/Pages/SectionUser/Index.cshtml", sectionUsers);
                    }
                }
                else
                {
                    return View("~/Views/Pages/SectionUser/SubmitFinalGrade.cshtml", sectionUserRecord);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed while submitting section user record.\n" + ex.Message;
                return View("~/Views/Pages/SectionUser/SubmitFinalGrade.cshtml", sectionUserRecord);
            }
        }
    }
}
