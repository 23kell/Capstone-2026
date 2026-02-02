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
    /// Last updated by:
    /// Last updated: 
    /// Changes: IUserAccessor Initial Creation.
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
    }
}
