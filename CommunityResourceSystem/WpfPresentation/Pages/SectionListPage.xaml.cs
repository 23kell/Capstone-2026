using DataAccessLayer;
using DataDomain;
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
using WpfPresentation.Pages;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/08/2026
    /// Summary: Code-behind for SectionListPage that loads active sections into the ListView, allows a user to navigate to edit the selected section, and supports returning to the previous page.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 02/08/2026
    /// What Was Changed: Initial Creation
    /// </Summary>
    /// </summary>
    public partial class SectionListPage : Page
    {
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Initializes the SectionListPage and loads its UI components.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public SectionListPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Handles the page Loaded event by calling LoadSections to populate the ListView.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadSections();
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Retrieves active sections using SectionAccessor, binds them to the ListView, and displays a message if no sections are found.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/11/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void LoadSections()
        {
            SectionAccessor accessor = new SectionAccessor();
            List<SectionRequest> sections = accessor.SelectSections();

            lvSections.ItemsSource = sections;

            if (sections.Count == 0)
            {
                MessageBox.Show(
                    "No sections were found.\n" +
                    "Create a section first, then come back here.",
                    "No Sections",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Validates that a section is selected in the ListView and navigates to CreateSectionPage to edit the selected section.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void BtnEditSelected_Click(object sender, RoutedEventArgs e)
        {
            SectionRequest selected = lvSections.SelectedItem as SectionRequest;

            if (object.Equals(selected, null))
            {
                MessageBox.Show(
                    "Please select a section first.\n" +
                    "Then click Edit Selected.",
                    "No Selection",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            NavigationService?.Navigate(new CreateSectionPage(selected));
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Navigates back to the previous page when possible; otherwise displays a message indicating there is no navigation history.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void BtnReturn_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
                return;
            }


            MessageBox.Show(
                "No previous page to return to.\n" +
                "Please use the main navigation.",
                "Return",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
