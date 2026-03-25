using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    ///<summary>
    /// Creator:            Gabriel Dillon
    /// Created:            03/07/2026
    /// Summary:            Data access fakes class for dependency groups
    /// Last updated by:    Gabriel Dillon
    /// Last updated:       03/07/2026
    /// Changes:            Initial Creation.
    /// </summary>
    public class DependencyGroupAccessorFakes : IDependencyGroupAccessor
    {

        List<User> _users = null;
        List<UserClaim> _userClaims = null;
        List<string> _validDependencyGroups = null;
        List<DependencyGroup> _dependencyGroups = null;

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Initializer and sample data for dependency group functions
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public DependencyGroupAccessorFakes()
        {
            _users = new List<User>();
            _userClaims = new List<UserClaim>();
            _validDependencyGroups = new List<string>();
            _dependencyGroups = new List<DependencyGroup>();

            // Now your Adds are safe
            _users.Add(new User()
            {
                UserID = "1",
                IsActive = true
            });
            _users.Add(new User()
            {
                UserID = "2",
                IsActive = true
            });
            _users.Add(new User()
            {
                UserID = "3",
                IsActive = true
            });
            _users.Add(new User()
            {
                UserID = "4",
                IsActive = true
            });
            _users.Add(new User()
            {
                UserID = "5",
                IsActive = true
            });

            _userClaims.Add(new UserClaim()
            {
                UserID = "1",
                DependencyGroupID = "Mental Health Assistance"
            });
            _userClaims.Add(new UserClaim()
            {
                UserID = "2",
                DependencyGroupID = "Elderly"
            });
            _userClaims.Add(new UserClaim()
            {
                UserID = "3",
                DependencyGroupID = "Mental Health Assistance"
            });
            _userClaims.Add(new UserClaim()
            {
                UserID = "4",
                DependencyGroupID = "Veteran"
            });
            _userClaims.Add(new UserClaim()
            {
                UserID = "5",
                DependencyGroupID = "Veteran"
            });
            _dependencyGroups.Add(new DependencyGroup()
            {
                DependencyGroupID = "Veteran",
                DependencyDescription = "Veteran dependency group",
                Active = true
            });
            _dependencyGroups.Add(new DependencyGroup()
            {
                DependencyGroupID = "Homeless",
                DependencyDescription = "Homeless dependency group",
                Active = true
            });
            _dependencyGroups.Add(new DependencyGroup()
            {
                DependencyGroupID = "Economic Hardship",
                DependencyDescription = "Economic Hardship dependency group",
                Active = true
            });
            _dependencyGroups.Add(new DependencyGroup()
            {
                DependencyGroupID = "Mental Health Assistance",
                DependencyDescription = "Mental Health Assistance dependency group",
                Active = true
            });
            _dependencyGroups.Add(new DependencyGroup()
            {
                DependencyGroupID = "Disabled",
                DependencyDescription = "Disabled dependency group",
                Active = true
            });
            _dependencyGroups.Add(new DependencyGroup()
            {
                DependencyGroupID = "Immigrant",
                DependencyDescription = "Immigrant dependency group",
                Active = false
            });
            _dependencyGroups.Add(new DependencyGroup()
            {
                DependencyGroupID = "Unassigned",
                DependencyDescription = "User that is not given a dependency group",
                Active = true
            });

            _validDependencyGroups.Add("Veteran");
            _validDependencyGroups.Add("Homeless");
            _validDependencyGroups.Add("Economic Hardship");
            _validDependencyGroups.Add("Disabled");
            _validDependencyGroups.Add("Immigrant");
            _validDependencyGroups.Add("Mental Health Assistance");
            _validDependencyGroups.Add("Substance Abuse Assistance");
            _validDependencyGroups.Add("Elderly");
            _validDependencyGroups.Add("Criminal Justice-Involved");
            _validDependencyGroups.Add("Unemployed");
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for deactivating dependency groups
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public int DeactivateDependencyGroup(string dependencyGroupID)
        {
            if (!_validDependencyGroups.Contains(dependencyGroupID))
            {
                throw new ArgumentException("Dependency Group does not exist for DeactivateDependencyGroup");
            }
            int index = _dependencyGroups.FindIndex(r => r.DependencyGroupID == dependencyGroupID);
            if (_dependencyGroups[index].Active == false)
            {
                throw new ArgumentException("Dependency Group is already deactivated");
            }
            _dependencyGroups[index].Active = false;
            return 1;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for deleting a user claim
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public int DeleteUserClaim(string userID, string dependencyGroupID)
        {
            if (!_userClaims.Any(ur => ur.UserID == userID))
            {
                throw new ArgumentException("User ID does not exist for DeleteUserClaim");
            }
            if (!_validDependencyGroups.Contains(dependencyGroupID))
            {
                throw new ArgumentException("Dependency Group does not exist for DeleteUserClaim");
            }
            var claim = _userClaims.FirstOrDefault(c => c.UserID == userID && c.DependencyGroupID == dependencyGroupID);
            if (claim == null)
            {
                throw new ApplicationException("Record does not exist for DeleteUserClaim");
            }
            _userClaims.Remove(claim);
            return 1;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for getting the details on a specific dependency group
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public DependencyGroup GetDependencyGroupDetails(string dependencyGroupID)
        {
            foreach (var i in _dependencyGroups)
            {
                if (i.DependencyGroupID == dependencyGroupID)
                {
                    return i;
                }
            }
            throw new ApplicationException("No dependency group for GetDependencyGroupDetails exists");
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for inserting a new user claim
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public int InsertUserClaim(string userID, string dependencyGroupID)
        {
            if (!_userClaims.Any(ur => ur.UserID == userID))
            {
                throw new ArgumentException("User ID does not exist for InsertUserClaim");
            }
            if (!_validDependencyGroups.Contains(dependencyGroupID))
            {
                throw new ArgumentException("Dependency Group does not exist for Insert User Claim");
            }
            bool exists = _userClaims.Any(c => c.UserID == userID && c.DependencyGroupID == dependencyGroupID);
            if (!exists)
            {
                _userClaims.Add(new UserClaim
                {
                    UserID = userID,
                    DependencyGroupID = dependencyGroupID
                });
                return 1;
            }
            throw new ApplicationException("Record already exists for InsertUserClaim");
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for reactivating a deactivated dependency group
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public int ReactivateDependencyGroup(string dependencyGroupID)
        {
            if (!_validDependencyGroups.Contains(dependencyGroupID))
            {
                throw new ArgumentException("Dependency Group does not exist for ReactivateDependencyGroup");
            }
            int index = _dependencyGroups.FindIndex(r => r.DependencyGroupID == dependencyGroupID);
            if (_dependencyGroups[index].Active == true)
            {
                throw new ArgumentException("Dependency Group is already reactivated");
            }
            _dependencyGroups[index].Active = true;
            return 1;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for getting all of the dependency groups in the system
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<DependencyGroup> SelectAllDependencyGroups()
        {
            return _dependencyGroups;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test Method for getting all of the user claims in the system
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<UserClaim> SelectAllUserClaims()
        {
            return _userClaims;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test Method for getting a specific user's claims
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<UserClaim> SelectUserClaims(string userID)
        {
            List<UserClaim> _specificUserClaims = new List<UserClaim>();
            foreach (var claim in _userClaims)
            {
                if (claim.UserID == userID)
                {
                    _specificUserClaims.Add(claim);
                }
            }
            if (_specificUserClaims.Count == 0)
            {
                throw new ArgumentException("No claims found for this user.");
            }

            return _specificUserClaims;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for getting a list of users associated with a specific dependency group
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public List<User> SelectUsersByDependencyGroup(string dependencyGroupID)
        {
            List<User> users = new List<User>();

            if (!_validDependencyGroups.Contains(dependencyGroupID))
            {
                throw new ArgumentException("User does not have any claims.");
            }
            foreach (var claim in _userClaims)
            {
                if (claim.DependencyGroupID == dependencyGroupID)
                {
                    var user = _users.FirstOrDefault(u => u.UserID == claim.UserID);

                    if (user != null)
                    {
                        users.Add(user);
                    }
                }
            }
            return users;
        }

        ///<summary>
        /// Creator:            Gabriel Dillon
        /// Created:            03/07/2026
        /// Summary:            Test method for updating an existing user claim
        /// Last updated by:    Gabriel Dillon
        /// Last updated:       03/07/2026
        /// Changes:            Initial Creation.
        /// </summary>
        public int UpdateExistingUserClaim(string userID, string oldDependencyGroupID, string newDependencyGroupID)
        {
            if (!_userClaims.Any(ur => ur.UserID == userID))
            {
                throw new ArgumentException("User ID does not exist for UpdateExistingUserClaim");
            }
            if (!_validDependencyGroups.Contains(oldDependencyGroupID))
            {
                throw new ArgumentException("Old Dependency Group does not exist for UpdateExistingUserClaim");
            }
            if (!_validDependencyGroups.Contains(newDependencyGroupID))
            {
                throw new ArgumentException("New Dependency Group does not exist for UpdateExistingUserClaim");
            }

            var claim = _userClaims.FirstOrDefault(c => c.UserID == userID && c.DependencyGroupID == oldDependencyGroupID);
            if (claim == null)
            {
                throw new ApplicationException("Record does not exist for UpdateExistingUserClaim");
            }
            claim.DependencyGroupID = newDependencyGroupID;
            return 1;
        }
    }
}

