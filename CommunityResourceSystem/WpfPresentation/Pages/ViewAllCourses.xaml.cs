using Azure.Core;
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
        private List<CourseDisplayItems> _allCourses;
        private string _currentUserId;

        public IEnumerable<Course> Courses => _coursesObservable;
        public string CurrentUserId
        {
            set { _currentUserId = value; }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: A method to view all courses
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-01-30
        /// What Was Changed: Moved work into separate methods
        /// </summary>
        public ViewAllCourses()
        {
            InitializeComponent();
            LoadCourseData();
            DisplayData();
        }


        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: A method to load the course data
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-01-30
        /// What Was Changed: Added check if no courses to display
        /// </summary>
        private void LoadCourseData()
        {
            _courseManager = new CourseManager();
            try
            {
                _courses = _courseManager.GetAllCourses();

            }
            catch (Exception ex)
            {
                throw;
                //throw new ApplicationException(MessageBox);
            }

            if (_courses.Count <= 0)
            {
                MessageBox.Show("No Courses Found");
                return;
            }

            _allCourses = _courses.Select(c => new CourseDisplayItems
            {
                CourseID = c.CourseID,
                ServiceProviderID = c.ServiceProviderID,
                CourseName = c.CourseName,
                CourseCategory = c.CourseCategory,
                CourseCredits = c.CourseCredits,
                CourseDescription = c.CourseDescription,
                CourseSyllabus = c.CourseSyllabus
            }).ToList();
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-30
        /// Summary: A method to display all of the course data
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-01-30
        /// What Was Changed: Inital creation
        /// </summary>
        public void DisplayData()
        {
            grdCourseData.ItemsSource = _allCourses;
            DataContext = new CourseDisplayItems();
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: A method to capture a button clicking to add new course
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-09
        /// What Was Changed: Hid button since struggling with navigation
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GrdCourseData_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // MessageBox.Show("Double clicked: " + sender + "\n\n" + grdCourseData.SelectedItem.ToString());

            if (grdCourseData.SelectedItems.Count > 0)
            {
                var course = (CourseDisplayItems)grdCourseData.SelectedItems[0];
                var fullCourse = _courses.First(c => c.CourseID == course.CourseID);
                NavigationService.Navigate(new ViewCourseDetails(fullCourse));
            }
            
            
        }
    }

    /// <summary>
    /// Creator: Cameron Bredberg
    /// Created: 2026-02-04
    /// Summary: A public class of displayable course items
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 2026-02-04
    /// What Was Changed: Initial Creation
    /// </summary>
    public class CourseDisplayItems()
    {
        public int CourseID { get; set; }
        public string ServiceProviderID { get; set; }
        public string CourseName { get; set; }
        public string CourseCategory { get; set; }
        public int CourseCredits { get; set; }
        public string CourseDescription { get; set; }
        public string CourseSyllabus { get; set; }
    }
}
