// Creator:        Edward McKeown
// Created:        04/19/2026
// Summary:        MVC Controller for the user self-service support ticket flow
//                 (CRS-SYS-40). Three actions: Create (GET/POST), Confirmation,
//                 and Index (My Tickets list). Sits separately from
//                 SupportTicketController.cs so it can use [Authorize] without
//                 inheriting the Admin-only restriction the admin controller has.
// Last Updated By: Edward McKeown
// Last Updated:    04/19/2026
// What Was Changed: Initial Creation.

using CommunityResourceWeb.Models;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            04/19/2026
    /// Summary:            User-facing MVC controller for support ticket
    ///                     self-service. Open to any authenticated user (gated
    ///                     by [Authorize]; banned users are already excluded
    ///                     from authenticated-user UI flows by the layout).
    ///                     CRS-SYS-40 — Create Support Ticket.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    [Authorize]
    public class MyTicketsController : Controller
    {
        private readonly ISupportTicketManager _ticketManager;
        private readonly ILogger<MyTicketsController> _logger;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Constructor injection per project n-tier conventions.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public MyTicketsController(
            ISupportTicketManager ticketManager,
            ILogger<MyTicketsController> logger)
        {
            _ticketManager = ticketManager;
            _logger = logger;
        }

        // =====================================================================
        // CRS-SYS-40  —  Index: My Tickets list
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            GET — Renders the signed-in user's submitted tickets,
        ///                     newest first. Empty list shows a friendly empty state
        ///                     with a Create call-to-action.
        ///                     Route: GET /MyTickets
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            ViewData["ActivePage"] = "MyTickets";

            var vm = new MyTicketsViewModel();

            try
            {
                var userID = User.FindFirstValue(ClaimTypes.NameIdentifier)
                             ?? string.Empty;

                if (string.IsNullOrWhiteSpace(userID))
                {
                    TempData["ErrorMessage"] =
                        "We couldn't identify your account. Please log out and log back in.";
                    return View("~/Views/Pages/MyTickets/Index.cshtml", vm);
                }

                var tickets = _ticketManager.GetTicketsByUser(userID);

                vm.Tickets = tickets
                    .Select(SupportTicketRowViewModel.FromDomain)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading My Tickets list");
                TempData["ErrorMessage"] =
                    "We couldn't load your tickets. Please try again.";
            }

            return View("~/Views/Pages/MyTickets/Index.cshtml", vm);
        }

        // =====================================================================
        // CRS-SYS-40  —  Create: GET (blank form)
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            GET — Renders the blank "Submit Support Ticket" form.
        ///                     Route: GET /MyTickets/Create
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["ActivePage"] = "MyTickets";

            var vm = new SupportTicketCreateViewModel();
            return View("~/Views/Pages/MyTickets/Create.cshtml", vm);
        }

        // =====================================================================
        // CRS-SYS-40  —  Create: POST (submit form)
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            POST — Validates the form, calls
        ///                     SupportTicketManager.AddSupportTicket against the
        ///                     signed-in user's ID, and redirects to the
        ///                     confirmation view on success.
        ///                     Route: POST /MyTickets/Create
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SupportTicketCreateViewModel vm)
        {
            ViewData["ActivePage"] = "MyTickets";

            if (!ModelState.IsValid)
            {
                return View("~/Views/Pages/MyTickets/Create.cshtml", vm);
            }

            try
            {
                var userID = User.FindFirstValue(ClaimTypes.NameIdentifier)
                             ?? string.Empty;

                if (string.IsNullOrWhiteSpace(userID))
                {
                    TempData["ErrorMessage"] =
                        "We couldn't identify your account. Please log out and log back in.";
                    return View("~/Views/Pages/MyTickets/Create.cshtml", vm);
                }

                int newTicketID = _ticketManager.AddSupportTicket(
                    userID,
                    vm.TicketSubject,
                    vm.TicketDescription);

                TempData["NewTicketID"] = newTicketID;
                TempData["NewTicketSubject"] = vm.TicketSubject;

                return RedirectToAction(nameof(Confirmation));
            }
            catch (ArgumentException aex)
            {
                ModelState.AddModelError(string.Empty, aex.Message);
                return View("~/Views/Pages/MyTickets/Create.cshtml", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating support ticket");
                ModelState.AddModelError(string.Empty,
                    "We couldn't submit your ticket. Please try again.");
                return View("~/Views/Pages/MyTickets/Create.cshtml", vm);
            }
        }

        // =====================================================================
        // CRS-SYS-40  —  Confirmation
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            GET — Renders the post-submit confirmation page.
        ///                     Reads TicketID and Subject from TempData, set by
        ///                     the Create POST action.
        ///                     Route: GET /MyTickets/Confirmation
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Confirmation()
        {
            ViewData["ActivePage"] = "MyTickets";

            // If the user navigated here directly, send them to the list.
            if (TempData["NewTicketID"] == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var vm = new SupportTicketConfirmationViewModel
            {
                TicketID = (int)TempData["NewTicketID"],
                TicketSubject = TempData["NewTicketSubject"] as string ?? string.Empty
            };

            return View("~/Views/Pages/MyTickets/Confirmation.cshtml", vm);
        }
    }
}
