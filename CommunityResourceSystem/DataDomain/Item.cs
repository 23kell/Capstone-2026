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
    /// What Was Changed: Added active field
    /// </summary>
    public class Item
    {
        public string ItemID { get; set; }
        public int? ItemLocationID { get; set; }
        public double Weight { get; set; }
        public bool IsFragile { get; set; }
        public string ItemTypeID { get; set; }
        public double? AvgValue { get; set; }
        public int QtyOnHand { get; set; }
        public int? QtyReserved { get; set; }
        public byte[]? ItemImage { get; set; }
        public bool Active { get; set; }
    }
}
