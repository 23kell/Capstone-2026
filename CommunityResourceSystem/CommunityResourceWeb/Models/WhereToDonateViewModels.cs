using DataDomain;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/14/2026
    /// Summary: View model for "Where to Donate" page displaying service provider cards.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/14/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public class WhereToDonateViewModel
    {
        /// <summary>
        /// List of service providers to display
        /// </summary>
        public List<DataDomain.ServiceProvider> ServiceProviders { get; set; } = new();

        /// <summary>
        /// Currently selected category filter
        /// </summary>
        public string? SelectedCategory { get; set; }

        /// <summary>
        /// Current search term
        /// </summary>
        public string? SearchTerm { get; set; }

        /// <summary>
        /// List of available categories for filtering
        /// </summary>
        public List<string> Categories { get; set; } = new();

        /// <summary>
        /// Total number of providers
        /// </summary>
        public int TotalProviders => ServiceProviders?.Count ?? 0;

        /// <summary>
        /// Gets a message indicating current filter status
        /// </summary>
        public string FilterStatus
        {
            get
            {
                if (!string.IsNullOrEmpty(SearchTerm) && string.IsNullOrEmpty(SelectedCategory))
                    return "All Service Providers";
                
                var parts = new List<string>();
                if (!string.IsNullOrEmpty(SelectedCategory))
                    parts.Add($"{SelectedCategory}");
                if (!string.IsNullOrEmpty(SearchTerm))
                    parts.Add($"\"{SearchTerm}\"");
                
                return $"{string.Join(" + ", parts)} Providers";
            }
        }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/14/2026
    /// Summary: View model for service provider details.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/14/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public class ServiceProviderDetailsViewModel
    {
        public DataDomain.ServiceProvider ServiceProvider { get; set; } = null!;
        
        /// <summary>
        /// Whether the current user is an admin (for edit functionality)
        /// </summary>
        public bool IsAdmin { get; set; } = false;

        /// <summary>
        /// Formatted address for display
        /// </summary>
        public string FullAddress
        {
            get
            {
                var parts = new List<string>();
                if (!string.IsNullOrEmpty(ServiceProvider.Address))
                    parts.Add(ServiceProvider.Address);
                if (!string.IsNullOrEmpty(ServiceProvider.City))
                    parts.Add(ServiceProvider.City);
                if (!string.IsNullOrEmpty(ServiceProvider.State))
                    parts.Add(ServiceProvider.State);
                if (!string.IsNullOrEmpty(ServiceProvider.ZipCode))
                    parts.Add(ServiceProvider.ZipCode);
                
                return string.Join(", ", parts);
            }
        }

        /// <summary>
        /// Formatted phone number for display
        /// </summary>
        public string FormattedPhone
        {
            get
            {
                if (string.IsNullOrEmpty(ServiceProvider.PhoneNumber))
                    return "Not available";
                
                var phone = ServiceProvider.PhoneNumber.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
                if (phone.Length == 10)
                {
                    return $"({phone.Substring(0, 3)}) {phone.Substring(3, 3)}-{phone.Substring(6)}";
                }
                
                return ServiceProvider.PhoneNumber;
            }
        }

        /// <summary>
        /// Gets the category badge CSS class
        /// </summary>
        public string CategoryBadgeClass
        {
            get
            {
                return ServiceProvider.ServiceType?.ToLower() switch
                {
                    "appointment" => "bg-success",
                    "walk-in" => "bg-primary",
                    "emergency" => "bg-danger",
                    "classroom" => "bg-warning text-dark",
                    "group" => "bg-secondary",
                    _ => "bg-light text-dark"
                };
            }
        }
    }
}
