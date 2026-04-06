using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/08/2026
    /// Summary: Code-behind for SectionListPage that loads active sections into the ListView, allows a user to navigate to edit the selected section, and supports returning to the previous page.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/28/2026
    /// What Was Changed: Removed direct DataAccessLayer usage from the presentation layer and updated the page to use SectionManager only.
    /// </Summary>
    /// </summary>
    public partial class SectionListPage : Page
    {
        private readonly ISectionManager _sectionManager;

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Initializes the SectionListPage and loads its UI components.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Added SectionManager dependency so the presentation layer no longer uses SectionAccessor directly.
        /// </Summary>
        /// </summary>
        public SectionListPage()
        {
            InitializeComponent();
            _sectionManager = new SectionManager();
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
        /// Summary: Retrieves active sections using SectionManager, binds them to the ListView, and displays a message if no sections are found.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Replaced direct SectionAccessor usage with SectionManager.
        /// </Summary>
        /// </summary>
        private void LoadSections()
        {
            try
            {
                List<SectionRequest> sections = _sectionManager.SelectSections();

                lvSections.ItemsSource = sections;

                if (sections.Count == 0)
                {
                    MessageBox.Show(
                        "No sections were found.\nCreate a section first, then come back here.",
                        "No Sections",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while loading sections.\n" + ex.Message,
                    "Section List",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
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
                    "Please select a section first.\nThen click Edit Selected.",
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
                "No previous page to return to.\nPlease use the main navigation.",
                "Return",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}