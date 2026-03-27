using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 01/27/2026
    /// Summary: This class represents a user within the system,
    ///          including all information related to them.
    /// Last updated by:
    /// Last updated: 
    /// Changes: User Initial Creation.
    /// </summary>
    public class User
    {
        public string? UserID { get; set; }          // nvarchar(50)
        public string? Email { get; set; }           // nvarchar(255)
        public string? GivenName { get; set; }       // nvarchar(100)
        public string? FamilyName { get; set; }      // nvarchar(100)
        public string? PhoneNumber { get; set; }     // nvarchar(20)
        public string? ZipCode { get; set; }         // nvarchar(15)
        public string? StreetAddress { get; set; }   // nvarchar(100)
        public bool IsActive { get; set; }           // bit
        public DateTime DateTimeout { get; set; }    // datetime 
        public DateTime CreatedAt { get; set; }      // datetime
        public bool MessagesStatus { get; set; }     // bit
    }
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 01/27/2026
    /// Summary: This class represents a view model for a user that includes their 
    ///          roles.
    /// Last updated by:
    /// Last updated: 
    /// Changes: UserVM Initial Creation.
    /// </summary>
    public class UserVM : User
    {
        public List<String> Roles { get; set; }

        public List<String> Claims { get; set; }

        public List<ProviderRestrictionVM>? Restrictions { get; set; }
    }
}
