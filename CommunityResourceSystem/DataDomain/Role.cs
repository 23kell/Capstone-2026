using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    ///<summary>
    /// Creator: Gabriel Dillon
    /// Created: 02/20/2026
    /// Summary: A model class representing a user role in the system, containing properties for role 
    /// identification, description, administrative status, and active status.
    /// Last updated by: Cameorn Bredberg
    /// Last updated: 04/17/2026
    /// Changes: Added data annotations
    /// </summary>
    public class Role
    {
        [Display(Name = "User ID")]
        public string? RoleID { get; set; }

        [Display(Name = "User Description")]
        // sql script default assigns empty string to description
        [StringLength(250, ErrorMessage = "User Description cannot exceed 250 characters")]
        public string? RoleDescription { get; set; }

        [Display(Name = "Admin")]
        public bool IsAdmin { get; set; }

        
        public bool Active { get; set; }
    }
}
