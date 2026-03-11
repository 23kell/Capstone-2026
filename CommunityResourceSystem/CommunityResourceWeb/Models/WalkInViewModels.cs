// Creator:        Edward McKeown
// Created:        03/07/2026
// Summary:        Web-layer ViewModels for the Walk-In Period MVC pages.
//                 Carries both domain data and UI state (filter values, provider
//                 display name, deactivation form fields) without polluting the
//                 DataDomain WalkInPeriod class with web concerns.
// Last Updated By: Edward McKeown
// Last Updated:    03/07/2026
// What Was Changed: Initial Creation.

using DataDomain;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    // =========================================================================
    // CRS-SP-14 / CRS-SP-15  —  Index (List + Filter)
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/07/2026
    /// Summary: ViewModel for the Walk-In Period list/filter view.
    ///          Carries the result set, filter state, and provider context so the
    ///          view can re-populate the filter bar and breadcrumb after GET.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/07/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class WalkInIndexViewModel
    {
        // ── Filter inputs ────────────────────────────────────────────────────
        public string ProviderId { get; set; }
        public string ServiceTypeFilter { get; set; }
        public string UrgencyFilter { get; set; }
        public DateTime? DateFilter { get; set; }
        public string ActiveFilter { get; set; } = "active";

        // ── Filter dropdown options ──────────────────────────────────────────
        public List<string> ServiceTypes { get; set; } = new();

        // ── Provider context ─────────────────────────────────────────────────
        public string ProviderName { get; set; }

        // ── Results ──────────────────────────────────────────────────────────
        public List<WalkInPeriod> Periods { get; set; } = new();
    }

    // =========================================================================
    // CRS-SP-13 / CRS-SP-17 / CRS-SP-18  —  Manage (Create / Edit / Deactivate)
    // =========================================================================

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/07/2026
    /// Summary: ViewModel for the unified Create/Edit/Deactivate walk-in period form.
    ///          Contains the period data plus the deactivation panel fields.
    ///          IsEditMode is derived from PeriodID presence.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/07/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class WalkInManageViewModel
    {
        // ── Period fields ─────────────────────────────────────────────────────
        public string PeriodID { get; set; }
        public string ProviderID { get; set; }

        [Required(ErrorMessage = "Walk-in Service Type is required")]
        [StringLength(100)]
        [Display(Name = "Walk-in Service Type")]
        public string WalkInServiceType { get; set; }

        [Required(ErrorMessage = "Service Name is required")]
        [StringLength(250)]
        [Display(Name = "Service Name")]
        public string ServiceName { get; set; }

        public string ServiceDescription { get; set; }

        [Required(ErrorMessage = "Service Date is required")]
        [Display(Name = "Service Date")]
        public DateTime ServiceDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Start Time is required")]
        [Display(Name = "Start Time")]
        public TimeSpan StartTime { get; set; } = new TimeSpan(8, 0, 0);

        [Required(ErrorMessage = "End Time is required")]
        [Display(Name = "End Time")]
        public TimeSpan EndTime { get; set; } = new TimeSpan(17, 0, 0);

        public string RecurringSchedule { get; set; }

        [Required(ErrorMessage = "Maximum Capacity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Max Capacity must be at least 1")]
        [Display(Name = "Max Capacity")]
        public int MaxCapacity { get; set; }

        [Display(Name = "Simultaneous Clients")]
        public int SimultaneousClients { get; set; }

        public string UrgencyLevel { get; set; }
        public string AppointmentLocation { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string ServiceAreas { get; set; }
        public string EligibilityRequirements { get; set; }
        public string BeforeInstructions { get; set; }
        public string DuringInstructions { get; set; }
        public string AfterInstructions { get; set; }
        public string SpecialRequirements { get; set; }
        public string ModificationReason { get; set; }
        public bool OnlineBooking { get; set; }
        public bool PhoneCheckIn { get; set; }
        public bool OnlineQueueSystem { get; set; }

        [Display(Name = "Recommended Arrival Window")]
        public string RecommendedArrivalWindow { get; set; }

        // Active status — needed so the view knows whether to show deactivation panel
        public bool Active { get; set; } = true;

        // ── Deactivation panel fields ─────────────────────────────────────────
        public string DeactivationReason { get; set; }
        public string DeactivationTiming { get; set; } = "Immediate";
        public string DeactivationNotes { get; set; }

        // ── Helper ───────────────────────────────────────────────────────────
        public bool IsEditMode => !string.IsNullOrWhiteSpace(PeriodID);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: Maps a WalkInPeriod domain object to this ViewModel.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public static WalkInManageViewModel FromDomain(WalkInPeriod p) => new()
        {
            PeriodID = p.PeriodID,
            ProviderID = p.ProviderID,
            WalkInServiceType = p.WalkInServiceType,
            ServiceName = p.ServiceName,
            ServiceDescription = p.ServiceDescription,
            ServiceDate = p.ServiceDate,
            StartTime = p.StartTime,
            EndTime = p.EndTime,
            RecurringSchedule = p.RecurringSchedule,
            MaxCapacity = p.MaxCapacity,
            SimultaneousClients = p.SimultaneousClients,
            UrgencyLevel = p.UrgencyLevel,
            AppointmentLocation = p.AppointmentLocation,
            City = p.City,
            State = p.State,
            ZipCode = p.ZipCode,
            Phone = p.Phone,
            Email = p.Email,
            ServiceAreas = p.ServiceAreas,
            EligibilityRequirements = p.EligibilityRequirements,
            BeforeInstructions = p.BeforeInstructions,
            DuringInstructions = p.DuringInstructions,
            AfterInstructions = p.AfterInstructions,
            SpecialRequirements = p.SpecialRequirements,
            OnlineBooking = p.OnlineBooking,
            PhoneCheckIn = p.PhoneCheckIn,
            OnlineQueueSystem = p.OnlineQueueSystem,
            RecommendedArrivalWindow = p.RecommendedArrivalWindow,
            Active = p.Active
        };

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/07/2026
        /// Summary: Maps this ViewModel back to a WalkInPeriod domain object
        ///          for passing to the logic layer.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/07/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public WalkInPeriod ToDomain() => new WalkInPeriod
        {
            PeriodID = PeriodID,
            ProviderID = ProviderID,
            WalkInServiceType = WalkInServiceType,
            ServiceName = ServiceName,
            ServiceDescription = ServiceDescription,
            ServiceDate = ServiceDate,
            StartTime = StartTime,
            EndTime = EndTime,
            RecurringSchedule = RecurringSchedule,
            MaxCapacity = MaxCapacity,
            SimultaneousClients = SimultaneousClients,
            UrgencyLevel = UrgencyLevel,
            AppointmentLocation = AppointmentLocation,
            City = City,
            State = State,
            ZipCode = ZipCode,
            Phone = Phone,
            Email = Email,
            ServiceAreas = ServiceAreas,
            EligibilityRequirements = EligibilityRequirements,
            BeforeInstructions = BeforeInstructions,
            DuringInstructions = DuringInstructions,
            AfterInstructions = AfterInstructions,
            SpecialRequirements = SpecialRequirements,
            ModificationReason = ModificationReason,
            OnlineBooking = OnlineBooking,
            PhoneCheckIn = PhoneCheckIn,
            OnlineQueueSystem = OnlineQueueSystem,
            RecommendedArrivalWindow = RecommendedArrivalWindow
        };
    }
}