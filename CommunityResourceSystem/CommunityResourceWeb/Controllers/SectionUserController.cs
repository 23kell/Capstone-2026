using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // Added for SelectList
using static System.Collections.Specialized.BitVector32;
using CommunityResourceWeb.Models;
using System.Linq;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Ryan VandenBerg
    /// Created: 04/17/2026
    /// Summary: MVC Controller for SectionUser pages. Handles Index, Details, Create, Edit actions.
    /// Last updated by: GitHub Copilot
    /// Last updated: April 24, 2026
    /// Changes: Added ICourseManager injection to display course names alongside sections in dropdowns.
    /// </summary>
    public class SectionUserController : Controller
    {
        private readonly ISectionUserManager _sectionUserManager;
        private readonly ISectionUserRecordManager _sectionUserRecordManager;
        private readonly IUserManager _userManager;
        private readonly ISectionManager _sectionManager;
        private readonly ICourseManager _courseManager;

        public SectionUserController(
            ISectionUserManager sectionUserManager, 
            ISectionUserRecordManager sectionUserRecordManager, 
            IUserManager userManager, 
            ISectionManager sectionManager,
            ICourseManager courseManager)
        {
            _sectionUserManager = sectionUserManager;
            _sectionUserRecordManager = sectionUserRecordManager;
            _userManager = userManager;
            _sectionManager = sectionManager;
            _courseManager = courseManager;
        }

        private void PopulateDropdowns(string selectedSectionId = null, string selectedUserId = null)
        {
            try
            {
                var sections = _sectionManager.SelectSections();
                var courses = _courseManager.GetAllCourses();
                var users = _userManager.GetUsers();
                
                var sectionList = sections.Select(s => {
                    var course = courses.FirstOrDefault(c => c.CourseID == s.CourseId);
                    return new {
                        SectionId = s.SectionId,
                        SectionDisplay = $"{s.SectionId} - {course?.CourseName ?? "Unknown Course"}"
                    };
                }).ToList();
                
                ViewBag.Sections = new SelectList(sectionList, "SectionId", "SectionDisplay", selectedSectionId);
                
                var userList = users.Select(u => new { 
                    UserID = u.UserID, 
                    Name = $"{u.GivenName} {u.FamilyName}" 
                }).ToList();
                ViewBag.Users = new SelectList(userList, "UserID", "Name", selectedUserId);
            }
            catch (Exception)
            {
                ViewBag.Sections = new SelectList(Enumerable.Empty<SelectListItem>());
                ViewBag.Users = new SelectList(Enumerable.Empty<SelectListItem>());
            }
        }


        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/17/2026
        /// Summary: Returns the Index view displaying a list of all section users.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: April 24, 2026
        /// Changes: Updated to use SectionUserViewModel to display GivenName and FamilyName.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin, Service Provider")]
        public ActionResult Index()
        {
            List<SectionUserViewModel> viewModels = new List<SectionUserViewModel>();
            
            try
            {
                var sectionUsers = _sectionUserManager.GetSectionUsers();
                
                foreach (var su in sectionUsers)
                {
                    var user = _userManager.GetUser(su.UserID);
                    
                    viewModels.Add(new SectionUserViewModel
                    {
                        SectionID = su.SectionID,
                        UserID = su.UserID,
                        GivenName = user?.GivenName,
                        FamilyName = user?.FamilyName,
                        LetterGrade = su.LetterGrade,
                        CreatedAt = su.CreatedAt,
                        UpdatedAt = su.UpdatedAt,
                        Active = su.Active
                    });
                }
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Section user list not available, try again.";
                return RedirectToAction("Error", "Home");
            }
            return View("~/Views/Pages/SectionUser/Index.cshtml", viewModels);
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
        /// Last updated: April 24, 2026
        /// Changes: Now populates dropdown data using PopulateDropdowns
        /// </summary>
        [Authorize(Roles = "Admin, Service Provider")]
        [HttpGet]
        public ActionResult Create()
        {
            PopulateDropdowns();
            return View("~/Views/Pages/SectionUser/Create.cshtml");
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/17/2026
        /// Summary: Handles the POST request for creating a new section user.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: April 24, 2026
        /// Changes: Added PopulateDropdowns inside invalid postbacks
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
                        PopulateDropdowns(sectionUser.SectionID, sectionUser.UserID);
                        return View("~/Views/Pages/SectionUser/Create.cshtml", sectionUser);
                    }

                    _sectionUserManager.CreateSectionUsers(sectionUser);
                    TempData["SuccessMessage"] = "Section user created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    PopulateDropdowns(sectionUser.SectionID, sectionUser.UserID);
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
