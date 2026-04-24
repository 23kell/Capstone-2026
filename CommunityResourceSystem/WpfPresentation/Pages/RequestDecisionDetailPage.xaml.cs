using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 03/09/2026
    /// Summary: Interaction logic for the request decision detail page. Displays a
    ///          single request and allows the volunteer to accept or decline it.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/22/2026
    /// What Was Changed: Migrated to new repository. Switched from SelectRequestByIdWithStatus()
    ///                   to SelectRequestById() to match the new repo's IRequestAccessor.
    ///                   Adapted status display to use the Active bool field.
    /// </summary>
    public partial class RequestDecisionDetailPage : Page
    {
        private readonly IRequestAccessor _requestAccessor;
        private readonly IRequestDecisionManager _requestDecisionManager;
        private readonly int _requestID;
        private readonly int _volunteerID;
        private readonly int? _modifiedBy;
        private Request? _request;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Constructs the page with request ID, volunteer ID, and optional
        ///          modifier ID. Loads the request details immediately on construction.
        /// </summary>
        public RequestDecisionDetailPage(int requestID, int volunteerID, int? modifiedBy = null)
        {
            InitializeComponent();
            _requestAccessor = new RequestAccessor();
            _requestDecisionManager = new RequestDecisionManager();
            _requestID = requestID;
            _volunteerID = volunteerID;
            _modifiedBy = modifiedBy;

            LoadRequest();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Loads and displays the selected request details. Uses SelectRequestById()
        ///          since the new repo does not expose SelectRequestByIdWithStatus().
        ///          Status is derived from the Active boolean on the Request model.
        /// </summary>
        private void LoadRequest()
        {
            try
            {
                // SelectRequestById is the equivalent method in the new repo's IRequestAccessor
                _request = _requestAccessor.SelectRequestById(_requestID);

                if (_request == null)
                {
                    MessageBox.Show(
                        "The selected request could not be found.",
                        "Request Not Found",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    if (NavigationService != null && NavigationService.CanGoBack)
                    {
                        NavigationService.GoBack();
                    }

                    return;
                }

                // Derive a status string from the Active bool since the new Request model
                // does not have a RequestStatus string property.
                string statusText = _request.Active ? "Active" : "Inactive";

                txtHeaderTitle.Text = $"Request #{_request.RequestID}";
                txtRequestStatus.Text = $"Status: {statusText}";
                txtRequestID.Text = _request.RequestID.ToString();
                txtUserID.Text = _request.UserID ?? "";
                txtRequestType.Text = _request.RequestTypeID ?? "";
                txtDescription.Text = _request.RequestDescription ?? "";
                txtStartDateTime.Text = _request.StartDateTime.ToString("f");
                txtStartAddress.Text = _request.StartAddress ?? "";
                txtEndDateTime.Text = _request.EndDateTime.ToString("f");
                txtEndAddress.Text = _request.EndAddress ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load request details.\n\n" + ex.Message,
                    "Load Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Returns the user to the previous page.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Accepts the selected request for the current volunteer after confirmation.
        /// </summary>
        private void btnAccept_Click(object sender, RoutedEventArgs e)
        {
            if (_request == null)
            {
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Do you want to accept Request #{_request.RequestID}?",
                "Confirm Accept",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                bool accepted = _requestDecisionManager.AcceptRequest(
                    _request.RequestID,
                    _volunteerID,
                    _modifiedBy,
                    txtNotes.Text);

                if (accepted)
                {
                    MessageBox.Show(
                        "The request has been accepted successfully.",
                        "Request Accepted",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    if (NavigationService != null && NavigationService.CanGoBack)
                    {
                        NavigationService.GoBack();
                    }
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;

                if (ex.InnerException != null)
                {
                    message += "\n\nInner Error: " + ex.InnerException.Message;
                }

                MessageBox.Show(message, "Accept Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 03/09/2026
        /// Summary: Declines the selected request for the current volunteer after confirmation.
        /// </summary>
        private void btnDecline_Click(object sender, RoutedEventArgs e)
        {
            if (_request == null)
            {
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Do you want to decline Request #{_request.RequestID}?",
                "Confirm Decline",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                bool declined = _requestDecisionManager.DeclineRequest(
                    _request.RequestID,
                    _volunteerID,
                    txtNotes.Text);

                if (declined)
                {
                    MessageBox.Show(
                        "The request has been declined successfully.",
                        "Request Declined",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    if (NavigationService != null && NavigationService.CanGoBack)
                    {
                        NavigationService.GoBack();
                    }
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;

                if (ex.InnerException != null)
                {
                    message += "\n\nInner Error: " + ex.InnerException.Message;
                }

                MessageBox.Show(message, "Decline Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
