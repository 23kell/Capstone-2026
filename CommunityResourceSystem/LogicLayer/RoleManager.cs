using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;

namespace LogicLayer
{
    /// <summary>
    /// Creator:            Gabriel Dillon
    /// Created:            02/14/2026
    /// Summary:            Manager class for Role operations.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/20/2026
    /// What Was Changed:   Added GetAllSystemRoles to support
    ///                     CRS-SYS-64, CRS-SYS-80, and CRS-SYS-81.
    /// </summary>
    public class RoleManager : IRoleManager
    {
        private IRoleAccessor _roleAccessor;

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Constructor for the normal methods
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public RoleManager()
        {
            _roleAccessor = new RoleAccessor();
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Constructor for the unit tests
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public RoleManager(IRoleAccessor roleAccessor)
        {
            _roleAccessor = roleAccessor;
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for adding a new user role relationship
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public bool AddUserRoleAssignment(string userID, string roleID)
        {
            bool result = false;
            if (roleID.IsNullOrEmpty() || roleID.Trim().Length > 50)
                throw new ArgumentException("Role ID argument for add user role assignment is invalid");
            if (userID.IsNullOrEmpty() || userID.Trim().Length > 50)
                throw new ArgumentException("User ID argument for add user role assignment is invalid");
            try
            {
                result = 1 == _roleAccessor.AddUserRoleAssignment(userID, roleID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Role addition unsuccessful", ex);
            }
            return result;
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for updating a user role relationship
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public bool UpdateUserRole(string userID, string oldRoleID, string newRoleID)
        {
            bool result = false;
            if (userID.IsNullOrEmpty() || oldRoleID.IsNullOrEmpty() || newRoleID.IsNullOrEmpty())
                throw new ArgumentException("An argument in UpdateUserRole cannot be null or empty");
            if (userID.Trim().Length > 50 || oldRoleID.Trim().Length > 50 || newRoleID.Trim().Length > 50)
                throw new ArgumentException("An argument in UpdateUserRole is too large");
            try
            {
                result = 1 == _roleAccessor.EditUserRole(userID, oldRoleID, newRoleID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Role change unsuccessful", ex);
            }
            return result;
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for removing a user role relationship
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public bool RemoveUserRoleAssignment(string userID, string roleID)
        {
            bool result = false;
            if (roleID.IsNullOrEmpty() || roleID.Trim().Length > 50)
                throw new ArgumentException("Role ID argument for remove user role assignment is invalid");
            if (userID.IsNullOrEmpty() || userID.Trim().Length > 50)
                throw new ArgumentException("User ID argument for remove user role assignment is invalid");
            try
            {
                result = 1 == _roleAccessor.DeleteUserRoleAssignment(userID, roleID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Role removal unsuccessful", ex);
            }
            return result;
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for adding a new role to the system
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public bool AddNewSystemRole(string roleID, string roleDescription, bool isAdmin)
        {
            bool result = false;
            if (roleID.IsNullOrEmpty() || roleDescription.IsNullOrEmpty())
                throw new ArgumentException("Argument in AddNewSystemRole cannot be null or empty");
            if (roleDescription.Trim().Length > 250)
                throw new ArgumentException("roleDescription in AddNewSystemRole is too large");
            if (roleID.Trim().Length > 50)
                throw new ArgumentException("roleID in AddNewSystemRole is too large");
            try
            {
                result = 1 == _roleAccessor.AddNewSystemRole(roleID, roleDescription, isAdmin);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("System Role addition unsuccessful", ex);
            }
            return result;
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for deactivating an existing system role
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public bool DeactivateSystemRole(string roleID)
        {
            bool result = false;
            if (roleID.IsNullOrEmpty() || roleID.Trim().Length > 50)
                throw new ArgumentException("Role ID argument for deactivate is invalid");
            try
            {
                result = 1 == _roleAccessor.DeactivateSystemRole(roleID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("System Role deactivation unsuccessful", ex);
            }
            return result;
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/16/2026
        /// Summary:            Method for reactivating an existing system role
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/16/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public bool ReactivateSystemRole(string roleID)
        {
            bool result = false;
            if (roleID.IsNullOrEmpty() || roleID.Trim().Length > 50)
                throw new ArgumentException("Role ID argument for reactivate is invalid");
            try
            {
                result = 1 == _roleAccessor.ReactivateSystemRole(roleID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("System Role reactivation unsuccessful", ex);
            }
            return result;
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/20/2026
        /// Summary:            Method for getting a system role's details
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/20/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public Role GetRoleDetails(string roleID)
        {
            Role roleDetails = null;
            if (roleID.IsNullOrEmpty() || roleID.Trim().Length > 50)
                throw new ArgumentException("Role ID argument for GetRoleDetails is invalid");
            try
            {
                roleDetails = _roleAccessor.GetRoleDetails(roleID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("GetRoleDetails procedure failed", ex);
            }
            return roleDetails;
        }

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/20/2026
        /// Summary:            Method for getting a list of users with a specific role
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/20/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public List<User> GetUsersByRole(string roleID)
        {
            List<User> users = null;
            if (roleID.IsNullOrEmpty() || roleID.Trim().Length > 50)
                throw new ArgumentException("Role ID argument for GetUsersByRole is invalid");
            try
            {
                users = _roleAccessor.GetUsersWithRole(roleID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("GetUsersWithRole procedure failed", ex);
            }
            return users;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/20/2026
        /// Summary:            Retrieves all system roles with full details ordered
        ///                     alphabetically by RoleID. Returns empty list (not null)
        ///                     when no roles are found. Used by CRS-SYS-64, 80, 81.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/20/2026
        /// What Was Changed:   Initial Creation
        /// </summary>
        public List<SystemRole> GetAllSystemRoles()
        {
            List<SystemRole> roles = null;
            try
            {
                roles = _roleAccessor.SelectAllSystemRoles();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("GetAllSystemRoles failed.", ex);
            }
            return roles ?? new List<SystemRole>();
        }
    }
}