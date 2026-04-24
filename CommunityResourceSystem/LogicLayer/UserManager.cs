using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace LogicLayer
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 01/28/2026
    /// Summary: This class provides business logic for user authentication,
    ///          password hashing, user retrieval, and role-based login operations.
    /// Last updated by: Celeste Brammer
    /// Last updated: 02/06/2026
    /// Changes: Added functionality for creating accounts along with validation
    /// Last updated by: Gabriel Dillon
    /// Last updated: 02/06/2026
    /// Changes: Added Get User and Get Users functions.
    /// Last updated by: Celeste Brammer
    /// Last updated: 04/13/2026
    /// Changes: Removed IsValidStreetAddress method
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
        /// Last updated by: Cameron Bredberg
        /// Last updated: 04/23/2026
        /// Changes: Added check if password is null  and changed == "" to .Equals("")
        /// </summary>
        public string HashSha256(string password)
        {
            string result = null;
            if (password.Equals("") || password == null)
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


        /// <summary>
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
                throw new ApplicationException("Login Failed", ex);
            }
            return userVM;
        }
		
        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/25/2026
        /// Summary: Calls the accessor's InsertUserAccount method and returns its ID
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/25/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="user">The account to create</param>
        /// <param name="passwordHash">The hashed password for the user</param>
        /// <returns>The id of the created user</returns>
        /// <exception cref="ApplicationException">Database error</exception>
        /// <exception cref="ArgumentException">If any of the provided fields are invalid</exception>
        public string CreateAccount(User user, string passwordHash)
        {
            string id = "";

            // ensures the phone number and street address are null, not empty strings
            if (user.PhoneNumber != null && user.PhoneNumber.Length == 0)
            {
                user.PhoneNumber = null;
            }
            if (user.StreetAddress != null && user.StreetAddress.Length == 0)
            {
                user.StreetAddress = null;
            }

            try
            {
                if (!ValidateEmail(user.Email))
                {
                    throw new Exception("Invalid email pattern.");
                }
            }
            catch (Exception ex)
            {

                throw new ArgumentException("Arguments were not valid.", ex);
            }

            try
            {
                id = _userAccessor.InsertUserAccount(user, passwordHash);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Account creation failed.", ex);
            }

            return id;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/27/2026
        /// Summary: Checks if a string is a valid email pattern, returning true if it is, and false otherwise
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/27/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="email">The email to check</param>
        /// <returns>True if the email is a valid pattern, false otherwise</returns>
        public bool ValidateEmail(string email)
        {
            bool result = false;

            // Regex from http://regular-expressions.info/email.html
            Regex emailRegex = new Regex("^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$");
            result = emailRegex.IsMatch(email);

            return result;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/28/2026
        /// Summary: Clears a phone number input of everything except numeric values.
        ///          From https://stackoverflow.com/a
        ///          Posted by Joel Coehoorn, modified by community. See post 'Timeline' for change history
        ///          Retrieved 2026-01-28, License - CC BY-SA 2.5
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/28/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="phone">The phone number to clean</param>
        /// <returns>The phone number as a string stripped of all punctuation and whitespace</returns>
        public string CleanPhone(string phone)
        {
            Regex digitsOnly = new Regex(@"[^\d]");
            return digitsOnly.Replace(phone, "");
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/30/2026
        /// Summary: Validates if the input is only letters with some punctuation included.
        ///             Valid punctuations are underscores, periods, apostrophes, as well as spaces
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/30/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="input">The input to validate</param>
        /// <returns>True if valid, false otherwise</returns>
        public bool ValidateInputIsOnlyLetters(string input)
        {
            bool result = true;
            Regex regex = new Regex("[^A-Za-z _.']");

            if (regex.IsMatch(input))
            {
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/10/2026
        /// Summary: Validates if the input is a valid ZIP code
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="input">The ZIP code to check</param>
        /// <returns>True if inpuit is valid, false otherwise</returns>
        public bool IsValidZipCode(string input)
        {
            bool valid = false;
            Regex zipRegex = new Regex("[0-9]{5}");
            Regex zipPlusFourRegex = new Regex("[0-9]{5}-[0-9]{4}");
            int zipCodeLength = 5;
            //this is 10 because of the required hyphen
            int zipPlusFourLength = 10;

            if ((input.Length == zipCodeLength && zipRegex.IsMatch(input)) || (input.Length == zipPlusFourLength && zipPlusFourRegex.IsMatch(input)))
            {
                valid = true;
            }

            return valid;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/2/2026
        /// Summary: Validates if the input email is a duplicate, returning true if so.
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/23/2026
        /// What Was Changed: Cast email list and input ToLower() to avoid duplicate emails
        /// </summary>
        /// <param name="input">The email to check</param>
        /// <returns>True if email is a duplicate, false if not</returns>
        /// <exception cref="ApplicationException">Database error</exception>
        public bool IsDuplicateEmail(string input)
        {
            bool valid = false;
            try
            {
                List<string> emailList = _userAccessor.SelectUserAccountEmails().Select(e => e.ToLower()).ToList(); ;

                if (emailList.Contains(input.ToLower()))
                {
                    valid = true;
                }
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Email retrieval failed.", ex);
            }

            return valid;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/25/2026
        /// Summary: Calls the accessor's UpdateUserAccount method and returns a bool
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/25/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="newUser">The information that the account will be updated to</param>
        /// <param name="id">The ID of the account to changet</param>
        /// <returns>True if exactly one row was changed, false otherwise</returns>
        /// <exception cref="ApplicationException">Database error</exception>
        /// <exception cref="ArgumentException">If any of the provided fields are invalid</exception>
        public bool EditAccount(User newUser, string id)
        {
            bool result = false;

            // ensures the phone number and street address are null, not empty strings
            if (newUser.PhoneNumber != null && newUser.PhoneNumber.Length == 0)
            {
                newUser.PhoneNumber = null;
            }
            if (newUser.StreetAddress != null && newUser.StreetAddress.Length == 0)
            {
                newUser.StreetAddress = null;
            }

            try
            {
                if (!ValidateEmail(newUser.Email))
                {
                    throw new Exception("Invalid email pattern.");
                }
            }
            catch (Exception ex)
            {

                throw new ArgumentException("Arguments were not valid.", ex);
            }

            try
            {
                result = 1 == _userAccessor.UpdateUserAccount(newUser, id);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Failed to save changes.", ex);
            }

            return result;
		}

        /// <summary>
        /// Creator:			Gabriel Dillon
        /// Created:			01/23/2026
        /// Summary:			Logic Layer Method to call the data access method
        ///			       and return the data received
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		1/23/2026	
        /// What Was Changed:	Initial Creation
        /// </summary>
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


        /// <summary>
        /// Creator:			Gabriel Dillon
        /// Created:			01/23/2026
        /// Summary:			Logic Layer Method to call the data access method
		///			        and return the data received
        /// Last Updated By:	Cameron Bredberg
        /// Last Updated:		4/22/2026	
        /// What Was Changed:	Changes _users to _user to meet coding standards
        /// </summary>
        public User GetUser(string userID)
        {
            User _user = null;
            try
            {
                _user = _userAccessor.GetUser(userID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Users not found", ex);
            }
            return _user;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/03/2026
        /// Summary: Updates a users password in the database
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool ResetPassword(string userId, string oldPassword, string newPassword)
        {
            bool isUpdated = false;

            try
            {
                oldPassword = HashSha256(oldPassword);
                newPassword = HashSha256(newPassword);
                isUpdated = (1 ==
                    _userAccessor.UpdatePasswordHash(userId, oldPassword, newPassword));
                if (!isUpdated)
                {
                    throw new ArgumentException("Bad Username or Password");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Authentication Failed", ex);
            }

            return isUpdated;
        }

        /// <summary>
        /// Creator:			Gabriel Dillon
        /// Created:			01/23/2026
        /// Summary:			Logic Layer Method to get all current system roles
        /// Last Updated By:	Gabriel Dillon
        /// Last Updated:		1/23/2026	
        /// What Was Changed:	Initial Creation
        /// </summary>
        public List<string> GetRoles()
        {
            List<string> _roles = null;
            try
            {
                _roles = _userAccessor.SelectRoles();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Roles not found", ex);
            }
            return _roles;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Method for deactivating a user
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeactivateUserByEmail(string userEmail)
        {
            bool result = false;

            try
            {
                result = (1 == _userAccessor.DeactivateUserByEmail(userEmail) ? true : false);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to deactivate user.", ex);
            }

            return result;
        }
    }
}
