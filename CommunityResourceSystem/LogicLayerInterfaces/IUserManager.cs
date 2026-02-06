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

    }
}
