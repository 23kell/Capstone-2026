using System.ComponentModel.DataAnnotations;
using DataDomain;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Abraham Kidane
    /// Created: 04/06/2026
    /// Summary: ViewModel for the Section create/edit form. Holds section form fields and the active course list for the course dropdown.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 04/06/2026
    /// What Was Changed: Initial Creation for MVC web section feature.
    /// </summary>
    public class SectionFormViewModel
    {
        public string? SectionId { get; set; }

        [Required(ErrorMessage = "Please select a course.")]
        [Display(Name = "Course")]
        public int? CourseId { get; set; }

        [Required(ErrorMessage = "Section summary is required.")]
        [Display(Name = "Section Summary")]
        public string? SectionSummary { get; set; }

        [Required(ErrorMessage = "Section details are required.")]
        [Display(Name = "Section Details")]
        public string? SectionDetails { get; set; }

        [Display(Name = "Online Only")]
        public bool IsOnlineOnly { get; set; }

        [Required(ErrorMessage = "Section start date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Section Start Date")]
        public DateTime? SectionStartDate { get; set; }

        [Required(ErrorMessage = "Section end date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Section End Date")]
        public DateTime? SectionEndDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Last Day To Drop")]
        public DateTime? LastDayToDrop { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "User capacity must be greater than zero.")]
        [Display(Name = "User Capacity")]
        public int UserCapacity { get; set; } = 30;

        public bool Active { get; set; } = true;

        [Display(Name = "Monday")]
        public bool Monday { get; set; }

        [Display(Name = "Tuesday")]
        public bool Tuesday { get; set; }

        [Display(Name = "Wednesday")]
        public bool Wednesday { get; set; }

        [Display(Name = "Thursday")]
        public bool Thursday { get; set; }

        [Display(Name = "Friday")]
        public bool Friday { get; set; }

        /// <summary>
        /// Active courses used to populate the course dropdown.
        /// </summary>
        public List<Course> Courses { get; set; } = new List<Course>();

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/06/2026
        /// Summary: Maps the form ViewModel to a SectionRequest domain object for create or update operations.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/06/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public SectionRequest ToDomain()
        {
            return new SectionRequest
            {
                SectionId = string.IsNullOrWhiteSpace(SectionId) ? null : SectionId,
                CourseId = CourseId ?? 0,
                SectionSummary = SectionSummary?.Trim(),
                SectionDetails = SectionDetails?.Trim(),
                IsOnlineOnly = IsOnlineOnly,
                SectionStartDate = SectionStartDate ?? DateTime.Today,
                SectionEndDate = SectionEndDate ?? DateTime.Today.AddMonths(3),
                LastDayToDrop = LastDayToDrop,
                UserCapacity = UserCapacity,
                Active = true,
                Monday = Monday,
                Tuesday = Tuesday,
                Wednesday = Wednesday,
                Thursday = Thursday,
                Friday = Friday
            };
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/06/2026
        /// Summary: Builds a SectionFormViewModel from an existing SectionRequest domain object for edit operations.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/06/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public static SectionFormViewModel FromDomain(SectionRequest section)
        {
            return new SectionFormViewModel
            {
                SectionId = section.SectionId,
                CourseId = section.CourseId,
                SectionSummary = section.SectionSummary,
                SectionDetails = section.SectionDetails,
                IsOnlineOnly = section.IsOnlineOnly,
                SectionStartDate = section.SectionStartDate,
                SectionEndDate = section.SectionEndDate,
                LastDayToDrop = section.LastDayToDrop,
                UserCapacity = section.UserCapacity,
                Active = section.Active,
                Monday = section.Monday,
                Tuesday = section.Tuesday,
                Wednesday = section.Wednesday,
                Thursday = section.Thursday,
                Friday = section.Friday
            };
        }
    }
}