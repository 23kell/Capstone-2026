using DataDomain;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 03/31/2026
    /// Summary: ViewModel for the unified Event Create/Edit form.
    ///          Mirrors the field set from the WPF CreateEventPage/EventDetailPage
    ///          and the Event data dictionary. Carries dropdown lists so the
    ///          controller can re-populate them if validation fails on POST.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 03/31/2026
    /// Changes: EventFormViewModel Initial creation with WPF-style comments.
    /// </summary>
    public class EventFormViewModel
    {
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: Event ID (0 for new events, > 0 for existing)
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: EventID property.
        /// </summary>
        public int EventID { get; set; }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: Indicates if this is edit mode (EventID > 0)
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: IsEditMode property.
        /// </summary>
        public bool IsEditMode => EventID > 0;

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: The name of the event for identification and display.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: EventName property.
        /// </summary>
        [Required(ErrorMessage = "Event name is required.")]
        [StringLength(100, ErrorMessage = "Event name cannot exceed 100 characters.")]
        [Display(Name = "Event Name")]
        public string EventName { get; set; } = string.Empty;

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: The group ID associated with this event.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: GroupID property.
        /// </summary>
        [Required(ErrorMessage = "Please select a group.")]
        [Display(Name = "Group")]
        public int GroupID { get; set; }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: The physical location where the event will take place.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: Location property.
        /// </summary>
        [Required(ErrorMessage = "Location is required.")]
        [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters.")]
        [Display(Name = "Location")]
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: The date when the event is scheduled to occur.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: EventDate property.
        /// </summary>
        [Required(ErrorMessage = "Event date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Event Date")]
        public DateTime EventDate { get; set; } = DateTime.Today.AddDays(1);

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: The time when the event is scheduled to occur.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: EventTime property.
        /// </summary>
        [Required(ErrorMessage = "Event time is required.")]
        [RegularExpression(@"^(0?[1-9]|1[0-2]):[0-5][0-9]\s?(AM|PM)$",
            ErrorMessage = "Please enter a valid time in format HH:MM AM/PM (e.g., 09:00 AM)")]
        [Display(Name = "Event Time")]
        public string EventTime { get; set; } = "09:00 AM";

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: Helper property to combine date and time into a single DateTime.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: EventDateTime helper property.
        /// </summary>
        public DateTime EventDateTime
        {
            get
            {
                if (DateTime.TryParse($"{EventDate:yyyy-MM-dd} {EventTime}", out DateTime result))
                {
                    return result;
                }
                return EventDate;
            }
            set
            {
                EventDate = value.Date;
                EventTime = value.ToString("hh:mm tt");
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: Detailed description of the event for volunteers.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: Description property.
        /// </summary>
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2,000 characters.")]
        [Display(Name = "Event Description")]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: Additional notes or special instructions for the event.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: Notes property.
        /// </summary>
        [StringLength(1000, ErrorMessage = "Notes cannot exceed 1,000 characters.")]
        [Display(Name = "Additional Notes")]
        public string? Notes { get; set; }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: The total number of volunteers requested for this event.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: VolunteersRequested property.
        /// </summary>
        [Required(ErrorMessage = "Volunteers Requested is required.")]
        [Range(1, 1000, ErrorMessage = "Volunteers Requested must be between 1 and 1,000.")]
        [Display(Name = "Volunteers Requested")]
        public int VolunteersRequested { get; set; } = 10;

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: The number of volunteers still needed for this event.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: VolunteersNeeded property.
        /// </summary>
        [Required(ErrorMessage = "Volunteers Needed is required.")]
        [Range(0, 1000, ErrorMessage = "Volunteers Needed must be between 0 and 1,000.")]
        [Display(Name = "Volunteers Needed")]
        public int VolunteersNeeded { get; set; } = 10;

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: Indicates whether the event is active and visible to volunteers.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: IsActive property.
        /// </summary>
        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: The user ID of the person who created this event.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: UserID property.
        /// </summary>
        [Display(Name = "Created By")]
        public string? UserID { get; set; }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: Byte array containing the event image data (optional).
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: Image property.
        /// </summary>
        [Display(Name = "Event Image")]
        public byte[]? Image { get; set; }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: Base64 string representation of the image for web display.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: ImageBase64 helper property.
        /// </summary>
        public string? ImageBase64 => Image != null ? Convert.ToBase64String(Image) : null;

        // Populated by the controller — not bound from the form POST

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: Available groups for dropdown selection populated by controller.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: Groups property.
        /// </summary>
        public List<SelectListItem> Groups { get; set; } = new();

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: Validates business rules that can't be expressed with attributes.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: ValidateBusinessRules method.
        /// </summary>
        public bool ValidateBusinessRules(out string errorMessage)
        {
            errorMessage = string.Empty;

            // Validate volunteers needed <= volunteers requested
            if (VolunteersNeeded > VolunteersRequested)
            {
                errorMessage = "Volunteers Needed cannot exceed Volunteers Requested.";
                return false;
            }

            // Validate event date is not in the past - use DateTime.Today for consistency
            if (EventDate.Date < DateTime.Today)
            {
                errorMessage = "Event date cannot be in the past.";
                return false;
            }

            // Validate group selection
            if (GroupID <= 0)
            {
                errorMessage = "Please select a valid group.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: Maps from EventVM domain model to this ViewModel.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: FromDomainModel static method.
        /// </summary>
        public static EventFormViewModel FromDomainModel(EventVM eventVM)
        {
            return new EventFormViewModel
            {
                EventID = eventVM.EventID,
                EventName = eventVM.EventName ?? string.Empty,
                GroupID = eventVM.GroupID,
                Location = eventVM.Location ?? string.Empty,
                EventDateTime = eventVM.EventDateTime,
                Description = eventVM.Description ?? string.Empty,
                Notes = eventVM.Notes,
                VolunteersRequested = eventVM.VolunteersRequested,
                VolunteersNeeded = eventVM.VolunteersNeeded,
                IsActive = eventVM.IsActive,
                UserID = eventVM.UserID,
                Image = eventVM.Image
            };
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: Maps this ViewModel to Event domain model.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: ToDomainModel method.
        /// </summary>
        public Event ToDomainModel()
        {
            return new Event
            {
                EventID = EventID,
                EventName = EventName,
                GroupID = GroupID,
                Location = Location,
                EventDateTime = EventDateTime,
                Description = Description,
                Notes = Notes,
                VolunteersRequested = VolunteersRequested,
                VolunteersNeeded = VolunteersNeeded,
                IsActive = IsActive,
                UserID = UserID,
                Image = Image
            };
        }
    }

    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 03/31/2026
    /// Summary: ViewModel for the Event list/index page (CRS-EVT-02).
    ///          Carries filter criteria and pagination data with role-based access.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 03/31/2026
    /// Changes: EventListViewModel Initial creation with WPF-style comments.
    /// </summary>
    public class EventListViewModel
    {
        [Display(Name = "From Date")]
        [DataType(DataType.Date)]
        public DateTime? FromDate { get; set; }

        [Display(Name = "To Date")]
        [DataType(DataType.Date)]
        public DateTime? ToDate { get; set; }

        [Display(Name = "Search Term")]
        public string? SearchTerm { get; set; }

        [Display(Name = "Status Filter")]
        public int? StatusFilter { get; set; } // 0=All, 1=Active, 2=Inactive

        public List<EventCardViewModel> Events { get; set; } = new();

        // ── Statistics ─────────────────────────────────────────────────────────

        public int TotalEvents { get; set; }
        public int ActiveEvents { get; set; }
        public int InactiveEvents { get; set; }

        // ── UI State ───────────────────────────────────────────────────────────

        public bool IsAdminOrManager { get; set; }

        // ── Filter Options ─────────────────────────────────────────────────────

        public List<SelectListItem> StatusOptions => new()
        {
            new SelectListItem { Value = "0", Text = "All Events" },
            new SelectListItem { Value = "1", Text = "Active Only" },
            new SelectListItem { Value = "2", Text = "Inactive Only" }
        };

        // ── Helper Methods ─────────────────────────────────────────────────────

        public bool HasActiveFilters => FromDate.HasValue ||
                                        ToDate.HasValue ||
                                        !string.IsNullOrWhiteSpace(SearchTerm) ||
                                        StatusFilter.HasValue;

        public void ClearFilters()
        {
            FromDate = null;
            ToDate = null;
            SearchTerm = null;
            StatusFilter = null;
        }
    }

    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 03/31/2026
    /// Summary: Card ViewModel for a single event in the list view.
    ///          Provides display helpers and formatted strings for UI rendering.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 03/31/2026
    /// Changes: EventCardViewModel Initial creation with WPF-style comments.
    /// </summary>
    public class EventCardViewModel
    {
        public int EventID { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string? GroupName { get; set; }
        public string Location { get; set; } = string.Empty;
        public DateTime EventDateTime { get; set; }
        public int VolunteersRequested { get; set; }
        public int VolunteersNeeded { get; set; }
        public bool IsActive { get; set; }
        public string? Description { get; set; }
        public byte[]? Image { get; set; }

        // Display Helpers
        public string FormattedDate => EventDateTime.ToString("MMM dd, yyyy");
        public string FormattedTime => EventDateTime.ToString("h:mm tt");
        public string FormattedDateTime => $"{FormattedDate} • {FormattedTime}";
        public string VolunteerProgress => $"{VolunteersNeeded} / {VolunteersRequested}";
        public int VolunteersFilled => VolunteersRequested - VolunteersNeeded;
        public double FilledPercentage => VolunteersRequested > 0
            ? (double)VolunteersFilled / VolunteersRequested * 100
            : 0;

        public string StatusBadgeClass => IsActive ? "badge-active" : "badge-inactive";
        public string StatusText => IsActive ? "ACTIVE" : "INACTIVE";

        public string? ImageBase64 => Image != null ? Convert.ToBase64String(Image) : null;
        public bool HasImage => Image != null && Image.Length > 0;

        public string ShortDescription => Description?.Length > 100
            ? Description.Substring(0, 100) + "..."
            : Description ?? string.Empty;

        public EventCardViewModel() { }

        public EventCardViewModel(EventVM eventVM)
        {
            EventID = eventVM.EventID;
            EventName = eventVM.EventName ?? string.Empty;
            GroupName = eventVM.GroupName;
            Location = eventVM.Location ?? string.Empty;
            EventDateTime = eventVM.EventDateTime;
            VolunteersRequested = eventVM.VolunteersRequested;
            VolunteersNeeded = eventVM.VolunteersNeeded;
            IsActive = eventVM.IsActive;
            Description = eventVM.Description;
            Image = eventVM.Image;
        }
    }

    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 03/31/2026
    /// Summary: ViewModel for the Event Detail page (CRS-EVT-04).
    ///          Wraps the Event domain object with display helpers and UI state.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 03/31/2026
    /// Changes: EventDetailViewModel Initial creation with WPF-style comments.
    /// </summary>
    public class EventDetailViewModel
    {
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/31/2026
        /// Summary: The main Event domain object wrapped by this ViewModel.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/31/2026
        /// Changes: Event property.
        /// </summary>
        public EventVM Event { get; set; } = new();

        // Display Helpers
        public string FormattedDate => Event.EventDateTime.ToString("dddd, MMMM dd, yyyy");
        public string FormattedTime => Event.EventDateTime.ToString("h:mm tt");
        public string FormattedDateTime => $"{FormattedDate} at {FormattedTime}";

        public int VolunteersFilled => Event.VolunteersRequested - Event.VolunteersNeeded;
        public double FilledPercentage => Event.VolunteersRequested > 0
            ? (double)VolunteersFilled / Event.VolunteersRequested * 100
            : 0;

        public string StatusBadgeClass => Event.IsActive ? "status-active" : "status-inactive";
        public string StatusText => Event.IsActive ? "ACTIVE" : "INACTIVE";
        public string StatusIcon => Event.IsActive ? "check-circle" : "x-circle";

        public string VolunteerProgressBarClass => VolunteersFilled == Event.VolunteersRequested
            ? "bg-success"
            : VolunteersFilled > 0 ? "bg-info" : "bg-warning";

        public bool CanEdit { get; set; }
        public bool CanDeactivate => Event.IsActive;
        public bool CanActivate => !Event.IsActive;

        public string? ImageBase64 => Event.Image != null ? Convert.ToBase64String(Event.Image) : null;
        public bool HasImage => Event.Image != null && Event.Image.Length > 0;

        public bool HasNotes => !string.IsNullOrWhiteSpace(Event.Notes);
        public bool HasDescription => !string.IsNullOrWhiteSpace(Event.Description);

        public EventDetailViewModel() { }

        public EventDetailViewModel(EventVM eventVM, bool canEdit = false)
        {
            Event = eventVM;
            CanEdit = canEdit;
        }
    }
}