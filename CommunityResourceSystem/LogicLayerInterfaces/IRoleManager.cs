using DataDomain;
using System.Collections.Generic;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator:            Gabriel Dillon
    /// Created:            02/14/2026
    /// Summary:            Interface for the RoleManager.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/20/2026
    /// What Was Changed:   Added GetAllSystemRoles to support
    ///                     CRS-SYS-64, CRS-SYS-80, and CRS-SYS-81.
    /// </summary>
    public interface IRoleManager
    {
        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for adding a new user role relationship
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public bool AddUserRoleAssignment(string userID, string roleID);

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for updating an existing user role relationship
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public bool UpdateUserRole(string userID, string oldRoleID, string newRoleID);

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for removing an existing user role relationship
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public bool RemoveUserRoleAssignment(string userID, string roleID);

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for adding a new role to the system
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public bool AddNewSystemRole(string roleID, string roleDescription, bool isAdmin);

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for deactivating an existing system role
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public bool DeactivateSystemRole(string roleID);

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/16/2026
        /// Summary:            Method for reactivating an existing system role
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/16/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public bool ReactivateSystemRole(string roleID);

        /// <summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/20/2026
        /// Summary:            Get a specific role's details
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       02/20/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public Role GetRoleDetails(string roleID);

        /// <summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/20/2026
        /// Summary:            Get all of the users assigned to a specific role
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       02/20/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<User> GetUsersByRole(string roleID);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/20/2026
        /// Summary:            Retrieves all system roles with full details ordered
        ///                     alphabetically by RoleID. Used by CRS-SYS-64, 80, 81
        ///                     for populating role filter dropdowns and search lists.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/20/2026
        /// What Was Changed:   Initial Creation
        /// </summary>
        public List<SystemRole> GetAllSystemRoles();
    }
}