// Creator:        Edward McKeown
// Created:        03/26/2026
// Summary:        MVC Controller for Admin-only pages. Serves the Admin Panel hub
//                 (Index) and the About page (About). Both actions require the
//                 "Admin" role — mirrors the WPF AdminPanelPage role check and the
//                 AboutWindow which is opened from the Help menu.
//                 Route prefix: /Admin
// Last Updated By: Mouftaou Orou Dramani
// Last Updated:    04/23/2026
// What Was Changed: Added IPasswordResetTokenManager injection and Admin Reset
//                   Password actions (ResetPassword GET list, ResetPasswordConfirm
//                   GET form, ResetPasswordConfirm POST handler).
using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/26/2026
    /// Summary: Controller for the Admin section of the CRS web application.
    ///          All actions are gated to the "Admin" role. Serves the Admin Panel
    ///          navigation hub (Index) and the project About page (About).
    ///          The Admin Panel mirrors the WPF AdminPanelPage.xaml card layout,
    ///          organized by the same six categories: User Management, Service
    ///          Providers, Donations, Programs, Inventory, and Communications.
    ///          The About page mirrors the WPF AboutWindow.xaml content.
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 04/13/2026
    /// What Was Changed: Updated to allow admin to deactivate a user
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ILogger<AdminController> _logger;
		private readonly IUserManager _userManager;
        private readonly IRoleManager _roleManager;
        private readonly IDependencyGroupManager _dependencyGroupManager;
        // Mouftaou Orou Dramani — 04/23/2026: injected for Admin Password Reset feature
        private readonly IPasswordResetTokenManager _passwordResetTokenManager;

        public AdminController(
            ILogger<AdminController> logger,
            IUserManager userManager,
            IRoleManager roleManager,
            IDependencyGroupManager dependencyGroupManager,
            IPasswordResetTokenManager passwordResetTokenManager)
        {
            _logger = logger;
			_userManager = userManager;
            _roleManager = roleManager;
            _dependencyGroupManager = dependencyGroupManager;
            _passwordResetTokenManager = passwordResetTokenManager;
        }

        // =====================================================================
        // Admin Panel — Index
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/26/2026
        /// Summary: GET — Renders the Admin Panel hub page. Passes the current
        ///          admin's display name to the view for the header greeting.
        ///          Mirrors AdminPanelPage.xaml constructor logic that sets
        ///          txtAdminName after verifying the Admin role.
        ///          Route: /Admin  or  /Admin/Index
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            // Pass admin display name to view (mirrors txtAdminName.Text in WPF)
            ViewData["AdminDisplayName"] = User.Identity?.Name ?? "Administrator";
            ViewData["Title"] = "Admin Panel";
            ViewData["ActivePage"] = "Admin";
            return View("~/Views/Pages/Admin/Index.cshtml");
        }

        // =====================================================================
        // About Page
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/26/2026
        /// Summary: GET — Renders the About page for the CRS project, displaying
        ///          project mission, key features, capstone info, full development
        ///          team organized by Scrum Groups 1–5, and Project Leadership.
        ///          Mirrors the content of AboutWindow.xaml.
        ///          Also reachable as Home/About (HomeController delegates here)
        ///          so the footer "About" link works for all authenticated users.
        ///          Route: /Admin/About
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult About()
        {
            ViewData["Title"] = "About";
            ViewData["ActivePage"] = "About";
            return View("~/Views/Pages/Admin/About.cshtml");
        }

        // =====================================================================
        // Stub pass-throughs referenced from _Layout.cshtml sidebar
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/26/2026
        /// Summary: GET — Redirects to the ServiceProvider Index (Manage Users
        ///          sidebar link in _Layout). Placeholder until a dedicated
        ///          web user-management page is built.
        ///          Route: /Admin/Users
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Users()
        {
            // TODO: Replace with dedicated user management view when available
            TempData["InfoMessage"] = "User management is not yet available in the web application.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/26/2026
        /// Summary: GET — Displays the Bans & Restrictions management page.
        ///          Route: /Admin/Bans
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/04/2026
        /// What Was Changed: Now properly routes to the Ban controller Index view.
        /// </summary>
        [HttpGet]
        public IActionResult Bans()
        {
            return RedirectToAction("Index", "Ban");
        }
		
		/// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles the GET request for the AdminUsers view, which displays a 
        /// list of all users in the system. The method retrieves
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/16/2026
        /// What Was Changed: Added error log and error messages
        /// </summary>
        [HttpGet]
        public IActionResult AdminUsers()
        {
            try
            {
                var users = _userManager.GetUsers();
                return View(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading admin list of users");
                TempData["ErrorMessage"] = "Unable to load list of users. Please try again later.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles the GET request for the AdminDetailUser view, which displays detailed information 
        /// about a specific user, including their roles and dependency groups.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult AdminDetailUser(string id, string email)
        {
            try
            {

                var userInfo = _userManager.GetUser(id);
                var userRoles = _userManager.GetUserRoles(email);
                var userDependencyGroups = _dependencyGroupManager.GetSingleUserClaims(id);
                ViewBag.userInfo = userInfo;
                ViewBag.Roles = userRoles;
                ViewBag.DependencyGroups = userDependencyGroups;
                return View(userInfo);
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Error loading user details");
                TempData["ErrorMessage"] = "Unable to load user details. Please try again later.";
                ViewBag.FriendlyMessage = "Unable to load user details. Please try again later.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles the GET request for the AdminUserDetailRolesModify view, which allows 
        /// administrators to modify the roles assigned to a specific user.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult AdminUserDetailRolesModify(string id, string email)
        {
            try
            {
                var userInfo = _userManager.GetUser(id);
                var userRoles = _userManager.GetUserRoles(email);
                var allRoles = _userManager.GetRoles();

                var vm = new AdminUserRolesModifyViewModel
                {
                    UserId = id,
                    Email = email,
                    Name = $"{userInfo.GivenName} {userInfo.FamilyName}",
                    UserRoles = userRoles.ToList(),
                    AllRoles = allRoles.ToList()
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user details");
                string message = "Unable to load user details. Please try again later.";
                TempData["ErrorMessage"] = message;
                ViewBag.FriendlyMessage = message;
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles the GET request to retrieve the roles assigned to a specific user 
        ///     and the list of all available roles in the system.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public JsonResult GetRolesForUser(string email)
        {
            try
            {
                var userRoles = _userManager.GetUserRoles(email);

                var systemRoles = _userManager.GetRoles();

                return Json(new { userRoles, systemRoles });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user roles");
                return Json(new { userRoles = new string[0], systemRoles = new string[0], error = "Error loading user roles" });
            }
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles the POST request to modify the roles 
        ///         assigned to a specific user based on the action specified in the request.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminUserDetailRoleModifyConfirmRoleChange([FromBody] UserRoleChangeRequest request)
        {
            try
            {
                switch (request.Action)
                {
                    case "Add":
                        _roleManager.AddUserRoleAssignment(request.UserId, request.SystemRole);
                        break;
                    case "Update":
                        _roleManager.UpdateUserRole(request.UserId, request.UserRole, request.SystemRole);
                        break;
                    case "Delete":
                        _roleManager.RemoveUserRoleAssignment(request.UserId, request.UserRole);
                        break;
                }

                var updatedUserRoles = _userManager.GetUserRoles(request.Email);
                var updatedSystemRoles = _userManager.GetRoles();

                return Json(new
                {
                    success = true,
                    message = "Role change processed.",
                    userRoles = updatedUserRoles,
                    systemRoles = updatedSystemRoles
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error modifying user role assignment");
                return Json(new { success = false, message = "Error modifying user role assignment" });
            }
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles the GET request for the AdminUserDetailDependencyGroupsModify view
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult AdminUserDetailDependencyGroupsModify(string id, string email)
        {
            try
            {
                var userInfo = _userManager.GetUser(id);
                var userGroups = _dependencyGroupManager.GetSingleUserClaims(id);
                var userGroupsList = userGroups
                                     .Select(g => g.DependencyGroupID)
                                     .ToList();
                var allDependencyGroups = _dependencyGroupManager.GetAllDependencyGroups();
                var allDependencyGroupsList = allDependencyGroups
                                                .Select(g => g.DependencyGroupID)
                                                .ToList();

                var vm = new AdminUserDetailDependencyGroupsModifyViewModel
                {
                    UserId = id,
                    Email = email,
                    Name = $"{userInfo.GivenName} {userInfo.FamilyName}",
                    UserDependencyGroups = userGroupsList,
                    AllDependencyGroups = allDependencyGroupsList
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user dependency groups");
                string message = "Unable to load user dependency groups. Please try again later.";
                TempData["ErrorMessage"] = message;
                ViewBag.FriendlyMessage = message;
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles the GET request to retrieve the dependency groups assigned to a 
        ///     specific user and the list of all available dependency groups in the system.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult GetUserDependencyGroups(string userId)
        {
            try
            {
                var userDependencyGroups = _dependencyGroupManager.GetSingleUserClaims(userId);
                var userDependencyGroupsList = userDependencyGroups
                                     .Select(g => g.DependencyGroupID)
                                     .ToList();
                var systemDependencyGroups = _dependencyGroupManager.GetAllDependencyGroups();
                var systemDependencyGroupsGroupsList = systemDependencyGroups
                                                .Select(g => g.DependencyGroupID)
                                                .ToList();
                return Json(new { userDependencyGroupsList, systemDependencyGroupsGroupsList });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user dependency groups");
                return Json(new { userDependencyUserDependencyGroups = new string[0], AllDependencyGroups = new string[0], error = "Error loading user dependency groups" });
            }
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles the POST request to modify the dependency groups assigned to a 
        /// specific user based on the action specified in the request.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminUserDetailDependencyGroupsModifyConfirmGroupChange([FromBody] UserGroupChangeRequest request)
        {
            try
            {
                switch (request.Action)
                {
                    case "Add":
                        _dependencyGroupManager.CreateUserClaim(request.UserId, request.SystemGroup);
                        break;
                    case "Update":
                        _dependencyGroupManager.UpdateUserClaim(request.UserId, request.UserGroup, request.SystemGroup);
                        break;
                    case "Delete":
                        _dependencyGroupManager.RemoveUserClaim(request.UserId, request.UserGroup);
                        break;
                }

                var updatedUserGroups = _dependencyGroupManager.GetSingleUserClaims(request.UserId);
                var updatedUserGroupsList = updatedUserGroups
                                     .Select(g => g.DependencyGroupID)
                                     .ToList();
                var allUpdatedSystemDependencyGroups = _dependencyGroupManager.GetAllDependencyGroups();
                var allUpdatedSystemDependencyGroupsList = allUpdatedSystemDependencyGroups
                                                .Select(g => g.DependencyGroupID)
                                                .ToList();

                return Json(new
                {
                    success = true,
                    message = "Role change processed.",
                    userGroups = updatedUserGroupsList,
                    systemGroups = allUpdatedSystemDependencyGroupsList
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error modifying user dependency groups");
                return Json(new { success = false, message = "Error modifying user dependency groups" });
            }
        }


        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/13/2026
        /// Summary: Handles button in user detail view for deactivating that user
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/13/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult DeactivateUser(string email)
        {
            try
            {
                bool deactivated = _userManager.DeactivateUserByEmail(email);
                if(deactivated)
                {
                    TempData["SuccessMessage"] = "Successfully deactivated account associated with " + email;
                    return RedirectToAction("AdminUsers");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to deactivate account associated with " + email;
                    return RedirectToAction("AdminUsers");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to deactivate account associated with " + email + ".\n" + ex.Message;
                return View();
            }
        }

        // =====================================================================
        // Admin Password Reset  — Mouftaou Orou Dramani (04/23/2026)
        // Mirrors the WPF AdminResetPasswordPage.xaml/cs flow.
        // =====================================================================

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: GET — Shows a searchable list of all users so the admin can
        ///          pick one whose password needs to be reset. Accepts an optional
        ///          search term that filters by name or email (case-insensitive).
        ///          Route: /Admin/ResetPassword
        /// </summary>
        [HttpGet]
        public IActionResult ResetPassword(string? search)
        {
            try
            {
                var users = _userManager.GetUsers();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    string term = search.Trim().ToLower();
                    users = users.Where(u =>
                        (u.GivenName  ?? "").ToLower().Contains(term) ||
                        (u.FamilyName ?? "").ToLower().Contains(term) ||
                        (u.Email      ?? "").ToLower().Contains(term))
                        .ToList();
                }

                ViewBag.Search = search;
                return View("~/Views/Pages/Admin/ResetPassword.cshtml", users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user list for password reset");
                TempData["ErrorMessage"] = "Unable to load users. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: GET — Shows the password-entry confirmation form for the
        ///          user identified by userID. Pre-fills the display fields (name,
        ///          email, active status) so the admin can confirm they chose the
        ///          right account before typing a new password.
        ///          Route: /Admin/ResetPasswordConfirm?userID=xxx
        /// </summary>
        [HttpGet]
        public IActionResult ResetPasswordConfirm(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
            {
                TempData["ErrorMessage"] = "No user selected.";
                return RedirectToAction(nameof(ResetPassword));
            }

            try
            {
                var user = _userManager.GetUser(userID);
                var vm = new AdminResetPasswordViewModel
                {
                    UserID   = user.UserID   ?? userID,
                    FullName = $"{user.GivenName} {user.FamilyName}".Trim(),
                    Email    = user.Email    ?? "",
                    IsActive = user.IsActive,
                };
                return View("~/Views/Pages/Admin/ResetPasswordConfirm.cshtml", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user for password reset confirm");
                TempData["ErrorMessage"] = "Could not load user details.";
                return RedirectToAction(nameof(ResetPassword));
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: POST — Validates the new password (min 8 chars, confirmation
        ///          match enforced by model annotations) then calls
        ///          IPasswordResetTokenManager.ResetUserPasswordViaEmail which
        ///          hashes the plaintext password and writes it to the database via
        ///          sp_reset_user_password_via_email. Redirects to ResetPassword on
        ///          success so the admin can reset another account if needed.
        ///          Route: POST /Admin/ResetPasswordConfirm
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResetPasswordConfirm(AdminResetPasswordViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Pages/Admin/ResetPasswordConfirm.cshtml", vm);
            }

            try
            {
                bool success = _passwordResetTokenManager.ResetUserPasswordViaEmail(
                    vm.UserID, vm.NewPassword);

                if (success)
                {
                    TempData["SuccessMessage"] =
                        $"Password for {vm.FullName} ({vm.Email}) has been reset successfully.";
                    return RedirectToAction(nameof(ResetPassword));
                }

                ModelState.AddModelError("", "The password could not be updated. The user may be inactive.");
                return View("~/Views/Pages/Admin/ResetPasswordConfirm.cshtml", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting password for user {UserID}", vm.UserID);
                ModelState.AddModelError("", "An error occurred while resetting the password: " + ex.Message);
                return View("~/Views/Pages/Admin/ResetPasswordConfirm.cshtml", vm);
            }
        }
    }
}

