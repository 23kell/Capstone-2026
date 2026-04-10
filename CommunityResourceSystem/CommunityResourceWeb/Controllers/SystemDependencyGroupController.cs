using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Gabriel Dillon
    /// Created: 04/03/2026
    /// Summary: Handles HTTP requests related to system dependency groups, including retrieving dependency group 
    /// information and managing their active status. This controller interacts with the DependencyGroupManager to 
    /// perform necessary operations and returns JSON responses for AJAX calls from the frontend.
    /// Last Updated By: Gabriel Dillon
    /// Last Updated: 04/03/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class SystemDependencyGroupController : Controller
    {
        private readonly IUserManager _userManager = new UserManager();
        private readonly IDependencyGroupManager _dependencyGroupManager = new DependencyGroupManager();

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: The constructor for the SystemDependencyGroupController class. It initializes the controller with the 
        /// necessary services for user and dependency group management.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public SystemDependencyGroupController(
        IUserManager userManager, IDependencyGroupManager dependencyGroupManager)
        {
            _userManager = userManager;
            _dependencyGroupManager = dependencyGroupManager;
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles GET requests to the index page of the SystemDependencyGroupController. 
        /// This action returns the default view for managing system dependency groups.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles GET requests to retrieve all system dependency groups. This action interacts with the 
        /// DependencyGroupManager to fetch the list of dependency groups and returns it as a JSON response for use 
        /// in AJAX calls from the frontend, allowing dynamic updates to the dependency group management interface 
        /// without requiring a full page reload.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult GetDependencyGroups()
        {
            try
            {
                var _dependencyGroups = _dependencyGroupManager.GetAllDependencyGroups();
                return Json(_dependencyGroups);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles GET requests to retrieve users associated with a specific dependency 
        /// group. This action takes a dependencyGroupID as a parameter, interacts with the DependencyGroupManager 
        /// to fetch the user data, and returns it as a JSON response for use in AJAX calls from the frontend, 
        /// allowing dynamic updates to the dependency group management interface without requiring a full page reload.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult GetUsersByDependencyGroup(string dependencyGroupID)
        {
            try
            {
                var _users = _dependencyGroupManager.GetUsersByDependencyGroup(dependencyGroupID);
                return Json(_users);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
            
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles GET requests to retrieve details of a specific dependency group based on the provided dependencyGroupID.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult GetDependencyGroupDetails(string dependencyGroupID)
        {
            try
            {
                var _dependencyGroup = _dependencyGroupManager.GetDependencyGroupDetails(dependencyGroupID);
                return Json(_dependencyGroup);
            }
            catch(Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
            
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles POST requests to reactivate a specific dependency group. This action takes a 
        /// DependencyGroup model as input and interacts with the DependencyGroupManager to change the 
        /// status of the specified dependency group to active.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        public IActionResult ReactivateDependencyGroupStatus([FromBody] DependencyGroup model)
        {
            try
            {
                _dependencyGroupManager.ReactivateDependencyGroup(model.DependencyGroupID);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles POST requests to deactivate a specific dependency group. This action takes a 
        /// DependencyGroup model as input and interacts with the DependencyGroupManager to change the 
        /// status of the specified dependency group to inactive.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        public IActionResult DeactivateDependencyGroupStatus([FromBody] DependencyGroup model)
        {
            try
            {
                _dependencyGroupManager.DeactivateDependencyGroup(model.DependencyGroupID);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }
    }
}
