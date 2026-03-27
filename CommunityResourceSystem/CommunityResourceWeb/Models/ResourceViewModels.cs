// Creator:        Edward McKeown
// Created:        03/20/2026
// Summary:        Web-layer ViewModels for Resource Update pages.
//                 CRS-SP-45/46: ResourceUpdateListViewModel + CardViewModel
//                 CRS-SP-47: ResourceUpdateDetailViewModel
// Last Updated By: Edward McKeown
// Last Updated:   03/27/2026
// What Was Changed: Added DataAnnotations to ResourceUpdateListViewModel filter fields.

using DataDomain;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: ViewModel for the resource update list/filter page (CRS-SP-45/46).
    ///          Filter fields are model-bound from GET query string.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/27/2026
    /// What Was Changed: Added DataAnnotations to filter fields.
    /// </summary>
    public class ResourceUpdateListViewModel
    {
        [MaxLength(50, ErrorMessage = "Update type filter cannot exceed 50 characters.")]
        [Display(Name = "Update Type")]
        public string? SelectedType { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "From Date")]
        public DateTime? DateFrom { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "To Date")]
        public DateTime? DateTo { get; set; }

        [Display(Name = "Status")]
        public string? ActiveFilter { get; set; }

        public List<ResourceUpdateCardViewModel> Updates { get; set; } = new();
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Card ViewModel for a ResourceUpdate in the list view.
    ///          Derives excerpt, badge CSS, and date label.
    ///          Read-only — populated from domain object, not model-bound.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ResourceUpdateCardViewModel
    {
        public int ResourceUpdateID { get; }
        public string UpdateTitle { get; }
        public string ServiceName { get; }
        public string UpdateType { get; }
        public string Excerpt { get; }
        public string DateLabel { get; }
        public string TypeBadgeCss { get; }
        public bool IsActive { get; }
        public string ActiveBadge { get; }
        public string ActiveBadgeColor { get; }

        public ResourceUpdateCardViewModel(ResourceUpdate u)
        {
            ResourceUpdateID = u.ResourceUpdateID;
            UpdateTitle = u.UpdateTitle;
            ServiceName = u.ServiceName;
            UpdateType = u.UpdateType;
            DateLabel = u.CreatedAt.ToString("MMM d, yyyy");

            Excerpt = string.IsNullOrWhiteSpace(u.UpdateBody)
                ? "No details provided."
                : u.UpdateBody.Length > 140
                    ? u.UpdateBody.Substring(0, 137) + "…"
                    : u.UpdateBody;

            TypeBadgeCss = u.UpdateType switch
            {
                "Emergency Notice" => "bg-danger",
                "Cancellation" => "bg-danger",
                "Program Change" => "bg-warning text-dark",
                "Schedule Change" => "bg-purple text-white",
                "New Service" => "bg-success",
                _ => "bg-info text-dark"
            };
            IsActive = u.Active;
            ActiveBadge = u.Active ? "" : "INACTIVE";
            ActiveBadgeColor = u.Active ? "Transparent" : "#6C757D";
        }
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Detail ViewModel for a single ResourceUpdate (CRS-SP-47).
    ///          Includes ServiceList contact fields for provider buttons.
    ///          Read-only — populated from domain object, not model-bound.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ResourceUpdateDetailViewModel
    {
        public int ResourceUpdateID { get; }
        public int ServiceListID { get; }
        public string ServiceName { get; }
        public string UpdateTitle { get; }
        public string UpdateBody { get; }
        public string UpdateType { get; }
        public string DateLabel { get; }
        public string TypeBadgeCss { get; }
        public string? WebsiteLink { get; }
        public string? Email { get; }
        public string? Phone { get; }
        public bool Active { get; }

        public ResourceUpdateDetailViewModel(ResourceUpdate u)
        {
            ResourceUpdateID = u.ResourceUpdateID;
            ServiceListID = u.ServiceListID;
            ServiceName = u.ServiceName;
            UpdateTitle = u.UpdateTitle;
            UpdateBody = u.UpdateBody;
            UpdateType = u.UpdateType;
            DateLabel = u.CreatedAt.ToString("MMMM d, yyyy");
            WebsiteLink = u.WebsiteLink;
            Email = u.Email;
            Phone = u.Phone;
            Active = u.Active;

            TypeBadgeCss = u.UpdateType switch
            {
                "Emergency Notice" => "bg-danger",
                "Cancellation" => "bg-danger",
                "Program Change" => "bg-warning text-dark",
                "Schedule Change" => "bg-purple text-white",
                "New Service" => "bg-success",
                _ => "bg-info text-dark"
            };
        }
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/21/2026
    /// Summary: Form ViewModel shared by Create (CRS-SP-44) and Edit (CRS-SP-48).
    ///          IsEdit flag controls which heading and hidden fields render.
    ///          All fields are model-bound from form POST — annotations enforced
    ///          by ASP.NET Core ModelState validation.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation. (Annotations present from initial creation.)
    /// </summary>
    public class ResourceUpdateFormViewModel
    {
        public int ResourceUpdateID { get; set; }
        public bool IsEdit { get; set; }
        public string? ServiceName { get; set; }

        [Required(ErrorMessage = "Please select a service program.")]
        public int ServiceListID { get; set; }

        [Required(ErrorMessage = "Update type is required.")]
        [MaxLength(50, ErrorMessage = "Update type cannot exceed 50 characters.")]
        public string UpdateType { get; set; } = "General Update";

        [Required(ErrorMessage = "Title is required.")]
        [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string UpdateTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Body is required.")]
        public string UpdateBody { get; set; } = string.Empty;

        public List<SelectListItem> ServiceListOptions { get; set; } = new();
    }

    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/21/2026
    /// Summary: ViewModel for the deactivation confirmation page (CRS-SP-49).
    ///          Read-only — populated from domain object, not model-bound.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class ResourceUpdateDeactivateViewModel
    {
        public int ResourceUpdateID { get; }
        public string UpdateTitle { get; }
        public string ServiceName { get; }
        public string UpdateType { get; }
        public string DateLabel { get; }

        public ResourceUpdateDeactivateViewModel(ResourceUpdate u)
        {
            ResourceUpdateID = u.ResourceUpdateID;
            UpdateTitle = u.UpdateTitle;
            ServiceName = u.ServiceName;
            UpdateType = u.UpdateType;
            DateLabel = u.CreatedAt.ToString("MMMM d, yyyy");
        }
    }
}