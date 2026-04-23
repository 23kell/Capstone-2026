// Creator:         Edward McKeown
// Created:         03/29/2026
// Summary:         MVC Controller for admin Support Ticket pages (CRS-SYS-111/112/113)
//                  and User Warning History page (CRS-SYS-116).
//                  All actions require Admin role.
// Last Updated By: Edward McKeown
// Last Updated:    03/29/2026
// What Was Changed: Initial Creation.

using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Admin controller for Support Ticket management and
    ///                     User Warning History. All actions require Admin role.
    ///                     CRS-SYS-111 — View All Support Tickets
    ///                     CRS-SYS-112 — Update Support Ticket Status
    ///                     CRS-SYS-113 — Close a Resolved Support Ticket
    ///                     CRS-SYS-116 — View User Warning History
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class SupportTicketController : Controller
    {
        private readonly ISupportTicketManager _ticketManager;
        private readonly IRestrictedUserManager _restrictedUserManager;
        private readonly IUserManager _userManager;
        private readonly ILogger<SupportTicketController> _logger;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Constructor with constructor injection per n-tier rules.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public SupportTicketController(
            ISupportTicketManager ticketManager,
            IRestrictedUserManager restrictedUserManager,
            IUserManager userManager,
            ILogger<SupportTicketController> logger)
        {
            _ticketManager = ticketManager;
            _restrictedUserManager = restrictedUserManager;
            _userManager = userManager;
            _logger = logger;
        }

        // =====================================================================
        // CRS-SYS-111 — View All Support Tickets
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            GET — Loads all tickets filtered by the status
        ///                     query-string parameter. Defaults to Open.
        ///                     Route: /SupportTicket/Index
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Index(string status = "Open")
        {
            var vm = new SupportTicketIndexViewModel { StatusFilter = status };

            try
            {
                string filterArg = status.Equals("All", StringComparison.OrdinalIgnoreCase)
                    ? null : status;

                var tickets = _ticketManager.GetTicketsByStatus(filterArg);

                vm.Tickets = tickets
                    .Select(SupportTicketRowViewModel.FromDomain)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading tickets with status {Status}", status);
                TempData["ErrorMessage"] = $"Could not load tickets: {ex.Message}";
            }

            return View("~/Views/Pages/SupportTicket/Index.cshtml", vm);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            GET — Loads detail for a single ticket.
        ///                     CRS-SYS-111 / CRS-SYS-112 / CRS-SYS-113.
        ///                     Route: /SupportTicket/Detail/{id}
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Detail(int id)
        {
            SupportTicket ticket = null;

            try
            {
                ticket = _ticketManager.GetTicketByID(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading ticket {Id}", id);
                TempData["ErrorMessage"] = $"Could not load ticket: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }

            if (ticket == null)
            {
                TempData["ErrorMessage"] = $"Ticket #{id} was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View("~/Views/Pages/SupportTicket/Detail.cshtml",
                new SupportTicketDetailViewModel { Ticket = ticket });
        }

        // =====================================================================
        // CRS-SYS-112 — Update Support Ticket Status
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            POST — Updates the status of a ticket.
        ///                     Route: POST /SupportTicket/UpdateStatus/{id}
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string newStatus)
        {
            string adminUserID = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                                 ?? "SYSTEM";

            try
            {
                _ticketManager.UpdateTicketStatus(id, newStatus, adminUserID);
                TempData["SuccessMessage"] =
                    $"Ticket #{id} status updated to '{newStatus}'.";
            }
            catch (InvalidOperationException ioex)
            {
                TempData["ErrorMessage"] = ioex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating ticket {Id}", id);
                TempData["ErrorMessage"] = $"Could not update ticket: {ex.Message}";
            }

            return RedirectToAction(nameof(Detail), new { id });
        }

        // =====================================================================
        // CRS-SYS-113 — Close a Resolved Support Ticket
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            POST — Closes a support ticket.
        ///                     Route: POST /SupportTicket/Close/{id}
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Close(int id)
        {
            try
            {
                _ticketManager.CloseTicket(id);
                TempData["SuccessMessage"] = $"Ticket #{id} has been closed.";
            }
            catch (InvalidOperationException ioex)
            {
                TempData["ErrorMessage"] = ioex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error closing ticket {Id}", id);
                TempData["ErrorMessage"] = $"Could not close ticket: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        // =====================================================================
        // CRS-SYS-116 — View User Warning History
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            GET — Loads the full restriction and warning history
        ///                     for a specific user, ordered most-recent-first.
        ///                     Route: /SupportTicket/WarningHistory/{userID}
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult WarningHistory(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
            {
                TempData["ErrorMessage"] = "A User ID is required to view warning history.";
                return RedirectToAction(nameof(UserLookup));
            }

            var vm = new UserWarningHistoryViewModel { TargetUserID = userID };

            try
            {
                var history = _restrictedUserManager.GetUserRestrictions(userID);
                // Sort most-recent first in the manager result
                vm.History = history
                    .OrderByDescending(r => r.RestrictedAt)
                    .ToList();

                // Try to get the display name for the page header
                try
                {
                    var user = _userManager.GetUser(userID);
                    if (user != null)
                    {
                        vm.TargetUserName = $"{user.GivenName} {user.FamilyName}".Trim();
                    }
                }
                catch
                {
                    vm.TargetUserName = userID;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading warning history for user {UserID}", userID);
                TempData["ErrorMessage"] = $"Could not load warning history: {ex.Message}";
            }

            return View("~/Views/Pages/SupportTicket/WarningHistory.cshtml", vm);
        }

        // =====================================================================
        // CRS-SYS-116 — User Lookup (entry point for Warning History)
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            GET — Loads all users into a searchable table so the
        ///                     admin can click directly through to any user's warning
        ///                     history without having to know or type a UserID.
        ///                     Route: /SupportTicket/UserLookup
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Replaced raw UserID text input with a full user list.
        /// </summary>
        [HttpGet]
        public IActionResult UserLookup(string search = null)
        {
            var vm = new UserLookupViewModel { Search = search };

            try
            {
                var users = _userManager.GetUsers();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    string s = search.Trim();
                    users = users.Where(u =>
                        (u.GivenName != null && u.GivenName.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                        (u.FamilyName != null && u.FamilyName.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                        (u.Email != null && u.Email.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                        (u.UserID != null && u.UserID.Contains(s, StringComparison.OrdinalIgnoreCase))
                    ).ToList();
                }

                vm.Users = users
                    .Select(UserLookupRowViewModel.FromDomain)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user list for warning history lookup");
                TempData["ErrorMessage"] = $"Could not load users: {ex.Message}";
            }

            return View("~/Views/Pages/SupportTicket/UserLookup.cshtml", vm);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            POST — Accepts the search term and re-renders the list.
        ///                     Route: POST /SupportTicket/UserLookup
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Updated to redirect to GET with search query string.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UserLookup(string userID, string search)
        {
            if (!string.IsNullOrWhiteSpace(userID))
            {
                return RedirectToAction(nameof(WarningHistory), new { userID = userID.Trim() });
            }

            return RedirectToAction(nameof(UserLookup), new { search });
        }

        // =====================================================================
        // CRS-SYS-40  —  Create on Behalf of User: GET (fresh form)
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            GET — Renders the admin "Create Ticket on Behalf
        ///                     of a User" form with no user selected yet. The
        ///                     view starts in search mode; admin types a name
        ///                     or email, clicks Search, picks a row, then fills
        ///                     in the ticket.
        ///                     CRS-SYS-40 — Create Support Ticket (admin path).
        ///                     Route: GET /SupportTicket/CreateOnBehalf
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult CreateOnBehalf()
        {
            ViewData["ActivePage"] = "SupportTickets";

            var vm = new SupportTicketCreateOnBehalfViewModel();
            return View("~/Views/Pages/SupportTicket/CreateOnBehalf.cshtml", vm);
        }

        // =====================================================================
        // CRS-SYS-40  —  Create on Behalf of User: POST (search + submit)
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            POST — Handles both the search-for-user step and
        ///                     the submit-ticket step on a single URL. The form
        ///                     submits a hidden "formAction" value of either
        ///                     "search" or "submit" so this action can branch.
        ///                     Search: runs SearchQuery against IUserManager.GetUsers()
        ///                             and re-renders the view with matches.
        ///                     Submit: requires a TargetUserID (set when admin
        ///                             clicked Select on a row) and the ticket
        ///                             fields. Creates the ticket and redirects
        ///                             to its Detail page.
        ///                     CRS-SYS-40 — Create Support Ticket (admin path).
        ///                     Route: POST /SupportTicket/CreateOnBehalf
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateOnBehalf(
            SupportTicketCreateOnBehalfViewModel vm,
            string formAction)
        {
            ViewData["ActivePage"] = "SupportTickets";

            // ── SEARCH step ─────────────────────────────────────────────────
            if (string.Equals(formAction, "search", StringComparison.OrdinalIgnoreCase))
            {
                // Searching invalidates any prior selection.
                vm.TargetUserID = string.Empty;
                vm.TargetUserFullName = string.Empty;
                vm.TargetUserEmail = string.Empty;

                vm.SearchSubmitted = true;
                vm.SearchResults = RunUserSearch(vm.SearchQuery);

                // Don't surface any ModelState errors from the search phase —
                // Subject / Description aren't expected to be filled in yet.
                ModelState.Clear();

                return View("~/Views/Pages/SupportTicket/CreateOnBehalf.cshtml", vm);
            }

            // ── SUBMIT step ─────────────────────────────────────────────────

            // Re-run the search on POST so the page re-renders in the same
            // visual state (results table still populated) if validation fails.
            if (vm.SearchSubmitted)
            {
                vm.SearchResults = RunUserSearch(vm.SearchQuery);
            }

            // Enforce the "user must be picked" rule manually — we didn't put
            // [Required] on TargetUserID in the VM because it trips during the
            // search step.
            if (!vm.HasSelectedUser)
            {
                ModelState.AddModelError(nameof(vm.TargetUserID),
                    "Please search for and select a user before submitting.");
            }

            if (string.IsNullOrWhiteSpace(vm.TicketSubject))
            {
                ModelState.AddModelError(nameof(vm.TicketSubject),
                    "Please enter a short subject line.");
            }
            if (string.IsNullOrWhiteSpace(vm.TicketDescription))
            {
                ModelState.AddModelError(nameof(vm.TicketDescription),
                    "Please describe the issue in detail.");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Pages/SupportTicket/CreateOnBehalf.cshtml", vm);
            }

            try
            {
                int newTicketID = _ticketManager.AddSupportTicket(
                    vm.TargetUserID,
                    vm.TicketSubject,
                    vm.TicketDescription);

                TempData["SuccessMessage"] =
                    $"Ticket #{newTicketID} created on behalf of {vm.TargetUserFullName}.";

                return RedirectToAction(nameof(Detail), new { id = newTicketID });
            }
            catch (ArgumentException aex)
            {
                ModelState.AddModelError(string.Empty, aex.Message);
                return View("~/Views/Pages/SupportTicket/CreateOnBehalf.cshtml", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error creating ticket on behalf of user {UserID}",
                    vm.TargetUserID);
                ModelState.AddModelError(string.Empty,
                    "We couldn't create the ticket. Please try again.");
                return View("~/Views/Pages/SupportTicket/CreateOnBehalf.cshtml", vm);
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Helper — runs the admin user search against the
        ///                     injected IUserManager. Empty query returns empty.
        ///                     Matches on GivenName, FamilyName, or Email
        ///                     (case-insensitive, partial). Results capped at 25
        ///                     so a ballooning user table can't render a wall
        ///                     of rows.
        ///                     CRS-SYS-40 — Create Support Ticket (admin path).
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private List<SupportTicketUserPickerRow> RunUserSearch(string query)
        {
            var empty = new List<SupportTicketUserPickerRow>();

            if (string.IsNullOrWhiteSpace(query))
            {
                return empty;
            }

            try
            {
                var allUsers = _userManager.GetUsers() ?? new List<DataDomain.User>();
                string q = query.Trim();

                return allUsers
                    .Where(u => u != null)
                    .Where(u =>
                        (!string.IsNullOrEmpty(u.GivenName) &&
                         u.GivenName.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (!string.IsNullOrEmpty(u.FamilyName) &&
                         u.FamilyName.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (!string.IsNullOrEmpty(u.Email) &&
                         u.Email.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0))
                    .OrderBy(u => u.FamilyName)
                    .ThenBy(u => u.GivenName)
                    .Take(25)
                    .Select(SupportTicketUserPickerRow.FromDomain)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running user search for CreateOnBehalf");
                return empty;
            }
        }
    }
}