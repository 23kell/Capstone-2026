using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /*                                                                
     <Summary>                                                         
     Creator: Camren Munn
     Created: 2/6/2026
     Summary: This Model Class represents the data object for Waste Logs
     Last Updated By: Camren Munn
     Last Updated: 2/12/2026
     What Was Changed: Initial Creation
     */
    public class WasteLog
    {
        public int WasteLogID { get; set; }

        [Required(ErrorMessage = "ItemID is required")]
        public string ItemID { get; set; }
        [Required(ErrorMessage = "ItemCount is required")]
        [Range(1,9999, ErrorMessage = "ItemCount Must be greater than 1 and less than 10000")]
        public int ItemCount { get; set; }
        [Required(ErrorMessage = "Waste Reason is required")]
        [StringLength(250, ErrorMessage = "Waste Reason cannot exceed 250 characters")]
        public string WasteReason { get; set; }
        [Required(ErrorMessage ="Date Removed is required")]
        public DateTime DateRemoved { get; set; }
        public bool Active { get; set; }
    }
}
