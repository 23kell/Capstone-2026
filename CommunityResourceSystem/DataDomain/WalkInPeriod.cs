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
    /// Created: 02/14/2026
    /// Summary: Domain model for Walk-in Service Period
    ///         Maps to WalkInPeriod table in database
    ///         Represents a scheduled time window when a service provider
    ///         accepts walk-in clients with defined capacity limits.
    ///         Uses DataAnnotations for validation
    /// Last Updated By: Edward McKeown
    /// Last Updated: 02/14/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class WalkInPeriod
    {
        // Primary Key - NVARCHAR(50) e.g., "WI-2025-0342"
        // Note: PeriodID is NOT [Required] because it's auto-generated on insert
        [StringLength(50, ErrorMessage = "Period ID cannot exceed 50 characters")]
        public string PeriodID { get; set; }

        // Foreign Key to ServiceProvider table - NVARCHAR(50) e.g., "SP-CLINIC-2024"
        [Required(ErrorMessage = "Provider ID is required")]
        [StringLength(50, ErrorMessage = "Provider ID cannot exceed 50 characters")]
        public string ProviderID { get; set; }

        // Walk-in Service Type - e.g., "General Medical Consultation", "Legal Aid"
        [Required(ErrorMessage = "Walk-in Service Type is required")]
        [StringLength(100, ErrorMessage = "Walk-in Service Type cannot exceed 100 characters")]
        public string WalkInServiceType { get; set; }

        // Service Name/Title - e.g., "Tuesday Afternoon Walk-in"
        [Required(ErrorMessage = "Service Name is required")]
        [StringLength(250, ErrorMessage = "Service Name cannot exceed 250 characters")]
        public string ServiceName { get; set; }

        // Service Description
        [StringLength(2000, ErrorMessage = "Service Description cannot exceed 2000 characters")]
        public string ServiceDescription { get; set; }

        // Schedule Information
        [Required(ErrorMessage = "Service Date is required")]
        public DateTime ServiceDate { get; set; }

        [Required(ErrorMessage = "Start Time is required")]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "End Time is required")]
        public TimeSpan EndTime { get; set; }

        // Recurring schedule (e.g., "Every Tuesday", null if one-time)
        [StringLength(100, ErrorMessage = "Recurring Schedule cannot exceed 100 characters")]
        public string RecurringSchedule { get; set; }

        // Capacity Management
        [Required(ErrorMessage = "Maximum Capacity is required")]
        [Range(1, 999, ErrorMessage = "Maximum Capacity must be between 1 and 999")]
        public int MaxCapacity { get; set; }

        [Range(0, 999, ErrorMessage = "Current Clients cannot be negative or exceed 999")]
        public int CurrentClients { get; set; }

        [Range(1, 99, ErrorMessage = "Simultaneous Clients must be between 1 and 99")]
        public int SimultaneousClients { get; set; }

        // Service Urgency Level
        [Required(ErrorMessage = "Urgency Level is required")]
        [StringLength(50, ErrorMessage = "Urgency Level cannot exceed 50 characters")]
        [UrgencyLevelValidation(ErrorMessage = "Urgency Level must be: Standard, Urgent, or Emergency")]
        public string UrgencyLevel { get; set; }

        // Location & Contact Information (can override provider defaults)
        [Required(ErrorMessage = "Appointment Location is required")]
        [StringLength(500, ErrorMessage = "Appointment Location cannot exceed 500 characters")]
        public string AppointmentLocation { get; set; }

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
        public string Phone { get; set; }

        [EmailAddress(ErrorMessage = "Email format is invalid")]
        [StringLength(250, ErrorMessage = "Email cannot exceed 250 characters")]
        public string Email { get; set; }

        [StringLength(250, ErrorMessage = "Website cannot exceed 250 characters")]
        public string Website { get; set; }

        // Service Specialties / Areas Offered (stored as comma-separated or JSON)
        [StringLength(2000, ErrorMessage = "Service Areas cannot exceed 2000 characters")]
        public string ServiceAreas { get; set; }

        // Eligibility & Requirements (stored as comma-separated)
        [StringLength(2000, ErrorMessage = "Eligibility Requirements cannot exceed 2000 characters")]
        public string EligibilityRequirements { get; set; }

        // What to Expect (Before, During, After)
        [StringLength(2000, ErrorMessage = "Before Instructions cannot exceed 2000 characters")]
        public string BeforeInstructions { get; set; }

        [StringLength(2000, ErrorMessage = "During Instructions cannot exceed 2000 characters")]
        public string DuringInstructions { get; set; }

        [StringLength(2000, ErrorMessage = "After Instructions cannot exceed 2000 characters")]
        public string AfterInstructions { get; set; }

        // Access Method & Contact
        public bool OnlineBooking { get; set; }
        public bool PhoneCheckIn { get; set; }
        public bool OnlineQueueSystem { get; set; }

        [StringLength(500, ErrorMessage = "Recommended Arrival Window cannot exceed 500 characters")]
        public string RecommendedArrivalWindow { get; set; }

        // Special Requirements or Notes
        [StringLength(2000, ErrorMessage = "Special Requirements cannot exceed 2000 characters")]
        public string SpecialRequirements { get; set; }

        // Deactivation Fields
        [StringLength(100, ErrorMessage = "Deactivation Reason cannot exceed 100 characters")]
        public string DeactivationReason { get; set; }

        [StringLength(2000, ErrorMessage = "Deactivation Notes cannot exceed 2000 characters")]
        public string DeactivationNotes { get; set; }

        [StringLength(50, ErrorMessage = "Deactivation Timing cannot exceed 50 characters")]
        public string DeactivationTiming { get; set; }

        // Modification tracking
        [StringLength(2000, ErrorMessage = "Modification Reason cannot exceed 2000 characters")]
        public string ModificationReason { get; set; }

        // Status
        public bool Active { get; set; }

        // Audit Fields
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Computed Properties (not stored in DB)
        public int AvailableSpots => MaxCapacity - CurrentClients;
        public double CapacityPercentage => MaxCapacity > 0 ? (double)CurrentClients / MaxCapacity * 100 : 0;
        public string FormattedTimeRange => $"{DateTime.Today.Add(StartTime):h:mm tt} - {DateTime.Today.Add(EndTime):h:mm tt}";
        public TimeSpan Duration => EndTime - StartTime;

        public string CapacityStatus
        {
            get
            {
                double pct = CapacityPercentage;
                if (pct >= 100)
                {
                    return "AT CAPACITY";
                }
                if (pct >= 80)
                {
                    return "NEAR CAPACITY";
                }
                if (ServiceDate.Date.Equals(DateTime.Today) &&
                    DateTime.Now.TimeOfDay >= StartTime &&
                    DateTime.Now.TimeOfDay <= EndTime)
                {
                    return "ACTIVE NOW";
                }
                if (ServiceDate.Date > DateTime.Today ||
                    (ServiceDate.Date.Equals(DateTime.Today) && DateTime.Now.TimeOfDay < StartTime))
                {
                    return "UPCOMING";
                }
                return "ACTIVE";
            }
        }

        public int TotalClientsServed { get; set; }

        // Default Constructor
        public WalkInPeriod()
        {
            Active = true;
            CurrentClients = 0;
            SimultaneousClients = 5;
            UrgencyLevel = "Standard";
            OnlineBooking = false;
            PhoneCheckIn = false;
            OnlineQueueSystem = false;
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }

        // Constructor with required fields
        public WalkInPeriod(string providerID, string walkInServiceType, string serviceName,
                           DateTime serviceDate, TimeSpan startTime, TimeSpan endTime,
                           int maxCapacity, string urgencyLevel,
                           string appointmentLocation, string city, string state, string zipCode)
        {
            ProviderID = providerID;
            WalkInServiceType = walkInServiceType;
            ServiceName = serviceName;
            ServiceDate = serviceDate;
            StartTime = startTime;
            EndTime = endTime;
            MaxCapacity = maxCapacity;
            UrgencyLevel = urgencyLevel;
            AppointmentLocation = appointmentLocation;
            City = city;
            State = state;
            ZipCode = zipCode;
            Active = true;
            CurrentClients = 0;
            SimultaneousClients = 5;
            OnlineBooking = false;
            PhoneCheckIn = false;
            OnlineQueueSystem = false;
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }

        // Override ToString for debugging
        public override string ToString()
        {
            return $"[{PeriodID}] {ServiceName} - {WalkInServiceType} ({ServiceDate:MM/dd/yyyy} {FormattedTimeRange}) [{CapacityStatus}]";
        }
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 02/14/2026
    /// Summary: Custom validation attribute for Urgency Level
    /// Last Updated By: Edward McKeown
    /// Last Updated: 02/14/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class UrgencyLevelValidationAttribute : ValidationAttribute
    {
        private static readonly string[] ValidUrgencyLevels =
        {
            "Standard",
            "Urgent",
            "Emergency"
        };

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (Object.Equals(value, null))
            {
                return ValidationResult.Success; // Required attribute handles null
            }

            string urgencyLevel = value.ToString();

            foreach (var validLevel in ValidUrgencyLevels)
            {
                if (validLevel.Equals(urgencyLevel, StringComparison.OrdinalIgnoreCase))
                {
                    return ValidationResult.Success;
                }
            }

            return new ValidationResult(
                $"Urgency Level must be one of: {string.Join(", ", ValidUrgencyLevels)}");
        }
    }
}