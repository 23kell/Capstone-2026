using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.Data.SqlClient;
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
using WpfPresentation.Helpers;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Ryan VandenBerg
    /// Created: 02/13/2026
    /// Summary: Page that displays details for a sponsor.
    /// Last Updated By: Ryan VandenBerg
    /// Last Updated: 02/13/2026
    /// What was Changed: SponsorDetailPage Initial Creation.
    /// </summary>
    public partial class SponsorDetailPage : Page
    {
        private ISponsorManager _sponsorManager;
        private string _sponsorID;
        private Sponsor _currentSponsor;


        public SponsorDetailPage(string sponsorID)
        {
            InitializeComponent();
            _sponsorID = sponsorID;
            _sponsorManager = new SponsorManager();
            LoadSponsorDetails();
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/13/2026
        /// Summary: Loads sponsor details.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/13/2026
        /// Changes: LoadSponsorDetails Initial Creation.
        /// </summary>
        private void LoadSponsorDetails()
        {
            try
            {
                _currentSponsor = _sponsorManager.GetSponsorByID(_sponsorID);
                DisplaySponsorDetails();
            }
            catch (InvalidOperationException ioex)
            {
                MessageBox.Show(
                    $"Error:\n\n{ioex.Message}",
                    "Sponsor Not Found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                if (this.NavigationService.CanGoBack)
                {
                    this.NavigationService.GoBack();
                }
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
                    $"Error loading sponsor details:\n\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/13/2026
        /// Summary: retieves the details of a sponsor and displays them on a page.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/13/2026
        /// Changes: DisplaySponsorDetails Initial Creation.
        /// </summary>
        private void DisplaySponsorDetails()
        {
            if (_currentSponsor == null) return;

            txtSponsorName.Text = _currentSponsor.Name;

            txtContactName.Text = $"Contact Name: {_currentSponsor.ContactPerson}";

            txtPhone.Text = _currentSponsor.ContactPhone;
            txtEmail.Text = _currentSponsor.ContactEmail;

            txtNotes.Text = _currentSponsor.Notes ?? "No notes.";

            txtDescription.Text = _currentSponsor.Description ?? "No description available.";
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/13/2026
        /// Summary: takes you back to the sponsor list
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void txtBackLink_Click(object sender, MouseButtonEventArgs e)
        {
            // Navigate directly to SponsorPage
            var listPage = new SponsorPage();
            this.NavigationService.Navigate(listPage);
        }
    }
}
