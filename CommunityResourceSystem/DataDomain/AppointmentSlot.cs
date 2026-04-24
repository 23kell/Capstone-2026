using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
	/// Creator: Ryan VandenBerg
	/// Created: 2026-04-10
    /// Summary: Maps to AppointmentSlot table in the database
    /// Last updated by: Ryan VandenBerg
	/// Last updated: 2026-04-10
	/// Changes: Initial Creation
	/// </summary>
    public class AppointmentSlot
    {
        public int BookingID { get; set; }
        public int AppointmentSlotID { get; set; }
        public string UserID { get; set; }
        [Required(ErrorMessage = "Booking Status is required.")]
        [StringLength(50, ErrorMessage = "Booking Status cannot exceed 50 characters.")]
        public string Status { get; set; }
        [Display(Name = "Booked At")]
        public DateTime BookedAt { get; set; }
        [Display(Name = "Cancelled At")]
        public DateTime? CancelledAt { get; set; }
        public string? Notes { get; set; }
        [Display(Name = "Contact Name")]
        public string ContactName { get; set; }
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }
        [Display(Name = "Email")]
        public string Email { get; set; }
        [Display(Name = "Cancel Reason")]
        [StringLength(500, ErrorMessage = "Cancel reason cannot exceed 500 characters.")]
        public string? CancelReason { get; set; }
        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; }

    }
}
