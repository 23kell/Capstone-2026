using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/06/2026
    /// Summary: Object representing a Donation Drive for the community system.
    ///          Used for tracking the Total Donations accumulated for a specific drive matching UC-7.3.7.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/06/2026
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public class DonationDrive
    {
        public int DriveID { get; set; }
        public string DriveName { get; set; }
        public string Location { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalDonationAmount { get; set; }
    }
}
