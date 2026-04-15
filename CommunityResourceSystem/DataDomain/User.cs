using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;


namespace DataDomain
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 01/27/2026
    /// Summary: This class represents a user within the system,
    ///          including all information related to them.
<<<<<<< HEAD
    /// Last updated by: Yahya Halim
    /// Last updated: 03/17/2026
    /// Changes: Added notification preferences property for CRS-VT-48.
=======
    /// Last updated by: Cameron Bredberg
    /// Last updated: 04/11/2026
    /// Changes: Added data annotations
>>>>>>> origin/main
    /// </summary>
    public class User
    {
        [Display(Name = "User ID")]
        public string? UserID { get; set; }          // nvarchar(50)

        [Display(Name = "Email")]
        [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
        public string? Email { get; set; }           // nvarchar(255)

        [Display(Name = "Given Name")]
        [StringLength(100, ErrorMessage = "Given name cannot exceed 100 characters")]
        public string? GivenName { get; set; }       // nvarchar(100)

        [Display(Name = "Family Name")]
        [StringLength(100, ErrorMessage = "Family name cannot exceed 100 characters")]
        public string? FamilyName { get; set; }      // nvarchar(100)

        [Required(ErrorMessage = "Phone Number is required")]
        [Phone(ErrorMessage = "Phone Number format is invalid")]
        [StringLength(20, ErrorMessage = "Phone Number cannot exceed 20 characters")]
        public string? PhoneNumber { get; set; }     // nvarchar(20)

        [Required(ErrorMessage = "Zip Code is required")]
        [StringLength(15, ErrorMessage = "Zip Code cannot exceed 15 characters")]
        [RegularExpression(@"^\d{5}(-\d{4})?$",
            ErrorMessage = "Zip Code must be in format: XXXXX or XXXXX-XXXX")]
        public string? ZipCode { get; set; }         // nvarchar(15)

        [Required(ErrorMessage = "Street Address is required")]
        [StringLength(100, ErrorMessage = "Street Address cannot exceed 100 characters")]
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
