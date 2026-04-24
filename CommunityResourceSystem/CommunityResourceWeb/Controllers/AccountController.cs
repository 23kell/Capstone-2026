// Creator:        Edward McKeown
// Created:        03/09/2026
// Summary:        MVC Controller that handles CRS authentication for the web application.
//                 Mirrors the three-path login logic in WPF LoginPage.xaml.cs:
//                   PATH 1 — Banned user   → redirect to /Account/Banned.
//                   PATH 2 — returnUrl set  → redirect to the originally requested page.
//                   PATH 3 — Normal login   → redirect to /Home/Index.
//                 Uses CRS IUserManager (ADO.NET) instead of ASP.NET Core Identity.
//                 Roles from UserVM are stored as ClaimTypes.Role claims so that
//                 [Authorize(Roles = "...")] and User.IsInRole() work throughout the app.
// Last Updated By: Cameron Bredberg
// Last Updated:    04/17/2026
// What Was Changed: User gets a friendly message instead of the program's exception message
// Last Updated By: Edward McKeown
// Last Updated:    04/06/2026
// What Was Changed: Merged CMW-SYS-05 Account Recovery actions (ForgotPassword,
//                   VerifyOtp, ResetPassword GET/POST) and IPasswordResetTokenManager
//                   injection with Celeste Brammer's Register, Edit, and
//                   StylizePhoneNumber additions. Restored cookie clearing on logout
//                   that was lost in the prior merge.


