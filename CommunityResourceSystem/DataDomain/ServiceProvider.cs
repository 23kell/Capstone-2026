using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DataDomain
{
    /// <summary>
	/// Creator: Edward McKeown
	/// Created: 02/03/2026
    /// Domain model for Service Provider
    /// Summary: Maps to ServiceProvider table in database
    /// 		Uses DataAnnotations for validation
    /// Last updated by: Cameron Bredberg
	/// Last updated: 04/23/2026
	/// Changes: Changed class to singular ServiceProvider to meet coding standards
	/// </summary>
    public class ServiceProvider
    {
        // Primary Key - NVARCHAR(50) e.g., "SP-001", "SP-CLINIC-2024"
        // Note: ProviderID is NOT [Required] because it's auto-generated on insert
        [StringLength(50, ErrorMessage = "Provider ID cannot exceed 50 characters")]
        public string ProviderID { get; set; }

        // Foreign Key to Users table - NVARCHAR(50) e.g., "USER-001", "USER-X7K9P2"
        [Required(ErrorMessage = "User ID is required")]
        [StringLength(50, ErrorMessage = "User ID cannot exceed 50 characters")]
        public string UserID { get; set; }

        // Organization Information
        [Required(ErrorMessage = "Organization Name is required")]
        [StringLength(250, ErrorMessage = "Organization Name cannot exceed 250 characters")]
        public string OrganizationName { get; set; }

        [Required(ErrorMessage = "Contact Name is required")]
        [StringLength(100, ErrorMessage = "Contact Name cannot exceed 100 characters")]
        public string ContactName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Email format is invalid")]
        [StringLength(250, ErrorMessage = "Email cannot exceed 250 characters")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone Number is required")]
        [Phone(ErrorMessage = "Phone Number format is invalid")]
        [StringLength(15, ErrorMessage = "Phone Number cannot exceed 15 characters")]
        [RegularExpression(@"^(\+\d{1,2}\s?)?\(?\d{3}\)?[\s.-]?\d{3}[\s.-]?\d{4}$",
            ErrorMessage = "Phone Number must be in format: (XXX) XXX-XXXX or XXX-XXX-XXXX")]
        public string PhoneNumber { get; set; }

        // Location Information
        [Required(ErrorMessage = "Street Address is required")]
        [StringLength(500, ErrorMessage = "Street Address cannot exceed 500 characters")]
        public string Address { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters")]
        public string City { get; set; }

        [Required(ErrorMessage = "State is required")]
        [StringLength(50, ErrorMessage = "State cannot exceed 50 characters")]
        public string State { get; set; }

        [Required(ErrorMessage = "Zip Code is required")]
        [StringLength(15, ErrorMessage = "Zip Code cannot exceed 15 characters")]
        [RegularExpression(@"^\d{5}(-\d{4})?$",
            ErrorMessage = "Zip Code must be in format: XXXXX or XXXXX-XXXX")]
        public string ZipCode { get; set; }

        // Service Information
        [Required(ErrorMessage = "Service Type is required")]
        [StringLength(50, ErrorMessage = "Service Type cannot exceed 50 characters")]
        [ServiceTypeValidation(ErrorMessage = "Service Type must be: Appointment, Walk-in, Emergency, Classroom, or Group")]
        public string ServiceType { get; set; }

        [StringLength(int.MaxValue, ErrorMessage = "Description is too long")]
        public string Description { get; set; }

        [WebsiteUrl(ErrorMessage = "Website URL format is invalid. Enter a valid website like 'www.company.com' or 'https://company.com'")]
        [StringLength(250, ErrorMessage = "Website URL cannot exceed 250 characters")]
        public string Website { get; set; }

        [StringLength(500, ErrorMessage = "Operating Hours cannot exceed 500 characters")]
        public string OperatingHours { get; set; }

        // Pre-fill Profile Fields (used to auto-populate walk-in period forms)
        [StringLength(2000, ErrorMessage = "Service Areas cannot exceed 2000 characters")]
        public string ServiceAreas { get; set; }

        [StringLength(2000, ErrorMessage = "Eligibility Requirements cannot exceed 2000 characters")]
        public string EligibilityRequirements { get; set; }

        [StringLength(2000, ErrorMessage = "Before Instructions cannot exceed 2000 characters")]
        public string BeforeInstructions { get; set; }

        [StringLength(2000, ErrorMessage = "During Instructions cannot exceed 2000 characters")]
        public string DuringInstructions { get; set; }

        [StringLength(2000, ErrorMessage = "After Instructions cannot exceed 2000 characters")]
        public string AfterInstructions { get; set; }

        public bool OnlineBooking { get; set; }
       
        public bool PhoneCheckIn { get; set; }
        
        public bool OnlineQueueSystem { get; set; }

        [StringLength(500, ErrorMessage = "Recommended Arrival Window cannot exceed 500 characters")]
        public string RecommendedArrivalWindow { get; set; }

        // Status
        public bool Active { get; set; }

        // Audit Fields
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Default Constructor
        public ServiceProvider()
        {
            Active = true;
            OnlineBooking = false;
            PhoneCheckIn = false;
            OnlineQueueSystem = false;
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }

        // Constructor with required fields
        public ServiceProvider(string userID, string organizationName, string contactName,
                              string email, string phoneNumber, string address,
                              string city, string state, string zipCode, string serviceType)
        {
            UserID = userID;
            OrganizationName = organizationName;
            ContactName = contactName;
            Email = email;
            PhoneNumber = phoneNumber;
            Address = address;
            City = city;
            State = state;
            ZipCode = zipCode;
            ServiceType = serviceType;
            Active = true;
            OnlineBooking = false;
            PhoneCheckIn = false;
            OnlineQueueSystem = false;
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }

        // Override ToString for debugging
        public override string ToString()
        {
            return $"[{ProviderID}] {OrganizationName} - {ServiceType} ({City}, {State})";
        }
    }

    /// <summary>
	/// Creator: Edward McKeown
	/// Created: 02/03/2026
    /// Summary: Custom validation attribute for Service Type
    /// Last updated by: Edward McKeown
	/// Last updated: 02/03/2026
	/// Changes: Initial Creation.
	/// </summary>
    public class ServiceTypeValidationAttribute : ValidationAttribute
    {
        private static readonly string[] ValidServiceTypes =
        {
            "Appointment",
            "Walk-in",
            "Emergency",
            "Classroom",
            "Group"
        };

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 02/03/2026
        /// Summary: method handles validation and nulls
        /// Last updated by: Edward McKeown
        /// Last updated: 02/03/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <returns></returns>
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success; // Required attribute handles null
            }

            string serviceType = value.ToString();

            foreach (var validType in ValidServiceTypes)
            {
                if (validType.Equals(serviceType, StringComparison.OrdinalIgnoreCase))
                {
                    return ValidationResult.Success;
                }
            }

            return new ValidationResult(
                $"Service Type must be one of: {string.Join(", ", ValidServiceTypes)}");
        }
    }
	
	 /// <summary>
	 /// Creator: Edward McKeown
	 /// Created: 02/03/2026
     /// Summary: Custom validation attribute for Website URLs
     /// 		Accepts both formats:
     /// 		- www.company.com
     /// 		- https://www.company.com
     /// 		- http://company.com
     /// Last updated by: Edward McKeown
	 /// Last updated: 02/03/2026
	 /// Changes: Initial Creation.
	 /// </summary>
    public class WebsiteUrlAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            // Empty/null is valid - [Required] handles that if needed
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success;
            }

            string url = value.ToString().Trim();

            // Check if URL already has a protocol
            bool hasProtocol = url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                              url.StartsWith("https://", StringComparison.OrdinalIgnoreCase);

            // If no protocol, add https:// for validation
            string urlToValidate = hasProtocol ? url : $"https://{url}";

            // Try to parse as URI
            if (Uri.TryCreate(urlToValidate, UriKind.Absolute, out Uri uriResult))
            {
                // Validate it's http or https
                if (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps)
                {
                    // Normalize the URL in the property (add https:// if missing)
                    if (!hasProtocol)
                    {
                        var property = validationContext.ObjectType.GetProperty(validationContext.MemberName);
                        if (property != null && property.CanWrite)
                        {
                            property.SetValue(validationContext.ObjectInstance, $"https://{url}");
                        }
                    }
                    return ValidationResult.Success;
                }
            }

            return new ValidationResult(
                "Website URL format is invalid. Enter a valid website like 'www.company.com' or 'https://company.com'");
        }
    }
}
