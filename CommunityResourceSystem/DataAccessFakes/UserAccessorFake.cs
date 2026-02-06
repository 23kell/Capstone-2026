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
    /// Last updated by: Gabriel Dillon
    /// Last updated: 02/06/2026
    /// Changes: Added fake data for selectusers and Getuser functions and implemented those functions in the fake accessor.
    /// </summary>
    public class UserAccessorFake : IUserAccessor
    {
        List<User> _users = new List<User>();
        List<UserVM> _userVMs = new List<UserVM>();
        string _passwordHash;
        List<User> _usersData = new List<User>();
        DateTime dateString = DateTime.Now;
        DateTime dateString2 = DateTime.Now;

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

            _usersData.Add(new User()
            {
                UserID = "USER01CP2026",
                Email = "testUser1@email.com",
                GivenName = "Test Man",
                FamilyName = "Test Unit",
                PhoneNumber = "111-222-3333",
                ZipCode = "11111-2222",
                IsActive = true,
                DateTimeout = dateString,
                CreatedAt = dateString2,
                MessagesStatus = true
            });

            _usersData.Add(new User()
            {
                UserID = "USER02CP2026",
                Email = "testUser2@email.com",
                GivenName = "Test Son",
                FamilyName = "Test Guy",
                PhoneNumber = "222-333-4444",
                ZipCode = "22222-3333",
                IsActive = true,
                DateTimeout = dateString,
                CreatedAt = dateString2,
                MessagesStatus = true
            });

            _usersData.Add(new User()
            {
                UserID = "USER03CP2026",
                Email = "testUser3@email.com",
                GivenName = "Test Mom",
                FamilyName = "Test Woman",
                PhoneNumber = "333-444-5555",
                ZipCode = "33333-4444",
                IsActive = true,
                DateTimeout = dateString,
                CreatedAt = dateString2,
                MessagesStatus = true
            });

            _usersData.Add(new User()
            {
                UserID = "USER04CP2026",
                Email = "testUser4@email.com",
                GivenName = "Test Daughter",
                FamilyName = "Test Girl",
                PhoneNumber = "444-555-6666",
                ZipCode = "44444-5555",
                IsActive = true,
                DateTimeout = dateString,
                CreatedAt = dateString2,
                MessagesStatus = true
            });

            _usersData.Add(new User()
            {
                UserID = "USER05CP2026",
                Email = "testUser5@email.com",
                GivenName = "Test Grandpa",
                FamilyName = "Test Papa",
                PhoneNumber = "555-666-7777",
                ZipCode = "55555-6666",
                IsActive = true,
                DateTimeout = dateString,
                CreatedAt = dateString2,
                MessagesStatus = true
            });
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



        /*
        <Summary>
        Creator:			Gabriel Dillon
        Created:			01/23/2026
        Summary:			Select Users Test Function for fake user data
        Last Updated By:	Gabriel Dillon
        Last Updated:		1/23/2026	
        What Was Changed:	Initial Creation
        <Summary>
        */
        public List<User> SelectUsers()
        {
            List<User> users = new List<User>();

            foreach (User testUser in _usersData)
            {
                users.Add(testUser);
            }
            if (users.Count == 0)
            {
                throw new ApplicationException("Users not found");
            }
            return users;
        }

        /*
        <Summary>
        Creator:			Gabriel Dillon
        Created:			01/28/2026
        Summary:			Select User Test Function for fake user data
        Last Updated By:	Gabriel Dillon
        Last Updated:		1/28/2026	
        What Was Changed:	Initial Creation
        <Summary>
        */
        public User GetUser(string userID)
        {
            User _user = null;

            foreach (User testUser in _usersData)
            {
                if (testUser.UserID == userID)
                {
                    _user = testUser;
                }
            }
            if (_user == null)
            {
                throw new ApplicationException();
            }
            return _user;
        }
    }
}