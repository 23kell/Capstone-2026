// Creator:         Edward McKeown
// Created:         04/18/2026
// Summary:         MVC Controller for the Employee-actor Service Referral Case
//                  feature. Handles Index (MyCaseload / AllCases), Details,
//                  Create (GET/POST), Edit (GET/POST), Assign (GET/POST),
//                  Close (POST), ClientHistory, and Report. Authorized to
//                  Admin, Manager, Coordinator, and Staff roles — civilian
//                  and Volunteer roles cannot reach these actions. Views
//                  live in Views/Pages/ServiceReferralCase/.
// Last Updated By: Edward McKeown
// Last Updated:    04/19/2026
// What Was Changed: Replaced unsupported u.Roles dropdown filter with a
//                   cascading Role→Employee pattern. Role dropdown now
//                   populated from IRoleManager.GetAllSystemRoles() minus
//                   the Banned role; Employee dropdown starts empty and
//                   is populated via the new GetUsersByRole AJAX action
//                   that calls IRoleManager.GetUsersByRole(roleID).
//                   Removed the StaffishRoles constant — no longer needed
//                   since User domain class has no Roles collection and
//                   role filtering now happens through IRoleManager.

using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/18/2026
    /// Summary: MVC Controller for the Service Referral Case feature,
    ///          serving CRS-SYS-55 through CRS-SYS-61. Gated to the four
    ///          staff-ish roles in the project Role table: Admin, Manager,
    ///          Coordinator, Staff. Inside actions, finer-grained checks
    ///          enforce "Staff can only see their own caseload; Admin and
    ///          Manager see all cases; Coordinator can assign but not
    ///          close-without-sign-off."
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/19/2026
    /// What Was Changed: Added Role-filter cascade. Role dropdown populated
    ///                   from IRoleManager on Create/Assign; Employee
    ///                   dropdown repopulated via GetUsersByRole AJAX.
    /// </summary>
    [Authorize(Roles = "Admin,Manager,Coordinator,Staff")]
    public class ServiceReferralCaseController : Controller
    {
        private readonly IServiceReferralCaseManager _caseManager;
        private readonly IUserManager _userManager;
        private readonly IServiceProviderManager _serviceProviderManager;
        private readonly IRoleManager _roleManager;
        private readonly ILogger<ServiceReferralCaseController> _logger;
        private readonly IReferralManager _referralManager;

        public ServiceReferralCaseController(
            IServiceReferralCaseManager caseManager,
            IUserManager userManager,
            IServiceProviderManager serviceProviderManager,
            IRoleManager roleManager,
            ILogger<ServiceReferralCaseController> logger,
            IReferralManager referralManager)
        {
            _caseManager = caseManager;
            _userManager = userManager;
            _serviceProviderManager = serviceProviderManager;
            _roleManager = roleManager;
            _logger = logger;
            _referralManager = referralManager;
        }

        // =====================================================================
        // CRS-SYS-56  —  Index: MyCaseload / AllCases
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: GET — Loads the current employee's assigned caseload
        ///          (Staff) or all cases in the system (Admin/Manager).
        ///          Coordinator sees only their own assigned cases by default
        ///          but can flip to "All cases" via ?allCases=true.
        ///          Route: /ServiceReferralCase, /ServiceReferralCase/Index
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Index(bool allCases = false, bool includeClosed = false)
        {
            ViewData["ActivePage"] = "CaseManagement";

            var vm = new ServiceReferralCaseListViewModel
            {
                IncludeClosed = includeClosed,
                AllCasesView = allCases && CanViewAllCases()
            };

            try
            {
                var userID = CurrentUserID();
                var cases = vm.AllCasesView
                    ? _caseManager.GetAllCases(includeClosed)
                    : _caseManager.GetCasesByAssignedEmployee(userID, includeClosed);

                var userLookup = BuildUserLookup();
                vm.CaseCards = cases
                    .Select(c => new ServiceReferralCaseCardViewModel(
                        c, ResolveUserDisplay(userLookup, c.ClientUserID)))
                    .ToList();

                vm.SupervisorMode = CanViewAllCases();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading case list");
                TempData["ErrorMessage"] =
                    $"Unable to load cases: {ex.Message}";
            }

            return View(
                "~/Views/Pages/ServiceReferralCase/Index.cshtml", vm);
        }

        // =====================================================================
        // CRS-SYS-56 — Details
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: GET — Loads a single case by ID with progress notes and
        ///          ownership check. Staff can only view their own assigned
        ///          cases or cases they created; Admin, Manager, Coordinator
        ///          may view any case.
        ///          Route: /ServiceReferralCase/Details/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Details(int id)
        {
            ViewData["ActivePage"] = "CaseManagement";

            try
            {
                var theCase = _caseManager.GetCaseById(id);
                if (!UserMaySeeCase(theCase))
                {
                    TempData["ErrorMessage"] =
                        "You do not have permission to view this case.";
                    return RedirectToAction(nameof(Index));
                }

                var notes = _caseManager.GetNotesByCase(id);
                var userLookup = BuildUserLookup();
                var vm = new ServiceReferralCaseDetailViewModel(
                    theCase, notes, userLookup,
                    TryGetProviderName(theCase.AssignedServiceProviderID));
                vm.CanEdit = UserMayEdit(theCase);

                return View(
                    "~/Views/Pages/ServiceReferralCase/Details.cshtml", vm);
            }
            catch (InvalidOperationException)
            {
                TempData["ErrorMessage"] = "Case not available.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading case detail {Id}", id);
                TempData["ErrorMessage"] = $"Failed to load case: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // =====================================================================
        // CRS-SYS-55 — Create GET/POST
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: GET — Returns the blank Create Case form populated with
        ///          the client, role, and provider dropdowns. The
        ///          Assigned-Employee dropdown is intentionally empty on
        ///          first render — it fills after the user picks a role,
        ///          via the GetUsersByRole AJAX endpoint.
        ///          Route: /ServiceReferralCase/Create
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: EmployeeOptions no longer pre-populated.
        ///                   Added RoleOptions to VM and LoadFormDropdowns.
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["ActivePage"] = "CaseManagement";
            var vm = new ServiceReferralCaseCreateViewModel();
            LoadFormDropdowns(vm);
            return View(
                "~/Views/Pages/ServiceReferralCase/Create.cshtml", vm);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: POST — Validates the new case form and calls CreateCase.
        ///          Redirects to Details on success.
        ///          Route: POST /ServiceReferralCase/Create
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ServiceReferralCaseCreateViewModel vm)
        {
            ViewData["ActivePage"] = "CaseManagement";
            if (!ModelState.IsValid)
            {
                LoadFormDropdowns(vm);
                return View(
                    "~/Views/Pages/ServiceReferralCase/Create.cshtml", vm);
            }

            try
            {
                // Normalize the optional civilian-referral link. Empty
                // <input type="number"> can arrive as 0 instead of null
                // depending on browser; NullIfZeroOrMissing coerces both
                // to null so the FK constraint is only evaluated when a
                // real referral ID was supplied.
                int? sourceRefID = NullIfZeroOrMissing(vm.SourceRecipientReferralID);

                var theCase = new ServiceReferralCase
                {
                    ClientUserID = vm.ClientUserID,
                    CreatedByEmployeeID = CurrentUserID(),
                    AssignedEmployeeID = NullIfBlank(vm.AssignedEmployeeID),
                    AssignedServiceProviderID = NullIfBlank(vm.AssignedServiceProviderID),
                    AssignedServiceListID = null,
                    CaseTitle = vm.CaseTitle?.Trim(),
                    CaseDescription = vm.CaseDescription?.Trim() ?? string.Empty,
                    ReferralType = vm.ReferralType ?? "General",
                    Priority = vm.Priority ?? "Normal",
                    SourceRecipientReferralID = sourceRefID
                };

                int newID = _caseManager.CreateCase(theCase);
                TempData["SuccessMessage"] =
                    $"Case created. Case ID: {newID}";
                return RedirectToAction(nameof(Details), new { id = newID });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating case");
                ModelState.AddModelError(string.Empty,
                    $"Unable to create case: {ex.Message}");
                LoadFormDropdowns(vm);
                return View(
                    "~/Views/Pages/ServiceReferralCase/Create.cshtml", vm);
            }
        }

        // =====================================================================
        // CRS-SYS-57 — Edit GET/POST (field edits)
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: GET — Returns the Edit Case form pre-populated with the
        ///          existing case's field values. Cases already Closed cannot
        ///          be edited.
        ///          Route: /ServiceReferralCase/Edit/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewData["ActivePage"] = "CaseManagement";
            try
            {
                var theCase = _caseManager.GetCaseById(id);
                if (!UserMayEdit(theCase))
                {
                    TempData["ErrorMessage"] =
                        "You do not have permission to edit this case.";
                    return RedirectToAction(nameof(Details), new { id });
                }
                if (theCase.Status == "Closed")
                {
                    TempData["ErrorMessage"] =
                        "Closed cases cannot be edited.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                var vm = ServiceReferralCaseEditViewModel.FromDomain(theCase);
                return View(
                    "~/Views/Pages/ServiceReferralCase/Edit.cshtml", vm);
            }
            catch (InvalidOperationException)
            {
                TempData["ErrorMessage"] = "Case not available.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: POST — Validates and applies field edits via UpdateCase.
        ///          Route: POST /ServiceReferralCase/Edit/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ServiceReferralCaseEditViewModel vm)
        {
            ViewData["ActivePage"] = "CaseManagement";
            if (!ModelState.IsValid)
                return View(
                    "~/Views/Pages/ServiceReferralCase/Edit.cshtml", vm);

            try
            {
                var existing = _caseManager.GetCaseById(id);
                if (!UserMayEdit(existing))
                {
                    TempData["ErrorMessage"] =
                        "You do not have permission to edit this case.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                existing.CaseTitle = vm.CaseTitle?.Trim();
                existing.CaseDescription = vm.CaseDescription?.Trim() ?? string.Empty;
                existing.ReferralType = vm.ReferralType ?? "General";
                existing.Priority = vm.Priority ?? "Normal";
                existing.Status = vm.Status ?? existing.Status;

                _caseManager.UpdateCase(existing);
                TempData["SuccessMessage"] = "Case updated.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating case {Id}", id);
                ModelState.AddModelError(string.Empty,
                    $"Unable to update case: {ex.Message}");
                return View(
                    "~/Views/Pages/ServiceReferralCase/Edit.cshtml", vm);
            }
        }

        // =====================================================================
        // CRS-SYS-59 — Assign GET/POST
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: GET — Returns the Assign form for a case. Coordinator,
        ///          Manager, and Admin roles may assign; Staff-only users
        ///          are redirected.
        ///          Route: /ServiceReferralCase/Assign/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Added RoleOptions population via
        ///                   LoadAssignDropdowns.
        /// </summary>
        [HttpGet]
        public IActionResult Assign(int id)
        {
            ViewData["ActivePage"] = "CaseManagement";
            if (!CanAssign())
            {
                TempData["ErrorMessage"] =
                    "Only Coordinators, Managers, or Admins may assign cases.";
                return RedirectToAction(nameof(Details), new { id });
            }
            try
            {
                var theCase = _caseManager.GetCaseById(id);
                if (theCase.Status == "Closed")
                {
                    TempData["ErrorMessage"] =
                        "Closed cases cannot be reassigned.";
                    return RedirectToAction(nameof(Details), new { id });
                }
                var vm = ServiceReferralCaseAssignViewModel.FromDomain(theCase);
                LoadAssignDropdowns(vm);
                return View(
                    "~/Views/Pages/ServiceReferralCase/Edit.cshtml", vm);
            }
            catch (InvalidOperationException)
            {
                TempData["ErrorMessage"] = "Case not available.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: POST — Applies the assignment via AssignCase.
        ///          Route: POST /ServiceReferralCase/Assign/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Assign(int id, ServiceReferralCaseAssignViewModel vm)
        {
            ViewData["ActivePage"] = "CaseManagement";
            if (!CanAssign())
            {
                TempData["ErrorMessage"] =
                    "Only Coordinators, Managers, or Admins may assign cases.";
                return RedirectToAction(nameof(Details), new { id });
            }
            if (!ModelState.IsValid)
            {
                LoadAssignDropdowns(vm);
                return View(
                    "~/Views/Pages/ServiceReferralCase/Edit.cshtml", vm);
            }
            try
            {
                _caseManager.AssignCase(
                    id,
                    NullIfBlank(vm.AssignedEmployeeID),
                    NullIfBlank(vm.AssignedServiceProviderID),
                    vm.AssignedServiceListID);
                TempData["SuccessMessage"] = "Case assignment updated.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning case {Id}", id);
                ModelState.AddModelError(string.Empty,
                    $"Unable to assign case: {ex.Message}");
                LoadAssignDropdowns(vm);
                return View(
                    "~/Views/Pages/ServiceReferralCase/Edit.cshtml", vm);
            }
        }

        // =====================================================================
        // CRS-SYS-58 — Close
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: GET — Returns the Close Case form (reason prompt).
        ///          Route: /ServiceReferralCase/Close/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Close(int id)
        {
            ViewData["ActivePage"] = "CaseManagement";
            try
            {
                var theCase = _caseManager.GetCaseById(id);
                if (!UserMayEdit(theCase))
                {
                    TempData["ErrorMessage"] =
                        "You do not have permission to close this case.";
                    return RedirectToAction(nameof(Details), new { id });
                }
                if (theCase.Status == "Closed")
                {
                    TempData["ErrorMessage"] =
                        "This case is already closed.";
                    return RedirectToAction(nameof(Details), new { id });
                }
                var vm = new ServiceReferralCaseCloseViewModel
                {
                    CaseID = id,
                    CaseTitle = theCase.CaseTitle
                };
                return View(
                    "~/Views/Pages/ServiceReferralCase/Close.cshtml", vm);
            }
            catch (InvalidOperationException)
            {
                TempData["ErrorMessage"] = "Case not available.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: POST — Calls CloseCase with the supplied reason.
        ///          Route: POST /ServiceReferralCase/Close/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Close(int id, ServiceReferralCaseCloseViewModel vm)
        {
            ViewData["ActivePage"] = "CaseManagement";
            if (!ModelState.IsValid)
                return View(
                    "~/Views/Pages/ServiceReferralCase/Close.cshtml", vm);

            try
            {
                bool closed = _caseManager.CloseCase(
                    id, vm.ClosureReason?.Trim(), CurrentUserID());
                if (closed)
                    TempData["SuccessMessage"] = "Case closed.";
                else
                    TempData["ErrorMessage"] =
                        "Case could not be closed (it may already be closed).";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error closing case {Id}", id);
                ModelState.AddModelError(string.Empty,
                    $"Unable to close case: {ex.Message}");
                return View(
                    "~/Views/Pages/ServiceReferralCase/Close.cshtml", vm);
            }
        }

        // =====================================================================
        // CRS-SYS-57 — AddNote (POST only, redirects back to Details)
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: POST — Adds a progress note to a case and redirects
        ///          back to Details. Called from the inline form on Details.
        ///          Route: POST /ServiceReferralCase/AddNote/{id}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddNote(int id, string noteText)
        {
            try
            {
                var theCase = _caseManager.GetCaseById(id);
                if (!UserMayEdit(theCase))
                {
                    TempData["ErrorMessage"] =
                        "You do not have permission to add notes to this case.";
                    return RedirectToAction(nameof(Details), new { id });
                }
                if (string.IsNullOrWhiteSpace(noteText))
                {
                    TempData["ErrorMessage"] = "Note text cannot be empty.";
                    return RedirectToAction(nameof(Details), new { id });
                }
                _caseManager.AddCaseNote(new ServiceReferralCaseNote
                {
                    CaseID = id,
                    AuthorEmployeeID = CurrentUserID(),
                    NoteText = noteText.Trim()
                });
                TempData["SuccessMessage"] = "Progress note added.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding note to case {Id}", id);
                TempData["ErrorMessage"] =
                    $"Unable to add note: {ex.Message}";
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // =====================================================================
        // CRS-SYS-60 — ClientHistory
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: GET — Returns the complete case history for a client
        ///          (including closed cases). Route parameter is a UserID.
        ///          Route: /ServiceReferralCase/ClientHistory/{clientUserID}
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult ClientHistory(string clientUserID)
        {
            ViewData["ActivePage"] = "CaseManagement";
            if (string.IsNullOrWhiteSpace(clientUserID))
            {
                TempData["ErrorMessage"] = "Client ID is required.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new ServiceReferralCaseClientHistoryViewModel
            {
                ClientUserID = clientUserID
            };

            try
            {
                var cases = _caseManager.GetCasesByClient(clientUserID);
                var userLookup = BuildUserLookup();
                vm.ClientDisplayName =
                    ResolveUserDisplay(userLookup, clientUserID);
                vm.CaseCards = cases
                    .Select(c => new ServiceReferralCaseCardViewModel(
                        c, vm.ClientDisplayName))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading client history {ClientId}",
                    clientUserID);
                TempData["ErrorMessage"] =
                    $"Unable to load client history: {ex.Message}";
            }

            return View(
                "~/Views/Pages/ServiceReferralCase/ClientHistory.cshtml", vm);
        }

        // =====================================================================
        // CRS-SYS-61 — Report
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: GET — Returns the grouped case-count report, filterable
        ///          by OpenedDate range. Admin and Manager only.
        ///          Route: /ServiceReferralCase/Report
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Report(DateTime? startDate, DateTime? endDate)
        {
            ViewData["ActivePage"] = "CaseManagement";
            if (!CanViewAllCases())
            {
                TempData["ErrorMessage"] =
                    "Only Managers and Admins may view reports.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new ServiceReferralCaseReportViewModel
            {
                StartDate = startDate,
                EndDate = endDate
            };

            try
            {
                vm.Rows = _caseManager.GetCaseReport(startDate, endDate);
            }
            catch (ArgumentException argEx)
            {
                TempData["ErrorMessage"] = argEx.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating report");
                TempData["ErrorMessage"] =
                    $"Unable to generate report: {ex.Message}";
            }

            return View(
                "~/Views/Pages/ServiceReferralCase/Report.cshtml", vm);
        }

        // =====================================================================
        // AJAX endpoint — GetUsersByRole (for cascading dropdown)
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: AJAX — Returns a JSON list of users holding the given
        ///          role, for the cascading Role → Employee dropdown on
        ///          the Create and Assign case forms. Mirrors the shape
        ///          returned by /SystemRole/GetUsersByRole (userID,
        ///          givenName, familyName, email) so existing client
        ///          patterns apply.
        ///          Route: /ServiceReferralCase/GetUsersByRole?roleID=...
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult GetUsersByRole(string roleID)
        {
            if (string.IsNullOrWhiteSpace(roleID))
                return Json(Array.Empty<object>());

            try
            {
                var users = _roleManager.GetUsersByRole(roleID)
                             ?? new List<User>();
                var payload = users
                    .OrderBy(u => u.FamilyName)
                    .ThenBy(u => u.GivenName)
                    .Select(u => new
                    {
                        userID = u.UserID,
                        givenName = u.GivenName,
                        familyName = u.FamilyName,
                        email = u.Email,
                        displayText =
                            $"{u.GivenName} {u.FamilyName}".Trim()
                    })
                    .ToList();
                return Json(payload);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error fetching users for role {RoleID}", roleID);
                return Json(Array.Empty<object>());
            }
        }

        // =====================================================================
        // Private helpers
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: Returns the UserID claim from the current auth cookie.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private string CurrentUserID() =>
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: True for users who may see every case in the system.
        ///          Used by the report and all-cases supervisor view.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private bool CanViewAllCases() =>
            User.IsInRole("Admin") || User.IsInRole("Manager");

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: True for users who may reassign cases.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private bool CanAssign() =>
            User.IsInRole("Admin") ||
            User.IsInRole("Manager") ||
            User.IsInRole("Coordinator");

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: Row-level ownership check for viewing. Supervisors see
        ///          every case; Staff users see only cases assigned to them
        ///          or created by them.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private bool UserMaySeeCase(ServiceReferralCase c)
        {
            if (CanViewAllCases() || User.IsInRole("Coordinator")) return true;
            var userID = CurrentUserID();
            return c.AssignedEmployeeID == userID ||
                   c.CreatedByEmployeeID == userID;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: Row-level ownership check for editing (same as view
        ///          for now — Staff may edit cases they own).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private bool UserMayEdit(ServiceReferralCase c) => UserMaySeeCase(c);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: Populates client, role, and provider dropdowns on the
        ///          Create form's ViewModel. EmployeeOptions is intentionally
        ///          left empty — it populates client-side via the cascading
        ///          GetUsersByRole AJAX call after a role is picked.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Replaced staff-role filter with role-dropdown
        ///                   population. Banned role excluded from list.
        /// </summary>
        private void LoadFormDropdowns(ServiceReferralCaseCreateViewModel vm)
        {
            try
            {
                var allUsers = _userManager.GetUsers()
                    ?? new List<User>();
                vm.ClientOptions = allUsers
                    .OrderBy(u => u.FamilyName)
                    .ThenBy(u => u.GivenName)
                    .Select(u => new UserOption(u))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not load users for client dropdown");
                vm.ClientOptions = new List<UserOption>();
            }

            vm.RoleOptions = LoadActiveRoles();
            vm.EmployeeOptions = new List<UserOption>();  // starts empty — see class comment

            try
            {
                vm.ProviderOptions = _serviceProviderManager
                    .GetAllServiceProviders()
                    .Where(p => p.Active)
                    .OrderBy(p => p.OrganizationName)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not load providers");
                vm.ProviderOptions = new List<DataDomain.ServiceProvider>();
            }
            // Source-referral dropdown — loads every referral, then the
            // Razor view filters client-side via the ReferralFilter radios.
            // One round-trip per form render, no re-fetch on filter change.
            try
            {
                var allRefs = _referralManager.GetAllReferrals()
                    ?? new List<Referral>();
                vm.AvailableReferrals = allRefs
                    .Select(r => new ReferralDropdownOption(r))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not load referrals for Source Referral dropdown");
                vm.AvailableReferrals = new List<ReferralDropdownOption>();
            }

        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: Populates role + provider dropdowns on the Assign form.
        ///          Employee dropdown left empty — see LoadFormDropdowns.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Replaced staff-role filter with role-dropdown
        ///                   population.
        /// </summary>
        private void LoadAssignDropdowns(ServiceReferralCaseAssignViewModel vm)
        {
            vm.RoleOptions = LoadActiveRoles();
            vm.EmployeeOptions = new List<UserOption>();  // starts empty

            try
            {
                vm.ProviderOptions = _serviceProviderManager
                    .GetAllServiceProviders()
                    .Where(p => p.Active)
                    .OrderBy(p => p.OrganizationName)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not load providers");
                vm.ProviderOptions = new List<DataDomain.ServiceProvider>();
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Fetches all active system roles, excluding the Banned
        ///          role. Shared by Create and Assign dropdown loaders.
        ///          Returns an empty list on error rather than throwing,
        ///          so a RoleManager outage degrades gracefully to a
        ///          non-functional dropdown rather than a 500.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private List<RoleOption> LoadActiveRoles()
        {
            try
            {
                var roles = _roleManager.GetAllSystemRoles()
                             ?? new List<SystemRole>();
                return roles
                    .Where(r => r.RoleActive &&
                                !string.Equals(r.RoleID, "Banned",
                                    StringComparison.OrdinalIgnoreCase))
                    .OrderBy(r => r.RoleID)
                    .Select(r => new RoleOption(r))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not load roles for dropdown");
                return new List<RoleOption>();
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: Builds a UserID → display-name lookup once per request.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private Dictionary<string, string> BuildUserLookup()
        {
            var lookup = new Dictionary<string, string>();
            try
            {
                foreach (var u in _userManager.GetUsers() ?? new List<User>())
                {
                    if (string.IsNullOrEmpty(u.UserID)) continue;
                    lookup[u.UserID] = $"{u.GivenName} {u.FamilyName}".Trim();
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not build user lookup");
            }
            return lookup;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: Resolves a user ID to a display name via the lookup.
        ///          Returns the raw ID if not found.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private string ResolveUserDisplay(
            Dictionary<string, string> lookup, string userID)
        {
            if (string.IsNullOrWhiteSpace(userID)) return "(unknown)";
            return lookup != null && lookup.TryGetValue(userID, out var name) &&
                   !string.IsNullOrWhiteSpace(name) ? name : userID;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: Resolves a provider ID to its organization name. Returns
        ///          the raw ID if lookup fails.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private string TryGetProviderName(string providerID)
        {
            if (string.IsNullOrWhiteSpace(providerID)) return string.Empty;
            try
            {
                var p = _serviceProviderManager.GetServiceProviderById(providerID);
                return p?.OrganizationName ?? providerID;
            }
            catch
            {
                return providerID;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: Returns null for blank / whitespace strings, otherwise
        ///          the original string. Used when mapping dropdown "(none)"
        ///          selections to null DB values.
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/18/2026
        /// Summary: Returns null when the string is null, empty, or only whitespace.
        ///          Used to normalize empty form fields so they are persisted as
        ///          NULL rather than empty string (avoids FK mismatch on
        ///          AssignedEmployeeID/AssignedServiceProviderID).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/18/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private static string NullIfBlank(string s) =>
            string.IsNullOrWhiteSpace(s) ? null : s;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Returns null when the nullable int is null OR zero. The model
        ///          binder for <input type="number"> can coerce an empty input
        ///          to 0 on some browsers/framework combos instead of null,
        ///          which then violates the SourceRecipientReferralID → Referral
        ///          FK. Using this helper normalizes "no referral linked" to
        ///          NULL regardless of which form we get back.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private static int? NullIfZeroOrMissing(int? value) =>
            (value.HasValue && value.Value > 0) ? value : null;
    }
}