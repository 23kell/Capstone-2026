using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 03/02/2026
    /// Summary: This class represents a Shipper within the system.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 03/02/2026
    /// Changes: Initial creation.
    /// </summary>
    public class Shipper
    {
        public int ShipperID { get; set; }            // int IDENTITY(1,1)
        public string? ShipperName { get; set; }      // nvarchar(50)
        public string? Description { get; set; }      // nvarchar(255)
        public bool IsActive { get; set; }            // bit
    }
}