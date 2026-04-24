// IUserManager contract expected by this page:
//   List<User> GetAllUsers()   — used to resolve display names

using DataAccessInterfaces;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Code-behind for the case detail page. Loads a single
    ///                   ServiceReferralCase by ID, displays its metadata and
    ///                   progress notes, and provides inline actions for
    ///                   Edit (CRS-SYS-57), Assign (CRS-SYS-59), Add Note
    ///                   (CRS-SYS-57), and Close (CRS-SYS-58).
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public partial class ServiceReferralCaseDetailPage : Page
    {
        private readonly int _caseID;
        private readonly UserVM _accessToken;
        private readonly IServiceReferralCaseManager _caseManager;
        private readonly IUserManager _userManager;
        private Dictionary<string, string> _userDisplayCache;
        private ServiceReferralCase _currentCase;

        public ServiceReferralCaseDetailPage(int caseID, UserVM accessToken)
        {
            _caseID = caseID;
            _accessToken = accessToken;
            _caseManager = new ServiceReferralCaseManager();
            _userManager = new UserManager();
            _userDisplayCache = new Dictionary<string, string>();

            InitializeComponent();
            Loaded += ServiceReferralCaseDetailPage_Loaded;
        }

        public ServiceReferralCaseDetailPage(
            int caseID,
            UserVM accessToken,
            IServiceReferralCaseManager caseManager,
            IUserManager userManager)
        {
            _caseID = caseID;
            _accessToken = accessToken;
            _caseManager = caseManager;
            _userManager = userManager;
            _userDisplayCache = new Dictionary<string, string>();

            InitializeComponent();
            Loaded += ServiceReferralCaseDetailPage_Loaded;
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Loads the case on page entry.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void ServiceReferralCaseDetailPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCase();
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Retrieves the case by ID. On InvalidOperationException
        ///                   (not found), shows a friendly warning and navigates
        ///                   back.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void LoadCase()
        {
            try
            {
                _currentCase = _caseManager.GetCaseById(_caseID);
                BindFields(_currentCase);
                LoadNotes();
                ApplyActionButtonState(_currentCase);
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show(
                    "Case not available.",
                    "Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load case:\n\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Maps case fields onto the XAML controls. Also
        ///                   toggles the closure panel for Closed cases.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void BindFields(ServiceReferralCase c)
        {
            txtCaseTitle.Text = c.CaseTitle;
            txtCaseSubtitle.Text = $"Case #{c.CaseID}  •  Opened {c.OpenedDate:MMM d, yyyy}";

            txtStatusBadge.Text = c.Status;
            bdrStatusBadge.Background = StatusColor(c.Status);

            txtClient.Text = TryResolveDisplayName(c.ClientUserID);
            txtReferralType.Text = c.ReferralType ?? "General";
            txtPriority.Text = c.Priority;
            txtPriority.Foreground = PriorityColor(c.Priority);

            txtAssignedEmployee.Text =
                string.IsNullOrWhiteSpace(c.AssignedEmployeeID)
                    ? "(unassigned)"
                    : TryResolveDisplayName(c.AssignedEmployeeID);

            txtOpenedDate.Text = c.OpenedDate.ToString("MMM d, yyyy h:mm tt");
            txtCreatedBy.Text = TryResolveDisplayName(c.CreatedByEmployeeID);

            txtDescription.Text =
                string.IsNullOrWhiteSpace(c.CaseDescription)
                    ? "No description provided."
                    : c.CaseDescription;

            if (c.Status == "Closed" && c.ClosedDate.HasValue)
            {
                pnlClosure.Visibility = Visibility.Visible;
                string closedBy = TryResolveDisplayName(c.ClosedByEmployeeID);
                string reason = string.IsNullOrWhiteSpace(c.ClosureReason)
                    ? "(no reason recorded)" : c.ClosureReason;
                txtClosure.Text =
                    $"Closed {c.ClosedDate.Value:MMM d, yyyy} by {closedBy} — {reason}";
            }
            else
            {
                pnlClosure.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Populates the progress notes list. Resolves each
        ///                   note's AuthorEmployeeID to a display name.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void LoadNotes()
        {
            try
            {
                var notes = _caseManager.GetNotesByCase(_caseID);
                var cards = notes
                    .Select(n => new ServiceReferralCaseNoteCardViewModel(
                        n, TryResolveDisplayName(n.AuthorEmployeeID)))
                    .ToList();

                icNotes.ItemsSource = cards;
                txtNoNotes.Visibility =
                    cards.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading notes:\n\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Disables Edit/Close/Add Note actions for already-
        ///                   closed cases — a closed case is read-only.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void ApplyActionButtonState(ServiceReferralCase c)
        {
            bool isClosed = c.Status == "Closed";
            btnEdit.IsEnabled = !isClosed;
            btnAssign.IsEnabled = !isClosed;
            btnClose.IsEnabled = !isClosed;
            btnAddNoteInline.IsEnabled = !isClosed;
        }

        // =====================================================================
        // Action button handlers
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Navigates to the edit-case page (CRS-SYS-57).
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCase == null) return;
            NavigationService?.Navigate(
                new CreateOrEditServiceReferralCasePage(
                    _accessToken, _caseManager, _userManager, _currentCase));
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Navigates to the edit-case page in Assign mode
        ///                   (CRS-SYS-59).
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void btnAssign_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCase == null) return;
            NavigationService?.Navigate(
                new CreateOrEditServiceReferralCasePage(
                    _accessToken, _caseManager, _userManager,
                    _currentCase, focusAssignment: true));
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Toggles the inline "Add note" panel.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void btnAddNote_Click(object sender, RoutedEventArgs e)
        {
            txtNewNote.Text = string.Empty;
            txtNewNoteError.Text = string.Empty;
            bdrAddNote.Visibility = Visibility.Visible;
            txtNewNote.Focus();
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Saves a new progress note (CRS-SYS-57).
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void btnSaveNote_Click(object sender, RoutedEventArgs e)
        {
            txtNewNoteError.Text = string.Empty;
            string noteText = txtNewNote.Text.Trim();

            if (noteText.Length == 0)
            {
                txtNewNoteError.Text = "Note cannot be empty.";
                return;
            }

            try
            {
                _caseManager.AddCaseNote(new ServiceReferralCaseNote
                {
                    CaseID = _caseID,
                    AuthorEmployeeID = _accessToken.UserID,
                    NoteText = noteText
                });

                bdrAddNote.Visibility = Visibility.Collapsed;
                LoadNotes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to save note:\n\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Cancels the note entry.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void btnCancelNote_Click(object sender, RoutedEventArgs e)
        {
            bdrAddNote.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Closes the case (CRS-SYS-58). Prompts the user
        ///                   for a closure reason, calls CloseCase, and
        ///                   refreshes the view on success.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCase == null) return;

            var dlg = new CloseCaseReasonDialog
            {
                Owner = Window.GetWindow(this)
            };
            if (dlg.ShowDialog() != true) return;

            try
            {
                bool closed = _caseManager.CloseCase(
                    _caseID, dlg.ReasonText, _accessToken.UserID);
                if (closed)
                {
                    MessageBox.Show(
                        "Case closed.",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadCase();
                }
                else
                {
                    MessageBox.Show(
                        "The case could not be closed (it may already be closed).",
                        "No change", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to close case:\n\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Back navigation. Always navigates forward to
        ///                   a fresh ServiceReferralCaseListPage rather than
        ///                   using NavigationService.GoBack().
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/19/2026
        /// What Was Changed: Replaced GoBack() with a forward Navigate() to
        ///                   the list. Previously, a user who navigated
        ///                   List -> Detail -> Edit -> Detail (after saving)
        ///                   and then clicked Back would land on the Edit
        ///                   page because GoBack() pops the nearest journal
        ///                   entry — which was Edit. Conceptually, the
        ///                   "Back" button on Detail means "return to my
        ///                   caseload", not "undo my last navigation",
        ///                   so an explicit Navigate to the list is the
        ///                   correct behaviour regardless of journal state.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(
                new ServiceReferralCaseListPage(
                    _accessToken, _caseManager, _userManager));
        }

        // =====================================================================
        // Helpers
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Resolves a UserID to a display name. Cached.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private string TryResolveDisplayName(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID)) return "(unknown)";
            if (_userDisplayCache.TryGetValue(userID, out var cached))
                return cached;

            string display = userID;
            try
            {
                var allUsers = _userManager.GetUsers();
                var match = allUsers.FirstOrDefault(u => u.UserID == userID);
                if (match != null)
                    display = $"{match.GivenName} {match.FamilyName}".Trim();
            }
            catch
            {
                // Fall back to raw ID
            }
            _userDisplayCache[userID] = display;
            return display;
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Status → badge color.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private SolidColorBrush StatusColor(string status) => status switch
        {
            "Open" => new SolidColorBrush(Color.FromRgb(0x4A, 0x90, 0xA4)),
            "InProgress" => new SolidColorBrush(Color.FromRgb(0x2C, 0x7B, 0xE5)),
            "Closed" => new SolidColorBrush(Color.FromRgb(0x6C, 0x75, 0x7D)),
            _ => new SolidColorBrush(Color.FromRgb(0x4A, 0x90, 0xA4))
        };

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Priority → text color.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private SolidColorBrush PriorityColor(string priority) => priority switch
        {
            "Urgent" => new SolidColorBrush(Color.FromRgb(0xC0, 0x39, 0x2B)),
            "Low" => new SolidColorBrush(Color.FromRgb(0x6C, 0x75, 0x7D)),
            _ => new SolidColorBrush(Color.FromRgb(0x2C, 0x3E, 0x50))
        };
    }

    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Simple modal dialog for capturing a case-closure
    ///                   reason. Shown by the detail page's Close button.
    ///                   Builds its UI in code to avoid adding another XAML
    ///                   file just for a single-field prompt.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public class CloseCaseReasonDialog : Window
    {
        public string ReasonText { get; private set; } = string.Empty;

        private readonly TextBox _txtReason;

        public CloseCaseReasonDialog()
        {
            Title = "Close Case";
            Width = 420; Height = 240;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;
            Background = Brushes.White;

            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var header = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x4A, 0x90, 0xA4)),
                Padding = new Thickness(12, 8, 12, 8),
                Child = new TextBlock
                {
                    Text = "Close Case — Reason",
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.Bold,
                    FontSize = 14
                }
            };
            Grid.SetRow(header, 0);
            grid.Children.Add(header);

            var body = new StackPanel { Margin = new Thickness(15) };
            body.Children.Add(new TextBlock
            {
                Text = "Please enter a reason for closing this case:",
                FontSize = 12,
                Margin = new Thickness(0, 0, 0, 6)
            });
            _txtReason = new TextBox
            {
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                Height = 80,
                Padding = new Thickness(6),
                VerticalContentAlignment = VerticalAlignment.Top
            };
            body.Children.Add(_txtReason);
            Grid.SetRow(body, 1);
            grid.Children.Add(body);

            var footer = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0xF8, 0xF8, 0xF8)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0xCC, 0xCC, 0xCC)),
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(10, 8, 10, 8)
            };
            var footerPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            var btnCancel = new Button
            {
                Content = "Cancel",
                Width = 80,
                Height = 28,
                Margin = new Thickness(0, 0, 6, 0)
            };
            btnCancel.Click += (s, e) => { DialogResult = false; Close(); };
            var btnOK = new Button
            {
                Content = "Close Case",
                Width = 100,
                Height = 28,
                FontWeight = FontWeights.Bold
            };
            btnOK.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_txtReason.Text))
                {
                    MessageBox.Show(
                        "Please enter a closure reason.",
                        "Required", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                ReasonText = _txtReason.Text.Trim();
                DialogResult = true;
                Close();
            };
            footerPanel.Children.Add(btnCancel);
            footerPanel.Children.Add(btnOK);
            footer.Child = footerPanel;
            Grid.SetRow(footer, 2);
            grid.Children.Add(footer);

            Content = grid;

            Loaded += (s, e) => _txtReason.Focus();
        }
    }

    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Card ViewModel for a progress note on the detail page.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public class ServiceReferralCaseNoteCardViewModel
    {
        public int NoteID { get; }
        public string NoteText { get; }
        public string AuthorDisplayName { get; }
        public string CreatedDisplay { get; }

        public ServiceReferralCaseNoteCardViewModel(
            ServiceReferralCaseNote n, string authorDisplayName)
        {
            NoteID = n.NoteID;
            NoteText = n.NoteText;
            AuthorDisplayName = authorDisplayName;
            CreatedDisplay = n.CreatedDate.ToString("MMM d, yyyy h:mm tt");
        }
    }
}