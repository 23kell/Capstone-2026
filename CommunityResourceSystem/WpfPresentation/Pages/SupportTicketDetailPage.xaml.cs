using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Code-behind for SupportTicketDetailPage.
    ///                     Displays full ticket details and provides Update Status
    ///                     and Close Ticket admin actions.
    ///                     CRS-SYS-111 — View detail
    ///                     CRS-SYS-112 — Update Support Ticket Status
    ///                     CRS-SYS-113 — Close a Resolved Support Ticket
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public partial class SupportTicketDetailPage : Page
    {
        private readonly ISupportTicketManager _manager;
        private readonly UserVM _accessToken;
        private SupportTicket _ticket;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Constructor. Receives the full ticket from the list page.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public SupportTicketDetailPage(UserVM accessToken, SupportTicket ticket)
        {
            InitializeComponent();
            _accessToken = accessToken;
            _ticket = ticket;
            _manager = new SupportTicketManager();
            Loaded += (s, e) => PopulateFields();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Populates all display fields and adjusts action panel
        ///                     visibility based on ticket status.
        ///                     CRS-SYS-111 — View detail.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void PopulateFields()
        {
            txtSubject.Text = _ticket.TicketSubject;
            txtUserID.Text = _ticket.UserID;
            txtReviewer.Text = string.IsNullOrWhiteSpace(_ticket.ReviewerAssigned)
                                 ? "Unassigned" : _ticket.ReviewerAssigned;
            txtDescription.Text = _ticket.TicketDescription;

            txtStatusBadge.Text = _ticket.TicketStatus;
            txtTicketMeta.Text = $"Ticket #{_ticket.TicketID}  |  " +
                                  $"Submitted {_ticket.CreatedAt:MMM d, yyyy}";

            string updated = _ticket.UpdatedAt.HasValue
                ? $"  |  Updated {_ticket.UpdatedAt.Value:MMM d, yyyy}"
                : string.Empty;
            txtTimestamps.Text = $"Created {_ticket.CreatedAt:MMM d, yyyy h:mm tt}{updated}";

            // Color-code the status banner
            switch (_ticket.TicketStatus)
            {
                case "Open":
                    bdrStatusBanner.Background = new SolidColorBrush(
                        Color.FromRgb(248, 215, 218));
                    txtStatusBadge.Foreground = new SolidColorBrush(
                        Color.FromRgb(114, 28, 36));
                    break;
                case "In Progress":
                    bdrStatusBanner.Background = new SolidColorBrush(
                        Color.FromRgb(255, 243, 205));
                    txtStatusBadge.Foreground = new SolidColorBrush(
                        Color.FromRgb(133, 100, 4));
                    break;
                case "Resolved":
                    bdrStatusBanner.Background = new SolidColorBrush(
                        Color.FromRgb(212, 237, 218));
                    txtStatusBadge.Foreground = new SolidColorBrush(
                        Color.FromRgb(21, 87, 36));
                    break;
                case "Closed":
                    bdrStatusBanner.Background = new SolidColorBrush(
                        Color.FromRgb(238, 238, 238));
                    txtStatusBadge.Foreground = new SolidColorBrush(
                        Color.FromRgb(100, 100, 100));
                    break;
            }

            // Pre-select the current status in the dropdown
            foreach (ComboBoxItem item in cmbNewStatus.Items)
            {
                if (item.Content.ToString().Equals(
                    _ticket.TicketStatus, StringComparison.OrdinalIgnoreCase))
                {
                    cmbNewStatus.SelectedItem = item;
                    break;
                }
            }

            // Hide action panel for closed tickets
            if (!_ticket.IsOpen)
            {
                pnlActions.Visibility = Visibility.Collapsed;
                bdrClosedNotice.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Updates the ticket status.
        ///                     CRS-SYS-112 — Update Support Ticket Status.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void btnUpdateStatus_Click(object sender, RoutedEventArgs e)
        {
            if (cmbNewStatus.SelectedItem == null)
            {
                txtStatusMessage.Text = "Please select a status.";
                return;
            }

            string newStatus = ((ComboBoxItem)cmbNewStatus.SelectedItem)
                               .Content.ToString();

            try
            {
                _manager.UpdateTicketStatus(
                    _ticket.TicketID, newStatus, _accessToken.UserID);

                MessageBox.Show(
                    $"Ticket #{_ticket.TicketID} status updated to '{newStatus}'.",
                    "Status Updated",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                NavigationService?.GoBack();
            }
            catch (InvalidOperationException ioex)
            {
                txtStatusMessage.Text = ioex.Message;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Closes the ticket after confirmation.
        ///                     CRS-SYS-113 — Close a Resolved Support Ticket.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            var confirm = MessageBox.Show(
                $"Close ticket #{_ticket.TicketID}?\n\n" +
                "A closed ticket cannot be updated. This action cannot be undone.",
                "Confirm Close",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                _manager.CloseTicket(_ticket.TicketID);

                MessageBox.Show(
                    $"Ticket #{_ticket.TicketID} has been closed.",
                    "Ticket Closed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                NavigationService?.GoBack();
            }
            catch (InvalidOperationException ioex)
            {
                txtStatusMessage.Text = ioex.Message;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Back link header click — navigates back to list.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void txtBackLink_Click(object sender, MouseButtonEventArgs e)
        {
            NavigationService?.GoBack();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Back button click.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}