using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DataDomain
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/09/2026
    /// Summary: Data object for volunteer task details.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository.
    /// </summary>
    public class VolunteerTask
    {
        public int VolunteerTaskID { get; set; }

        [Required]
        [StringLength(50)]
        public string UserID { get; set; }

        public int TaskID { get; set; }

        [Required]
        [StringLength(200)]
        public string TaskName { get; set; }

        [Required]
        [StringLength(200)]
        public string TaskDescription { get; set; }

        [Required]
        [StringLength(200)]
        public string SkillRequired { get; set; }

        public decimal EstimatedHours { get; set; }

        public bool IsRecurring { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime LastUpdated { get; set; }

        public VolunteerTask()
        {
            UserID = "";
            TaskName = "";
            TaskDescription = "";
            SkillRequired = "";
            CreatedDate = DateTime.Now;
            LastUpdated = DateTime.Now;
        }
    }
}
