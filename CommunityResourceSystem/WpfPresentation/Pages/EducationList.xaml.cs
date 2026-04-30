using Azure;
using DataDomain;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Cameron Bredberg
    /// Created: 2026-03-19
    /// Summary: A page to display all course
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 2026-03-19
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class EducationList : Page
    {
        private List<CourseVM> _courses;
        private CourseManager _courseManager;
        private List<CourseVM> _filteredCourses;
        private List<string> _organizations;

        public EducationList()
        {
            InitializeComponent();
            LoadCourseData();

        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: A method to load the course data
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-19
        /// What Was Changed: Initial Creation
        /// </summary>
        private void LoadCourseData()
        {
            _courseManager = new CourseManager();
            try
            {
                _courses = _courseManager.GetAllActiveCoursesVM();

                _filteredCourses = _courses;

                if (_courses.Count <= 0)
                {
                    MessageBox.Show("No Courses Found");
                    return;
                }

                PopulateOrganizations();
                PopulateCourseCategories();
                DisplayData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                   $"Error:\n\n{ex.Message}",
                   "Education List Not Found",
                   MessageBoxButton.OK,
                   MessageBoxImage.Error);

                if (this.NavigationService.CanGoBack)
                {
                    this.NavigationService.GoBack();
                }
                return;
            }

            txtSearchCourses.Focus();
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: Populates the combo box with the organization names
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-19
        /// What Was Changed: Initial Creation
        /// </summary>
        private void PopulateOrganizations()
        {
            var organizations = _courses.Select(c => c.Organization).Distinct().ToList();

            cmbOrganizationFilter.Items.Clear();
            cmbOrganizationFilter.Items.Add(new ComboBoxItem
            { Content = "All Organizations", IsSelected = true });
            foreach (var org in organizations)
            {
                cmbOrganizationFilter.Items.Add(new ComboBoxItem { Content = org });
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: Populates the combo box with the course categories
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-19
        /// What Was Changed: Initial Creation
        /// </summary>
        private void PopulateCourseCategories()
        {
            var categories = _courses.Select(c => c.CourseCategory).Distinct().ToList();

            cmbCourseCategoryFilter.Items.Clear();
            cmbCourseCategoryFilter.Items.Add(new ComboBoxItem
            { Content = "All Course Categories", IsSelected = true });
            foreach (var category in categories)
            {
                cmbCourseCategoryFilter.Items.Add(new ComboBoxItem { Content = category });
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: A method to display all of the course data
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-19
        /// What Was Changed: Inital Creation
        /// </summary>
        public void DisplayData()
        {
            grdCourseData.ItemsSource = _filteredCourses;

            DataContext = new Course();

            // If columns are already generated, style immediately.
            if (grdCourseData.Columns.Count > 0)
            {
                StyleDataGrid();
            }
            else
            {
             /**
             * Wait until the data dris is loaded before styling it
             * += means subscribe to the event aka when Loaded happens to the lamdba expression
             * (s, e) => { } is a lambda expression taking in object s (grdCourseData)
             *  and event e (loaded) then do the method StyleDataGrid
             */
                grdCourseData.Loaded += (s, e) =>
                {
                    StyleDataGrid();
                };
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: Applies the selected filters for the list of courses
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-19
        /// What Was Changed: Initial Creation
        /// </summary>
        private void ApplyFilters()
        {
            // apply search function
            string searchText = txtSearchCourses.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchText)
                        && searchText != "search")
            {
                _filteredCourses = _courses.Where(c =>
                                    c.CourseName.ToLower().Contains(searchText) ||
                                    c.CourseCategory.ToLower().Contains(searchText) ||
                                    c.CourseDescription.ToLower().Contains(searchText) ||
                                    c.CourseSyllabus.ToLower().Contains(searchText)
                                    ).ToList();
            }

            // Organization filter
            if (cmbOrganizationFilter.SelectedIndex > 0)
            {
                string organization = ((ComboBoxItem)cmbOrganizationFilter.SelectedItem).Content.ToString();
                _filteredCourses = _courses.Where(c => c.Organization == organization).ToList();
            }

            // Course Category Filter
            if (cmbCourseCategoryFilter.SelectedIndex > 0)
            {
                string category = ((ComboBoxItem)cmbCourseCategoryFilter.SelectedItem).Content.ToString();
                _filteredCourses = _courses.Where(c => c.CourseCategory == category).ToList();
            }

            DisplayData();
        }


        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: A method to style the data grid
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-19
        /// What Was Changed: Initial Creation
        /// </summary>
        public void StyleDataGrid()
        {
            if (grdCourseData.Columns.Count > 8)
            {
                grdCourseData.Columns.RemoveAt(7);
                grdCourseData.Columns.RemoveAt(7);
                grdCourseData.Columns.RemoveAt(7);
                grdCourseData.Columns.RemoveAt(7);
                grdCourseData.Columns.RemoveAt(1);
                grdCourseData.Columns.RemoveAt(1);
            }
            /**
             *  -0 = Organization
             *  1 = ID
             *  2 = provider ID
             *  3 = name
             *  4 = category
             *  5 = credits
             *  6 = description
             *  7 = syllabus
             */

                        grdCourseData.Columns[0].Header = "Organization";
            grdCourseData.Columns[1].Header = "Course Name";
            grdCourseData.Columns[2].Header = "Category";
            grdCourseData.Columns[3].Header = "Credits";
            grdCourseData.Columns[4].Header = "Description";

        }



        // ==================== EVENT HANDLERS ====================



        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: A method to capture a double click on a grid row
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-19
        /// What Was Changed: Initial Creation
        /// </summary>
        private void grdCourseData_MouseDoubleClick(object sender, RoutedEventArgs e)
        {
            if (grdCourseData.SelectedItems.Count > 0)
            {
                var course = (CourseVM)grdCourseData.SelectedItems[0];
                NavigationService.Navigate(new EducationDetails(course));
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: A method to apply a category filter sleection
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-19
        /// What Was Changed: Initial Creation
        /// </summary>
        private void cmbCourseCategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_courses != null)
            {
                ApplyFilters();
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: A method to apply selected organization filter
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-19
        /// What Was Changed: Initial Creation
        /// </summary>
        private void cmbOrganizationFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_courses != null)
            {
                ApplyFilters();
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: A method to apply status filter
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-19
        /// What Was Changed: Initial Creation
        /// </summary>
        private void cmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_courses != null)
            {
                ApplyFilters();
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: A method to apply search input
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-19
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: A method to clear filters
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-19
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            txtSearchCourses.Text = "";
            cmbOrganizationFilter.SelectedIndex = 0;
            cmbCourseCategoryFilter.SelectedIndex = 0;

            // Refresh the list
            LoadCourseData();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Navigate back — adjust to match how other List pages return
                if (NavigationService != null && NavigationService.CanGoBack)
                {
                    NavigationService.GoBack();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
