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
    /// Created: 03/06/2026
    /// Summary: Data object for a volunteer response to a request.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository.
    /// </summary>
    public class VolunteerRequestResponse
    {
        public int ResponseID { get; set; }

        public int RequestID { get; set; }

        public int VolunteerID { get; set; }

        [Required]
        [StringLength(50)]
        public string ResponseStatus { get; set; } = "";

        public DateTime ResponseDate { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        public bool Active { get; set; }
    }
}
