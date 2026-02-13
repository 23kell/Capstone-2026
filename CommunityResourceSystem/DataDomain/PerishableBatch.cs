using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataDomain
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-09
    /// Summary: Code Representation of the PerishableBatch Table from CommunityDb
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-09
    /// What Was Changed: Inital Creation
    /// </summary>
    public class PerishableBatch
    {
        public int PerishableBatchID { get; set; }
        public string PerishableItemTypeID { get; set; }
        public int PerishableLocationID { get; set; }
        public int ItemCount { get; set; }
        public string Description { get; set; }
        public DateTime ExpirationDate { get; set; }
        public DateTime DateObtained { get; set; }
        public decimal Weight { get; set; }
        public bool Fragile { get; set; }
        public bool Active { get; set; }
    }
}