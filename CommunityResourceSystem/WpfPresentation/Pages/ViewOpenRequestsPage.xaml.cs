using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/09/2026
    /// Summary: Interaction logic for the view open requests page. Loads all active
    ///          requests so the volunteer can select one and make a decision.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Migrated to new repository. Switched from SelectOpenRequests()
    ///                   to SelectAllActiveRequests() to match the new repo's IRequestAccessor.
    ///                   Added btnHome_Click so the volunteer can return to home without
    ///                   using the application menu.
    /// </summary>
    public partial class ViewOpenRequestsPage : Page
    {
        private readonly IRequestAccessor _requestAccessor;
        private readonly int _volunteerID;
        private readonly int? _modifiedBy;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Constructs the page with the volunteer ID and optional modifier ID,
        ///          then loads all active requests.
        /// </summary>
        public ViewOpenRequestsPage(int volunteerID, int? modifiedBy = null)
        {
            InitializeComponent();
            _requestAccessor = new RequestAccessor();
            _volunteerID = volunteerID;
            _modifiedBy = modifiedBy;

            LoadRequests();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Retrieves open requests the volunteer has not yet responded to
        ///          and binds them to the data grid. Accepted requests are excluded
        ///          because their status flips to Accepted; declined requests are
        ///          excluded per-volunteer so other volunteers still see them.
        /// Last Updated By: Mouftaou Orou Dramani
        /// Last Updated: 04/24/2026
        /// What Was Changed: Switched from SelectAllActiveRequests to
        ///                   SelectOpenRequestsForVolunteer so accepted and declined
        ///                   requests no longer appear in the volunteer's list.
        /// </summary>
        private void LoadRequests()
        {
            try
            {
                List<Request> requests = _requestAccessor.SelectOpenRequestsForVolunteer(_volunteerID);
                dgRequests.ItemsSource = requests;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load open requests.\n\n" + ex.Message,
                    "Load Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Navigates back to the home page when the Home button is clicked.
        /// </summary>
        private void btnHome_Click(object sender, RoutedEventArgs e)
        {
            // Mouftaou Orou Dramani — navigate home via MainWindow.NavigateToHome() (04/23/2026)
            var parentWindow = Window.GetWindow(this) as MainWindow;
            parentWindow?.NavigateToHome();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Refreshes the request list when the Refresh button is clicked.
        /// </summary>
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadRequests();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Navigates to the request decision detail page for the selected request.
        /// </summary>
        private void btnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if (dgRequests.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a request first.",
                    "No Request Selected",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            Request selectedRequest = (Request)dgRequests.SelectedItem;
            NavigationService?.Navigate(new RequestDecisionDetailPage(selectedRequest.RequestID, _volunteerID, _modifiedBy));
        }
    }
}
