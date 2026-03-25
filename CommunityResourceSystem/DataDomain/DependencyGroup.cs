using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    ///<summary>
    /// Creator:            Gabriel Dillon
    /// Created:            03/07/2026
    /// Summary:            Data class for dependency groups
    /// Last updated by:    Gabriel Dillon
    /// Last updated:       03/07/2026
    /// Changes:            Initial Creation.
    /// </summary>
    public class DependencyGroup
    {
        public string DependencyGroupID { get; set; }
        public string DependencyDescription { get; set; }
        public bool Active { get; set; }
    }
}
