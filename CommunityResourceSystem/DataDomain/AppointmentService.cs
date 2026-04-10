using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
	/// Creator: Hunter Jordan
	/// Created: 2026-02-16
    /// Summary: Maps to AppointmentService table in database
    /// Last updated by: Hunter Jordan
	/// Last updated: 2026-03-24
	/// Changes: Added Data Annotations
	/// </summary>
    public class AppointmentService
    {
        public int AppointmentSlotID { get; set; }

        [Required(ErrorMessage = "Provider ID is required")]
        [StringLength(50, ErrorMessage = "Provider ID cannot exceed 50 characters")]
        public string ProviderID { get; set; }

        [Required(ErrorMessage = "Service Name is required")]
        [StringLength(100, ErrorMessage = "Service Name cannot exceed 100 characters")]
        public string ServiceName { get; set; }

        [Required(ErrorMessage = "Service Description is required")]
        [StringLength(2000, ErrorMessage = "Service Description cannot exceed 2000 characters")]
        public string ServiceDescription { get; set; }

        [Required(ErrorMessage = "Slot Date is required")]
        [FutureDateValidation]
        public DateOnly SlotDate { get; set; }

        [Required(ErrorMessage = "Slot Time is required")]
        public TimeOnly SlotTime { get; set; }

        // Nullable so the required error message displays instead of
        // "" is invalid
        [Required(ErrorMessage = "Duration Mintues is required")]
        [Range(15, 240, ErrorMessage = "Duration Minutes must be between 15 and 240 minutes")]
        public int? DurationMinutes { get; set; }

        [Required(ErrorMessage = "Service Type is required")]
        [StringLength(100, ErrorMessage = "Service Type cannot exceed 100 characters")]
        public string ServiceType { get; set; }

        // Nullable so the required error message displays instead of
        // "" is invalid
        [Required(ErrorMessage = "Capacity is required")]
        public int? Capacity { get; set; }

        [Required(ErrorMessage = "Booked Count is required")]
        public int BookedCount { get; set; }

        [StringLength(50, ErrorMessage = "Stauts cannot excced 50 characters")]
        public string? Status { get; set; }

        [Required(ErrorMessage = "Street Address is required")]
        [StringLength(500, ErrorMessage = "Street Address cannot exceed 500 characters")]
        public string StreetAddress { get; set; }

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

        [Phone(ErrorMessage = "Phone Number format is invalid")]
        [StringLength(15, ErrorMessage = "Phone Number cannot exceed 15 characters")]
        public string? Phone { get; set; }

        [EmailAddress(ErrorMessage = "Email format is invalid")]
        [StringLength(250, ErrorMessage = "Email cannot exceed 250 characters")]
        public string? Email { get; set; }

        [StringLength(250, ErrorMessage = "Website cannot exceed 250 characters")]
        public string? Website { get; set; }

        [Required(ErrorMessage = "Service Specialties is required")]
        [StringLength(2000, ErrorMessage = "Service Specialties cannot exceed 2000 characters")]
        public string ServiceSpecialties { get; set; }

        // Validation must be handled in the controller
        [StringLength(2000, ErrorMessage = "Requirements cannot exceed 2000 characters")]
        public string? Requirements { get; set; }

        [Required(ErrorMessage = "Before Instructions is required")]
        [StringLength(2000, ErrorMessage = "Before Instructions cannot exceed 2000 characters")]
        public string BeforeInstructions { get; set; }

        [Required(ErrorMessage = "During Instructions is required")]
        [StringLength(2000, ErrorMessage = "During Instructions cannot exceed 2000 characters")]
        public string DuringInstructions { get; set; }

        [Required(ErrorMessage = "After Instructions is required")]
        [StringLength(2000, ErrorMessage = "After Instructions cannot exceed 2000 characters")]
        public string AfterInstructions { get; set; }

        public bool OnlineBooking { get; set; }
        public bool PhoneCheckIn { get; set; }
        public bool OnlineQueueSystem { get; set; }

        [Required(ErrorMessage = "Advance Notice is required")]
        [StringLength(500, ErrorMessage = "Advance Notice cannot exceed 500 characters")]
        public string AdvanceNotice { get; set; }

        [StringLength(2000, ErrorMessage = "Special Requirements cannot exceed 2000 characters")]
        public string? SpecialRequirements { get; set; }

        [StringLength(100, ErrorMessage = "Deactivation Reason cannot exceed 100 characters")]
        public string? DeactivationReason { get; set; }

        [StringLength(2000, ErrorMessage = "Deactivation Notes cannot exceed 2000 characters")]
        public string? DeactivationNotes { get; set; }

        [StringLength(50, ErrorMessage = "Deactivation Timing cannot exceed 50 characters")]
        public string? DeactivationTiming { get; set; }

        [StringLength(2000, ErrorMessage = "Modification Reason cannot exceed 2000 characters")]
        public string? ModificationReason { get; set; }

        public bool Active { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? DeactivatedAt { get; set; }
    }

    /// <summary>
	/// Creator: Hunter Jordan
	/// Created: 2026-02-16
    /// Summary: View Model for the AppointmentService table in database
    /// Last updated by: Hunter Jordan
	/// Last updated: 2026-03-23
	/// Changes: Updated DescriptionDisplay to cut off the description after the word at 150 characters
	/// </summary>
    public class AppointmentServiceVM : AppointmentService
    {
        public string ProviderName { get; set; } // provider table
        public string SlotDateTime
        {
            get
            {
                return SlotDate.ToString() + " " + SlotTime.ToString();
            }
        }
        public string DurationDisplay
        {
            get
            {
                return DurationMinutes.ToString() + " minutes";
            }
        }
        public int AvailableSpots
        {
            get
            {
                return (int)(Capacity - BookedCount);
            }
        }
        public string StatusDisplay
        {
            get
            {
                return Status;
            }
        }
        public string LocationDisplay
        {
            get
            {
                return StreetAddress + "\n" + City + "," + State + ", " + ZipCode;
            }
        }
        public string DescriptionDisplay
        {
            get
            {
                if (string.IsNullOrEmpty(ServiceDescription) ||
                    ServiceDescription.Length <= 175)
                {
                    return ServiceDescription;
                }

                string truncated = ServiceDescription.Substring(0, 150);

                int lastSpace = truncated.LastIndexOf(' ');
                if (lastSpace > 0)
                {
                    truncated = truncated.Substring(0, lastSpace);
                }

                return truncated + "...";
            }
        }
        public string DeactivateDisplay
        {
            get
            {
                string result = "Deactivate";
                if (!Active)
                {
                    result = "Reactivate";
                }
                return result;

            }
        }
        public List<AppointmentVM> Bookings { get; set; }
    }

    /// <summary>
	/// Creator: Hunter Jordan
	/// Created: 2026-03-24
    /// Summary: Custom validation attribute to check
    ///          if a DateOnly is in the future
    /// Last updated by: Hunter Jordan
	/// Last updated: 2026-03-24
	/// What Was Changed: Inital Creation
	/// </summary>
    public class FutureDateValidation : ValidationAttribute
    {
        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-24
        /// Summary: Sets the custom error message for the attribute
        /// Last updated by: Hunter Jordan
        /// Last updated: 2026-03-24
        /// What Was Changed: Inital Creation
        /// </summary>
        public FutureDateValidation()
        {
            ErrorMessage = "The date must be in the future";
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-24
        /// Summary: Validates that the value is a DateOnly and is in the future
        /// Last updated by: Hunter Jordan
        /// Last updated: 2026-03-24
        /// What Was Changed: Inital Creation
        /// </summary>
        protected override ValidationResult? IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateOnly date)
            {
                var today = DateOnly.FromDateTime(DateTime.Now);
                if (date > today)
                {
                    return ValidationResult.Success;
                }

                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }
}