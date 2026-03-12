using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
	/// Last updated: 2026-02-25
	/// Changes: Added Location, Audit, and Booking properties
    ///          Removed BookingMethods
	/// </summary>
    public class AppointmentService
    {
        public int AppointmentSlotID { get; set;}
        public string ProviderID { get; set;}
        public string ServiceName { get; set;}
        public string ServiceDescription {  get; set;}
        public DateOnly SlotDate { get; set;}
        public TimeOnly SlotTime { get; set;}
        public int DurationMinutes { get; set;}
        public string ServiceType { get; set;}
        public int Capacity { get; set;}
        public int BookedCount { get; set;}
        public string Status { get; set;}
        public string StreetAddress { get; set;}
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; }
        public string ServiceSpecialties { get; set;}
        public string Requirements { get; set;}
        public string BeforeInstructions { get; set;}
        public string DuringInstructions { get; set;}
        public string AfterInstructions { get; set;}
        public bool OnlineBooking { get; set; }
        public bool PhoneCheckIn { get; set; }
        public bool OnlineQueueSystem { get; set; }
        public string AdvanceNotice { get; set;}
        public string? SpecialRequirements { get; set;}
        public string? DeactivationReason { get; set;}
        public string? DeactivationNotes { get; set; }
        public string? DeactivationTiming { get; set; }
        public string? ModificationReason { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedAt { get; set;}
        public DateTime UpdatedAt { get; set;}
        public DateTime? DeactivatedAt { get; set;}
    }

    /// <summary>
	/// Creator: Hunter Jordan
	/// Created: 2026-02-16
    /// Summary: View Model for the AppointmentService table in database
    /// Last updated by: Hunter Jordan
	/// Last updated: 2026-02-25
	/// Changes: Updated how LocationDisplay gets the result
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
                return Capacity - BookedCount;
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
                string result = ServiceDescription;
                if(ServiceDescription.Length > 100)
                {
                    result = ServiceDescription.Substring(0,100) + "...";
                }
                return result;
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
}