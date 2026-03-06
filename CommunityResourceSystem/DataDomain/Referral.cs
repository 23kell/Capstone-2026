using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator:    Celeste Brammer
    /// Created:    3/4/2026
    /// Summary:    Class representing the Referral table in the database
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 3/4/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public class Referral
    {
        public int ReferralID { get; set; }
        public string UserID { get; set; }
        public string ProviderID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public string ReferredGivenName { get; set; }
        public string ReferredFamilyName { get; set; }
        public string ReferredEmail { get; set; }
        public string ReferredPhone { get; set; }
        public string PreferredContactMethod { get; set; }
        public string Considerations { get; set; }
        public bool IsVeteran { get; set; }
        public bool HasDisability { get; set; }
        public bool IsSenior { get; set; }
    }

    /// <summary>
    /// Creator:    Celeste Brammer
    /// Created:    3/4/2026
    /// Summary:    The view model for Referral objects
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 3/4/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public class ReferralVM : Referral
    {
        public User User { get; set; }
        public ServiceProvider Provider { get; set; }
    }
}
