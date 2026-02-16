using System;
using System.Collections.Generic;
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
        public string SponsorID { get; set; }
        public string UserID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public string ContactPerson { get; set; }
        public string ContactEmail { get; set; }
        public string ContactPhone { get; set; }
        public string? Description { get; set; }
        public string? Notes { get; set; }
        public byte[]? Image { get; set; }
    }
}
