using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DataDomain
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-09
    /// Summary: Code Representation of the PerishableBatch Table from CommunityDb
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-13
    /// What Was Changed: Added Data Annotaions and made ItemCount, ExpirationDate, and Weight Nullable
    /// </summary>
    public class PerishableBatch
    {
        [DisplayName("Perishable Batch ID")]
        public int PerishableBatchID { get; set; }

        [DisplayName("Item Type")]
        [Required(ErrorMessage = "Item type is required.")]
        [StringLength(100, ErrorMessage = "Item type must be less than 100 characters.")]
        public string PerishableItemTypeID { get; set; }

        [DisplayName("Storage Location")]
        [Required(ErrorMessage = "Storage location is required.")]
        [Range(1,int.MaxValue, ErrorMessage = "Please select a storage location.")]
        public int PerishableLocationID { get; set; }

        [DisplayName("Item Count")]
        [Required(ErrorMessage = "Item count is required.")]
        [Range(1,double.MaxValue,ErrorMessage = "There must be at least one item stored.")]
        public int? ItemCount { get; set; }

        [DisplayName("Description")]
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(100, ErrorMessage = "Description must be less than 100 characters.")]
        public string Description { get; set; }

        [DisplayName("Expiration Date")]
        [Required(ErrorMessage = "Expiration date is required.")]
        [FutureDateValidation]
        public DateTime? ExpirationDate { get; set; }

        [DisplayName("Date Obtained")]
        public DateTime DateObtained { get; set; }

        [DisplayName("Weight")]
        [Required(ErrorMessage = "Weight is required.")]
        [Range(.01, 9999999.99, ErrorMessage = "The batch must weigh be between .01 and 9,999,999.99 pounds.")]
        public decimal? Weight { get; set; }

        [DisplayName("Fragile")]
        [Required(ErrorMessage = "Fragile is required.")]
        public bool Fragile { get; set; }

        [DisplayName("Active")]
        public bool Active { get; set; }
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-04-13
    /// Summary: Has standard PerishableBatch properties as well as
    ///          CorrectTemp, ItemImage, and Nutrition from the PerishableItemType table
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-13
    /// What Was Changed: Inital Creation
    /// </summary>
    public class PerishableBatchVM : PerishableBatch
    {
        [DisplayName("Correct Temperature")]
        public decimal CorrectTemperature { get; set; }

        [DisplayName("Item Type Image")]
        public byte[]? PerishableItemTypeImage { get; set; }

        [DisplayName("Nutrition Label")]
        public byte[]? NuritionLabelImage { get; set; }
    }
}