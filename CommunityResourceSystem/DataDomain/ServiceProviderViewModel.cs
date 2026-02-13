using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
	/// Creator: Edward McKeown
	/// Created: 02/03/2026
    /// Summary: View Model for displaying Service Provider in lists
    /// 		Contains only data from ServiceProvider, no UI logic
    /// Last updated by: Edward McKeown
	/// Last updated: 02/03/2026
	/// Changes: Initial Creation.
	/// </summary>
    public class ServiceProviderViewModel
    {
        public string ProviderID { get; set; }
        public string OrganizationName { get; set; }
        public string ContactName { get; set; }
        public string ServiceType { get; set; }  // From database: "Appointment", "Walk-in", "Emergency", "Classroom", "Group"
        public bool Active { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        /// <summary>
		/// Creator: Edward McKeown
		/// Created: 02/03/2026
        /// Summary: Creates a ViewModel from a ServiceProvider domain model
        /// 		Simple mapping - no UI logic here
        /// Last updated by: Edward McKeown
		/// Last updated: 02/03/2026
		/// Changes: Initial Creation.
		/// </summary>
        public static ServiceProviderViewModel FromServiceProvider(ServiceProvider provider)
        {
            if (provider == null)
                return null;

            return new ServiceProviderViewModel
            {
                ProviderID = provider.ProviderID,
                OrganizationName = provider.OrganizationName,
                ContactName = provider.ContactName,
                ServiceType = provider.ServiceType,
                Active = provider.Active,
                City = provider.City,
                State = provider.State,
                Email = provider.Email,
                PhoneNumber = provider.PhoneNumber
            };
        }
    }
}
