using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Caspian Wilson
    /// Created: 04/22/2026
    /// Summary: Controller for handling Volunteer Requests
    /// Last Updated By: Caspian Wilson
    /// Last Updated: 04/23/2026
    /// What Was Changed: Integrated IUserManager for auto-fill; fixed save error by preserving non-form fields.
    /// </summary>
    [Authorize(Roles = "Admin,Volunteer Coordinator")]
    public class VolunteerRequestController : Controller
    {
        private readonly IVolunteerManager _volunteerManager;
        private readonly IUserManager _userManager;

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Constructor for VolunteerRequestController
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public VolunteerRequestController(IVolunteerManager volunteerManager, IUserManager userManager)
        {
            _volunteerManager = volunteerManager;
            _userManager = userManager;
        }

        // GET: VolunteerRequest
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Displays the volunteer requests index with filtering
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ActionResult Index(string statusFilter = "All", string activeFilter = "All")
        {
            try
            {
                ViewBag.StatusFilter = statusFilter;
                ViewBag.ActiveFilter = activeFilter;
                var requests = _volunteerManager.GetAllVolunteerRequestVMs();

                if (!statusFilter.Equals("All"))
                {
                    requests = requests.Where(r => r.StatusID.Equals(statusFilter)).ToList();
                }

                if (activeFilter.Equals("Active"))
                    requests = requests.Where(r => r.Active).ToList();
                else if (activeFilter.Equals("Inactive"))
                    requests = requests.Where(r => !r.Active).ToList();

                return View(requests);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An internal database error occurred while fetching volunteer requests.";
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: VolunteerRequest/Details/5
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Displays the details of a volunteer request
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ActionResult Details(int id)
        {
            try
            {
                var request = _volunteerManager.GetAllVolunteerRequestVMs().FirstOrDefault(r => r.VolunteerID == id);
                if (request == null)
                {
                    TempData["ErrorMessage"] = "Volunteer request not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View("Details", request);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An internal database error occurred while fetching the request.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: VolunteerRequest/Create
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Displays the form to create a volunteer request
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ActionResult Create()
        {
            try
            {
                ViewBag.Title = "Create Volunteer Request";
                ViewBag.Groups = _volunteerManager.GetAllGroups();
                ViewBag.Statuses = _volunteerManager.GetAllStatuses();
                ViewBag.Users = _userManager.GetUsers();
                return View("AddEdit", new VolunteerVM { Active = true, StatusID = "Pending" });
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An internal database error occurred while preparing the form.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: VolunteerRequest/Edit/5
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Displays the form to edit a volunteer request
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ActionResult Edit(int id)
        {
            try
            {
                var request = _volunteerManager.GetAllVolunteerRequestVMs().FirstOrDefault(r => r.VolunteerID == id);
                if (request == null)
                {
                    TempData["ErrorMessage"] = "Volunteer request not found.";
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.Title = "Edit Volunteer Request";
                ViewBag.Groups = _volunteerManager.GetAllGroups();
                ViewBag.Statuses = _volunteerManager.GetAllStatuses();
                ViewBag.Users = _userManager.GetUsers();
                return View("AddEdit", request);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An internal database error occurred while fetching the request.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: VolunteerRequest/Save
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Handles the submission of the add/edit volunteer request form
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 04/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(Volunteer volunteer)
        {
            try
            {
                // Resolve email (from form) to UserID
                if (!string.IsNullOrEmpty(volunteer.UserID))
                {
                    try
                    {
                        var user = _userManager.GetUserByEmail(volunteer.UserID);
                        if (user != null)
                        {
                            volunteer.UserID = user.UserID;
                        }
                    }
                    catch { /* If it's already a UserID or not found, keep it as is or handle error */ }
                }

                if (volunteer.VolunteerID.Equals(0))
                {
                    if (string.IsNullOrEmpty(volunteer.StatusID))
                    {
                        volunteer.StatusID = "Pending";
                    }

                    if (volunteer.Description == null)
                    {
                        volunteer.Description = string.Empty;
                    }
                    if (volunteer.Website == null)
                    {
                        volunteer.Website = string.Empty;
                    }
                    if (volunteer.AvgRequestTime == null)
                    {
                        volunteer.AvgRequestTime = string.Empty;
                    }
                    volunteer.ReviewAvg = "";
                    volunteer.WillingnessDescription = "";


                    _volunteerManager.AddVolunteerRequest(volunteer);
                    TempData["SuccessMessage"] = "Volunteer request created successfully!";
                }
                else
                {
                    var oldVolunteer = _volunteerManager.GetAllVolunteerRequestVMs().FirstOrDefault(r => r.VolunteerID.Equals(volunteer.VolunteerID));
                    if (oldVolunteer != null)
                    {
                        // Preserve non-form fields to avoid data loss and SQL DateTime errors
                        volunteer.Active = oldVolunteer.Active;
                        volunteer.SignedUp = oldVolunteer.SignedUp;
                        volunteer.RequestsCompleted = oldVolunteer.RequestsCompleted;
                        volunteer.RequestsInProgress = oldVolunteer.RequestsInProgress;
                        volunteer.VolunteerHours = oldVolunteer.VolunteerHours;
                        
                        if (string.IsNullOrEmpty(volunteer.ReviewAvg))
                        {
                            volunteer.ReviewAvg = oldVolunteer.ReviewAvg ?? "";
                        }
                        if (volunteer.Description == null)
                        {
                            volunteer.Description = string.Empty;
                        }
                        if (volunteer.Website == null)
                        {
                            volunteer.Website = string.Empty;
                        }
                        if (volunteer.AvgRequestTime == null)
                        {
                            volunteer.AvgRequestTime = string.Empty;
                        }
                        volunteer.WillingnessDescription = "";
                        _volunteerManager.EditVolunteerRequest(oldVolunteer, volunteer);
                        TempData["SuccessMessage"] = "Volunteer request updated successfully!";
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                ViewBag.ErrorMessage = "An internal database error occurred while saving the request.";
                ViewBag.Title = volunteer.VolunteerID == 0 ? "Create Volunteer Request" : "Edit Volunteer Request";
                try
                {
                    ViewBag.Groups = _volunteerManager.GetAllGroups();
                    ViewBag.Statuses = _volunteerManager.GetAllStatuses();
                    ViewBag.Users = _userManager.GetUsers();
                }
                catch { }
                return View("AddEdit", volunteer);
            }
        }

        // POST: VolunteerRequest/Accept
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Accepts a volunteer request
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Accept(int id)
        {
            try
            {
                _volunteerManager.AcceptVolunteerRequest(id);
                TempData["SuccessMessage"] = "Request accepted successfully.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An internal database error occurred while accepting the request.";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: VolunteerRequest/Deny
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Denies a volunteer request
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Deny(int id)
        {
            try
            {
                _volunteerManager.DenyVolunteerRequest(id);
                TempData["SuccessMessage"] = "Request denied successfully.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An internal database error occurred while denying the request.";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: VolunteerRequest/Deactivate
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Deactivates a volunteer request
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Deactivate(int id)
        {
            try
            {
                _volunteerManager.DeactivateVolunteerRequest(id);
                TempData["SuccessMessage"] = "Request deactivated successfully.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An internal database error occurred while deactivating the request.";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: VolunteerRequest/Activate
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 04/24/2026
        /// Summary: Activates a volunteer request
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Activate(int id)
        {
            try
            {
                _volunteerManager.ActivateVolunteerRequest(id);
                TempData["SuccessMessage"] = "Request activated successfully.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An internal database error occurred while activating the request.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}


