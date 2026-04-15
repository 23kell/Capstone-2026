using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 01/28/2026
    /// Summary: The data domain object representing a meeting.
    /// Last updated by: Cooper Wilson
    /// Last updated: 03/27/2026
    /// Changes: Added data validation attributes for web
    /// </summary>
    public class Meeting
    {
        public int MeetingID { get; set; }

        [DisplayName("Name")]
        [Required(ErrorMessage = "Please enter a name.")]
        [StringLength(50, ErrorMessage = "Name must be less than 50 characters.")]
        public string MeetingName { get; set; }

        [DisplayName("Association")]
        [Required(ErrorMessage = "Must select an association")]
        public string MeetingType { get; set; }

        [Required(ErrorMessage = "Must enter something for limitations.")]
        [StringLength(50, ErrorMessage = "Limitations must be less than 50 characters.")]
        public string Limitations { get; set; }

        [DisplayName("Description")]
        [StringLength(255, ErrorMessage = "Description must be less than 255 characters")]
        public string MeetingDescription { get; set; }

        [DisplayName("Address")]
        [Required]
        [StringLength(255, ErrorMessage = "Address must be less than 255 characters.")]
        public string MeetingAddress { get; set; }

        [DisplayName("Frequency")]
        [StringLength(50, ErrorMessage = "Frequency must be less than 50 characters.")]
        public string MeetingFrequency { get; set; }

        [DisplayName("Start Time")]
        [DataType(DataType.Time)]
        public TimeOnly StartTime { get; set; }

        [DisplayName("End Time")]
        [DataType(DataType.Time)]
        public TimeOnly EndTime { get; set; }

        [DisplayName("Meeting Day")]
        [Required]
        [ValidDate]
        [FutureDate(ErrorMessage = "Meeting day must be in the future.")]
        public string MeetingDay { get; set; }

        [DisplayName("Max Capacity")]
        public int MaxCapacity { get; set;}

        [DisplayName("Date Created")]
        public DateTime CreatedAt { get; set;}

        [DisplayName("Date Last Updated")]
        public DateTime UpdatedAt { get; set; }

        [Required]
        public bool Active { get; set; }


        public int SponsorID { get; set; }

        [Required]
        [StringLength(255, ErrorMessage = "Notes must be less than 255 characters.")]
        public string Notes { get; set; }
    }


    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 04/10/2026
    /// Summary: A custom validation attribute to check if a date is in the future
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 04/10/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class FutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return ValidationResult.Success;

            // Try to parse the string value coming from the model
            if (DateTime.TryParse(value.ToString(), out DateTime parsedDate))
            {
                // Compare the parsed date against Now
                return parsedDate > DateTime.Now
                    ? ValidationResult.Success
                    : new ValidationResult(ErrorMessage ?? "Date must be in the future");
            }

            return new ValidationResult("Invalid date format");
        }
    }

    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 04/10/2026
    /// Summary: A custom validation attribute to check if the input is a valid date
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 04/10/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class ValidDateAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success; // Let [Required] handle nulls
            }

            if (DateTime.TryParse(value.ToString(), out _))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult("Please enter a valid date.");
        }
    }
}
