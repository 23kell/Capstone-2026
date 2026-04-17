using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DataDomain
{
    /// <summary>
    /// Creator: Emilia Keller
    /// Created: 01/27/2026     
    /// Summary: data defenition of a servicelist.
    /// Last Updated By: Emilia Keller
    /// Last Updated: 01/27/2026
    /// What Was Changed: inital creation
    /// </summary>
    public class ServiceList
    {
        [Key]
        [Display(Name ="Service List ID")]
        public int ServiceListID { get; set; }
        
        [Required (ErrorMessage = "Add a Service Name")]
        [StringLength(250, ErrorMessage = "Service Name Length Exceeded")]
        [Display(Name = "Service Name")]
        public string? ServiceName { get; set; }
        
        [Required (ErrorMessage = "Add a Service Description")]
        [StringLength(400, ErrorMessage = "Service Description Length Exceeded")]
        [Display(Name = "Service Description")]
        public string? ServiceDescription { get; set; }
        
        [Required(ErrorMessage = "Add Listing Requirements and Elegability")]
        [StringLength(400, ErrorMessage = "Listing Requirements Length Exceeded")]
        [Display(Name = "Listing Requirements")]
        public string? ListingRequirements { get; set; }
        
        [Required(ErrorMessage = "Add a Website Link")]
        [StringLength(250, ErrorMessage = "Website Link Length Exceeded")]
        [Display(Name = "Website Link")]
        [RegularExpression(@"^https?:\/\/(?:www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b(?:[-a-zA-Z0-9()@:%_\+.~#?&\/=]*)$|^[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b(?:[-a-zA-Z0-9()@:%_\+.~#?&\/=]*)$", ErrorMessage= "Website must be in a Proper Format")]
        public string? WebsiteLink { get; set; }
        
        [StringLength(100, ErrorMessage = "Email Address Length Exceeded")]
        [RegularExpression(@"[^@ \t\r\n]+@[^@ \t\r\n]+\.[^@ \t\r\n]+", ErrorMessage = "Email Address must be in proper format.")]
        public string? Email { get; set; }
        
        [StringLength(20, ErrorMessage = "Phone Number Length Exceeded")]
        [RegularExpression (@"^[\+]?[(]?[0-9]{3}[)]?[-\s\.]?[0-9]{3}[-\s\.]?[0-9]{4,6}$", ErrorMessage = "Phone Number must be in proper format.")]
        [Display(Name = "Phone Number")]
        public string? Phone { get; set; }
        
        [Required(ErrorMessage = "Add Days and Times Available")]
        [StringLength(400, ErrorMessage = "Availability Description Length Exceeded")]
        [Display(Name = "General Availability")]
        public string? GeneralAvailability { get; set; }
        
        public bool Active { get; set; }
    }
    /// <summary>
    /// Creator: Emilia Keller
    /// Created: 01/27/2026     
    /// Summary: data defenition of a servicelistvm relating to the optional location information.
    /// Last Updated By: Emilia Keller
    /// Last Updated: 01/27/2026
    /// What Was Changed: inital creation
    /// </summary>
    [RequireCompleteAddress(ErrorMessage = "Address Info cannot be partally filled in.")]
    public class ServiceListVM : ServiceList
    {
        [StringLength(2, ErrorMessage = "State must be a 2 character state code")]
        [Display(Name = "State/Territory")]
        public string? USState { get; set; }
        
        [StringLength(60, ErrorMessage = "City Name Length Exceeded")]
        public string? City { get; set; }
        
        [StringLength(5, ErrorMessage = "ZipCode Length Exceeded")]
        [RegularExpression(@"^[0-9]{5}(?:-[0-9]{4})?$", ErrorMessage = "ZipCode must be in proper format.")]
        public string? ZipCode { get; set; }
        
        [StringLength(100, ErrorMessage = "Address Info Length Exceeded")]
        public string? Address { get; set; }
    }

    /// <summary>
    /// Creator: Emilia Keller, Gemini 3.1 Pro
    /// Created: 03/23/2026     
    /// Summary: Custom Data Annotation to handle optional address info 
    /// Last Updated By: Emilia Keller Gemini 3.1 Pro
    /// Last Updated: 03/23/2026
    /// What Was Changed: inital creation
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class RequireCompleteAddressAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // Cast the object being validated to your View Model
            var model = value as ServiceListVM;

            // If it's not the right model or is null, we can skip or return success 
            // (letting [Required] attributes handle standard null checks if they existed)
            if (model == null)
            {
                return ValidationResult.Success;
            }

            // 1. Check if ANY address field has a value
            bool hasAnyAddressInfo = !string.IsNullOrWhiteSpace(model.USState) ||
                                     !string.IsNullOrWhiteSpace(model.City) ||
                                     !string.IsNullOrWhiteSpace(model.ZipCode) ||
                                     !string.IsNullOrWhiteSpace(model.Address);

            // 2. If at least one is filled, validate them all
            if (hasAnyAddressInfo)
            {
                var missingFields = new List<string>();

                if (string.IsNullOrWhiteSpace(model.Address)) missingFields.Add(nameof(model.Address));
                if (string.IsNullOrWhiteSpace(model.City)) missingFields.Add(nameof(model.City));
                if (string.IsNullOrWhiteSpace(model.USState)) missingFields.Add(nameof(model.USState));
                if (string.IsNullOrWhiteSpace(model.ZipCode)) missingFields.Add(nameof(model.ZipCode));

                // If we recorded any missing fields, return an error encompassing all of them
                if (missingFields.Any())
                {
                    return new ValidationResult(
                        "If you provide location information, Address, City, State, and Zip Code are all required.",
                        missingFields);
                }
            }

            // If we make it here, it means either ALL fields are filled, or NONE are.
            return ValidationResult.Success;
        }
    }
}
