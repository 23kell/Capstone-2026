using Azure.Core;
using DataDomain;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Authentication;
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
    /// Created: 2026-02-12
    /// Summary: A page to display all course
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 2026-01-30
    /// What Was Changed: broke into smaller methods
    /// </summary>
    public partial class ViewAllCourses : Page
    {
        private List<Course> _courses;
        private CourseManager _courseManager;
        private ObservableCollection<Course> _coursesObservable;
        //private List<CourseDisplayItems> _allCourses;
        private List<Course> _filteredCourses;
        private List<string> _serviceProviderIDs;
        private string _currentUserId;

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: A method to view all courses
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-01-30
        /// What Was Changed: Moved work into separate methods
        /// </summary>
        public ViewAllCourses(string currentUserId)
        {
            _currentUserId = currentUserId;
            InitializeComponent();
            LoadCourseData();
        }


        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: A method to load the course data
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
        /// What Was Changed: got rid of DisplayItem
        /// </summary>
        private void LoadCourseData()
        {
            _courseManager = new CourseManager();
            try
            {
                _courses = _courseManager.GetAllCourses();

                _filteredCourses = _courses;

                PopulateServiceProviders();
                PopulateCourseCategories();
                DisplayData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                   $"Error:\n\n{ex.Message}",
                   "Course List Not Found",
                   MessageBoxButton.OK,
                   MessageBoxImage.Error);

                if (this.NavigationService.CanGoBack)
                {
                    this.NavigationService.GoBack();
                }
            }

            if (_courses.Count <= 0)
            {
                MessageBox.Show("No Courses Found");
                return;
            }

            txtSearchCourses.Focus();

            // got rid of DisplayItem
            //_allCourses = _courses.Select(c => new CourseDisplayItems
            //{
            //    CourseID = c.CourseID,
            //    ServiceProviderID = c.ServiceProviderID,
            //    CourseName = c.CourseName,
            //    CourseCategory = c.CourseCategory,
            //    CourseCredits = c.CourseCredits,
            //    CourseDescription = c.CourseDescription,
            //    CourseSyllabus = c.CourseSyllabus
            //}).ToList();
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-30
        /// Summary: A method to display all of the course data
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
        /// What Was Changed: Moved column removal to new method
        /// </summary>
        public void DisplayData()
        {
            grdCourseData.ItemsSource = _filteredCourses;

            DataContext = new Course();
        }


        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-22
        /// Summary: Populates the combo box with the service provider IDs
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
        /// What Was Changed: Initial Creation
        /// </summary>
        private void PopulateServiceProviders()
        {

            var serviceProviderIDs = _courses.Select(c => c.ServiceProviderID).Distinct().ToList();

            // convert to provider name or company?

            cmbServiceProviderFilter.Items.Clear();
            cmbServiceProviderFilter.Items.Add(new ComboBoxItem
            { Content = "All Service Providers", IsSelected = true });
            foreach (var serviceProvider in serviceProviderIDs)
            {
                cmbServiceProviderFilter.Items.Add(new ComboBoxItem { Content = serviceProvider });
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-22
        /// Summary: Populates the combo box with the course categories
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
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
        /// Created: 2026-02-22
        /// Summary: Applies the selected filters for the list of courses
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
        /// What Was Changed: changed _filteredCourses to _courses so using original list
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

            // Service Provider ID filter
            if (cmbServiceProviderFilter.SelectedIndex > 0)
            {
                string serviceProviderID = ((ComboBoxItem)cmbServiceProviderFilter.SelectedItem).Content.ToString();
                _filteredCourses = _courses.Where(c => c.ServiceProviderID == serviceProviderID).ToList();
            }

            // Course Category Filter
            if (cmbCourseCategoryFilter.SelectedIndex > 0)
            {
                string category = ((ComboBoxItem)cmbCourseCategoryFilter.SelectedItem).Content.ToString();
                _filteredCourses = _courses.Where(c => c.CourseCategory == category).ToList();
            }

            // Status Filter
            if (cmbStatusFilter.SelectedIndex > 0)
            {
                string status = ((ComboBoxItem)cmbStatusFilter.SelectedItem).Content.ToString();
                bool activeFilter = status == "Active Only";
                _filteredCourses = _courses.Where(p => p.Active == activeFilter).ToList();
            }

            DisplayData();

            if (grdCourseData.IsLoaded)
            {
                StyleDataGrid();
            }
        }



        // ==================== EVENT HANDLERS ====================


        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-22
        /// Summary: Handles selection changes in course category drop down controls
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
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
        /// Created: 2026-01-26
        /// Summary: A method to capture a button clicking to add new course
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-09
        /// What Was Changed: Hide button since struggling with navigation
        /// </summary>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Check authentication
            if (_currentUserId == null)
            {
                MessageBox.Show(
                    "Please log in to add a new course.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }
            NavigationService?.Navigate(new AddACourse(_currentUserId));
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-12
        /// Summary: A method to capture a double click and direct to the details of selected course
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Initial Creation
        /// </summary>
        private void GrdCourseData_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // MessageBox.Show("Double clicked: " + sender + "\n\n" + grdCourseData.SelectedItem.ToString());

            if (grdCourseData.SelectedItems.Count > 0)
            {
                var course = (Course)grdCourseData.SelectedItems[0];
                NavigationService.Navigate(new ViewCourseDetails(_currentUserId, course));
            }


        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-22
        /// Summary: Handles selection changes in Service Provider ID drop down controls
        /// 
        ///         NEED TO CHANGE TO PROVIDER NAME OR COMPANY
        ///         
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
        /// What Was Changed: Initial Creation
        /// </summary>
        private void cmbServiceProviderFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_courses != null)
            {
                ApplyFilters();
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-22
        /// Summary: Handles selection changes in Active/Inactive drop down controls
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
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
        /// Created: 2026-02-22
        /// Summary: Clears the filters and resests the combo boxes
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            //reset search text
            txtSearchCourses.Text = "Search";

            // reset filter combo boxes
            cmbServiceProviderFilter.SelectedIndex = 0;
            cmbCourseCategoryFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndex = 0;

            // Need to refresh the list
            LoadCourseData();
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-22
        /// Summary: Handles the user pressing enter to search by keyword
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
        /// What Was Changed: Initial Creation
        /// </summary>
        //private void txtSearchCourses_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.Key == Key.Enter)
        //    {
        //        ApplyFilters();
        //    }
        //}

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-22
        /// Summary: A method to handle the search button
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
        /// What Was Changed: Initial Creation 
        /// </summary>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-25
        /// Summary: A method that waits until the grid is loaded to style the data
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-25
        /// What Was Changed: Initial Creation
        /// </summary>
        private void grdCourseData_Loaded(object sender, RoutedEventArgs e)
        {
            StyleDataGrid();
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-25
        /// Summary: A method to style the data grid
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-25
        /// What Was Changed: Initial Creation
        /// </summary>
        public void StyleDataGrid()
        {
            if (grdCourseData.Columns.Count > 5)
            {
                grdCourseData.Columns.RemoveAt(9);
                grdCourseData.Columns.RemoveAt(8);
                grdCourseData.Columns.RemoveAt(7);
                grdCourseData.Columns.RemoveAt(1);
                grdCourseData.Columns.RemoveAt(0);
            }

            grdCourseData.Columns[0].Header = "Name";
            grdCourseData.Columns[1].Header = "Category";
            grdCourseData.Columns[2].Header = "Credits";
            grdCourseData.Columns[3].Header = "Description";
            grdCourseData.Columns[4].Header = "Syllabus";

        }

    }
}



    // =========== OBSOLETE =========
    ///// <summary>
    ///// Creator: Cameron Bredberg
    ///// Created: 2026-02-04
    ///// Summary: A public class of displayable course items
    ///// Last Updated By: Cameron Bredberg
    ///// Last Updated: 2026-02-22
    ///// What Was Changed: Got rid of this
    ///// </summary>
    //public class CourseDisplayItems()
    //{
    //    public int CourseID { get; set; }
    //    public string ServiceProviderID { get; set; }
    //    public string CourseName { get; set; }
    //    public string CourseCategory { get; set; }
    //    public int CourseCredits { get; set; }
    //    public string CourseDescription { get; set; }
    //    public string CourseSyllabus { get; set; }
    //}
