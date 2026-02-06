using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;


namespace LogicLayer
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 01/28/2026
    /// Summary: This class provides business logic for user authentication,
    ///          password hashing, user retrieval, and role-based login operations.
    /// Last updated by: Gabriel Dillon
    /// Last updated: 02/06/2026
    /// Changes: Added Get User and Get Users functions.
    /// </summary>
    public class UserManager : IUserManager
    {
        private IUserAccessor _userAccessor;
        public UserManager()
        {
            _userAccessor = new UserAccessor();
        }

        public UserManager(IUserAccessor userAccessor)
        {
            _userAccessor = userAccessor;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/28/2026
        /// Summary: This method generates a SHA-256 hash for a specified text.
        /// Last updated by:
        /// Last updated: 
        /// Changes: HashSha256 Initial Creation.
        /// </summary>
        public string HashSha256(string password)
        {
            string result = null;
            if (password == "")
            {
                throw new ArgumentOutOfRangeException(password);
            }
            byte[] data;
            using (SHA256 sHA256hasher = SHA256.Create())
            {
                data = sHA256hasher.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
            var hashOutput = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                hashOutput.Append(data[i].ToString("x2").ToLower());
            }
            result = hashOutput.ToString();
            return result;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/28/2026
        /// Summary: This method authenticates a user by validating the provided
        ///          email and password against stored credentials.
        /// Last updated by:
        /// Last updated: 
        /// Changes: AuthenticateUser Initial Creation.
        /// </summary>
        public bool AuthenticateUser(string email, string password)
        {
            bool IsAuthenticated = false;
            try
            {
                password = HashSha256(password);
                IsAuthenticated = 1 == _userAccessor.
                    AuthenticateUserEmailPasswordHash(email, password);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Authentication Failed", ex);
            }
            return IsAuthenticated;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/28/2026
        /// Summary: This method retrieves a user by their email address.
        /// Last updated by:
        /// Last updated: 
        /// Changes: GetUserByEmail Initial Creation.
        /// </summary>
        public User GetUserByEmail(string email)
        {
            User user = null;
            try
            {
                user = _userAccessor.SelectUserbyEmail(email);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("User not found", ex);
            }
            return user;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/28/2026
        /// Summary: This method retrieves all roles assigned to a user.
        /// Last updated by:
        /// Last updated: 
        /// Changes: GetUserRoles Initial Creation.
        /// </summary>
        public List<string> GetUserRoles(string email)
        {
            List<string> roles = null;
            try
            {
                roles = _userAccessor.SelectRolesByEmail(email);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("User not found", ex);
            }
            return roles;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/28/2026
        /// Summary: This method authenticates a user and returns a populated UserVM
        ///          containing user details and assigned roles.
        /// Last updated by:
        /// Last updated: 
        /// Changes: LoginUser Initial Creation.
        /// </summary>
        public UserVM LoginUser(string email, string password)
        {
            UserVM userVM = null;

            try
            {
                if (AuthenticateUser(email, password))
                {

                    User user = GetUserByEmail(email);
                    userVM = new UserVM()
                    {
                        UserID = user.UserID,
                        Email = user.Email,
                        GivenName = user.GivenName,
                        FamilyName = user.FamilyName,
                        PhoneNumber = user.PhoneNumber,
                        ZipCode = user.ZipCode,
                        StreetAddress = user.StreetAddress,
                        IsActive = user.IsActive,
                        DateTimeout = user.DateTimeout,
                        CreatedAt = user.CreatedAt,
                        MessagesStatus = user.MessagesStatus,
                        Roles = GetUserRoles(email),
                    };
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Login Failed, ex");
            }
            return userVM;
        }

        /*
        <Summary>
        Creator:			Gabriel Dillon
        Created:			01/23/2026
        Summary:			Logic Layer Method to call the data access method
					        and return the data received
        Last Updated By:	Gabriel Dillon
        Last Updated:		1/23/2026	
        What Was Changed:	Initial Creation
        <Summary>
        */
        public List<User> GetUsers()
        {
            List<User> _users = null;
            try
            {
                _users = _userAccessor.SelectUsers();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Users not found", ex);
            }
            return _users;
        }


        /*
        <Summary>
        Creator:			Gabriel Dillon
        Created:			01/23/2026
        Summary:			Logic Layer Method to call the data access method
					        and return the data received
        Last Updated By:	Gabriel Dillon
        Last Updated:		1/23/2026	
        What Was Changed:	Initial Creation
        <Summary>
        */
        public User GetUser(string userID)
        {
            User _users = null;
            try
            {
                _users = _userAccessor.GetUser(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Users not found", ex);
            }
            return _users;
        }
    }
}
