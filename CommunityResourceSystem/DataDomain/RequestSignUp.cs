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
    /// Summary: Data object for a volunteer sign up to a task.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository.
    /// </summary>
    public class RequestSignUp
    {
        public int SignUpID { get; set; }

        public int VolunteerID { get; set; }

        public int TaskID { get; set; }

        [Required]
        [StringLength(50)]
        public string SignUpStatus { get; set; }

        public bool Active { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime? DateModified { get; set; }

        [StringLength(50)]
        public string ApprovedBy { get; set; }

        public DateTime? ApprovedDate { get; set; }

        public RequestSignUp()
        {
            SignUpStatus = "Pending";
            Active = true;
            DateCreated = DateTime.Now;
        }
    }
}
