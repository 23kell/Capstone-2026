using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;


namespace DataAccessInterfaces
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 01/27/2026
    /// Summary: This interface contains methods for accessing user-related data.
    /// Last updated by: Celeste Brammer
    /// Last updated: 02/06/2026
    /// Changes: Added account creation and email retrieval functionality
    /// Last updated by: Gabriel Dillon
    /// Last updated: 02/06/2026
    /// Changes: Added SelectUsers and GetUser functions to the interface.
    /// </summary>
    public interface IUserAccessor
    {
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/27/2026
        /// Summary: This method defines user authentication by validating the 
        ///          provided email and password hash.
        /// Last updated by:
        /// Last updated: 
        /// Changes: AuthenticateUserEmailPasswordHash Initial Creation.
        /// </summary>
        int AuthenticateUserEmailPasswordHash(string email, string passwordHash);


        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/27/2026
        /// Summary: This method defines the retrieval of the user object based 
        ///          on the provided email address.
        /// Last updated by:
        /// Last updated: 
        /// Changes: SelectUserbyEmail Initial Creation.
        /// </summary>
        User SelectUserbyEmail(string email);


        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/27/2026
        /// Summary: This method defines the retrieval of a list of roles associated
        ///          with a user identified by the provided email address.
        /// Last updated by:
        /// Last updated: 
        /// Changes: SelectRolesByEmail Initial Creation.
        /// </summary>
        List<string> SelectRolesByEmail(string email);

		
        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    1/26/2026
        /// Summary:    Creates an account by reading from a User object
        ///             and returns the id as a string
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/26/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="userAccount">The User object used to create an account</param>
        /// <param name="passwordHash">The user's password that's been hashed</param>
        /// <returns>The auto-generated GUID of the created account</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        public string InsertUserAccount(User userAccount, string passwordHash);


        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    2/2/2026
        /// Summary:    Returns a list of emails that are being used by accounts
        ///             for the purpose of validation
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 2/2/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>A list of all emails currently in use by accounts</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        public List<string> SelectUserAccountEmails();


        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 1/26/2026
        /// Summary: Updates the user account with the information the newUser parameter is supplied
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 1/26/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="newUser">The information the account will be updated to</param>
        /// <param name="id">The id of the user to change</param>
        /// <returns>The number of rows affected</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        public int UpdateUserAccount(User newUser, string id);

        ///<summary>
        /// Creator: Gabriel Dillon
        /// Created: 02/06/2026
        /// Summary: Get a list of all users in the system. This method is intended for administrative 
        /// use and may return a large dataset, so it should be used with caution.
        /// Last updated by: Gabriel Dillon
        /// Last updated: 02/26/2026
        /// Changes: SelectUsers Initial Creation.
        /// </summary>
        public List<User> SelectUsers();

        ///<summary>
        /// Creator: Gabriel Dillon
        /// Created: 02/06/2026
        /// Summary: Get a user object based on the provided user ID. This method is intended for 
        /// administrative use and may return sensitive information, so it should be used with caution.
        /// Last updated by: Gabriel Dillon
        /// Last updated: 02/26/2026
        /// Changes: GetUser Initial Creation.
        /// </summary>
        public User GetUser(string userID);

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/10/2026
        /// Summary: Updates a users passwordhash
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        int UpdatePasswordHash(string userId, string oldPasswordHash, string newPasswordHash);


        ///<summary>
        /// Creator: Gabriel Dillon
        /// Created: 02/06/2026
        /// Summary: Gets a list of the current systems roles
        /// Last updated by: Gabriel Dillon
        /// Last updated: 02/26/2026
        /// Changes: SelectRoles Initial Creation.
        /// </summary>
        public List<string>? SelectRoles();

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Method for deactivating a user
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateUserByEmail(string userEmail);
    }
}
