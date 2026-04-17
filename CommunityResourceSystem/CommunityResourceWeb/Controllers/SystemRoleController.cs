using Microsoft.AspNetCore.Mvc;
using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Gabriel Dillon
    /// Created: 04/03/2026
    /// Summary: Handles HTTP requests related to system roles, including retrieving role information 
    /// and managing their active status. This controller interacts with the RoleManager to perform necessary 
    /// operations and returns JSON responses for AJAX calls from the frontend.
    /// Last Updated By: Gabriel Dillon
    /// Last Updated: 04/03/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class SystemRoleController : Controller
    {
        private readonly IUserManager _userManager = new UserManager();
        private readonly IRoleManager _roleManager = new RoleManager();

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: The constructor for the SystemRoleController class. It initializes the controller with 
        /// the necessary services for user and role management.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public SystemRoleController(
        IUserManager userManager, IRoleManager roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles GET requests to the index page of the SystemRoleController. 
        /// This action returns the default view for managing system roles.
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
        /// Summary: Handles GET requests to retrieve a list of all system roles. This action interacts with the RoleManager to 
        /// fetch the role data and returns it as a JSON response for use in AJAX calls from the frontend, allowing dynamic 
        /// updates to the role management interface without requiring a full page reload.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult GetRoles()
        {
            try
            {
                var _roles = _userManager.GetRoles();
                return Json(_roles);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles GET requests to retrieve a list of users associated with a specific role. This action 
        /// takes a role ID as a parameter, interacts with the RoleManager to fetch the user data, and returns it 
        /// as a JSON response for use in AJAX calls from the frontend.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult GetUsersByRole(string roleID)
        {
            try
            {
                var _users = _roleManager.GetUsersByRole(roleID);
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
        /// Summary: Handles GET requests to retrieve detailed information about a specific role. This action takes a role ID 
        /// as a parameter, interacts with the RoleManager to fetch the role details, and returns it as a JSON response for use in 
        /// AJAX calls from the frontend.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpGet]
        public IActionResult GetRoleDetails(string roleID)
        {
            try
            {
                var _role = _roleManager.GetRoleDetails(roleID);
                return Json(_role);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        /// <summary>
        /// Creator: Gabriel Dillon
        /// Created: 04/03/2026
        /// Summary: Handles POST requests to reactivate a specific role. This action takes a Role model as input, interacts with the RoleManager to 
        /// reactivate the role based on its ID, and returns a JSON response indicating the success or failure of the operation 
        /// for use in AJAX calls from the frontend.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        public IActionResult ReactivateRoleStatus([FromBody] Role model)
        {
            try
            {
                _roleManager.ReactivateSystemRole(model.RoleID);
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
        /// Summary: Handles POST requests to deactivate a specific role. This action takes a Role model as input, interacts with the RoleManager to 
        /// deactivate the role based on its ID, and returns a JSON response indicating the success or failure of the operation 
        /// for use in AJAX calls from the frontend.
        /// Last Updated By: Gabriel Dillon
        /// Last Updated: 04/03/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [HttpPost]
        public IActionResult DeactivateRoleStatus([FromBody] Role model)
        {
            try
            {
                _roleManager.DeactivateSystemRole(model.RoleID);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }


    }
}
