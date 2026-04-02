using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-09
    /// Summary: Code Representation of the Item Table from CommunityDb
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-09
    /// What Was Changed: Initial Creation
    /// 
    /// Updated By: Nicole Shireman
    /// Updated On: 2026-03-07
    /// What Was Changed: Changed Weight and AvgValue to type decimal to align with the data dictionary
    /// </summary>
    public class Item
    {
        public string ItemID { get; set; }
        public int? ItemLocationID { get; set; }
        public decimal Weight { get; set; }
        public bool IsFragile { get; set; }
        public string ItemTypeID { get; set; }
        public decimal? AvgValue { get; set; }
        public int QtyOnHand { get; set; }
        public int? QtyReserved { get; set; }
        public byte[]? ItemImage { get; set; }
        public bool IsActive { get; set; }
    }
}
