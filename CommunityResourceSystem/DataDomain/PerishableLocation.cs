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
    /// Summary: Code Represntation of the PerishableLocation Table from CommunityDb
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-03
    /// What Was Changed: Added the Active field
    /// </summary>
    public class PerishableLocation
    {
        public int PerishableLocationID { get; set; }
        public string PerishableLocationTypeID { get; set; }
        public bool IsFull { get; set; }
        public decimal MaxWeight { get; set; }
        public decimal StorageSize { get; set; }
        public bool Active { get; set; }
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-09
    /// Summary: ViewModel for the PerishableLocation table
    /// in the database
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-09
    /// What Was Changed: Inital Creation
    /// </summary>
    public class PerishableLocationVM : PerishableLocation
    {
        public decimal StorageAvailable
        {
            get
            {
                return MaxWeight - CurrentWeight;
            }
        }
        public decimal CurrentWeight { get; set; }

        public string? PerishableItemTypeID { get; set; }
        public int ItemCount { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public List<double> TempLog { get; set; }
    }
}
