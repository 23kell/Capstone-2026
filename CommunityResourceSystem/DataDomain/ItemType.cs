using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Nicole Shireman
    /// Created: 2026-03-08
    /// Summary: Code Representation of the ItemType Table from CommunityDb
    /// Last Updated By: Nicole Shireman
    /// Last Updated: 2026-03-08
    /// What Was Changed: Initial Creation
    /// 
    /// </summary>
    public class ItemType
    {
        public string ItemTypeID { get; set; }
        public string Description { get; set; }
        public string Requirements { get; set; }
        public bool IsActive { get; set; }
    }
}
