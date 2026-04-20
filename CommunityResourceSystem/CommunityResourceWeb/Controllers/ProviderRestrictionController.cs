using System.Security.Claims;
using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 04/02/2026
    /// Summary: MVC Controller for the Provider Restriction classes.
    /// Last Updated By: Lawson Bradenburg
    /// Last Updated: 04/02/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    [Authorize]
    public class ProviderRestrictionController : Controller
    {
        private readonly IProviderRestrictionManager _providerRestrictionManager;
        private readonly IUserManager _userManager;
        private readonly IServiceProviderManager _serviceProviderManager;
        private readonly ILogger<ProviderRestrictionController> _logger;

        public ProviderRestrictionController(IProviderRestrictionManager restrictionManager, IUserManager userManager, ILogger<ProviderRestrictionController> logger, IServiceProviderManager serviceProviderManager)
        {
            _providerRestrictionManager = restrictionManager;
            _userManager = userManager;
            _logger = logger;
            _serviceProviderManager = serviceProviderManager;

        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/02/2026
        /// Summary: The index which gets all Provider Restrictions based on passed in criteria.
        /// Last Updated By: Lawson Bradenburg
        /// Last Updated: 04/03/2026
        /// What Was Changed: Fixed issues in filtering and got added a default so providerID would not be null at start.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Coordinator")]
        public ActionResult Index(string? providerID, string? activeFilter, string? restrictionType, DateTime? startDate, DateTime? endDate)
        {
            var vm = new ProviderRestrictionIndexViewModel()
            {
                ProviderID = providerID,
                ActiveFilter = activeFilter ?? "Active",
                RestrictionType = restrictionType,
                StartDate = startDate,
                EndDate = endDate
            };

            try
            {
                string userID = User.FindFirstValue(ClaimTypes.NameIdentifier);


                var providers = _serviceProviderManager.GetServiceProvidersByUserId(userID);

                vm.ServiceProviders = providers;


                if (string.IsNullOrWhiteSpace(providerID) && providers.Any())
                {
                    providerID = providers.First().ProviderID;
                }

                vm.ProviderID = providerID;

                var active = _providerRestrictionManager
     .GetAllProviderRestrictionsByActive(providerID, true);

                var inactive = _providerRestrictionManager
                    .GetAllProviderRestrictionsByActive(providerID, false);

                var all = active
                    .Concat(inactive)
                    .Select(ProviderRestrictionVM.FromProviderRestriction)
                    .ToList();

                vm.RestrictionTypes = _providerRestrictionManager.GetProviderRestrictionTypes();
                vm.RestrictionTypes.Remove("<-- Select one -->");



                IEnumerable<ProviderRestrictionVM> filtered = vm.ActiveFilter switch
                {
                    "Inactive" => all.Where(p => !p.Active),
                    "All" => all,
                    _ => all.Where(p => p.Active)
                };

                if (!string.IsNullOrWhiteSpace(restrictionType))
                {
                    filtered = filtered.Where(p => p.RestrictionType == restrictionType);
                }

                if (startDate.HasValue)
                {
                    filtered = filtered.Where(p => p.RestrictionDuration >= startDate.Value);
                }

                if (endDate.HasValue)
                {
                    filtered = filtered.Where(p => p.RestrictionDuration <= endDate.Value);
                }

                vm.Restrictions = filtered
                    .OrderBy(p => p.ProviderID)
                    .ToList();
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.Controller = "ProviderRestriction";
                ViewBag.Action = "Index";
                ViewBag.LinkText = "Return to Index";
                return RedirectToAction("Error", "Home");
            }

            return View("~/Views/Pages/ProviderRestriction/Index.cshtml", vm);
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/03/2026
        /// Summary: The controller for getting details for a restriction based on a passed in ID.
        /// Last Updated By: Lawson Bradenburg
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Coordinator")]
        public ActionResult Details(int id)
        {
            ProviderRestrictionVM restriction;
            try
            {
                restriction = _providerRestrictionManager.GetAProviderRestrictionByID(id);
                restriction.RestrictionID = id;
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.Controller = "ProviderRestriction";
                ViewBag.Action = "Details";
                ViewBag.LinkText = "Return to Index";
                return RedirectToAction("Error", "Home");
            }
            return View("~/Views/Pages/ProviderRestriction/Details.cshtml", restriction);
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/03/2026
        /// Summary: The controller sending a user to the create page.
        /// Last Updated By: Lawson Bradenburg
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Coordinator")]
        public ActionResult Create()
        {
            var vm = new ProviderRestrictionFormViewModel();

            string userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            try
            {

            
            var providers = _serviceProviderManager.GetServiceProvidersByUserId(userID);

            vm.ServiceProviders = providers;
            vm.RestrictionTypes = _providerRestrictionManager.GetProviderRestrictionTypes();
            vm.RestrictionTypes.Remove("<-- Select one -->");
            vm.UserID = userID;

            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.Controller = "ProviderRestriction";
                ViewBag.Action = "Index";
                ViewBag.LinkText = "Return to Index";
                return RedirectToAction("Error", "Home");
            }

            return View("~/Views/Pages/ProviderRestriction/Create.cshtml", vm);
        }


        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/03/2026
        /// Summary: The controller for taking back an object created from the fields of the page
        ///     and attempting to add it to the database.
        /// Last Updated By: Lawson Bradenburg
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [Authorize(Roles = "Admin,Manager,Coordinator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProviderRestrictionFormViewModel vm)
        {
            ProviderRestriction restriction;

            if (!ModelState.IsValid)
            {
                string userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

                vm.ServiceProviders = _serviceProviderManager.GetServiceProvidersByUserId(userID);
                vm.RestrictionTypes = _providerRestrictionManager.GetProviderRestrictionTypes();
                vm.RestrictionTypes.Remove("<-- Select one -->");
                vm.UserID = userID;

                return View("~/Views/Pages/ProviderRestriction/Create.cshtml", vm);
            }

            try
            {

                if (vm.AdditionalNotes.IsNullOrEmpty())
                {
                    vm.AdditionalNotes = "None";
                }
                restriction = new ProviderRestriction
                {
                    UserID = _userManager.GetUserByEmail(vm.Email).UserID,
                    ProviderID = vm.ProviderID,
                    RestrictionDuration = vm.RestrictionDuration,
                    RestrictionReason = vm.RestrictionReason,
                    RestrictionType = vm.RestrictionType,
                    AdditionalNotes = vm.AdditionalNotes,
                };
                _providerRestrictionManager.AddProviderRestriction(restriction);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.Controller = "ProviderRestriction";
                ViewBag.Action = "Create";
                ViewBag.LinkText = "Return to Index";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/03/2026
        /// Summary: The controller for sending a user to the edit page with an object gotten by its ID.
        /// Last Updated By: Lawson Bradenburg
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Coordinator")]
        public ActionResult Edit(int id)
        {
            ProviderRestrictionVM providerRestriction;
            ProviderRestrictionFormViewModel restriction;
            try
            {
                string userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
                providerRestriction = _providerRestrictionManager.GetAProviderRestrictionByID(id);
                restriction = new ProviderRestrictionFormViewModel
                {
                    RestrictionID = id,
                    UserID = providerRestriction.UserID,
                    Email = _userManager.GetUser(userID).Email,
                    RestrictionDuration = providerRestriction.RestrictionDuration,
                    RestrictionReason = providerRestriction.RestrictionReason,
                    RestrictionType = providerRestriction.RestrictionType,
                    AdditionalNotes = providerRestriction.AdditionalNotes,
                    RestrictionTypes = _providerRestrictionManager.GetProviderRestrictionTypes(),
                    ServiceProviders = _serviceProviderManager.GetServiceProvidersByUserId(userID),
                };
                restriction.RestrictionTypes.Remove("<-- Select one -->");
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.Controller = "ProviderRestriction";
                ViewBag.Action = "Edit";
                ViewBag.LinkText = "Return to Index";
                return RedirectToAction("Error", "Home");
            }
            return View("~/Views/Pages/ProviderRestriction/Edit.cshtml", restriction);
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/03/2026
        /// Summary: The controller taking the input from a user and attempting to build a provider 
        ///     restriction and add it to the database.
        /// Last Updated By: Lawson Bradenburg
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Coordinator")]
        public ActionResult Edit(ProviderRestrictionFormViewModel providerRestriction)
        {
            ProviderRestriction restriction;
            try
            {
                if (ModelState.IsValid)
                {
                    restriction = new ProviderRestriction
                    {
                        RestrictionID = providerRestriction.RestrictionID,
                        RestrictionDuration = providerRestriction.RestrictionDuration,
                        RestrictionReason = providerRestriction.RestrictionReason,
                        RestrictionType = providerRestriction.RestrictionType,
                        ProviderID = providerRestriction.ProviderID,
                        Active = providerRestriction.Active,
                        AdditionalNotes = providerRestriction.AdditionalNotes,
                        CreatedAt = providerRestriction.CreatedAt,
                        UpdatedAt = DateTime.Now,
                        UserID = providerRestriction.UserID,
                    };
                    _providerRestrictionManager.ModifyProviderRestriction(restriction);
                    return RedirectToAction(nameof(Index));
                }
                return View("~/Views/Pages/ProviderRestriction/Edit.cshtml", providerRestriction);
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;

                ViewBag.Controller = "ProviderRestriction";
                ViewBag.Action = "Edit";
                ViewBag.LinkText = "Return to Index";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/03/2026
        /// Summary: The controller for deactivating a restriction based on its ID.
        /// Last Updated By: Lawson Bradenburg
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Coordinator")]
        public ActionResult Delete(int id)
        {
            try
            {
                _providerRestrictionManager.DeactivateProviderRestriction(id);
                TempData["SuccessMessage"] = "The restriction has been successfully deactivated.";
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.Controller = "ProviderRestriction";
                ViewBag.Action = "Delete";
                ViewBag.LinkText = "Return to Index";
                return RedirectToAction("Error", "Home");
            }
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/17/2026
        /// Summary: The controller for reactivating a restriction based on its ID.
        /// Last Updated By: Lawson Bradenburg
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Coordinator")]
        public ActionResult Reactivate(int id)
        {
            try
            {
                _providerRestrictionManager.ReactivateProviderRestriction(id);
                TempData["SuccessMessage"] = "The restriction has been successfully reactivated.";
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.Controller = "ProviderRestriction";
                ViewBag.Action = "Reactivate";
                ViewBag.LinkText = "Return to Index";
                return RedirectToAction("Error", "Home");
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
