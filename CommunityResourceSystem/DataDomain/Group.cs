using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Caspian Wilson
    /// Created: 04/23/2026
    /// Summary: Class representing the Group table
    /// </summary>
    public class Group
    {
        public int GroupID { get; set; }
        public string GroupName { get; set; }
        public string UserID { get; set; }
    }
}
