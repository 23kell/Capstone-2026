using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using WpfPresentation.Converters;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-04-10
    /// Summary: Code for View a Detailed Perishable Batch Page
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-10
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class DetailPerishableBatch : Page
    {
        IBatchManager _perishableBatchManager;
        PerishableBatchVM _perishableBatch;
        ByteArrayToImageConverter _byteArrayToImageConverter;
        private int _perishableBatchID;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Stores the perishableBatchID
        ///         initializes the manager 
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Initial Creation
        /// </summary>
        public DetailPerishableBatch(int perishableBatchID)
        {
            InitializeComponent();
            _perishableBatchManager = new BatchManager();
            _byteArrayToImageConverter = new ByteArrayToImageConverter();
            _perishableBatchID = perishableBatchID;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Displays the details when the page is loaded
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Initial Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            BitmapImage itemTypeImage = null;
            BitmapImage nutritionLabel = null;
            try
            {
                _perishableBatch = _perishableBatchManager.GetPerishableBatchByID(_perishableBatchID);

                if (_perishableBatch.PerishableItemTypeImage != null)
                {
                    itemTypeImage =  _byteArrayToImageConverter.Convert(_perishableBatch.PerishableItemTypeImage, null,null,null) as BitmapImage;
                }

                if (_perishableBatch.NuritionLabelImage != null)
                { 
                    nutritionLabel =  _byteArrayToImageConverter.Convert(_perishableBatch.NuritionLabelImage, null,null,null) as BitmapImage;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
                btnGoBack_Click(sender, e);
                return;
            }

            if (_perishableBatch == null)
            {
                btnGoBack_Click(sender, e);
                return;
            }

            txtBatchID.Text = _perishableBatch.PerishableBatchID.ToString();
            txtItemType.Text = _perishableBatch.PerishableItemTypeID;
            txtLocationID.Text = _perishableBatch.PerishableLocationID.ToString();
            txtItemCount.Text = _perishableBatch.ItemCount.ToString();
            txtDescription.Text = _perishableBatch.Description;
            txtExpirationDate.Text = _perishableBatch.ExpirationDate?.ToString("MM-dd-yyyy");
            txtDateObtained.Text = _perishableBatch.DateObtained.ToString("MM-dd-yyyy");
            txtWeight.Text = _perishableBatch.Weight.ToString();
            txtFragile.Text = _perishableBatch.Fragile.ToString();
            txtActive.Text = _perishableBatch.Active.ToString();

            if (itemTypeImage != null)
            {
                imgItemType.Source = itemTypeImage;
            }
            if (nutritionLabel != null)
            {
                imgNutritionLabel.Source = nutritionLabel;
            }
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-04-10
        /// Summary: Returns the user to the previous page
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-04-10
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnGoBack_Click(object sender, RoutedEventArgs e)
        {
            var listPage = new ViewInventory();
            NavigationService.Navigate(listPage);
        }
    }
}