using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/09/2026
    /// Summary: Handles user authentication for the CRS web application using the CRS
    ///          UserManager and cookie authentication. Provides Login, Logout, Banned,
    ///          and AccessDenied actions.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/09/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class AccountController : Controller
    {
        private readonly IUserManager _userManager;
        private readonly ILogger<AccountController> _logger;
        private readonly IUserSettingsManager _userSettingsManager;
        private readonly IPasswordResetTokenManager _passwordResetTokenManager;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/09/2026
        /// Summary: Constructor — receives IUserManager and ILogger via DI.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/06/2026
        /// What Was Changed: Added IPasswordResetTokenManager parameter (CMW-SYS-05).
        /// </summary>
        public AccountController(
            IUserManager userManager,
            IUserSettingsManager userSettingsManager,
            IPasswordResetTokenManager passwordResetTokenManager,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _userSettingsManager = userSettingsManager;
            _passwordResetTokenManager = passwordResetTokenManager;
            _logger = logger;
        }

        // =====================================================================
        // LOGIN — GET
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/09/2026
        /// Summary: GET — Displays the login form. Stores returnUrl in ViewData so
        ///          the POST action can redirect back to the originally requested page
        ///          after a successful login (mirrors WPF _pendingNavigation pattern).
        ///          Redirects already-authenticated users to Home.
        ///          Route: GET /Account/Login
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/09/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            // Already logged in — send home
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // =====================================================================
        // LOGIN — POST
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/09/2026
        /// Summary: POST — Validates credentials via CRS IUserManager, builds a
        ///          ClaimsPrincipal from the returned UserVM, signs the user in with
        ///          a cookie, then follows one of three paths:
        ///            PATH 1 — Banned role  → /Account/Banned (pending nav skipped).
        ///            PATH 2 — returnUrl set → Redirect(returnUrl).
        ///            PATH 3 — Normal login  → /Home/Index.
        ///          Route: POST /Account/Login
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/17/2026
        /// What Was Changed: User gets a friendly message instead of the program's exception message
        ///     Redirects to error page
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                UserVM userVM = _userManager.LoginUser(model.Email, model.Password);

                if (userVM == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid email or password.");
                    return View(model);
                }

                // PATH 1 — Banned user: blocked from the app entirely.
                //           returnUrl is intentionally ignored, matching WPF behavior.
                if (userVM.Roles.Contains("Banned"))
                {
                    // Sign in with a minimal cookie so Banned view can show user info,
                    // then immediately redirect to the restricted page.
                    await SignInUserAsync(userVM);
                    TempData["BannedUserName"] = userVM.GivenName + " " + userVM.FamilyName;
                    return RedirectToAction(nameof(Banned));
                }

                // Build cookie for authenticated (non-banned) user
                await SignInUserAsync(userVM);

                _logger.LogInformation("User {Email} logged in successfully.", model.Email);

                // PATH 2 — A page was requested before the user was logged in.
                //           ASP.NET Core passes the original URL as returnUrl automatically
                //           when an [Authorize] action is hit while unauthenticated.
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                // PATH 3 — Normal login with no pending destination.
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login error for {Email}", model.Email);
                TempData["ErrorMessage"] = "A login error occurred. Please try again later.";
                return RedirectToAction("Error", "Home");
            }
        }

        // =====================================================================
        // LOGOUT — POST
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/09/2026
        /// Summary: POST — Signs the user out by clearing the auth cookie, then
        ///          redirects to the home page. Mirrors WPF MainWindow.LogOut().
        ///          Also clears the crs-theme and crs-font-size appearance cookies
        ///          (CRS-SYS-103) so the next page load always starts in the
        ///          default light/medium state regardless of what the previous
        ///          user had saved.
        ///          Route: POST /Account/Logout
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Added CRS-SYS-103 cookie clearing on logout.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            _logger.LogInformation("User logged out.");

            // CRS-SYS-103: Clear appearance preference cookies on logout so the
            // next user (or a fresh session) always starts with light/medium defaults.
            // The next authenticated user's preferences are re-applied from the
            // database when they visit Settings or when the head script reads their
            // cookie (which won't exist until they log in and save preferences).
            Response.Cookies.Delete("crs-theme",
                new Microsoft.AspNetCore.Http.CookieOptions { Path = "/" });
            Response.Cookies.Delete("crs-font-size",
                new Microsoft.AspNetCore.Http.CookieOptions { Path = "/" });

            return RedirectToAction("Index", "Home");
        }

        // =====================================================================
        // BANNED — GET
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/09/2026
        /// Summary: GET — Displays the account-restricted page for banned users.
        ///          Mirrors WPF BannedUserPage. No navigation links are shown.
        ///          Route: GET /Account/Banned
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/09/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Banned()
        {
            return View();
        }

        // =====================================================================
        // ACCESS DENIED — GET
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/09/2026
        /// Summary: GET — Displayed when an authenticated user attempts to access
        ///          a resource they do not have the required role for.
        ///          Mirrors the WPF "Authorization Error" MessageBox pattern.
        ///          Route: GET /Account/AccessDenied
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/09/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/27/2026
        /// Summary: Presents an empty account creation form
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/27/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Register()
        {
            ViewBag.IsEdit = false;
            return View();
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/27/2026
        /// Summary: Creates a user account and redirects them to the login page
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/27/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        public IActionResult Register(AccountViewModel model)
        {
            if (ModelState.IsValid)
            {
                UserVM user = new UserVM()
                {
                    Email = model.Email,
                    GivenName = model.GivenName,
                    FamilyName = model.FamilyName,
                    PhoneNumber = model.PhoneNumber == null ? null : _userManager.CleanPhone(model.PhoneNumber),
                    ZipCode = model.ZipCode,
                    StreetAddress = model.StreetAddress
                };
                try
                {
                    if (_userManager.IsDuplicateEmail(user.Email))
                    {
                        TempData["ErrorMessage"] = "The Email you provided is already in use. If this is your email, please login";
                        return View(model);
                    }
                    _userManager.CreateAccount(user, _userManager.HashSha256(model.Password));
                    TempData["SuccessMessage"] = "Successfully created account! Please log in to continue";
                    return RedirectToAction(nameof(Login));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Failed to create account";
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                return View(model);
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/31/2026
        /// Summary: Gets the user's details and populates the edit page
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/31/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        [Authorize]
        public IActionResult Edit()
        {
            try
            {
                var user = _userManager.GetUser(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty);
                AccountViewModel vm = new AccountViewModel()
                {
                    Email = user.Email == null ? "" : user.Email,
                    GivenName = user.GivenName == null ? "" : user.GivenName,
                    FamilyName = user.FamilyName == null ? "" : user.FamilyName,
                    PhoneNumber = StylizePhoneNumber(user.PhoneNumber),
                    ZipCode = user.ZipCode == null ? "" : user.ZipCode,
                    StreetAddress = user.StreetAddress == null ? "" : user.StreetAddress
                };
                ViewBag.IsEdit = true;
                return View("Register", vm);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to get profile details";
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/31/2026
        /// Summary: Updates the user's account if input is valid
        ///          and re-signs in the user to get the updated information
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 03/31/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Edit(AccountViewModel model)
        {
            if (ModelState.IsValid)
            {
                User newUser = new User()
                {
                    Email = model.Email,
                    GivenName = model.GivenName,
                    FamilyName = model.FamilyName,
                    PhoneNumber = model.PhoneNumber == null ? null : _userManager.CleanPhone(model.PhoneNumber),
                    ZipCode = model.ZipCode,
                    StreetAddress = model.StreetAddress
                };
                try
                {
                    string userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                    // Only check duplicate email if user is changing it
                    User oldDetails = _userManager.GetUser(userID);
                    if (!newUser.Email.Equals(oldDetails.Email) && _userManager.IsDuplicateEmail(newUser.Email))
                    {
                        TempData["ErrorMessage"] = "The Email you provided is already in use by another user.";
                        ViewBag.IsEdit = true;
                        return View("Register", model);
                    }

                    if (_userManager.EditAccount(newUser, userID))
                    {
                        TempData["SuccessMessage"] = "Successfully updated account!";

                        // Get updated information
                        newUser = _userManager.GetUserByEmail(model.Email);
                        UserVM newUserVM = new UserVM()
                        {
                            UserID = newUser.UserID,
                            Email = newUser.Email,
                            GivenName = newUser.GivenName,
                            FamilyName = newUser.FamilyName,
                            PhoneNumber = newUser.PhoneNumber,
                            ZipCode = newUser.ZipCode,
                            StreetAddress = newUser.StreetAddress,
                            IsActive = newUser.IsActive,
                            DateTimeout = newUser.DateTimeout,
                            CreatedAt = newUser.CreatedAt,
                            MessagesStatus = newUser.MessagesStatus,
                            Roles = _userManager.GetUserRoles(newUser.Email),
                        };
                        await SignInUserAsync(newUserVM);
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Failed to save changes";
                        ViewBag.IsEdit = true;
                        return View("Register", model);
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Failed to save changes";
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                ViewBag.IsEdit = true;
                return View("Register", model);
            }
        }
		
		// =====================================================================
        // FORGOT PASSWORD — STEP 1 (GET)  CMW-SYS-05
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: GET — Displays the Forgot Password form (Step 1 of Account Recovery).
        ///          The user enters their email address here. Mirrors the email entry panel
        ///          in WPF AccountRecoveryControl.xaml (pnlEmail).
        ///          Route: GET /Account/ForgotPassword
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View("~/Views/Account/ForgotPassword.cshtml", new ForgotPasswordViewModel());
        }

        // =====================================================================
        // FORGOT PASSWORD — STEP 1 (POST)  CMW-SYS-05
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: POST — Receives the email address, calls IPasswordResetTokenManager.SendOTP,
        ///          and routes to Step 2 (VerifyOtp). Mirrors WPF SendRecovery_Click.
        ///
        ///          TWO OUTCOMES:
        ///            EMAIL SENT     → redirect to VerifyOtp view; user checks their inbox.
        ///            EMAIL NOT SENT → redirect to VerifyOtp view with FallbackOtp populated;
        ///                             the view displays the code on-screen (demo / unconfigured).
        ///
        ///          Always succeeds silently for valid emails to avoid user enumeration.
        ///          For invalid emails the accessor will throw, which we catch and suppress.
        ///          Route: POST /Account/ForgotPassword
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Account/ForgotPassword.cshtml", model);

            string fallbackOtp = null;

            try
            {
                bool emailSent = _passwordResetTokenManager.SendOTP(model.Email);

                if (!emailSent)
                {
                    fallbackOtp = _passwordResetTokenManager.LastFallbackOtp;
                    _logger.LogWarning(
                        "Account recovery email could not be sent for {Email}. " +
                        "Falling back to on-screen OTP display.", model.Email);
                }
                else
                {
                    _logger.LogInformation(
                        "Account recovery OTP email sent for {Email}.", model.Email);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Account recovery SendOTP failed for {Email} (address may not exist).",
                    model.Email);
            }

            var vm = new VerifyOtpViewModel
            {
                Email = model.Email,
                FallbackOtp = fallbackOtp
            };
            return View("~/Views/Account/VerifyOtp.cshtml", vm);
        }

        // =====================================================================
        // VERIFY OTP — STEP 2 (GET)  CMW-SYS-05
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: GET — Displays the OTP entry form (Step 2 of Account Recovery).
        ///          Normally not reached directly — users arrive via the POST redirect
        ///          from ForgotPassword. A direct GET lands on an empty form.
        ///          Route: GET /Account/VerifyOtp
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult VerifyOtp()
        {
            return View("~/Views/Account/VerifyOtp.cshtml", new VerifyOtpViewModel());
        }

        // =====================================================================
        // VERIFY OTP — STEP 2 (POST)  CMW-SYS-05
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: POST — Receives the OTP code entered by the user and calls
        ///          IPasswordResetTokenManager.VerifyOTP. On success, passes the
        ///          verified UserID to the ResetPassword view (Step 3). On failure,
        ///          re-renders the form with an error. Mirrors WPF ConfirmOTP_Click.
        ///          Route: POST /Account/VerifyOtp
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult VerifyOtp(VerifyOtpViewModel model)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Account/VerifyOtp.cshtml", model);

            try
            {
                UserVM userVM = _passwordResetTokenManager.VerifyOTP(model.Email, model.OtpCode);

                if (userVM == null)
                {
                    ModelState.AddModelError(string.Empty,
                        "Invalid or expired code. Please check the code and try again.");
                    return View("~/Views/Account/VerifyOtp.cshtml", model);
                }

                _logger.LogInformation(
                    "Account recovery OTP verified for {Email}. Proceeding to password reset.",
                    model.Email);

                var resetVm = new ResetPasswordViewModel { UserID = userVM.UserID };
                return View("~/Views/Account/ResetPassword.cshtml", resetVm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying OTP for {Email}", model.Email);
                ModelState.AddModelError(string.Empty,
                    "An error occurred while verifying your code. Please try again.");
                return View("~/Views/Account/VerifyOtp.cshtml", model);
            }
        }

        // =====================================================================
        // RESET PASSWORD — STEP 3 (GET)  CMW-SYS-05
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: GET — Not used in the normal flow (Step 3 is rendered directly
        ///          from the VerifyOtp POST action). Provided for completeness and
        ///          to prevent a 404 if someone navigates here directly.
        ///          Route: GET /Account/ResetPassword
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult ResetPassword()
        {
            return RedirectToAction(nameof(ForgotPassword));
        }

        // =====================================================================
        // RESET PASSWORD — STEP 3 (POST)  CMW-SYS-05
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: POST — Receives the new password and calls
        ///          IPasswordResetTokenManager.ResetUserPasswordViaEmail with the
        ///          verified UserID carried forward from Step 2. On success, redirects
        ///          to Login with a success message. Mirrors WPF ChangePasswordOTP
        ///          btnSubmit_Click.
        ///          Route: POST /Account/ResetPassword
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Account/ResetPassword.cshtml", model);

            try
            {
                bool success = _passwordResetTokenManager.ResetUserPasswordViaEmail(
                    model.UserID, model.NewPassword);

                if (success)
                {
                    _logger.LogInformation(
                        "Password reset successfully for UserID {UserID}.", model.UserID);
                    TempData["SuccessMessage"] = "Your password has been reset. Please log in.";
                    return RedirectToAction(nameof(Login));
                }

                ModelState.AddModelError(string.Empty,
                    "Password could not be reset. Please try again.");
                return View("~/Views/Account/ResetPassword.cshtml", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting password for UserID {UserID}", model.UserID);
                ModelState.AddModelError(string.Empty,
                    "An unexpected error occurred. Please try again.");
                return View("~/Views/Account/ResetPassword.cshtml", model);
            }
        }


		// =====================================================================
		// Private Helpers
		// =====================================================================

		/// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/09/2026
        /// Summary: Builds a ClaimsPrincipal from a UserVM and signs the user in
        ///          with the CRS cookie authentication scheme. Roles from UserVM
        ///          are stored as individual ClaimTypes.Role claims so that
        ///          [Authorize(Roles = "...")] and User.IsInRole() work throughout
        ///          the application without additional middleware.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/09/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        /// <param name="userVM">The authenticated user's view model from CRS UserManager.</param>
        private async Task SignInUserAsync(UserVM userVM)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userVM.UserID),
                new Claim(ClaimTypes.Email, userVM.Email ?? string.Empty),
                new Claim(ClaimTypes.Name, userVM.GivenName + " " + userVM.FamilyName),
                new Claim(ClaimTypes.GivenName, userVM.GivenName ?? string.Empty),
                new Claim(ClaimTypes.Surname, userVM.FamilyName ?? string.Empty),
            };

            // Each role becomes its own Role claim so [Authorize(Roles = "Admin")] works
            foreach (var role in userVM.Roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = false,   // session cookie — cleared when browser closes
                    AllowRefresh = true
                });
        }


        // =====================================================================
        // SETTINGS — GET
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: GET — Loads the settings page for the currently authenticated
        ///          user (CRS-SYS-103). Retrieves or creates default settings via
        ///          IUserSettingsManager and passes them to the Settings view.
        ///          Route: GET /Account/Settings
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        [Authorize]
        public IActionResult Settings()
        {
            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            try
            {
                var settings = _userSettingsManager.GetOrCreateUserSettings(userID);
                var vm = new UserSettingsViewModel
                {
                    MessagesOptIn = settings.MessagesOptIn,
                    Theme = settings.Theme,
                    FontSize = settings.FontSize
                };
                ViewData["Title"] = "My Settings";
                ViewData["ActivePage"] = "Settings";
                return View("~/Views/Account/Settings.cshtml", vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading settings for user {UserID}", userID);
                TempData["ErrorMessage"] = "Could not load settings.";
                return RedirectToAction("Index", "Home");
            }
        }

        // =====================================================================
        // SETTINGS — POST
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: POST — Validates and saves the user's settings (CRS-SYS-103).
        ///          On success, refreshes the page with a success flash message.
        ///          On validation or save failure, re-renders the form.
        ///          Route: POST /Account/Settings
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/17/2026
        /// What Was Changed: User gets a friendly message instead of the program's exception message
        ///     Redirects to error home page
        /// </summary>
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult Settings(UserSettingsViewModel vm)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Account/Settings.cshtml", vm);

            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            try
            {
                var settings = new UserSettings
                {
                    UserID = userID,
                    MessagesOptIn = vm.MessagesOptIn,
                    Theme = vm.Theme,
                    FontSize = vm.FontSize
                };

                bool saved = _userSettingsManager.SaveUserSettings(settings);

                if (saved)
                    TempData["SuccessMessage"] = "Settings saved successfully.";
                else
                    TempData["ErrorMessage"] = "Settings could not be saved. Please try again.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving settings for user {UserID}", userID);
                TempData["ErrorMessage"] = "Unable to save your settings. Please try again later";
                return RedirectToAction("Error", "Home");
            }

            return RedirectToAction(nameof(Settings));
		}

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 03/27/2026
        /// Summary: Stylizes the phone number output so it's not just a wall of numbers
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/31/2026
        /// What Was Changed: Copied over from the WpfPresentation layer
        /// </summary>
        private string StylizePhoneNumber(string? phoneNumber)
        {
            string output = "";
            if (phoneNumber != null && phoneNumber.Length == 10)
            {
                string firstPart = "(" + phoneNumber.Substring(0, 3) + ") ";
                string secondPart = phoneNumber.Substring(3, 3) + "-" + phoneNumber.Substring(6, 4);
                output = firstPart + secondPart;
            }
            return output;
        }

        /// <summary>
        /// Creator:Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Controller to load the change password page
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/23/2026
        /// What Was Changed: Added summary
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }

        /// <summary>
        /// Creator:Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Controller to change the user's password
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/23/2026
        /// What Was Changed: Changed internal message to friendly message for the user
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            else
            {
                var userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
                try
                {
                    User user = _userManager.GetUser(userID);
                    if(user is null)
                    {
                        TempData["ErrorMessage"] = "An unexpected error occured.";
                        return RedirectToAction("Index", "Home");
                    }
                    if (!_userManager.AuthenticateUser(user.Email, model.OldPassword)) 
                    {
                        TempData["ErrorMessage"] = "Old password does not match.";

                        return View(model);
                    }
                    else
                    {
                        bool isUpdated = false;
                        isUpdated = _userManager.ResetPassword(userID, model.OldPassword , model.NewPassword);
                        if (isUpdated)
                        {
                            TempData["SuccessMessage"] = "Password successfully updated!";
                            return RedirectToAction("Settings", "Account");
                        }
                        else
                        {
                            TempData["ErrorMessage"] = "Failed to update password, please try again later.";
                            return RedirectToAction("Settings", "Account");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error saving settings for user {UserID}", userID);
                    ModelState.AddModelError(string.Empty, "Error saving settings for user");
                    return View("~/Views/Account/ChangePassword.cshtml", model);
                }
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: GET — Renders the read-only "My Account" page (CRS-SYS-121) for the
        ///          signed-in user. Looks up the full user record via IUserManager so
        ///          fields that are NOT stored on the auth cookie claims (street
        ///          address, zip, phone) are displayed alongside the claim-based
        ///          identity data.
        ///          Route: GET /Account/Profile
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [Authorize]
        [HttpGet]
        public IActionResult Profile()
        {
            ViewData["ActivePage"] = "Profile";

            var email = User.FindFirstValue(ClaimTypes.Email)
                        ?? User.Identity?.Name
                        ?? string.Empty;

            var userID = User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? string.Empty;

            var vm = new MyAccountViewModel
            {
                UserID = userID,
                Email = email,
                GivenName = User.FindFirstValue(ClaimTypes.GivenName) ?? string.Empty,
                FamilyName = User.FindFirstValue(ClaimTypes.Surname) ?? string.Empty,
                IsActive = true
            };

            try
            {
                // Load the full user record for fields not carried on claims.
                var user = _userManager.GetUserByEmail(email);
                if (user != null)
                {
                    vm.GivenName = user.GivenName ?? vm.GivenName;
                    vm.FamilyName = user.FamilyName ?? vm.FamilyName;
                    vm.PhoneNumber = user.PhoneNumber ?? string.Empty;
                    vm.ZipCode = user.ZipCode ?? string.Empty;
                    vm.StreetAddress = user.StreetAddress ?? string.Empty;
                    vm.IsActive = user.IsActive;
                }

                // Roles: prefer the auth cookie claim list; fall back to the DB lookup.
                var claimRoles = User.FindAll(ClaimTypes.Role)
                                     .Select(c => c.Value)
                                     .Where(r => !string.IsNullOrWhiteSpace(r))
                                     .Distinct()
                                     .ToList();
                if (claimRoles.Count > 0)
                {
                    vm.Roles = claimRoles;
                }
                else
                {
                    try
                    {
                        vm.Roles = _userManager.GetUserRoles(email) ?? new List<string>();
                    }
                    catch
                    {
                        vm.Roles = new List<string>();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading profile for {Email}", email);
                TempData["ErrorMessage"] =
                    "We couldn't load your full profile. Please try again.";
            }

            return View("~/Views/Account/Profile.cshtml", vm);
        }
    }
}