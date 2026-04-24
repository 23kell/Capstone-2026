// Creator:         Edward McKeown
// Created:         04/19/2026
// Summary:         Code-behind for ErrorPage.xaml. Accepts an optional friendly
//                  message, reference ID, and technical detail; wires up the
//                  Home / Go Back / Contact Support buttons.
//                  Mirrors the web Error.cshtml behavior so users get a
//                  consistent experience on both platforms.
// Last Updated By: Edward McKeown
// Last Updated:    04/19/2026
// What Was Changed: Initial Creation.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/19/2026
    /// Summary: Code-behind for the shared WPF ErrorPage. Constructors let the
    ///          caller pass a friendly message, a reference/correlation ID, and
    ///          a technical detail string (typically exception.ToString() in
    ///          Development, suppressed in Production).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/19/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class ErrorPage : Page
    {
        private readonly MainWindow _mainWindow;

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Default — shows the generic error message only.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ErrorPage(MainWindow mainWindow)
            : this(mainWindow, null, null, null)
        { }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Full constructor. Any argument may be null — the page hides
        ///          the corresponding section when the value is null or blank.
        /// </summary>
        /// <param name="mainWindow">Owning MainWindow, for navigation routing.</param>
        /// <param name="friendlyMessage">User-facing explanation (optional).</param>
        /// <param name="referenceId">Correlation / trace ID for support (optional).</param>
        /// <param name="technicalDetail">Exception.ToString() or similar (optional).</param>
        public ErrorPage(
            MainWindow mainWindow,
            string friendlyMessage,
            string referenceId,
            string technicalDetail)
        {
            _mainWindow = mainWindow;
            InitializeComponent();
            Loaded += (_, __) =>
                Populate(friendlyMessage, referenceId, technicalDetail);
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Fills the page visuals with the provided values. Sections
        ///          are shown / hidden based on whether their content is
        ///          populated.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void Populate(string friendlyMessage, string referenceId, string technicalDetail)
        {
            if (!string.IsNullOrWhiteSpace(friendlyMessage))
            {
                txtFriendlyMessage.Text = friendlyMessage;
                brdFriendlyMessage.Visibility = Visibility.Visible;
            }
            else
            {
                brdFriendlyMessage.Visibility = Visibility.Collapsed;
            }

            if (!string.IsNullOrWhiteSpace(referenceId))
            {
                txtRequestId.Text = referenceId;
                pnlRequestId.Visibility = Visibility.Visible;
            }
            else
            {
                pnlRequestId.Visibility = Visibility.Collapsed;
            }

            if (!string.IsNullOrWhiteSpace(technicalDetail))
            {
                txtDetail.Text = technicalDetail;
                brdDetail.Visibility = Visibility.Visible;
            }
            else
            {
                brdDetail.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Returns to the Home page via MainWindow.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnHome_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _mainWindow?.NavigateToHome();
            }
            catch
            {
                // If even NavigateToHome fails, there's nothing more we can do here.
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Goes back in the navigation history if possible; otherwise
        ///          falls back to the Home page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (NavigationService != null && NavigationService.CanGoBack)
                {
                    NavigationService.GoBack();
                }
                else
                {
                    _mainWindow?.NavigateToHome();
                }
            }
            catch
            {
                _mainWindow?.NavigateToHome();
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Opens the existing ContactWindow dialog (CRS-SYS-102) so the
        ///          user can reach support from inside the error page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnContact_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var contactWindow = new ContactWindow
                {
                    Owner = _mainWindow ?? Application.Current?.MainWindow
                };
                contactWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to open the contact window:\n\n{ex.Message}",
                    "Contact Support",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
