using System;
using System.Collections.Generic;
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
    /// Last updated by: Gabriel Dillon
    /// Last updated: 02/202/2026
    /// Changes: User Initial Creation.
    /// </summary>
    public class Role
    {
        public string? RoleID { get; set; }
        public string? RoleDescription { get; set; }
        public bool IsAdmin { get; set; }
        public bool Active { get; set; }
    }
}
