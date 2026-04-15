using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
	/// Creator: Ryan VandenBerg
	/// Created: 02/06/2026
    /// Summary: view model for showing sponsors in lists
    /// 
    /// Last updated by: Ryan VandenBerg
	/// Last updated: 02/06/2026
	/// Changes: Initial Creation.
	/// </summary>
    public class Sponsor
    {
        [Display(Name = "Sponsor ID")]
        public string SponsorID { get; set; }
        [Display(Name = "User ID")]
        public string UserID { get; set; }
        [Required(ErrorMessage = "Please enter a Sponsor Name")]
        [Display(Name = "Sponsor Name")]
        [StringLength(150, ErrorMessage = "Sponsor Name cannot be longer than 150 characters.")]
        public string Name { get; set; }
        public bool Active { get; set; }
        [Required(ErrorMessage = "Please enter a Contact Person")]
        [Display(Name = "Contact Person")]
        [StringLength(50, ErrorMessage = "Contact Person cannot be longer than 50 characters.")]
        public string ContactPerson { get; set; }
        [Required(ErrorMessage = "Please enter a Contact Email")]
        [Display(Name = "Contact Email")]
        [StringLength(50, ErrorMessage = "Contact Email cannot be longer than 50 characters.")]
        public string ContactEmail { get; set; }
        [Required(ErrorMessage = "Please enter a Contact Phone")]   
        [Display(Name = "Contact Phone")]
        [StringLength(11, ErrorMessage = "Contact Phone cannot be longer than 11 characters.")]
        public string ContactPhone { get; set; }
        [StringLength(500, ErrorMessage = "Description cannot be longer than 500 characters.")]
        public string? Description { get; set; }
        [StringLength(500, ErrorMessage = "Notes cannot be longer than 500 characters.")]
        public string? Notes { get; set; }
        public byte[]? Image { get; set; }
    }
}
