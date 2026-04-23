using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfPresentation.Pages
{
    // =========================================================================
    // Card ViewModel
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            WPF card ViewModel for a single SupportTicket.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class SupportTicketCardViewModel
    {
        public int TicketID { get; set; }
        public string TicketSubject { get; set; }
        public string TicketStatus { get; set; }
        public string SubtitleLine { get; set; }
        public string SubmittedSummary { get; set; }

        public string StatusColor => TicketStatus switch
        {
            "Open" => "#F8D7DA",
            "In Progress" => "#FFF3CD",
            "Resolved" => "#D4EDDA",
            "Closed" => "#EEEEEE",
            _ => "#F5F5F5"
        };

        public static SupportTicketCardViewModel FromDomain(SupportTicket t)
        {
            string reviewer = string.IsNullOrWhiteSpace(t.ReviewerAssigned)
                ? "Unassigned" : t.ReviewerAssigned;

            return new SupportTicketCardViewModel
            {
                TicketID = t.TicketID,
                TicketSubject = t.TicketSubject,
                TicketStatus = t.TicketStatus,
                SubtitleLine = $"Ticket #{t.TicketID}  •  Reviewer: {reviewer}",
                SubmittedSummary = $"Submitted {t.CreatedAt:MMM d, yyyy}"
            };
        }
    }

    // =========================================================================
    // Code-Behind
    // =========================================================================

    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Code-behind for SupportTicketListPage.
    ///                     Admin only. Loads support tickets filtered by the
    ///                     status dropdown and navigates to detail on card click.
    ///                     CRS-SYS-111 — View All Support Tickets.
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public partial class SupportTicketListPage : Page
    {
        private readonly ISupportTicketManager _manager;
        private readonly UserVM _accessToken;
        private List<SupportTicket> _allTickets;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Constructor. Admin token required.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public SupportTicketListPage(UserVM accessToken)
        {
            InitializeComponent();
            _accessToken = accessToken;
            _manager = new SupportTicketManager();
            Loaded += (s, e) => LoadTickets();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Loads tickets from the manager based on the current
        ///                     filter selection and binds card ViewModels.
        ///                     CRS-SYS-111 — View All Support Tickets.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void LoadTickets()
        {
            try
            {
                string statusFilter = GetSelectedStatus();
                _allTickets = _manager.GetTicketsByStatus(statusFilter);

                var cards = _allTickets
                    .Select(SupportTicketCardViewModel.FromDomain)
                    .ToList();

                icTickets.ItemsSource = cards;

                bool hasResults = cards.Count > 0;
                scrollTickets.Visibility = hasResults
                    ? Visibility.Visible : Visibility.Collapsed;
                bdrNoResults.Visibility = hasResults
                    ? Visibility.Collapsed : Visibility.Visible;

                string label = statusFilter ?? "all";
                txtResultsCount.Text = $"Showing {cards.Count} {label.ToLower()} ticket(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to load tickets:\n{ex.Message}",
                    "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Translates ComboBox selection to a status filter string.
        ///                     Null means return all.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private string GetSelectedStatus()
        {
            if (cmbStatusFilter.SelectedItem is ComboBoxItem selected)
            {
                return selected.Content.ToString() switch
                {
                    "All Tickets" => null,
                    var s => s
                };
            }
            return "Open";
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Reloads on filter change.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void cmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_manager != null)
            {
                LoadTickets();
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Refreshes from database.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadTickets();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Navigates to SupportTicketDetailPage for the clicked card.
        ///                     CRS-SYS-112 / CRS-SYS-113.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private void TicketCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border &&
                border.DataContext is SupportTicketCardViewModel card)
            {
                var fullTicket = _allTickets
                    .FirstOrDefault(t => t.TicketID == card.TicketID);

                if (fullTicket != null)
                {
                    NavigationService?.Navigate(
                        new SupportTicketDetailPage(_accessToken, fullTicket));
                }
            }
        }
    }
}