using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessFakes
{
    public class RoleAccessorFakes : IRoleAccessor
    {


        List<User> _users = null;
        List<UserVM> _userRoles = null;
        List<string> validRoles = null;
        List<SystemRole> _systemRoles = null;
        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Constructor for sample User/Role records
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public RoleAccessorFakes()
        {
            _users = new List<User>();
            _userRoles = new List<UserVM>();
            validRoles = new List<string>();
            _systemRoles = new List<SystemRole>();

            // Now your Adds are safe
            _users.Add(new User()
            {
                UserID = "1",
                IsActive = true
            });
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

            _userRoles.Add(new UserVM()
            {
                UserID = "1",
                Roles = new List<string> { "Admin", "Basic" }
            });
            _userRoles.Add(new UserVM()
            {
                UserID = "2",
                Roles = new List<string> { "Moderator" }
            });
            _userRoles.Add(new UserVM()
            {
                UserID = "3",
                Roles = new List<string> { "Guest" }
            });
            _userRoles.Add(new UserVM()
            {
                UserID = "4",
                Roles = new List<string> { "Donator" }
            });
            _userRoles.Add(new UserVM()
            {
                UserID = "5",
                Roles = new List<string> { "ServiceProvider" }
            });
            _systemRoles.Add(new SystemRole()
            {
                RoleID = "Admin",
                RoleDescription = "Admin role with all permissions",
                IsAdmin = true,
                RoleActive = true
            });
            _systemRoles.Add(new SystemRole()
            {
                RoleID = "Manager",
                RoleDescription = "Manager role with elevated permissions",
                IsAdmin = false,
                RoleActive = true
            });
            _systemRoles.Add(new SystemRole()
            {
                RoleID = "Moderator",
                RoleDescription = "Moderator role with permissions to manage content",
                IsAdmin = false,
                RoleActive = true
            });
            _systemRoles.Add(new SystemRole()
            {
                RoleID = "Donator",
                RoleDescription = "Donator role with permissions to donate resources",
                IsAdmin = false,
                RoleActive = true
            });
            _systemRoles.Add(new SystemRole()
            {
                RoleID = "Guest",
                RoleDescription = "Guest role with limited permissions",
                IsAdmin = false,
                RoleActive = true
            });
            _systemRoles.Add(new SystemRole()
            {
                RoleID = "ServiceProvider",
                RoleDescription = "Service Provider role with permissions to offer services",
                IsAdmin = false,
                RoleActive = true
            });
            _systemRoles.Add(new SystemRole()
            {
                RoleID = "Unassigned",
                RoleDescription = "User that is not assigned a role",
                IsAdmin = false,
                RoleActive = true
            });

            validRoles.Add("Admin");
            validRoles.Add("Manager");
            validRoles.Add("Moderator");
            validRoles.Add("Donator");
            validRoles.Add("Guest");
            validRoles.Add("ServiceProvider");
            validRoles.Add("Unassigned");
            validRoles.Add("Basic");
        }


        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Method for adding a new user role relationship
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public int AddUserRoleAssignment(string userID, string roleID)
        {
            if (!_userRoles.Any(ur => ur.UserID == userID))
            {
                throw new ArgumentException("User ID does not exist for addUserRoleAssignment");
            }
            if (!validRoles.Contains(roleID))
            {
                throw new ArgumentException("Role does not exist for addUserAssignmentRole");
            }
            var valid = true;
            var result = 0;
            foreach (var assignment in _userRoles)
            {
                if (assignment.UserID == userID && assignment.Roles.Contains(roleID))
                {
                    valid = false;
                    throw new ArgumentException("User Role association already exists");
                }
            }
            if (valid)
            {
                _userRoles.Add(new UserVM()
                {
                    UserID = userID,
                    Roles = new List<string>() { roleID }
                });
                result++;
            }
            else
            {
                throw new ArgumentException("This user already has this role assigned.");
            }

            return result;
        }


        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Method for updating a user's role relationship with a new role
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public int EditUserRole(string userID, string oldRoleID, string newRoleID)
        {
            if (!validRoles.Contains(oldRoleID))
            {
                throw new ArgumentException("Old Role does not exist for EditUserRole");
            }
            if (!validRoles.Contains(newRoleID))
            {
                throw new ArgumentException("New Role does not exist for EditUserRole");
            }
            var userRole = _userRoles.FirstOrDefault(u => u.UserID == userID);

            if (userRole == null)
            {
                throw new ArgumentException("User ID does not exist for EditUserRole");
            }


            if (!userRole.Roles.Contains(oldRoleID))
            {
                throw new ArgumentException("User does not have the old role assigned");
            }

            userRole.Roles.Remove(oldRoleID);
            userRole.Roles.Add(newRoleID);

            return 1;
        }


        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Method for removing a user's role relationship
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public int DeleteUserRoleAssignment(string userID, string roleID)
        {
            if (!_userRoles.Any(ur => ur.UserID == userID))
            {
                throw new ArgumentException("User ID does not exist for DeleteUserRoleAssignment");
            }
            if (!validRoles.Contains(roleID))
            {
                throw new ArgumentException("Role does not exist for DeleteUserRoleAssignment");
            }
            var userRole = _userRoles.FirstOrDefault(u => u.UserID == userID);
            if (userRole == null)
            {
                throw new ArgumentException();
            }

            userRole.Roles.Remove(roleID);

            return 1;
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Method for adding a new role to the system
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public int AddNewSystemRole(string roleID, string roleDescription, bool isAdmin)
        {
            if (validRoles.Contains(roleID))
            {
                throw new ApplicationException("Role does not exist");
            }
            _systemRoles.Add(new SystemRole()
            {
                RoleID = roleID,
                RoleDescription = roleDescription,
                IsAdmin = isAdmin,
                RoleActive = true
            });
            return 1;
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Method for deactivating a role in the system
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public int DeactivateSystemRole(string roleID)
        {
            if (!validRoles.Contains(roleID))
            {
                throw new ArgumentException("Role does not exist for DeactivateSystemRole");
            }
            if (_systemRoles[_systemRoles.FindIndex(r => r.RoleID == roleID)].RoleActive == false)
            {
                throw new ArgumentException("Role is already deactivated");
            }
            return 1;
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/14/2026
        /// Summary:			Method for reactivating a role in the system
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/14/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public int ReactivateSystemRole(string roleID)
        {
            if (!validRoles.Contains(roleID))
            {
                throw new ArgumentException("Role does not exist for ReactivateSystemRole");
            }
            if (_systemRoles[_systemRoles.FindIndex(r => r.RoleID == roleID)].RoleActive == true)
            {
                throw new ArgumentException("Role is already activated");
            }
            return 1;
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/20/2026
        /// Summary:			Method for getting a specific role's details
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/20/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public Role GetRoleDetails(string roleID)
        {
            if (!validRoles.Contains(roleID))
            {
                throw new ArgumentException("Role does not exist for GetRoleDetails");
            }
            Role role = new Role()
            {
                RoleID = roleID,
                RoleDescription = _systemRoles[_systemRoles.FindIndex(r => r.RoleID == roleID)].RoleDescription,
                IsAdmin = _systemRoles[_systemRoles.FindIndex(r => r.RoleID == roleID)].IsAdmin,
                Active = _systemRoles[_systemRoles.FindIndex(r => r.RoleID == roleID)].RoleActive
            };
            return role;

        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			02/20/2026
        /// Summary:			Method for getting all users with a specific role
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/20/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public List<User>? GetUsersWithRole(string roleID)
        {
            List<User> usersWithRole = new List<User>();
            if (!validRoles.Contains(roleID))
            {
                throw new ArgumentException("Role does not exist for GetUsersWithRole");
            }
            foreach (var userRole in _userRoles)
            {
                if (userRole.Roles.Contains(roleID))
                {
                    var user = _users.FirstOrDefault(u => u.UserID == userRole.UserID);
                    if (user != null)
                    {
                        usersWithRole.Add(user);
                    }
                }
            }
            return usersWithRole;
        }

        /// <Summary>
        /// Creator:			Gabriel Dillon
        /// Created:			03/07/2026
        /// Summary:			Method for inserting a default
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		02/20/2026
        /// What Was Changed:	Initial Creation
        /// <Summary>
        public int InsertDefaultUserRole(string userID)
        {
            if (!_userRoles.Any(ur => ur.UserID == userID))
            {
                throw new ArgumentException("User ID does not exist for addUserRoleAssignment");
            }
            var valid = true;
            var result = 0;
            foreach (var assignment in _userRoles)
            {
                if (assignment.UserID == userID && assignment.Roles.Contains("Basic"))
                {
                    valid = false;
                    throw new ArgumentException("User Role association already exists");
                }
            }
            if (valid)
            {
                _userRoles.Add(new UserVM()
                {
                    UserID = userID,
                    Roles = new List<string>() { "Basic" }
                });
                result++;
            }
            else
            {
                throw new ArgumentException("This user already has this role assigned.");
            }

            return result;
        }
    }
}


