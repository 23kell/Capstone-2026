using System.Collections.Generic;
using DataDomain;

namespace CommunityResourceWeb.Models
{
    public class DonationApprovalViewModel
    {
        public List<Donation> PendingDonations { get; set; } = new List<Donation>();
        public List<Donation> PausedDonations { get; set; } = new List<Donation>();
        public List<Donation> RescheduledDonations { get; set; } = new List<Donation>();
        public List<DeactivationRequestDetail> DeactivationRequests { get; set; } = new List<DeactivationRequestDetail>();
    }
}
