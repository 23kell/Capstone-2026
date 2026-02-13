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
    /// Summary: Code Representation of TempLog from CommunityDb
    /// </summary>
    public class TempLog
    {
        public int TempLogID { get; set; }
        public int PerishableLocationID { get; set; }
        public string UserID { get; }
        public decimal Temperature { get; set; }
        public DateTime LoggedTime { get; set; }
        public decimal CorrectTemperature { get; set; }
    }
}
