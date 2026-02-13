using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{

    /// <summary>
    /// Creator: Blake Blong
    /// Created: 01/29/2026
    /// Summary: Contains the properties and toString method
    ///          for Vehicle objects
    ///          
    /// Last Updated By: N/A
    /// Last Updated: 
    /// Changes: 
    /// </summary>
    public class Vehicle
    {
        public int VehicleID { get; set; }
        public string UserID { get; set; }
        public string Make {  get; set; }
        public string Model { get; set; }
        public int ModelYear { get; set; }
        public int MaxCapacity { get; set; }
        public Boolean Accessible { get; set; }
        public Boolean Active { get; set; }

        public override string ToString()
        {
            return $"{Make},  {Model},  {ModelYear}";
        }

        public string ActionButtonText => Active ? "Remove" : "Activate";
        public string ActionButtonColor => Active ? "#EF4444" : "#10B981";
    }
}
