using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    ///<summary>
    /// Creator:            Gabriel Dillon
    /// Created:            03/07/2026
    /// Summary:            Interface for handling Dependency Groups
    /// Last updated by:    Gabriel Dillon
    /// Last updated:       03/07/2026
    /// Changes:            Initial Creation.
    /// </summary>
    public interface IDependencyGroupManager
    {
        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for creating a new user claim
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public bool CreateUserClaim(string userID, string dependencyGroupID);

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for updating an existing user claim
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public bool UpdateUserClaim(string userID, string oldDependencyGroupID, string newDependencyGroupID);

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for removing an existing user claim
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public bool RemoveUserClaim(string userID, string dependencyGroupID);

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for Deactivation an existing dependency group currently active
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public bool DeactivateDependencyGroup(string dependencyGroupID);

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for Reactivating an existing dependency group currently deactivated
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public bool ReactivateDependencyGroup(string dependencyGroupID);

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for getting all of the user claims currently in the system
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<UserClaim> GetAllUserClaims();

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for getting a single user's claims
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<UserClaim> GetSingleUserClaims(string userID);

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for getting the details on a specific dependency group
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public DependencyGroup GetDependencyGroupDetails(string dependencyGroupID);

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for getting all of the dependency groups currently in the system
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<DependencyGroup> GetAllDependencyGroups();

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for getting a list of users associated with a specific dependency group
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<User> GetUsersByDependencyGroup(string dependencyGroupID);
    }
}