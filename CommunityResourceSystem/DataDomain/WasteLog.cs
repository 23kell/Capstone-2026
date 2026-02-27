using System;
using System.Collections.Generic;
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
        public string ItemID { get; set; }
        public int ItemCount { get; set; }
        public string WasteReason { get; set; }
        public DateTime DateRemoved { get; set; }
        public bool Active { get; set; }
    }
}
