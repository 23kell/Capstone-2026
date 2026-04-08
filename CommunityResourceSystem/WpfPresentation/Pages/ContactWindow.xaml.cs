// Creator:        Edward McKeown
// Created:        03/28/2026
// Summary:        Code-behind for the ContactWindow (CRS-SYS-102 WPF side).
//                 Opened by mnuContactUs_Click in MainWindow.xaml.cs.
//                 No data access required — static informational content only.
//                 Place at: WpfPresentation/Pages/ContactWindow.xaml.cs
// Last Updated By: Edward McKeown
// Last Updated:    03/28/2026
// What Was Changed: Initial Creation.

using System.Windows;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/28/2026
    /// Summary: Code-behind for the Contact Us window (CRS-SYS-102).
    ///          Static display only — no managers or database calls needed.
    ///          Opened as a modal dialog from MainWindow.mnuContactUs_Click.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/28/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class ContactWindow : Window
    {
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Default constructor.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ContactWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/28/2026
        /// Summary: Closes the Contact window when the user clicks the Close button.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}