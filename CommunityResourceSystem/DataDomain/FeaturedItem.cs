using System;

namespace DataDomain
{
    /// <summary>
    /// Creator:         Edward McKeown
    /// Created:         04/06/2026
    /// Summary:         Unified presentation-layer domain object for the Featured Services
    ///                  aggregation. Normalises records from four source tables
    ///                  (ServiceList, AppointmentService, WalkInPeriod, Event) into a
    ///                  single flat shape that the Featured Services list and detail pages
    ///                  can bind against without knowing which table a record came from.
    ///
    ///                  SourceType values (constants on this class):
    ///                      "ServiceListing"   — ServiceList table  (Emilia Keller)
    ///                      "Appointment"      — AppointmentService table (Hunter Jordan)
    ///                      "WalkIn"           — WalkInPeriod table      (Edward McKeown)
    ///                      "Event"            — Event table             (Mohmed Ahmed)
    ///
    ///                  SourceID is the primary-key value of the originating row, stored
    ///                  as a string so it covers both INT keys (ServiceList, Appointment,
    ///                  Event) and NVARCHAR keys (WalkInPeriod.PeriodID).
    ///
    ///                  Implements CRS-SYS-02 (View Featured Services).
    /// Last Updated By: Edward McKeown
    /// Last Updated:    04/06/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class FeaturedItem
    {
        // ── Source-type constants ─────────────────────────────────────────────
        public const string TypeServiceListing = "ServiceListing";
        public const string TypeAppointment = "Appointment";
        public const string TypeWalkIn = "WalkIn";
        public const string TypeEvent = "Event";

        // ── Identity / routing ────────────────────────────────────────────────
        /// <summary>Primary-key value of the originating row (string to cover
        /// both INT and NVARCHAR keys).</summary>
        public string SourceID { get; set; }

        /// <summary>One of the four TypeXxx constants above.</summary>
        public string SourceType { get; set; }

        // ── Card display fields ───────────────────────────────────────────────
        public string Title { get; set; }
        public string Description { get; set; }
        public string CategoryLabel { get; set; }  // e.g. "Walk-In Service"
        public string Availability { get; set; }  // hours / date-time / schedule
        public string Requirements { get; set; }
        public string LocationSummary { get; set; }  // "City, ST" or "Virtual / Online"
        public bool HasLocation { get; set; }

        // ── Detail fields (used only on the detail page) ──────────────────────
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string BeforeInstructions { get; set; }
        public string DuringInstructions { get; set; }
        public string AfterInstructions { get; set; }
        public string SpecialNotes { get; set; }

        // ── Default constructor ───────────────────────────────────────────────
        public FeaturedItem() { }
    }
}