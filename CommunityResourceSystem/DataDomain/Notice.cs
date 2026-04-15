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
    /// Created: 03/01/2026
    /// Summary: Represents a Notice record used to inform users about system messages such as downtime during launch.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/01/2026
    /// What Was Changed: Initial Creation
    /// </Summary>
    /// </summary>
    public class Notice
    {
        public string NoticeID { get; set; }

        public string Title { get; set; }

        public string Body { get; set; }

        public string TargetType { get; set; }

        public string TargetID { get; set; }

        public DateTime? StartsAt { get; set; }

        public DateTime? EndsAt { get; set; }

        public string CreatedByUserID { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool Active { get; set; }
    }
}
