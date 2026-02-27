using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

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
        private string _currentUserID;
        private Course _course;

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: Sets the user id and initialized the page
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-19
        /// What Was Changed: added Course curse = null
        /// </summary>
        public AddACourse(string userID)
        {
            _currentUserID = userID;
            _courseManager = new CourseManager();
            _seviceProviderManager = new ServiceProviderManager();
            InitializeComponent();
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-17
        /// Summary: Sets the user id, course to be edited and initializes the page
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-17
        /// What Was Changed: Initial Creation
        /// </summary>
        public AddACourse(string userID, Course course)
        {
            _course = course;
            _currentUserID = userID;
            _courseManager = new CourseManager();
            _seviceProviderManager = new ServiceProviderManager();

            InitializeComponent();
        }


        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-29
        /// Summary: This method takes in bew course information and tries to add a new course.
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-04
        /// What Was Changed: Moved validate input to it's own method
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            Course course = new Course();
            _courseManager = new CourseManager();
            _seviceProviderManager = new ServiceProviderManager();
            List<ServiceProvider> _serviceProviders;

            if (string.IsNullOrWhiteSpace(_currentUserID))
            {
                MessageBox.Show(
                    $"Error:\n\n User ID Not Found",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            // get service provider IDs needs to be changes
            try
            {
                //MessageBox.Show(_currentUserID);
                _serviceProviders = _seviceProviderManager.GetServiceProvidersByUserId(_currentUserID);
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

            course.CourseName = txtCourseName.Text.Trim();
            course.CourseCategory = txtCourseCategory.Text.Trim();
            course.CourseDescription = txtCourseDescription.Text.Trim();
            course.CourseSyllabus = txtCourseSyllabus.Text.Trim();

            ValidateInput(course);

            try
            {
                if (_courseManager.AddNewCourse(course))
                {
                    MessageBox.Show("Course Added.");
                    NavigationService.Navigate(new ViewAllCourses(_currentUserID));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-17
        /// Summary: This method loads the information of the course to be updated
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-17
        /// What Was Changed: Initial creation
        /// </summary>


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
        } // end validateInput


        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-17
        /// Summary: This method takes the use back to the previous page if it can. 
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-20
        /// What Was Changed: added back navigation
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
            {
                this.NavigationService.GoBack();
            }
        }

        // have provider ID passed in instead of UserID
    }
}
