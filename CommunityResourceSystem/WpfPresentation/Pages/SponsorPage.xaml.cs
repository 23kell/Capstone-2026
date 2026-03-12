using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfPresentation.Helpers;

namespace WpfPresentation.Pages
{
    ///<summary>
    /// Creator: Ryan VandenBerg
    /// Created: 01/30/2026
    /// Summary: This page displays information related to sponsor information.
    /// Last updated by: Ryan VandenBerg
    /// Last updated: 01/30/2026
    /// Changes: SponsorList Initial Creation.
    /// </summary>
    public partial class SponsorPage : Page
    {
        private ISponsorManager _sponsorManager;
        private List<SponsorDisplayItem> _sponsors;
        public SponsorPage()
        {
            InitializeComponent();
            _sponsorManager = new SponsorManager();
            LoadSponsors();
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/09/2026
        /// Summary: This method is used to populate the display area with sponsor information
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/09/2026
        /// Changes: LoadSponsors Initial Creation.
        /// </summary>
        private void LoadSponsors()
        {
            try
            {
                var sponsors = _sponsorManager.GetAllSponsors();
                _sponsors = sponsors.Select(sp => new SponsorDisplayItem
                {
                    SponsorID = sp.SponsorID,
                    UserID = sp.UserID,
                    Name = sp.Name,
                    ContactPerson = sp.ContactPerson,
                    ContactEmail = sp.ContactEmail,
                    ContactPhone = sp.ContactPhone,
                    Image = sp.Image,
                    Active = sp.Active,
                    Description = sp.Description,
                    Notes = sp.Notes,
                    StatusText = ServiceProviderUIHelper.GetStatusText(sp.Active),
                    StatusColor = ServiceProviderUIHelper.GetStatusBadgeColor(sp.Active),
                    ContactInfo = $"Contact: {sp.ContactPerson}\n" +
                                  $"📧 {sp.ContactEmail}\n" +
                                  $"📞 {sp.ContactPhone}"

                }).ToList();

                _sponsors.ToList();

                icSponsors.ItemsSource = _sponsors;
            }
            catch (ValidationException vex)
            {
                MessageBox.Show(
                    $"Validation Error:\n\n{vex.Message}",
                    "Validation Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (InvalidOperationException ioex)
            {
                MessageBox.Show(
                    $"Error:\n\n{ioex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (SqlException sex)
            {
                MessageBox.Show(
                    $"Database Error:\n\n{sex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/13/2026
        /// Summary: Pulls up the detials page when the user clicks on the sponsor card.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void SponsorCard_Click(object sender, MouseButtonEventArgs e)
        {
            Border border = sender as Border;
            if (border != null && border.DataContext is SponsorDisplayItem selectedItem)
            {
                NavigationService.Navigate(new SponsorDetailPage(selectedItem.SponsorID));
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Display item class for UI binding that lives in the Presentation Layer
        ///          only and contains both data properties from ServiceProvider and UI-specific
        ///          properties like badge colors and formatted display text for efficient
        ///          data binding to the provider card template.
        /// Last Updated By: Ryan VandenBerg
        /// Last Updated: 02/09/2026
        /// What was Changed: Edited to format the sponsors information.
        /// </summary>
        private class SponsorDisplayItem
        {
            public string SponsorID { get; set; }
            public string UserID { get; set; }
            public string Name { get; set; }
            public bool Active { get; set; }
            public string ContactPerson { get; set; }
            public string ContactEmail { get; set; }
            public string ContactPhone { get; set; }
            public string? Description { get; set; }
            public string? Notes { get; set; }
            public byte[]? Image { get; set; }
            public string StatusText { get; set; }
            public SolidColorBrush StatusColor { get; set; }
            public string ContactInfo { get; set; }
        }
    }
}
