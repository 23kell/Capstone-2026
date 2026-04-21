using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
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

        [Required]
        public string Make { get; set; }
        [Required]
        public string Model { get; set; }

        [Required]
        [Range(1950, 2030)]
        [DisplayName("Model Year")]
        public int ModelYear { get; set; }

        [Required]
        [Range(1, 20)]
        [DisplayName("Max Capacity")]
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
