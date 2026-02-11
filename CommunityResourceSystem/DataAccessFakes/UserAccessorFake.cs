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
    /// Last updated by: Celeste Brammer
    /// Last updated: 02/06/2026
    /// Changes: Added fakes for creating an account and retrieving all emails
    /// </summary>
    public class UserAccessorFake : IUserAccessor
    {
        List<User> _users = new List<User>();
        List<UserVM> _userVMs = new List<UserVM>();
        string _passwordHash;
        public List<string> _emails;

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

            _emails = new List<string>()
            {
                "Test1",
                "Test2"
            };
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

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/25/2026
        /// Summary: Replicates how the database would insert a user by returning the id
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/25/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>A string representation of the new account's index in the _users list</returns>
        /// <exception cref="Exception">If the new account's email is already in use by another account's</exception>
        public string InsertUserAccount(User userAccount, string passwordHash)
        {
            string id = "";
            bool duplicate = false;

            foreach (var user in _users)
            {
                if (userAccount.Email.Equals(user.Email))
                {
                    duplicate = true;
                }
            }
            if (!duplicate)
            {
                id = _users.Count.ToString();
                userAccount.UserID = id;
                _users.Add(userAccount);
            }
            else
            {
                throw new Exception("Duplicate email detected!");
            }

            return id;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/2/2026
        /// Summary: Returns the _emails list for testing
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/2/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>A list of all test emails</returns>
        public List<string> SelectUserAccountEmails()
        {
            return _emails;
        }


        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Returns all users in the _users list for testing
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/06/2026
        /// Changes: Added summary comments
        /// </summary>
        public List<User> GetFakeAccountList()
        {
            return _users;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/25/2026
        /// Summary: Replicates how the database would insert a user by returning the "rows" affected
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/25/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="newUser">The information the account will be updated to</param>
        /// <param name="id">The id of the user to change</param>
        /// <returns>The number of rows affected</returns>
        public int UpdateUserAccount(User newUser, string id)
        {
            int rows = 0;

            for (int i = 0; i < _users.Count; i++)
            {
                if (_users[i].UserID.Equals(newUser.UserID))
                {
                    _users[i] = newUser;
                    rows++;
                    break;
                }
            }

            return rows;
        }
    }
}