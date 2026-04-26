using System;

namespace DataDomain
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/23/2026
    /// Summary: View model for a user booking joined with appointment service data.
    ///          Used by the View Upcoming Appointments feature (SR-UC-23) to surface
    ///          date, time, location, and provider contact details alongside the
    ///          booking record without requiring a second round-trip to the service table.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class AppointmentSlotVM : AppointmentSlot
    {
        public string ProviderID { get; set; } = "";

        public string ServiceName { get; set; } = "";

        public DateOnly SlotDate { get; set; }

        public TimeOnly SlotTime { get; set; }

        public int? DurationMinutes { get; set; }

        public string ServiceType { get; set; } = "";

        public string StreetAddress { get; set; } = "";

        public string City { get; set; } = "";

        public string State { get; set; } = "";

        public string ZipCode { get; set; } = "";

        public string? ProviderPhone { get; set; }

        public string? ProviderEmail { get; set; }

        public string SlotDateDisplay => SlotDate.ToString("MMMM d, yyyy");

        public string SlotTimeDisplay => SlotTime.ToString("h:mm tt");

        public string LocationDisplay => $"{StreetAddress}, {City}, {State} {ZipCode}";
    }
}
