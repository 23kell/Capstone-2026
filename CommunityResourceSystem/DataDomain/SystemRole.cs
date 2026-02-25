using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    public class SystemRole
    {
        public string RoleID { get; set; }
        public string RoleDescription { get; set; }
        public bool IsAdmin { get; set; }
        public bool RoleActive { get; set; }
    }
}

