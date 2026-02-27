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
    /// Summary: Represents the data required to create or update a class section, including scheduling details, capacity, delivery mode, descriptive fields, and active status.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 02/11/2026
    /// What Was Changed: deleted image path
    /// </Summary>
    /// </summary>
    public class SectionRequest
    {
        public string SectionId { get; set; }
        public string CourseId { get; set; }
        public string SectionSummary { get; set; }
        public string SectionDetails { get; set; }
        public bool IsOnlineOnly { get; set; }
        public DateTime SectionStartDate { get; set; }
        public DateTime SectionEndDate { get; set; }
        public DateTime LastDayToDrop { get; set; }
        public int UserCapacity { get; set; }
        public bool Active { get; set; }
       
    }
}
