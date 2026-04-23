// Creator:         Edward McKeown
// Created:         04/19/2026
// Summary:         Code-behind for CreateSupportTicketPage.xaml (CRS-SYS-40).
//                  Role-aware: regular users submit against their own UserID
//                  (user-search section hidden); Admins / Moderators search for
//                  a target user by name or email rather than pasting a GUID.
//                  User search is performed client-side over the list returned
//                  by UserManager.GetUsers(), cached once per page load.
// Last Updated By: Edward McKeown
// Last Updated:    04/19/2026
// What Was Changed: Replaced raw TargetUserID TextBox with a search-box +
//                   ListBox + selected-user card workflow that matches the
//                   existing CreateOrEditProviderRestriction precedent.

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
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/19/2026
    /// Summary: WPF code-behind for CRS-SYS-40 — Create Support Ticket. Single
    ///          page serving both the self-service path (regular users) and the
    ///          admin-on-behalf-of path (Admin / Moderator), gated by the
    ///          signed-in user's role list on the access token. Admins find the
    ///          target user via a search box rather than pasting a GUID.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/19/2026
    /// What Was Changed: Added user search workflow (txtUserSearch, lbxUserResults,
    ///                   pnlSelectedUser) replacing the raw TargetUserID text box.
    /// </summary>
    public partial class CreateSupportTicketPage : Page
    {
        private readonly UserVM _accessToken;
        private readonly ISupportTicketManager _ticketManager;
        private readonly UserManager _userManager;
        private readonly bool _isAdminMode;

        // Cached user list loaded once when admin-mode is entered. Small in
        // CRS scale (seeded test data + developer accounts), so filtering is
        // done client-side. No reason to hit the DB on every keystroke.
        private List<User> _allUsers;

        // The user picked from lbxUserResults. Null until one is chosen.
        private User _selectedUser;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Default constructor used by MainWindow's nav handler.
        ///          Creates a real SupportTicketManager internally.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public CreateSupportTicketPage(UserVM accessToken)
            : this(accessToken, new SupportTicketManager())
        { }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: DI-style constructor for unit tests / mocking. Lets tests
        ///          inject a fake ISupportTicketManager.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public CreateSupportTicketPage(
            UserVM accessToken,
            ISupportTicketManager ticketManager)
        {
            _accessToken = accessToken;
            _ticketManager = ticketManager;
            _userManager = new UserManager();

            _isAdminMode = HasAdminRole(accessToken);

            InitializeComponent();
            Loaded += CreateSupportTicketPage_Loaded;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Returns true if the access token indicates an Admin or
        ///          Moderator role. Case-insensitive.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private bool HasAdminRole(UserVM token)
        {
            if (token == null || token.Roles == null)
            {
                return false;
            }
            return token.Roles.Any(r =>
                r != null &&
                (r.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                 r.Equals("Moderator", StringComparison.OrdinalIgnoreCase)));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Page Loaded handler. Adjusts visible UI to match the
        ///          current user's mode. For admins, pre-loads the user list
        ///          once so subsequent searches filter in memory.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Added user-list pre-load for admin mode.
        /// </summary>
        private void CreateSupportTicketPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (_isAdminMode)
            {
                txtPageTitle.Text = "Create Ticket on Behalf of User";
                txtSubtitle.Text =
                    "Record a support request from a user who reported it through " +
                    "a different channel.";
                pnlTargetUser.Visibility = Visibility.Visible;

                PreloadUsers();
                txtUserSearch.Focus();
            }
            else
            {
                txtPageTitle.Text = "Submit Support Ticket";
                txtSubtitle.Text = "Tell us what's going on and our team will follow up.";
                pnlTargetUser.Visibility = Visibility.Collapsed;
                txtSubject.Focus();
            }
        }

        // =====================================================================
        // User Search
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Loads the full user list once on admin-mode entry. The list
        ///          is small at CRS scale, so subsequent searches filter this
        ///          cached list in memory rather than hitting the DB repeatedly.
        ///          Silent failure is intentional — if the user list can't be
        ///          loaded we simply stay empty and searches return nothing; the
        ///          admin will see the "no matches" hint.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void PreloadUsers()
        {
            try
            {
                _allUsers = _userManager.GetUsers()?.ToList() ?? new List<User>();
            }
            catch (Exception ex)
            {
                _allUsers = new List<User>();
                ShowError("Could not load the user list: " + ex.Message);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Pressing Enter in the search box fires the same action as
        ///          clicking the Search button.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void txtUserSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                RunUserSearch();
                e.Handled = true;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Search button handler.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnUserSearch_Click(object sender, RoutedEventArgs e)
        {
            RunUserSearch();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Filters the cached user list by first/last name or email
        ///          (case-insensitive partial match). Empty query clears results.
        ///          Shows the ListBox when there are matches, the "no matches"
        ///          hint when the query returned nothing, or neither when the
        ///          query is empty.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void RunUserSearch()
        {
            HideError();

            // Any new search invalidates any prior selection.
            ClearSelectedUser();

            string query = (txtUserSearch.Text ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(query))
            {
                lbxUserResults.ItemsSource = null;
                lbxUserResults.Visibility = Visibility.Collapsed;
                txtNoUserResults.Visibility = Visibility.Collapsed;
                return;
            }

            if (_allUsers == null)
            {
                PreloadUsers();
            }

            var matches = (_allUsers ?? new List<User>())
                .Where(u => u != null)
                .Where(u =>
                    (!string.IsNullOrEmpty(u.GivenName) &&
                     u.GivenName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(u.FamilyName) &&
                     u.FamilyName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(u.Email) &&
                     u.Email.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0))
                .OrderBy(u => u.FamilyName)
                .ThenBy(u => u.GivenName)
                .Take(25) // keep the ListBox scannable
                .ToList();

            if (matches.Count == 0)
            {
                lbxUserResults.ItemsSource = null;
                lbxUserResults.Visibility = Visibility.Collapsed;
                txtNoUserResults.Visibility = Visibility.Visible;
            }
            else
            {
                lbxUserResults.ItemsSource = matches;
                lbxUserResults.Visibility = Visibility.Visible;
                txtNoUserResults.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: User picked a row in the search results ListBox. Binds the
        ///          selected-user card, hides the results list, and reveals the
        ///          Clear button. _selectedUser holds the actual domain object
        ///          so we don't have to re-match by text on submit.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void lbxUserResults_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (lbxUserResults.SelectedItem is User picked)
            {
                _selectedUser = picked;

                string displayName =
                    $"{picked.GivenName} {picked.FamilyName}".Trim();
                if (string.IsNullOrWhiteSpace(displayName))
                {
                    displayName = picked.Email ?? picked.UserID;
                }

                txtSelectedUserName.Text = displayName;
                txtSelectedUserEmail.Text = picked.Email ?? string.Empty;

                pnlSelectedUser.Visibility = Visibility.Visible;
                btnClearSelectedUser.Visibility = Visibility.Visible;

                // Collapse the results list now that a pick has been made.
                lbxUserResults.Visibility = Visibility.Collapsed;
                txtNoUserResults.Visibility = Visibility.Collapsed;

                HideError();
                txtSubject.Focus();
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Clears any existing selection and resets the search UI.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnClearSelectedUser_Click(object sender, RoutedEventArgs e)
        {
            ClearSelectedUser();
            txtUserSearch.Text = string.Empty;
            txtUserSearch.Focus();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Resets the selected-user state without clearing the search
        ///          box contents. Used both by btnClearSelectedUser_Click and
        ///          by RunUserSearch (a new search invalidates any prior pick).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ClearSelectedUser()
        {
            _selectedUser = null;
            txtSelectedUserName.Text = string.Empty;
            txtSelectedUserEmail.Text = string.Empty;
            pnlSelectedUser.Visibility = Visibility.Collapsed;
            btnClearSelectedUser.Visibility = Visibility.Collapsed;
        }

        // =====================================================================
        // Submit / Cancel
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Validates the form and submits the ticket via the manager.
        ///          On success: shows a confirmation MessageBox with the new
        ///          TicketID, then navigates somewhere sensible based on mode.
        ///          On failure: shows the error inline at the bottom of the form.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: TargetUserID now read from _selectedUser instead
        ///                   of a raw TextBox.
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            HideError();

            // ── Determine the UserID this ticket should belong to ──
            string targetUserID;
            if (_isAdminMode)
            {
                if (_selectedUser == null ||
                    string.IsNullOrWhiteSpace(_selectedUser.UserID))
                {
                    ShowError("Please search for and select the user this ticket should be filed under.");
                    txtUserSearch.Focus();
                    return;
                }
                targetUserID = _selectedUser.UserID;
            }
            else
            {
                if (_accessToken == null ||
                    string.IsNullOrWhiteSpace(_accessToken.UserID))
                {
                    ShowError("You must be signed in to submit a support ticket.");
                    return;
                }
                targetUserID = _accessToken.UserID;
            }

            // ── Subject + description validation ──
            string subject = (txtSubject.Text ?? string.Empty).Trim();
            string description = (txtDescription.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(subject))
            {
                ShowError("Please enter a subject for the ticket.");
                txtSubject.Focus();
                return;
            }

            if (subject.Length > 255)
            {
                ShowError("Subject cannot exceed 255 characters.");
                txtSubject.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                ShowError("Please describe the issue in the description field.");
                txtDescription.Focus();
                return;
            }

            // ── Submit ──
            try
            {
                btnSubmit.IsEnabled = false;
                btnCancel.IsEnabled = false;

                int newTicketID = _ticketManager.AddSupportTicket(
                    targetUserID, subject, description);

                MessageBox.Show(
                    $"Ticket #{newTicketID} has been submitted.\n\n" +
                    $"You'll see updates as our team works on it.",
                    "Ticket Submitted",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                NavigateAfterSuccess(newTicketID);
            }
            catch (ArgumentException aex)
            {
                ShowError(aex.Message);
            }
            catch (Exception ex)
            {
                ShowError($"We couldn't submit the ticket: {ex.Message}");
            }
            finally
            {
                btnSubmit.IsEnabled = true;
                btnCancel.IsEnabled = true;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Navigates after a successful submit. Admins land on the new
        ///          ticket's detail page (so they can triage immediately); regular
        ///          users go back wherever they came from, falling through to
        ///          the Home page if there's no back stack.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Uses SupportTicketDetailPage(UserVM, SupportTicket)
        ///                   signature; re-fetches the new ticket before nav.
        /// </summary>
        private void NavigateAfterSuccess(int newTicketID)
        {
            try
            {
                if (_isAdminMode)
                {
                    SupportTicket newTicket = null;
                    try
                    {
                        newTicket = _ticketManager.GetTicketByID(newTicketID);
                    }
                    catch
                    {
                        // Fall through to fallback below.
                    }

                    if (newTicket != null)
                    {
                        NavigationService?.Navigate(
                            new SupportTicketDetailPage(_accessToken, newTicket));
                        return;
                    }

                    NavigationService?.Navigate(
                        new SupportTicketListPage(_accessToken));
                    return;
                }

                if (NavigationService != null && NavigationService.CanGoBack)
                {
                    NavigationService.GoBack();
                }
                else
                {
                    NavigationService?.Navigate(new HomePage());
                }
            }
            catch
            {
                // Navigation failure shouldn't override the successful submit
                // — the ticket is already saved. Stay on this page silently.
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Cancel button handler. Returns to the previous page if any,
        ///          otherwise navigates Home.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (NavigationService != null && NavigationService.CanGoBack)
                {
                    NavigationService.GoBack();
                }
                else
                {
                    NavigationService?.Navigate(new HomePage());
                }
            }
            catch
            {
                // Best-effort.
            }
        }

        // =====================================================================
        // Inline error banner
        // =====================================================================

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Displays an inline error banner at the bottom of the content area.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void ShowError(string message)
        {
            txtError.Text = message;
            pnlError.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Hides the inline error banner.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void HideError()
        {
            txtError.Text = string.Empty;
            pnlError.Visibility = Visibility.Collapsed;
        }
    }
}