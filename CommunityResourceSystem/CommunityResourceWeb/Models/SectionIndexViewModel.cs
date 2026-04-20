using DataDomain;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Abraham Kidane
    /// Created: 04/07/2026
    /// Summary: ViewModel for the Section index page. Stores filter values, active course options, and the list of sections to display.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 04/07/2026
    /// What Was Changed: Initial Creation for the MVC Section feature.
    /// </summary>
    public class SectionIndexViewModel
    {
        /// <summary>
        /// Gets or sets the text used to search sections by ID, summary, or details.
        /// </summary>
        public string? SearchText { get; set; }

        /// <summary>
        /// Gets or sets the selected course filter.
        /// </summary>
        public int? CourseId { get; set; }

        /// <summary>
        /// Gets or sets the active filter value. Expected values are active, inactive, or all.
        /// </summary>
        public string ActiveFilter { get; set; } = "active";

        /// <summary>
        /// Gets or sets the active course list used to populate the course filter dropdown.
        /// </summary>
        public List<Course> Courses { get; set; } = new List<Course>();

        /// <summary>
        /// Gets or sets the sections shown on the index page after filtering.
        /// </summary>


        public List<SectionRequest> Sections { get; set; } = new List<SectionRequest>();

        public List<string> SignedUpSectionIds { get; set; } = new List<string>();
    }
}