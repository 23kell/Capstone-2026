using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 02/26/2026
    /// Summary: Code representation of the DonationRequestLine table in CommunityDb.
    ///          Stores the line-item details of a donation request, including the
    ///          item being requested, quantity, whether it is perishable, and status.
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 04/17/2026
    /// What Was Changed: Added attributes for web validation
    /// </summary>
    public class DonationRequestLine
    {
        public int DonationRequestID { get; set; }

        [Required]
        [StringLength(150, ErrorMessage = "Name must be less than 150 characters.")]
        public string ItemID { get; set; }

        [Required]
        [Range(0, 1000, ErrorMessage = "Quantity must be between 0 and 1000.")]
        public int Quantity { get; set; }

        [Required]
        public bool Perishable { get; set; }


        public string StatusID { get; set; }
    }
}