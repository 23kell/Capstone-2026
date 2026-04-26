using System;
using System.ComponentModel.DataAnnotations;

namespace DataDomain
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/09/2026
    /// Summary: Data object for a volunteer opportunity task.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Added TaskType, Difficulty, and PhysicalRequirements for
    ///                   Filter Tasks By Type (CRS-VT-23), View Task Requirements
    ///                   (CRS-VT-24), and View Upcoming Tasks (CRS-VT-81) features.
    /// </summary>
    public class VolunteerOpportunity
    {
        public int TaskID { get; set; }
        public int GroupID { get; set; }
        public string TaskDescription { get; set; } = "";
        public string Address { get; set; } = "";
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime PostedDate { get; set; }
        public DateTime? TaskDate { get; set; }
        public string? ExpectationBefore { get; set; }
        public string? ExpectationDuring { get; set; }
        public string? ExpectationAfter { get; set; }
        public string TaskStatus { get; set; } = "";

        // ── CRS-VT-23 / CRS-VT-24 / CRS-VT-81 ──────────────────────────────
        public string TaskType { get; set; } = "General";

        public string Difficulty { get; set; } = "Moderate";

        public string? PhysicalRequirements { get; set; }
    }
}
