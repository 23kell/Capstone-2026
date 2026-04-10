using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
    /// Last Updated: 2026-04-01
    /// What Was Changed: Added data annotations
    /// </summary>
    public class ItemLocation
    {
        public int ItemLocationID { get; set; }

        [Required(ErrorMessage = "Storage type is required")]
        [StringLength(150, ErrorMessage = "Item location type id must be less than 150 characters")]
        public string ItemLocationTypeID { get; set; }
        public bool IsFull {get; set; }

        [Required(ErrorMessage = "Max weight is required")]
        [Range(0, 9999999.99, ErrorMessage = "Max weight must be between 0 and 9,999,999.99")]
        public decimal? MaxWeight { get; set; }

        [Required(ErrorMessage = "Storage size is required")]
        [Range(0, 9999999.99, ErrorMessage = "Storage size must be between 0 and 9,999,999.99")]
        public decimal? StorageSize { get; set; }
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
                return (decimal)MaxWeight - CurrentWeight;
            }
         }
        public decimal CurrentWeight { get; set; }
        public string? ItemID { get; set; }
    }
}
