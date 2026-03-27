using DataDomain;
using System.Collections.Generic;

namespace DataAccessInterfaces
{
    public interface IRoleAccessor
    {
        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for adding a new user role relationship
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public int AddUserRoleAssignment(string userID, string roleID);

        /// <summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/12/2026
        /// Summary:            Update a user role with a given user ID and role ID along with the old roleID
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       02/26/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public int EditUserRole(string userID, string oldRoleID, string newRoleID);

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for removing a user role relationship
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public int DeleteUserRoleAssignment(string userID, string roleID);

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for adding a new role into the system
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public int AddNewSystemRole(string roleID, string roleDescription, bool isAdmin);

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/14/2026
        /// Summary:            Method for deactivating a role in the system
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/14/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public int DeactivateSystemRole(string roleID);

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/16/2026
        /// Summary:            Method for reactivating a role in the system
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/16/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public int ReactivateSystemRole(string roleID);

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/20/2026
        /// Summary:            Method for getting a role's details by its ID
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/20/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public Role GetRoleDetails(string roleID);

        /// <Summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/20/2026
        /// Summary:            Method for getting a list of users that have a given role ID
        /// Last Updated By:    Gabriel Dillon
        /// Last Updated:       02/20/2026
        /// What Was Changed:   Initial Creation
        /// <Summary>
        public List<User>? GetUsersWithRole(string roleID);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/20/2026
        /// Summary:            Retrieves all system roles with full details, ordered
        ///                     alphabetically by RoleID. Calls sp_select_all_system_roles.
        ///                     Used by CRS-SYS-64, CRS-SYS-80, and CRS-SYS-81 for
        ///                     populating role filter dropdowns and search lists.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/20/2026
        /// What Was Changed:   Initial Creation
        /// </summary>
        public List<SystemRole> SelectAllSystemRoles();
    }
}