using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/02/2026
    /// Summary: Represents the data required to create or update a class section, including course selection, scheduling details, capacity, delivery mode, descriptive fields, nullable drop date, active status, and weekday availability using checkboxes only.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/23/2026
    /// What Was Changed: Removed all day time fields and replaced them with boolean fields for weekday selection (checkbox-based scheduling).
    /// </Summary>
    /// </summary>
    public class SectionRequest
    {
        public string SectionId { get; set; }
        public int CourseId { get; set; }
        public string SectionSummary { get; set; }
        public string SectionDetails { get; set; }
        public bool IsOnlineOnly { get; set; }
        public DateTime SectionStartDate { get; set; }
        public DateTime SectionEndDate { get; set; }
        public DateTime? LastDayToDrop { get; set; }
        public int UserCapacity { get; set; }
        public bool Active { get; set; }

        // : Checkbox-based days (no times)
        public bool Monday { get; set; }
        public bool Tuesday { get; set; }
        public bool Wednesday { get; set; }
        public bool Thursday { get; set; }
        public bool Friday { get; set; }
    }
}