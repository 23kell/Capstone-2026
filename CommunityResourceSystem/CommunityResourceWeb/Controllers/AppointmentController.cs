using System.ComponentModel.Design.Serialization;
using System.Diagnostics;
using System.Security.Claims;
using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-03-23
    /// Summary: Controller for Appointment Services
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-03-23
    /// What Was Changed: Inital Creation
    /// </summary>
    [Authorize]
    public class AppointmentController : Controller
    {
        private readonly IAppointmentServiceManager _serviceManager;
        private readonly IServiceProviderManager _serviceProviderManager;
        private readonly ILogger<AppointmentController> _logger;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-23
        /// Summary: Initalizes the interfaces using dependancy injection
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-23
        /// What Was Changed: Inital Creation
        /// </summary>
        public AppointmentController(IAppointmentServiceManager serviceManager,
                                     IServiceProviderManager serviceProviderManager,
                                     ILogger<AppointmentController> logger)
        {
            _serviceManager = serviceManager;
            _serviceProviderManager = serviceProviderManager;
            _logger = logger;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-23
        /// Summary: GET method for the index page. This is a list view of
        ///          appointment services either by the provider id or for a general user
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-23
        /// What Was Changed: Inital Creation
        /// </summary>
        public ActionResult Index(string providerID, string serviceTypeFilter = "all",
                                  string statusFilter = "available", int pageNumber = 1)
        {
            const int PageSize = 15;

            try
            {
                var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                var providers = _serviceProviderManager.GetServiceProvidersByUserId(userID);

                if (providers == null || !providers.Any())
                {
                    TempData["ErrorMessage"] = "No service provider profile found for your account.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading appointment services");
                TempData["ErrorMessage"] = $"Failed to load appointment services: {ex.Message}";
            }


            var vm = new AppointmentServiceIndexVM()
            {
                ProviderID = providerID,
                ServiceTypeFilter = serviceTypeFilter,
                StatusFilter = statusFilter,
            };

            try
            {
                if (!String.IsNullOrEmpty(providerID))
                {
                    vm.ProviderName = _serviceProviderManager.GetServiceProviderById(providerID).OrganizationName;

                    //If a provider is specified get there appointments
                    vm.Services = _serviceManager.GetAppointmentServiceByProviderPaginated(providerID,
                                                                                           status: statusFilter,
                                                                                           serviceType: serviceTypeFilter,
                                                                                           pageNumber: pageNumber,
                                                                                           pageSize: PageSize);
                }
                else
                {
                    // No providerID supplied
                    // Display All appointmetns
                    vm.Services = _serviceManager.GetAppointmentServicePaginated(status: statusFilter,
                                                                                 serviceType: serviceTypeFilter,
                                                                                 pageNumber: pageNumber,
                                                                                 pageSize: PageSize);

                }

                // Fill filter boxes with options
                vm.ServiceTypes = _serviceManager.GetAppointmentServiceTypes();

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading appointment services");
                TempData["ErrorMessage"] = $"Failed to load appointment services: {ex.Message}";
            }


            return View("~/Views/Pages/Appointment/Index.cshtml", vm);
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-31
        /// Summary: GET method for the detail page.
        ///          Displays the content about one Appointment Service
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-31
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpGet]
        public ActionResult Details(int appointmentID)
        {
            try
            {
                // Gets the providers id
                var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                var providers = _serviceProviderManager.GetServiceProvidersByUserId(userID);
                ViewBag.ProviderIDs = providers.Select(provider => provider.ProviderID);


                // Gets the current appointment
                var appointment = _serviceManager.GetAppointmentServiceByID(appointmentID);
                if (appointment == null)
                {
                    TempData["ErrorMessage"] = "Appointment service not found.";
                    return RedirectToAction(nameof(Index));
                }

                // Gets related services
                ViewBag.RelatedServices = _serviceManager.GetRelatedAppointmentServices(appointmentID,appointment.ServiceType);

                return View("~/Views/Pages/Appointment/Details.cshtml",appointment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading appointment service details");
                TempData["ErrorMessage"] = $"Could not load service: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-24
        /// Summary: GET method for the create page. This is a create view for
        ///          appointment services prefill the appointment with the 
        ///          provider's information
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-24
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        public ActionResult Create()
        {
            AppointmentService service = new AppointmentService();

            // Gets tomorrow's date to display as default
            var tomorrow = DateTime.Now.AddDays(1);

            try
            {
                // Gets the users provider information if the user doesn't have
                // a provider account return them to the general list view
                var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                var provider = _serviceProviderManager.GetServiceProvidersByUserId(userID)[0];

                if (provider == null)
                {
                    TempData["ErrorMessage"] = "No service provider profile found for your account.";
                    return RedirectToAction(nameof(Index));
                }

                // Sets default values to display for the user
                service = new AppointmentService()
                {
                    ProviderID = provider.ProviderID,
                    SlotDate = DateOnly.FromDateTime(tomorrow),
                    SlotTime = new TimeOnly(8, 0),
                    StreetAddress = provider.Address,
                    City = provider.City,
                    State = provider.State,
                    ZipCode = provider.ZipCode,
                    Email = provider.Email,
                    Phone = provider.PhoneNumber,
                    Website = provider.Website == null ? "" : provider.Website,
                    ServiceSpecialties = provider.ServiceAreas,
                    Requirements = provider.EligibilityRequirements,
                    BeforeInstructions = provider.BeforeInstructions == null ? "" : provider.BeforeInstructions,
                    DuringInstructions = provider.DuringInstructions == null ? "" : provider.DuringInstructions,
                    AfterInstructions = provider.AfterInstructions == null ? "" : provider.AfterInstructions,
                    OnlineBooking = provider.OnlineBooking,
                    PhoneCheckIn = provider.PhoneCheckIn,
                    OnlineQueueSystem = provider.OnlineQueueSystem,
                    AdvanceNotice = provider.RecommendedArrivalWindow == null ? "" : provider.RecommendedArrivalWindow,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resolving provider for current user");
                TempData["ErrorMessage"] = $"Unable to load create an appointment: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }

            return View("~/Views/Pages/Appointment/Create.cshtml", service);
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-24
        /// Summary: POST method for the create page. Validates the requirements here
        ///          becuase of a validation timing issue. Then tries to add the new service to the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-24
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AppointmentService appointmentService, List<string> requirementsList)
        {
            // Requirements need to be validated here instead of using
            // [Required] because of validation timing
            if (requirementsList == null || !requirementsList.Any())
            {
                ModelState.AddModelError("Requirements", "At least one requirement is required.");
            }
            else
            {
                appointmentService.Requirements = string.Join(",", requirementsList);
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Pages/Appointment/Create.cshtml", appointmentService);
            }

            try
            {
                int newID = _serviceManager.AddAppointmentService(appointmentService);
                var newService = _serviceManager.GetAppointmentServiceByID(newID);

                if (newService != null)
                {
                    TempData["SuccessMessage"] = $"Appointment service '{newService.ServiceName}' created successfully!";
                    return RedirectToAction(nameof(Details), new { appointmentID = newID });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating appointment service");
                ModelState.AddModelError(string.Empty, $"Unexpected error: {ex.InnerException?.Message}");

            }
            return View("~/Views/Pages/Appointment/Create.cshtml", appointmentService);
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-25
        /// Summary: GET method for the edit page. This is a edit view for
        ///          appointment services prefill the appointment with the 
        ///          old appointment's information
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-25
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        public ActionResult Edit(int appointmentID)
        {
            AppointmentService service = new AppointmentService();

            try
            {
                service = _serviceManager.GetAppointmentServiceByID(appointmentID);

                if (service == null)
                {
                    TempData["ErrorMessage"] = "Appointment service not found.";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading appointment service for edit");
                TempData["ErrorMessage"] = $"Could not load service: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }

            return View("~/Views/Pages/Appointment/Edit.cshtml", service);
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-24
        /// Summary: POST method for the edit page. Validates the requirements here
        ///          becuase of a validation timing issue.
        ///          Then tries to update the service in the database.
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-24
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AppointmentService appointmentService, List<string> requirementsList)
        { 

            if (string.IsNullOrWhiteSpace(appointmentService.ModificationReason))
            {
                ModelState.AddModelError("ModificationReason", "A reson for modification is required.");
            }

            if (requirementsList == null || !requirementsList.Any())
            {
                ModelState.AddModelError("Requirements", "At least one requirement is required.");
            }
            else
            {
                appointmentService.Requirements = string.Join(",", requirementsList);
            }


            try
            {
                var oldService = _serviceManager.GetAppointmentServiceByID(appointmentService.AppointmentSlotID);
                appointmentService.BookedCount = oldService.BookedCount;
                appointmentService.Status = oldService.Status;

                if (!ModelState.IsValid)
                {
                    return View("~/Views/Pages/Appointment/Edit.cshtml", appointmentService);
                }

                bool wasUpdated = _serviceManager.EditAppointmentService(appointmentService, oldService);

                if (wasUpdated)
                {
                    TempData["SuccessMessage"] = $"Appointment service '{appointmentService.ServiceName}' updated successfully!";
                    return RedirectToAction(nameof(Details), new { appointmentID = appointmentService.AppointmentSlotID });
                }
                else
                {
                    return RedirectToAction(nameof(Index), new { providerID = appointmentService.ProviderID });
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating appointment service");
                TempData["ErrorMessage"] = $"Could not update service: {ex.Message}";
                return View("~/Views/Pages/Appointment/Edit.cshtml", appointmentService);
            }

        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-27
        /// Summary: POST method for the edit's page deactivation box.
        ///          Validates the deativation boxes server side.
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-27
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public ActionResult Deactivate(string providerID, int appointmentID, string reason, string notes, string timing)
        {

            if (string.IsNullOrWhiteSpace(reason))
            {
                TempData["ErrorMessage"] = "A deactivation reason is required.";
                return RedirectToAction(nameof(Edit), new { appointmentID = appointmentID });
            }

            try
            {
                _serviceManager.DeactivateAppointmentService(appointmentID, reason, notes, timing);

                TempData["SuccessMessage"] = "Appointment service has been deactivated.";
                return RedirectToAction(nameof(Index), new { providerID = providerID });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating your appointment service");
                TempData["ErrorMessage"] = $"Could not deactivate service: {ex.Message}";
                return RedirectToAction(nameof(Edit), new { appointmentID = appointmentID });
            }

        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-27
        /// Summary: POST method for the edit's page reactivation button
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-27
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        [ValidateAntiForgeryToken]
        public ActionResult Reactivate(string providerID, int appointmentID)
        {
            try
            {
                _serviceManager.ReactivateAppointmentService(appointmentID);

                TempData["SuccessMessage"] = "Appointment service has been reactivated.";
                return RedirectToAction(nameof(Index), new { providerID = providerID });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reactivating your appointment service");
                TempData["ErrorMessage"] = $"Could not reactivate service: {ex.Message}";
                return RedirectToAction(nameof(Edit), new { appointmentID = appointmentID });
            }

        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-23
        /// Summary: Get method for the Index page from the Home page's My Appointments tab.
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-23
        /// What Was Changed: Inital Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        public IActionResult MyServices()
        {
            try
            {
                var userID = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

                var providers = _serviceProviderManager.GetServiceProvidersByUserId(userID);

                if (providers == null || !providers.Any())
                {
                    TempData["ErrorMessage"] = "No service provider profile found for your account.";
                    return RedirectToAction(nameof(Index));
                }

                return RedirectToAction(nameof(Index), new { providerId = providers[0].ProviderID });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resolving provider for current user");
                TempData["ErrorMessage"] = $"Unable to load appointments: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
