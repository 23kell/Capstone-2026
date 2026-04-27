using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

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
        ICourseManager _courseManager;
        List<Course> _courses;
        List<SectionRequest> _sections;
        List<SectionRequest> _filteredSections;
        string _placeholderSearchText;
        bool _loading;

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
            _loading = true;
            InitializeComponent();
            _sectionManager = new SectionManager();
            _courseManager = new CourseManager();
            _courses = new List<Course>();
            _sections = new List<SectionRequest>();
            _filteredSections = new List<SectionRequest>();
            _placeholderSearchText = txtSearch.Text;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Populates the _courses list for course filtering
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void LoadCourses()
        {
            try
            {
                _courses = _courseManager.GetAllCourses();
                PopulateCourseFilter();
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    MessageBox.Show(ex.Message + "\n\n" + ex.InnerException.Message);
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Populates the course filter box with items from the _courses list
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void PopulateCourseFilter()
        {
            foreach (var course in _courses)
            {
                cmbCourseFilter.Items.Add(course.CourseName);
            }
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Handles the page Loaded event by calling LoadSections to populate the ListView.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Added call to FilterSections
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {

            LoadSections();
            LoadCourses();
            FilterSections();
            _loading = false;
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Retrieves active sections using SectionManager, binds them to the ListView, and displays a message if no sections are found.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Replaced direct SectionAccessor usage with SectionManager.
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Changed sections variable to a class level one to enable filtering
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Moved displaying sections to its own method
        /// </summary>
        private void LoadSections()
        {
            try
            {
                _sections = _sectionManager.SelectSections();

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
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Changes _filteredSections based on the chosen filters
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void FilterSections()
        {
            _filteredSections = new List<SectionRequest>();
            Course? courseFilter = cmbCourseFilter.SelectedIndex == 0 ? null : _courses[cmbCourseFilter.SelectedIndex - 1];
            string searchText = txtSearch.Text.Equals(_placeholderSearchText) ? "" : txtSearch.Text;
            bool ascending = cmbSortOrder.SelectedIndex == 0;
            _filteredSections = _sectionManager.FilterAndSortSections(_sections, courseFilter, searchText, ascending);
            DisplaySections();
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Refactored from LoadSections. Loads the items currently in _filteredSections
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void DisplaySections()
        {
            lvSections.ItemsSource = _filteredSections;

            if (lvSections.Items.Count == 0)
            {
                MessageBox.Show(
                    "No sections were found.\nTry changing filters or creating a new section.",
                    "No Sections",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Validates that a section is selected in the ListView and navigates to CreateSectionPage to edit the selected section.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/14/2026
        /// What Was Changed: Now navigates to detail view instead of editing
        /// </summary>
        private void BtnEditSelected_Click(object sender, RoutedEventArgs e)
        {
            SectionRequest selected = lvSections.SelectedItem as SectionRequest;

            if (object.Equals(selected, null))
            {
                MessageBox.Show(
                    "Please select a section first.\nThen click View Selected.",
                    "No Selection",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            NavigationService?.Navigate(new ViewSection(selected));
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Navigates back to the previous page when possible; otherwise displays a message indicating there is no navigation history.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/14/2026
        /// What Was Changed: Previous implementation could cause infinite loops, so now just sends user to Hub page
        /// </summary>
        private void BtnReturn_Click(object sender, RoutedEventArgs e)
        {
                NavigationService.Navigate(new ClassProvidersHubPage());
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Filters list when search button is clicked
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            FilterSections();
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Clears placeholder text when user focuses
        ///          on the searchbar. Logic stolen from the Service Provider List page
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            // Clear placeholder text when user clicks in search box
            if (txtSearch.Text == _placeholderSearchText)
            {
                txtSearch.Text = "";
                txtSearch.Foreground = new SolidColorBrush(Colors.Black);
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Restores placeholder text if the searchbar is empty
        ///          when user clicks away. Logic stolen from the Service Provider List page
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void txtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            // Restore placeholder text if search box is empty
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = _placeholderSearchText;
                txtSearch.Foreground = new SolidColorBrush(Colors.Gray);
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Clears filters and applies default filters (which shows all sections)
        ///          when the button is clicked
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            txtSearch_LostFocus(sender, e);
            cmbSortOrder.SelectedIndex = 0;
            cmbCourseFilter.SelectedIndex = 0;

            FilterSections();
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Automatically applies all filters when course filter is changed
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void cmbCourseFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_loading)
            {
                FilterSections();
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Automatically applies all filters when sort order is changed
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void cmbSortOrder_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_loading)
            {
                FilterSections();
            }
        }
        private void CourseNameTextBlock_Loaded(object sender, RoutedEventArgs e)
        {
            TextBlock textBlock = sender as TextBlock;

            if (textBlock == null)
            {
                return;
            }

            if (int.TryParse(textBlock.Text, out int courseId))
            {
                Course course = _courses.FirstOrDefault(c => c.CourseID == courseId);

                if (course != null)
                {
                    textBlock.Text = course.CourseName;
                }
                else
                {
                    textBlock.Text = "Unknown Course";
                }
            }
        }
    }
}