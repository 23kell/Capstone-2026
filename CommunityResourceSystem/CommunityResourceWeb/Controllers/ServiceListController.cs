using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mono.TextTemplating;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Emilia Keller
    /// Created: 03/27/2026     
    /// Summary: Controller class for servicelists.
    /// Last Updated By: Emilia Keller
    /// Last Updated: 03/27/2026
    /// What Was Changed: inital creation
    /// </summary>
    public class ServiceListController : Controller
    {
        private IServiceListManager _serviceListManager;

        public ServiceListController()
        {
            _serviceListManager = new ServiceListManager();
        }

        // GET: ServiceListController
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller Get Method to get active servicelists w/ filter handling.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        public ActionResult Index(string serviceType, string state)
        {
            List<ServiceListVM> serviceLists = new List<ServiceListVM>();

            try
            {
                // 1. All Service Lists
                if (string.IsNullOrEmpty(serviceType))
                {
                    serviceLists = _serviceListManager.GetActiveServiceLists();
                }
                // 2. Virtual Only (@GetLocations = 0)
                else if (serviceType == "Virtual")
                {
                    // Note: You will need to add this method to your Manager and Interface
                    serviceLists = _serviceListManager.GetActiveServiceListsWithDetailsForFilters();
                }
                // 3. Filter By State (@GetLocations = 1)
                else if (serviceType == "State")
                {
                    serviceLists = _serviceListManager.GetActiveServiceListsWithDetailsForFilters(location: true);

                    // Since the SP returns all locations, we filter by the specific state using LINQ
                    if (!string.IsNullOrEmpty(state))
                    {
                        // Assuming your ServiceListVM has a property named USState based on your SP
                        serviceLists = serviceLists.Where(s => s.USState == state).ToList();
                    }
                }
            }
            catch (Exception)
            {
                // If an error occurs during filtering, return an empty list to avoid crashing the view
                return View(new List<ServiceListVM>());
            }

            return View(serviceLists);
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller Get Method to get inactive servicelists w/ filter handling.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        public ActionResult DeactivatedList(string serviceType, string state) // display a list of something.
        {
            
            List<ServiceListVM> serviceLists = new List<ServiceListVM>();

            try
            {
                // 1. All Service Lists
                if (string.IsNullOrEmpty(serviceType))
                {
                    serviceLists = _serviceListManager.GetActiveServiceLists(false);
                }
                // 2. Virtual Only (@GetLocations = 0)
                else if (serviceType == "Virtual")
                {
                    // Note: You will need to add this method to your Manager and Interface
                    serviceLists = _serviceListManager.GetActiveServiceListsWithDetailsForFilters(false);
                }
                // 3. Filter By State (@GetLocations = 1)
                else if (serviceType == "State")
                {
                    serviceLists = _serviceListManager.GetActiveServiceListsWithDetailsForFilters(false,location: true);

                    // Since the SP returns all locations, we filter by the specific state using LINQ
                    if (!string.IsNullOrEmpty(state))
                    {
                        // Assuming your ServiceListVM has a property named USState based on your SP
                        serviceLists = serviceLists.Where(s => s.USState == state).ToList();
                    }
                }
            }
            catch (Exception)
            {
                // If an error occurs during filtering, return an empty list to avoid crashing the view
                return View(new List<ServiceListVM>());
            }

            return View(serviceLists);
        }

        // GET: ServiceListController/Details/5
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller Get Method to get details of a servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        public ActionResult Details(int id)
        {
            ServiceListVM serviceList = new ServiceListVM();
            try
            {
                serviceList = _serviceListManager.GetDetailsForServiceList(id);
            }
            catch (Exception)
            {
                return RedirectToAction(nameof(Index));

            }

            return View(serviceList);
        }

        // GET: ServiceListController/Create
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller Get Method to Create a servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        public ActionResult Create()
        {
            return View();
        }

        // POST: ServiceListController/Create
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller HttpPost Method to create a servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DataDomain.ServiceListVM serviceListVM)
        {

            try
            {
                if (ModelState.IsValid)
                {
                    _serviceListManager.AddServiceList(serviceListVM);
                    return RedirectToAction(nameof(Index));
                }
                else 
                {
                    throw new Exception("Invalid Form");
                }
            }
            catch (Exception)
            {
                return View(serviceListVM);
            }
        }

        // GET: ServiceListController/Edit/5
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller Get Method to edit a servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        public ActionResult Edit(int id)
        {
            
            try
            {
                
                var serviceList = _serviceListManager.GetDetailsForServiceList(id);
                return View(serviceList);
            }
            catch (Exception)
            {

                return RedirectToAction(nameof(Index));
            }

            
        }

        // POST: ServiceListController/Edit/5
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller HttpPost Method to edit a servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, DataDomain.ServiceListVM serviceListVM)
        {
            try
            {
                
                serviceListVM.ServiceListID = id;
                if (ModelState.IsValid)
                {
                    _serviceListManager.EditServiceList(serviceListVM.ServiceListID, serviceListVM);
                    return RedirectToAction(nameof(Index));
                }
                else 
                {
                    return View(serviceListVM);
                }
                    
            }
            catch
            {
                return View(serviceListVM);
            }
        }


        // GET: ServiceListController/Delete/5
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller Get method for Deactivating servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        public ActionResult Deactivate(int id)
        {
            try
            {
                var serviceListVM = _serviceListManager.GetDetailsForServiceList(id);
                return View(serviceListVM);
                
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
            
            
        }

        // POST: ServiceListController/Delete/5
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller HttpPost method for Deactivating servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Deactivate(int id, IFormCollection collection)
        {
            try
            {
                bool result = _serviceListManager.SetActvationOnServiceList(id);
                if (result)
                {
                    return RedirectToAction(nameof(Index));
                }
                else 
                {
                    ViewBag.ServiceListID = id;
                    ViewBag.Message = "Service List Deactivate Failed";
                    return View("Error");
                }
            }
            catch
            {
                return View();
            }
        }




        // GET: GolfCartController/Deactivate/5 // display the deactivate page
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller Get method for Reactivating servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        public ActionResult Reactivate(int id)
        {
            try
            {
                var serviceListVM = _serviceListManager.GetDetailsForServiceList(id);
                return View(serviceListVM);

            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: GolfCartController/Deactivate/5 // process the deactivate request
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 03/27/2026     
        /// Summary: Controller HttpPost method for Reactivating servicelist.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 03/27/2026
        /// What Was Changed: inital creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reactivate(int id, IFormCollection collection)
        {
            try
            {
                bool result = _serviceListManager.SetActvationOnServiceList(id,true);
                if (result)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ViewBag.ServiceListID = id;
                    ViewBag.Message = "Service List Reactivate Failed";
                    return View("Error");
                }
            }
            catch
            {
                return View();
            }
        }
    }
}
