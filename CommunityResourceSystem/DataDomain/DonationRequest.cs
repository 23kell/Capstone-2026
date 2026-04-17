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

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/16/2026
    /// Summary: View model for expired donation request with user information
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/16/2026
    /// What Was Changed: Initial Creation - UC-EPK-02
    /// </summary>
    public class ExpiredDonationRequestVM
    {
        public int DonationRequestID { get; set; }
        public string UserID { get; set; }
        public string Email { get; set; }
        public string GivenName { get; set; }
        public string FamilyName { get; set; }
        public string StreetAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string StatusID { get; set; }
        public int PickupDeliveryDetailsID { get; set; }
        public DateTime RequestDate { get; set; }
        public bool IsActive { get; set; }
        public string ItemsSummary { get; set; }
    }
}

