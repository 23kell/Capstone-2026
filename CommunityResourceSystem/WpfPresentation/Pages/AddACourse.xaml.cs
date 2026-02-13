using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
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

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Cameron Bredberg
    /// Created: 2026-01-26
    /// Summary: Interaction logic for AddACourse.xaml
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 2026-02-12
    /// What Was Changed: Added comments
    /// </summary>
    public partial class AddACourse : Page
    {
        private ICourseManager _courseManager;
        private IServiceProviderManager _seviceProviderManager;
        private string _userID;

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-04
        /// Summary: Set's the user ID to the current user id
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-04
        /// What Was Changed: Initial Creation
        /// </summary>
        public string CurrentUserId
        {
            set { _userID = value; }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: Sets the user id and initialized the page
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Set userID to userID
        /// </summary>
        /// <param name="userID"></param>
        public AddACourse(string userID)
        {
             _userID = userID;
            InitializeComponent();
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-29
        /// Summary: Focused the mouse on the Course Name text box when the page loads
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added comments
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            txtCourseName.Focus();
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-29
        /// Summary: This method takes in bew course information and tries to add a new course.
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-04
        /// What Was Changed: Moved validate input to it's own method
        /// </summary>
        /// 
        private void btnSubmit_Click_1(object sender, RoutedEventArgs e)
        {
            Course course = new Course();
            _courseManager = new CourseManager();
            _seviceProviderManager = new ServiceProviderManager();
            List<ServiceProvider> _serviceProviders;

            if(string.IsNullOrWhiteSpace(_userID))
            {
                MessageBox.Show(
                    $"Error:\n\n User ID Not Found",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }
            // get service provider IDs
            try
            {
                //MessageBox.Show(_userID);
                _serviceProviders =  _seviceProviderManager.GetServiceProvidersByUserId(_userID);
                course.ServiceProviderID = _serviceProviders[0].ProviderID;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error:\n\n{ex.Message}",
                    "Provider Not Found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                if (this.NavigationService.CanGoBack)
                {
                    this.NavigationService.GoBack();
                }
            }
            
            course.CourseName = txtCourseName.Text;
            course.CourseCategory = txtCourseCategory.Text;
            course.CourseDescription = txtCourseDescription.Text;
            course.CourseSyllabus = txtCourseSyllabus.Text;

            ValidateInput(course);

            try
            {
                if (_courseManager.AddNewCourse(course))
                {
                    MessageBox.Show("Course Added.");
                    NavigationService.Navigate(new ViewAllCourses());
                    //(new ViewAllCourses());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-04
        /// Summary: This method validates the input for a course
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-04
        /// What Was Changed: Initial creation
        /// </summary>
        private void ValidateInput(Course course)
        {
            if (String.IsNullOrWhiteSpace(txtCourseCredits.Text))
            {
                course.CourseCredits = 0;
                MessageBox.Show("Course credits set to zero.");
            }
            else
            {
                try
                {
                    course.CourseCredits = Int32.Parse(txtCourseCredits.Text);

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Course credits must be an integer\n\n" + ex.Message);
                    return;
                }
            }

            if (String.IsNullOrWhiteSpace(course.CourseName))
            {
                MessageBox.Show("Course name cannot be empty");
                return;
            }

            if (String.IsNullOrWhiteSpace(course.CourseDescription))
            {
                MessageBox.Show("Course description cannot be empty");
                return;
            }

            if (String.IsNullOrWhiteSpace(course.CourseSyllabus))
            {
                MessageBox.Show("Course syllabus cannot be empty");
                return;
            }


        }

    }
}
