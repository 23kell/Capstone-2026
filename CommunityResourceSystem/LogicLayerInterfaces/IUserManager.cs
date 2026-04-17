using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 01/27/2026
    /// Summary: This interface contains methods that define business logic operations
    ///          related to the user.
    /// Last updated by: Gabriel Dillon
    /// Last updated: 02/06/2026
    /// Changes: Added Interface functions for GetUsers and GetUser.
    /// </summary>
    public interface IUserManager
    {
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/27/2026
        /// Summary: This method defines the generation of a SHA-256 hash for a 
        ///          specified text password.
        /// Last updated by:
        /// Last updated: 
        /// Changes: HashSha256 Initial Creation.
        /// </summary>
        string HashSha256(string password);


        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/27/2026
        /// Summary: This method defines user authentication by validating the 
        ///          provided email and text password.
        /// Last updated by:
        /// Last updated: 
        /// Changes: AuthenticateUser Initial Creation.
        /// </summary>
        public bool AuthenticateUser(string email, string password);


        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/27/2026
        /// Summary: This method defines the retrieval of the user object based 
        ///          on the provided email address.
        /// Last updated by:
        /// Last updated: 
        /// Changes: GetUserByEmail Initial Creation.
        /// </summary>
        public User GetUserByEmail(string email);


        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/27/2026
        /// Summary: This method defines the retrieval of a list of roles associated
        ///          with a user identified by the provided email address.
        /// Last updated by:
        /// Last updated: 
        /// Changes: GetUserRoles Initial Creation.
        /// </summary>
        public List<String> GetUserRoles(string email);
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/27/2026
        /// Summary: This method defines authenticating a user and returning a populated
        ///          UserVM containing user details and assigned roles.
        /// Last updated by:
        /// Last updated: 
        /// Changes: LoginUser Initial Creation.
        /// </summary>
        public UserVM LoginUser(string email, string password);


        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/25/2026
        /// Summary: Calls the accessor's InsertUserAccount method and returns its ID
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/25/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="user">The user object that will be used for account creation</param>
        /// <param name="passwordHash">The hashed password for the account</param>
        /// <returns>The id given to the account</returns>
        /// <exception cref="ApplicationException">Database error</exception>
        /// <exception cref="ArgumentException">If any of the provided fields are invalid</exception>
        public string CreateAccount(User user, string passwordHash);


        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/27/2026
        /// Summary: Checks if a string is a valid email pattern, returning true if it is, and false otherwise
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/27/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="email">The email to be validated</param>
        /// <returns>True if email is valid, false if not</returns>
        public bool ValidateEmail(string email);

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/28/2026
        /// Summary: Clears a phone number input of everything except numeric values.
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/28/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="phone">The phone number input</param>
        /// <returns>The phone number stripped of any dashes, parenthesis, and spaces</returns>
        public string CleanPhone(string phone);

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/30/2026
        /// Summary: Validates if the input is only letters with some punctuation included.
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/30/2026
        /// What Was Changed: Initial copy/paste
        /// </summary>
        public bool ValidateInputIsOnlyLetters(string input);

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 02/06/2026
        /// Summary: Validates if the input is in the correct zip code format
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 02/06/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="input">The zip code to validate</param>
        /// <returns>True if valid, false if not</returns>
        public bool IsValidZipCode(string input);

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/2/2026
        /// Summary: Validates if the input email is a duplicate, returning true if so.
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/2/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="input">The email to check</param>
        /// <returns>True if email is a duplicate, false if not</returns>
        /// <exception cref="ApplicationException">If the database throws an error</exception>
        public bool IsDuplicateEmail(string input);

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 2/11/2026
        /// Summary: Validates if the input is a valid street address pattern.
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/11/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="input">The address to check</param>
        /// <returns>True if address is valid, false if not</returns>
        public bool IsValidStreetAddress(string input);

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
        public bool EditAccount(User newUser, string id);
		
        ///<summary>
        /// Creator: Gabriel Dillon
        /// Created: 02/06/2026
        /// Summary: Get a list of all users in the system. This method is 
        /// intended for administrative use and may return a large dataset,
        /// Last updated by: Gabriel Dillon
        /// Last updated: 02/26/2026
        /// Changes: GetUsers Initial Creation.
        /// </summary>
        List<User> GetUsers();

        ///<summary>
        /// Creator: Gabriel Dillon
        /// Created: 02/06/2026
        /// Summary: Get a user object based on the provided user ID. This method is intended for 
        /// administrative use and may return sensitive information, so it should be used with caution.
        /// Last updated by: Gabriel Dillon
        /// Last updated: 02/26/2026
        /// Changes: GetUser Initial Creation.
        /// </summary>
        User GetUser(string userID);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/10/2026
        /// Summary: Method for a user to reset their own password
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        bool ResetPassword(string userId, string oldPassword, string newPassword);

        ///<summary>
        /// Creator: Gabriel Dillon
        /// Created: 02/12/2026
        /// Summary: Get all of the system's current role IDs
        /// Last updated by: Gabriel Dillon
        /// Last updated: 02/06/2026
        /// Changes: GetUser Initial Creation.
        /// </summary>
        public List<string> GetRoles();
    }
}
