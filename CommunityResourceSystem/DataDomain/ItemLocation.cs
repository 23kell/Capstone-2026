using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Code Represntation of the ItemLocation Table from CommunityDb
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-03
    /// What Was Changed: Added the Active field
    /// </summary>
    public class ItemLocation
    {
        public int ItemLocationID { get; set; }
        public string ItemLocationTypeID { get; set; }
        public bool IsFull {get; set; }
        public decimal MaxWeight { get; set; }
        public decimal StorageSize { get; set; }
        public bool Active { get; set; }
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-09
    /// Summary: ViewModel for the ItemLocation table
    /// in the database
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-09
    /// What Was Changed: Initial Creation
    /// </summary>
    public class ItemLocationVM : ItemLocation
    {
        public decimal StorageAvailable
        {
            get
            {
                return MaxWeight - CurrentWeight;
            }
         }
        public decimal CurrentWeight { get; set; }
        public string? ItemID { get; set; }
    }
}
