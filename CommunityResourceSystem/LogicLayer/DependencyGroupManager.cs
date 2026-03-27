using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using Microsoft.IdentityModel.Tokens;

namespace LogicLayer
{
    ///<summary>
    /// Creator:            Gabriel Dillon
    /// Created:            03/07/2026
    /// Summary:            Manager class to handle dependency groups
    /// Last updated by:    Gabriel Dillon
    /// Last updated:       03/07/2026
    /// Changes:            Initial Creation.
    /// </summary>
    public class DependencyGroupManager : IDependencyGroupManager
    {
        private IDependencyGroupAccessor _dependencyGroupAccessor;

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Initializer for sql connections
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public DependencyGroupManager()
        {
            _dependencyGroupAccessor = new DependencyGroupAccessor();
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Initializer for dependency group fakes
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public DependencyGroupManager(IDependencyGroupAccessor iDependencyGroupAccessor)
        {
            _dependencyGroupAccessor = iDependencyGroupAccessor;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for creating a user claim
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public bool CreateUserClaim(string userID, string dependencyGroupID)
        {
            bool result = false;

            if (userID.IsNullOrEmpty() || userID.Trim().Length > 50)
            {
                throw new ArgumentException("User ID argument for create user claim assignment is invalid");
            }

            if (dependencyGroupID.IsNullOrEmpty() || dependencyGroupID.Trim().Length > 50)
            {
                throw new ArgumentException("Dependency Group ID for create user claim assignment is invalid");
            }

            try
            {
                result = 1 == _dependencyGroupAccessor.InsertUserClaim(userID, dependencyGroupID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("User Claim addition unsuccessful", ex);
            }

            return result;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for deactivating a dependency group
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public bool DeactivateDependencyGroup(string dependencyGroupID)
        {
            bool result = false;

            if (dependencyGroupID.IsNullOrEmpty() || dependencyGroupID.Trim().Length > 50)
            {
                throw new ArgumentException("Dependency Group ID for deactivate dependency group is invalid");
            }

            try
            {
                result = 1 == _dependencyGroupAccessor.DeactivateDependencyGroup(dependencyGroupID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Dependency Group Deactivation unsuccessful", ex);
            }

            return result;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for getting all dependency groups
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<DependencyGroup> GetAllDependencyGroups()
        {
            List<DependencyGroup> dependencyGroups = null;

            try
            {
                dependencyGroups = _dependencyGroupAccessor.SelectAllDependencyGroups();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("GetAllDependencyGroups procedure failed", ex);
            }
            return dependencyGroups;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for getting all user claims in the system
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<UserClaim> GetAllUserClaims()
        {
            List<UserClaim> userClaims = null;

            try
            {
                userClaims = _dependencyGroupAccessor.SelectAllUserClaims();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("GetAllUserClaims procedure failed", ex);
            }
            return userClaims;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for getting the details on a dependency group
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public DependencyGroup GetDependencyGroupDetails(string dependencyGroupID)
        {
            DependencyGroup dependencyGroup = null;

            if (dependencyGroupID.IsNullOrEmpty() || dependencyGroupID.Trim().Length > 50)
            {
                throw new ArgumentException("Dependency Group ID for get dependency group details is invalid");
            }

            try
            {
                dependencyGroup = _dependencyGroupAccessor.GetDependencyGroupDetails(dependencyGroupID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("GetDependencyGroupDetails procedure failed", ex);
            }
            return dependencyGroup;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for getting a user's claims
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<UserClaim> GetSingleUserClaims(string userID)
        {
            List<UserClaim> userClaims = null;

            if (userID.IsNullOrEmpty() || userID.Trim().Length > 50)
            {
                throw new ArgumentException("User ID argument for get single user claims is invalid");
            }

            try
            {
                userClaims = _dependencyGroupAccessor.SelectUserClaims(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("GetSingleUserClaims procedure failed", ex);
            }
            return userClaims;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for getting a list of users based on association with a dependency group
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<User> GetUsersByDependencyGroup(string dependencyGroupID)
        {
            List<User> users = null;

            if (dependencyGroupID.IsNullOrEmpty() || dependencyGroupID.Trim().Length > 50)
            {
                throw new ArgumentException("Dependency Group ID for dependency group reactivation is invalid");
            }

            try
            {
                users = _dependencyGroupAccessor.SelectUsersByDependencyGroup(dependencyGroupID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("GetUsersByDependencyGroup procedure failed", ex);
            }
            return users;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for reactivating a dependency group
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public bool ReactivateDependencyGroup(string dependencyGroupID)
        {
            bool result = false;

            if (dependencyGroupID.IsNullOrEmpty() || dependencyGroupID.Trim().Length > 50)
            {
                throw new ArgumentException("Dependency Group ID for dependency group reactivation is invalid");
            }

            try
            {
                result = 1 == _dependencyGroupAccessor.ReactivateDependencyGroup(dependencyGroupID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Dependency Group Reactivation Unsuccessful", ex);
            }

            return result;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for deleting a user claim
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public bool RemoveUserClaim(string userID, string dependencyGroupID)
        {
            bool result = false;

            if (userID.IsNullOrEmpty() || userID.Trim().Length > 50)
            {
                throw new ArgumentException("User ID argument for remove user claim assignment is invalid");
            }

            if (dependencyGroupID.IsNullOrEmpty() || dependencyGroupID.Trim().Length > 50)
            {
                throw new ArgumentException("Dependency Group ID for remove user claim assignment is invalid");
            }

            try
            {
                result = 1 == _dependencyGroupAccessor.DeleteUserClaim(userID, dependencyGroupID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("User Claim Deletion unsuccessful", ex);
            }

            return result;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Method for updating a user claim
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public bool UpdateUserClaim(string userID, string oldDependencyGroupID, string newDependencyGroupID)
        {
            bool result = false;

            if (userID.IsNullOrEmpty() || userID.Trim().Length > 50)
            {
                throw new ArgumentException("User ID argument for update user claim assignment is invalid");
            }

            if (oldDependencyGroupID.IsNullOrEmpty() || oldDependencyGroupID.Trim().Length > 50)
            {
                throw new ArgumentException("Old Dependency Group ID argument for update user claim assignment is invalid");
            }

            if (newDependencyGroupID.IsNullOrEmpty() || newDependencyGroupID.Trim().Length > 50)
            {
                throw new ArgumentException("New Dependency Group ID argument for update user claim assignment is invalid");
            }

            try
            {
                result = 1 == _dependencyGroupAccessor.UpdateExistingUserClaim(userID, oldDependencyGroupID, newDependencyGroupID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("User Claim Update unsuccessful", ex);
            }

            return result;
        }
    }
}

