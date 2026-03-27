using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Ethan Thompson
    /// Created: 02/26/2026
    /// Summary: Code representation of the DonationRequest table in CommunityDb.
    ///          Stores the header-level information for a user's donation request,
    ///          including who made it, its status, pickup/delivery details, and date.
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 03/06/2026
    /// What Was Changed: Added request lines
    /// </summary>
    public class DonationRequest
    {
        public int DonationRequestID { get; set; }
        public string UserID { get; set; }
        public string StreetAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string StatusID { get; set; }
        public int PickupDeliveryDetailsID { get; set; }
        public DateTime RequestDate { get; set; }
        public bool IsActive { get; set; }
		public List<DonationRequestLine>? RequestLines { get; set; }
    }
}

