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
    /// Creator: Mohmed Ahmed
    /// Created: 01/28/2026
    /// Summary: This class creates fake data used for testing user-related 
    ///          functionality without connecting to the database.
    /// Last updated by:
    /// Last updated: 
    /// Changes: UserAccessorFake Initial Creation.
    /// </summary>
    public class UserAccessorFake : IUserAccessor
    {
        List<User> _users = new List<User>();
        List<UserVM> _userVMs = new List<UserVM>();
        string _passwordHash;

        public UserAccessorFake()
        {
            _users.Add(new User()
            {
                UserID = "11111111-1111-1111-1111-111111111111",
                GivenName = "Test",
                FamilyName = "User",
                Email = "testuser1@CommunityResource.com",
                IsActive = true
            });

            _userVMs.Add(new UserVM()
            {
                UserID = _users[0].UserID,
                Email = _users[0].Email,
                IsActive = _users[0].IsActive,
                Roles = new List<string> { "Admin", "User" }
            });

            _passwordHash =
                "5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8";
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/28/2026
        /// Summary: This method verifies whether the provided email and password hash
        ///          match an active user within the fake data.
        /// Last updated by:
        /// Last updated: 
        /// Changes: AuthenticateUserEmailPasswordHash Initial Creation.
        /// </summary>
        public int AuthenticateUserEmailPasswordHash(string email, string passwordHash)
        {
            int result = 0;

            foreach (var user in _users)
            {
                if (user.Email == email &&
                    passwordHash == _passwordHash &&
                    user.IsActive)
                {
                    result++;
                }
            }
            return result;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/28/2026
        /// Summary: This method retrieves a user object from the fake data based on 
        ///          the provided email address.
        /// Last updated by:
        /// Last updated: 
        /// Changes: SelectUserbyEmail Initial Creation.
        /// </summary>
        public User SelectUserbyEmail(string email)
        {
            User user = null;

            foreach (var u in _users)
            {
                if (u.Email == email)
                {
                    user = u;
                }
            }

            if (user == null)
            {
                throw new AggregateException("Email not found");
            }
            return user;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/28/2026
        /// Summary: This method retrieves a list of roles associated with a user
        ///          based on the provided email address within the fake data.
        /// Last updated by:
        /// Last updated: 
        /// Changes: SelectRolesByEmail Initial Creation.
        /// </summary>
        public List<string> SelectRolesByEmail(string email)
        {
            List<string> roles = null;

            foreach (var u in _userVMs)
            {
                if (u.Email == email)
                {
                    roles = u.Roles;
                }
            }

            if (roles == null)
            {
                throw new AggregateException("Email not found");
            }
            return roles;
        }
    }
}