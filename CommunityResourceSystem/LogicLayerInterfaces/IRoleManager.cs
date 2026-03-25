using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <Summary>
    /// Creator:			Gabriel Dillon
    /// Created:			02/14/2026
    /// Summary:			Interface for the RoleManager
    /// Last Updated By:	Gabriel Dillon
    /// Last Updated:		02/14/2026
    /// What Was Changed:	Initial Creation
    /// <Summary>
    public interface IRoleManager
    {
        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Method for adding a new user role relationship
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public bool AddUserRoleAssignment(string userID, string roleID);

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Method for updating an existing user role relationship by replacing the role with a new one
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public bool UpdateUserRole(string userID, string oldRoleID, string newRoleID);

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Method for removing an existing user role relationship
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public bool RemoveUserRoleAssignment(string userID, string roleID);

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Method for adding a new role to the system
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public bool AddNewSystemRole(string roleID, string roleDescription, bool isAdmin);

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Method for deactivating an existing system role
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public bool DeactivateSystemRole(string roleID);

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/16/2026
        /// Summary:			Method for reactivating an existing system role
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/16/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public bool ReactivateSystemRole(string roleID);


        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/20/2026
        /// Summary:            Get a specific roles details
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       02/20/2026
        /// Changes:            GetUser Initial Creation.
        /// </summary>
        public Role GetRoleDetails(string roleID);

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            02/20/2026
        /// Summary:            Get all of the users that are assigned to a specific role.
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       02/20/2026
        /// Changes:            GetUser Initial Creation.
        /// </summary>
        public List<User> GetUsersByRole(string roleID);

        ///<summary>
        /// Creator: Gabriel Dillon
        /// Created: 03/07/2026
        /// Summary: Insert a default role for a user
        /// Last updated by: Gabriel Dillon
        /// Last updated: 03/07/2026
        /// Changes: GetUser Initial Creation.
        /// </summary>
        public bool InsertDefaultUserRole(string userID);
    }
}



