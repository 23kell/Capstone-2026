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
    /// Last updated by: Yahya Halim
    /// Last updated: 03/17/2026
    /// Changes: Added notification preferences property for CRS-VT-48.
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
        
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: User notification preferences for real-time alerts.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        public NotificationPreferences? NotificationPreferences { get; set; }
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
