// Creator:        Edward McKeown
// Created:        03/20/2026
// Summary:        MVC Controller for Announcement Subscriptions (CRS-SR-42).
//                 Index: shows user's subscriptions + available groups.
//                 Subscribe POST: saves a new subscription preference.
//                 Unsubscribe POST: removes a subscription preference.
//                 Requires authentication — actor is Referral Recipient.
// Last Updated By: Edward McKeown
// Last Updated:   03/20/2026
// What Was Changed: Initial Creation.

using CommunityResourceWeb.Models;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Authenticated MVC controller for CRS-SR-42 (Subscribe for
    ///          Announcements). Manages subscription preferences for the
    ///          logged-in Referral Recipient.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    [Authorize]
    public class SubscriptionController : Controller
    {
        private readonly IAnnouncementSubscriptionManager _subscriptionManager;
        private readonly ILogger<SubscriptionController> _logger;

        public SubscriptionController(
            IAnnouncementSubscriptionManager subscriptionManager,
            ILogger<SubscriptionController> logger)
        {
            _subscriptionManager = subscriptionManager;
            _logger = logger;
        }

        // =====================================================================
        // CRS-SR-42  —  Index: Manage Subscriptions
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: GET — Loads the user's current subscriptions and all available
        ///          groups. Maps to CRS-SR-42 Normal Flow steps 1-2.
        ///          Route: /Subscription
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            ViewData["ActivePage"] = "Subscription";
            var vm = new SubscriptionViewModel();

            try
            {
                var userID = User.FindFirstValue(ClaimTypes.NameIdentifier)
                             ?? string.Empty;

                vm.MySubscriptions = _subscriptionManager
                    .GetSubscriptionsByUser(userID)
                    .Select(s => s.GroupsName)
                    .ToList();

                var subscribedSet = vm.MySubscriptions.ToHashSet();

                vm.AvailableGroups = _subscriptionManager
                    .GetAvailableGroups()
                    .Where(g => !subscribedSet.Contains(g))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading subscription page");
                TempData["ErrorMessage"] =
                    $"Unable to load subscriptions: {ex.Message}";
            }

            return View("~/Views/Pages/Subscription/Index.cshtml", vm);
        }

        // =====================================================================
        // CRS-SR-42  —  Subscribe: Save preference
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: POST — Saves a new subscription preference for the user.
        ///          Maps to CRS-SR-42 Normal Flow step 3.
        ///          Route: POST /Subscription/Subscribe
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Subscribe(string GroupsName)
        {
            if (string.IsNullOrWhiteSpace(GroupsName))
            {
                TempData["ErrorMessage"] = "Please select a group to subscribe to.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var userID = User.FindFirstValue(ClaimTypes.NameIdentifier)
                             ?? string.Empty;
                _subscriptionManager.Subscribe(userID, GroupsName);
                TempData["SuccessMessage"] =
                    $"You are now subscribed to \"{GroupsName}\".";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error subscribing to {Group}", GroupsName);
                TempData["ErrorMessage"] =
                    $"Failed to subscribe: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        // =====================================================================
        // CRS-SR-42  —  Unsubscribe: Remove preference
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: POST — Removes a subscription preference for the user.
        ///          Maps to CRS-SR-42 Alternative Flow: recipient changes preferences.
        ///          Route: POST /Subscription/Unsubscribe
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Unsubscribe(string GroupsName)
        {
            if (string.IsNullOrWhiteSpace(GroupsName))
            {
                TempData["ErrorMessage"] = "Please select a subscription to remove.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var userID = User.FindFirstValue(ClaimTypes.NameIdentifier)
                             ?? string.Empty;
                _subscriptionManager.Unsubscribe(userID, GroupsName);
                TempData["SuccessMessage"] =
                    $"You have unsubscribed from \"{GroupsName}\".";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error unsubscribing from {Group}", GroupsName);
                TempData["ErrorMessage"] =
                    $"Failed to unsubscribe: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}