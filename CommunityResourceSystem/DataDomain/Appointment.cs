using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
	/// Creator: Hunter Jordan
	/// Created: 2026-02-16
    /// Summary: Maps to AppointmentSlot table in database
    /// Last updated by: Hunter Jordan
	/// Last updated: 2026-02-16
	/// Changes: Initial Creation.
	/// </summary>
    public class Appointment
    {
        public int BookingID { get; set; }
        public int AppointmentSlotID { get; set; }
        public string UserID { get; set; }
        public string Status { get; set; }
        public DateTime BookedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public string Notes { get; set; }
        public string CancelReason { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
	/// Creator: Hunter Jordan
	/// Created: 2026-02-16
    /// Summary: View Model for the AppointmentSlot table in database
    /// Last updated by: Hunter Jordan
	/// Last updated: 2026-02-16
	/// Changes: Initial Creation.
	/// </summary>
    public class AppointmentVM : Appointment
    {
        public string SlotDateTime { get; set; }        //AppointmentService Table return date and time
        public string UserName { get; set; }            // user table
        public string StatusDisplay { get; set; }       //AppointmentService Table
        public string BookingDateDisplay 
        {
            get
            {
                return BookedAt.ToString();
            }
        }  
        public string CancellationDate 
        {
            get
            {
                if (CancelledAt == null)
                { 
                    return string.Empty;
                }

                return CancelledAt.ToString();
            }
        }    
        public string NotesDisplay { get; set; }       
    }
}
