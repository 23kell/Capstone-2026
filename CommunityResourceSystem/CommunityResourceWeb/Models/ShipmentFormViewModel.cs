using DataDomain;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 04/02/2026
    /// Summary: ViewModel for the unified Shipment Create/Edit form.
    ///          Mirrors the field set from the WPF CreateShipmentPage/ShipmentDetailPage
    ///          and the Shipment data dictionary. Carries dropdown lists so the
    ///          controller can re-populate them if validation fails on POST.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 04/02/2026
    /// Changes: ShipmentFormViewModel Initial creation with WPF-style comments.
    /// </summary>
    public class ShipmentFormViewModel
    {
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: Shipment ID (0 for new shipments, > 0 for existing)
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: ShipmentID property.
        /// </summary>
        public int ShipmentID { get; set; }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: Indicates if this is edit mode (ShipmentID > 0)
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: IsEditMode property.
        /// </summary>
        public bool IsEditMode => ShipmentID > 0;

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: The donation request ID associated with this shipment.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: DonationRequestID property.
        /// </summary>
        [Required(ErrorMessage = "Please select a donation request.")]
        [Display(Name = "Donation Request")]
        public int DonationRequestID { get; set; }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: The shipper ID assigned to this shipment (optional).
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: ShipperID property.
        /// </summary>
        [Display(Name = "Shipper")]
        public int? ShipperID { get; set; }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: The date when the shipment is scheduled to be sent out.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: SendOutDate property.
        /// </summary>
        [Required(ErrorMessage = "Send out date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Send Out Date")]
        public DateTime SendOutDate { get; set; } = DateTime.Today.AddDays(1);

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: The time when the shipment is scheduled to be sent out.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: SendOutTime property.
        /// </summary>
        [Required(ErrorMessage = "Send out time is required.")]
        [RegularExpression(@"^(0?[1-9]|1[0-2]):[0-5][0-9]\s?(AM|PM)$",
            ErrorMessage = "Please enter a valid time in format HH:MM AM/PM (e.g., 09:00 AM)")]
        [Display(Name = "Send Out Time")]
        public string SendOutTime { get; set; } = "09:00 AM";

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: Helper property to combine send out date and time into a single DateTime.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: SendOutDateTime helper property.
        /// </summary>
        public DateTime? SendOutDateTime
        {
            get
            {
                if (DateTime.TryParse($"{SendOutDate:yyyy-MM-dd} {SendOutTime}", out DateTime result))
                {
                    return result;
                }
                return SendOutDate;
            }
            set
            {
                if (value.HasValue)
                {
                    SendOutDate = value.Value.Date;
                    SendOutTime = value.Value.ToString("hh:mm tt");
                }
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: The date when the shipment was received (optional).
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: ReceivedDate property.
        /// </summary>
        [DataType(DataType.Date)]
        [Display(Name = "Received Date")]
        public DateTime? ReceivedDate { get; set; }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: The time when the shipment was received (optional).
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: ReceivedTime property.
        /// </summary>
        [RegularExpression(@"^(0?[1-9]|1[0-2]):[0-5][0-9]\s?(AM|PM)$",
            ErrorMessage = "Please enter a valid time in format HH:MM AM/PM (e.g., 02:30 PM)")]
        [Display(Name = "Received Time")]
        public string? ReceivedTime { get; set; }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: Helper property to combine received date and time into a single DateTime.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: ReceivedDateTime helper property.
        /// </summary>
        public DateTime? ReceivedDateTime
        {
            get
            {
                if (ReceivedDate.HasValue && !string.IsNullOrWhiteSpace(ReceivedTime))
                {
                    if (DateTime.TryParse($"{ReceivedDate.Value:yyyy-MM-dd} {ReceivedTime}", out DateTime result))
                    {
                        return result;
                    }
                }
                return ReceivedDate;
            }
            set
            {
                if (value.HasValue)
                {
                    ReceivedDate = value.Value.Date;
                    ReceivedTime = value.Value.ToString("hh:mm tt");
                }
                else
                {
                    ReceivedDate = null;
                    ReceivedTime = null;
                }
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: Special handling instructions for the shipment.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: Instructions property.
        /// </summary>
        [StringLength(500, ErrorMessage = "Instructions cannot exceed 500 characters.")]
        [Display(Name = "Special Instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: The last recorded temperature for the shipment (optional).
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: LastRecordedTemp property.
        /// </summary>
        [Range(-99.9, 999.9, ErrorMessage = "Temperature must be between -99.9 and 999.9")]
        [Display(Name = "Last Recorded Temperature (°F)")]
        public decimal? LastRecordedTemp { get; set; }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: Indicates whether the shipment is active.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: IsActive property.
        /// </summary>
        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: The user ID of the person who created this shipment.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: UserID property.
        /// </summary>
        [Display(Name = "Created By")]
        public string? UserID { get; set; }

        // Populated by the controller — not bound from the form POST

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: Available donation requests for dropdown selection populated by controller.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: DonationRequests property.
        /// </summary>
        public List<SelectListItem> DonationRequests { get; set; } = new();

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: Available shippers for dropdown selection populated by controller.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: Shippers property.
        /// </summary>
        public List<SelectListItem> Shippers { get; set; } = new();

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: Validates business rules that can't be expressed with attributes.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: ValidateBusinessRules method.
        /// </summary>
        public bool ValidateBusinessRules(out string errorMessage)
        {
            errorMessage = string.Empty;

            // Debug output to see what values we're working with
            System.Diagnostics.Debug.WriteLine($"SendOutDate: {SendOutDate}, SendOutTime: '{SendOutTime}', SendOutDateTime: {SendOutDateTime}");
            System.Diagnostics.Debug.WriteLine($"Today: {DateTime.Today}");

            // Validate send out date is not in the past - use DateTime.Today for consistency
            // Only validate for NEW shipments or when explicitly changing to a past date
            // Allow existing shipments with past dates to be edited (historical records)
            if (ShipmentID == 0 && SendOutDate.Date < DateTime.Today)
            {
                errorMessage = "Send out date cannot be in the past.";
                return false;
            }
            // For existing shipments, only prevent setting NEW dates in the past
            // Don't validate if the shipment already exists and we're not changing the date to a newer past date
            // This allows editing of historical shipments

            // Validate send out date/time is not in the past - use DateTime.Today for date comparison
            // Apply the same logic as above for new vs existing shipments
            if (ShipmentID == 0 && SendOutDateTime.HasValue && SendOutDateTime.Value.Date < DateTime.Today)
            {
                errorMessage = "Send out time cannot be in the past.";
                return false;
            }
            // For existing shipments, allow editing even with past dates
            // This enables editing of historical shipment records

            // Validate received time is not in the future - use DateTime.Today for date comparison
            if (ReceivedDateTime.HasValue && ReceivedDateTime.Value.Date > DateTime.Today)
            {
                errorMessage = "Received time cannot be in the future.";
                return false;
            }

            // Validate received time is not before send out time
            if (SendOutDateTime.HasValue && ReceivedDateTime.HasValue && 
                ReceivedDateTime.Value < SendOutDateTime.Value)
            {
                errorMessage = "Received time cannot be before send out time.";
                return false;
            }

            // Validate donation request selection
            if (DonationRequestID <= 0)
            {
                errorMessage = "Please select a valid donation request.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: Maps from ShipmentVM domain model to this ViewModel.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: FromDomainModel static method.
        /// </summary>
        public static ShipmentFormViewModel FromDomainModel(ShipmentVM shipmentVM)
        {
            var viewModel = new ShipmentFormViewModel
            {
                ShipmentID = shipmentVM.ShipmentID,
                DonationRequestID = shipmentVM.DonationRequestID,
                ShipperID = shipmentVM.ShipperID,
                Instructions = shipmentVM.Instructions,
                LastRecordedTemp = shipmentVM.LastRecordedTemp,
                IsActive = shipmentVM.IsActive,
                UserID = shipmentVM.UserID
            };

            // Handle SendOutTime - set date and time separately to avoid parsing issues
            if (shipmentVM.SendOutTime.HasValue)
            {
                viewModel.SendOutDate = shipmentVM.SendOutTime.Value.Date;
                viewModel.SendOutTime = shipmentVM.SendOutTime.Value.ToString("hh:mm tt");
            }

            // Handle ReceivedTime - set date and time separately to avoid parsing issues
            if (shipmentVM.ReceivedTime.HasValue)
            {
                viewModel.ReceivedDate = shipmentVM.ReceivedTime.Value.Date;
                viewModel.ReceivedTime = shipmentVM.ReceivedTime.Value.ToString("hh:mm tt");
            }

            return viewModel;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: Maps this ViewModel to Shipment domain model.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: ToDomainModel method.
        /// </summary>
        public Shipment ToDomainModel()
        {
            return new Shipment
            {
                ShipmentID = ShipmentID,
                DonationRequestID = DonationRequestID,
                ShipperID = ShipperID,
                SendOutTime = SendOutDateTime,
                ReceivedTime = ReceivedDateTime,
                Instructions = Instructions,
                LastRecordedTemp = LastRecordedTemp,
                IsActive = IsActive,
                UserID = UserID ?? string.Empty
            };
        }
    }

    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 04/02/2026
    /// Summary: ViewModel for the Shipment list/index page.
    ///          Carries filter criteria and pagination data with role-based access.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 04/02/2026
    /// Changes: ShipmentListViewModel Initial creation with WPF-style comments.
    /// </summary>
    public class ShipmentListViewModel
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

        public List<ShipmentCardViewModel> Shipments { get; set; } = new();

        // ── Statistics ─────────────────────────────────────────────────────────

        public int TotalShipments { get; set; }
        public int ActiveShipments { get; set; }
        public int InactiveShipments { get; set; }

        // ── UI State ───────────────────────────────────────────────────────────

        public bool IsAdminOrManager { get; set; }

        // ── Filter Options ─────────────────────────────────────────────────────

        public List<SelectListItem> StatusOptions => new()
        {
            new SelectListItem { Value = "0", Text = "All Shipments" },
            new SelectListItem { Value = "1", Text = "Active" },
            new SelectListItem { Value = "2", Text = "Inactive" }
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
    /// Created: 04/02/2026
    /// Summary: Card ViewModel for a single shipment in the list view.
    ///          Provides display helpers and formatted strings for UI rendering.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 04/02/2026
    /// Changes: ShipmentCardViewModel Initial creation with WPF-style comments.
    /// </summary>
    public class ShipmentCardViewModel
    {
        public int ShipmentID { get; set; }
        public int DonationRequestID { get; set; }
        public string? RequesterFullName { get; set; }
        public string? ShipperName { get; set; }
        public DateTime? SendOutTime { get; set; }
        public DateTime? ReceivedTime { get; set; }
        public string? Instructions { get; set; }
        public decimal? LastRecordedTemp { get; set; }
        public bool IsActive { get; set; }
        public string? RequestStreetAddress { get; set; }
        public string? RequestCity { get; set; }
        public string? RequestState { get; set; }
        public string? RequestZipCode { get; set; }

        // Display Helpers
        public string FormattedSendOutDate => SendOutTime?.ToString("MMM dd, yyyy") ?? "Not set";
        public string FormattedSendOutTime => SendOutTime?.ToString("h:mm tt") ?? "Not set";
        public string FormattedSendOutDateTime => SendOutTime?.ToString("MMM dd, yyyy • h:mm tt") ?? "Not set";
        
        public string FormattedReceivedDate => ReceivedTime?.ToString("MMM dd, yyyy") ?? "Not received";
        public string FormattedReceivedTime => ReceivedTime?.ToString("h:mm tt") ?? "Not received";
        public string FormattedReceivedDateTime => ReceivedTime?.ToString("MMM dd, yyyy • h:mm tt") ?? "Not received";

        public string FormattedTemperature => LastRecordedTemp?.ToString("F1") + "°F" ?? "Not recorded";

        public string StatusBadgeClass => IsActive ? "badge-active" : "badge-inactive";
        public string StatusText => IsActive ? "ACTIVE" : "INACTIVE";

        public string ShipmentStatus
        {
            get
            {
                if (!IsActive) return "Inactive";
                if (ReceivedTime.HasValue) return "Delivered";
                if (SendOutTime.HasValue && SendOutTime <= DateTime.Now) return "In Transit";
                return "Pending";
            }
        }

        public string StatusColorClass
        {
            get
            {
                if (!IsActive) return "text-muted";
                if (ReceivedTime.HasValue) return "text-success";
                if (SendOutTime.HasValue && SendOutTime <= DateTime.Now) return "text-warning";
                return "text-info";
            }
        }

        public string FullRequestAddress => !string.IsNullOrWhiteSpace(RequestStreetAddress) 
            ? $"{RequestStreetAddress}, {RequestCity}, {RequestState} {RequestZipCode}"
            : "Address not available";

        public string ShortInstructions => Instructions?.Length > 100
            ? Instructions.Substring(0, 100) + "..."
            : Instructions ?? string.Empty;

        public ShipmentCardViewModel() { }

        public ShipmentCardViewModel(ShipmentVM shipmentVM)
        {
            ShipmentID = shipmentVM.ShipmentID;
            DonationRequestID = shipmentVM.DonationRequestID;
            RequesterFullName = shipmentVM.RequesterFullName;
            ShipperName = shipmentVM.ShipperName;
            SendOutTime = shipmentVM.SendOutTime;
            ReceivedTime = shipmentVM.ReceivedTime;
            Instructions = shipmentVM.Instructions;
            LastRecordedTemp = shipmentVM.LastRecordedTemp;
            IsActive = shipmentVM.IsActive;
            RequestStreetAddress = shipmentVM.RequestStreetAddress;
            RequestCity = shipmentVM.RequestCity;
            RequestState = shipmentVM.RequestState;
            RequestZipCode = shipmentVM.RequestZipCode;
        }
    }

    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 04/02/2026
    /// Summary: ViewModel for the Shipment Detail page.
    ///          Wraps the Shipment domain object with display helpers and UI state.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 04/02/2026
    /// Changes: ShipmentDetailViewModel Initial creation with WPF-style comments.
    /// </summary>
    public class ShipmentDetailViewModel
    {
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 04/02/2026
        /// Summary: The main Shipment domain object wrapped by this ViewModel.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 04/02/2026
        /// Changes: Shipment property.
        /// </summary>
        public ShipmentVM Shipment { get; set; } = new();

        // Display Helpers
        public string FormattedSendOutDate => Shipment.SendOutTime?.ToString("dddd, MMMM dd, yyyy") ?? "Not set";
        public string FormattedSendOutTime => Shipment.SendOutTime?.ToString("h:mm tt") ?? "Not set";
        public string FormattedSendOutDateTime => Shipment.SendOutTime?.ToString("dddd, MMMM dd, yyyy 'at' h:mm tt") ?? "Not set";
        
        public string FormattedReceivedDate => Shipment.ReceivedTime?.ToString("dddd, MMMM dd, yyyy") ?? "Not received";
        public string FormattedReceivedTime => Shipment.ReceivedTime?.ToString("h:mm tt") ?? "Not received";
        public string FormattedReceivedDateTime => Shipment.ReceivedTime?.ToString("dddd, MMMM dd, yyyy 'at' h:mm tt") ?? "Not received";

        public string FormattedTemperature => Shipment.LastRecordedTemp?.ToString("F1") + "°F" ?? "Not recorded";

        public string StatusBadgeClass => Shipment.IsActive ? "status-active" : "status-inactive";
        public string StatusText => Shipment.IsActive ? "ACTIVE" : "INACTIVE";
        public string StatusIcon => Shipment.IsActive ? "check-circle" : "x-circle";

        public string ShipmentStatus
        {
            get
            {
                if (!Shipment.IsActive) return "Inactive";
                if (Shipment.ReceivedTime.HasValue) return "Delivered";
                if (Shipment.SendOutTime.HasValue && Shipment.SendOutTime <= DateTime.Now) return "In Transit";
                return "Pending";
            }
        }

        public string StatusColorClass
        {
            get
            {
                if (!Shipment.IsActive) return "text-muted";
                if (Shipment.ReceivedTime.HasValue) return "text-success";
                if (Shipment.SendOutTime.HasValue && Shipment.SendOutTime <= DateTime.Now) return "text-warning";
                return "text-info";
            }
        }

        public bool CanEdit { get; set; }
        public bool CanDeactivate => Shipment.IsActive;
        public bool CanActivate => !Shipment.IsActive;

        public bool HasInstructions => !string.IsNullOrWhiteSpace(Shipment.Instructions);
        public bool HasTemperature => Shipment.LastRecordedTemp.HasValue;
        public bool HasShipper => !string.IsNullOrWhiteSpace(Shipment.ShipperName);

        public string FullRequestAddress => !string.IsNullOrWhiteSpace(Shipment.RequestStreetAddress) 
            ? $"{Shipment.RequestStreetAddress}, {Shipment.RequestCity}, {Shipment.RequestState} {Shipment.RequestZipCode}"
            : "Address not available";

        public ShipmentDetailViewModel() { }

        public ShipmentDetailViewModel(ShipmentVM shipmentVM, bool canEdit = false)
        {
            Shipment = shipmentVM;
            CanEdit = canEdit;
        }
    }
}
