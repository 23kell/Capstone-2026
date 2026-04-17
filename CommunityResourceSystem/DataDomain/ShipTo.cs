using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    public class ShipTo
    {
        
        public int ShipToID { get; set; }
        public string UserID { get; set; }

        [Required(ErrorMessage ="Street Address is required")]
        [StringLength(250, ErrorMessage ="Street Address cannot be longer than 250 characters")]
        public string StreetAddress { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(100, ErrorMessage = "CIty cannot be longer than 100 characters")]
        public string City { get; set; }
        [Required(ErrorMessage ="State Is Required")]
        public string State { get; set; }
        [Required(ErrorMessage = "ZipCode is required")]
        [StringLength(15, ErrorMessage = "ZipCode cannot be longer than 15 characters")]
        public string Zip { get; set; }
        public string? Country { get; set; }

        [StringLength(250, ErrorMessage = "Notes cannot be longer than 250 characters")]
        public string? Notes { get; set; }
        public bool Active { get; set; }
    }
}
