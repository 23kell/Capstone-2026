using Azure.Core;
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
    /// Created: 2026-02-12
    /// Summary: A page to display details of selected course
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 2026-02-19
    /// What Was Changed: added user ID string
    /// </summary>
    public partial class ViewCourseDetails : Page
    {
        private CourseVM _course;
        private CourseVM _editedCourse = new CourseVM();
        private ICourseManager _courseManager;
        private IServiceProviderManager _serviceProviderManager;
        private string _currentUserId;
        private List<ServiceProvider> _serviceProviders;

        /// <summary>
        ///// Creator: Cameron Bredberg
        ///// Created: 2026-01-30
        ///// Summary: A display class for course items
        ///// Last Updated By: Cameron Bredberg
        ///// Last Updated: 2026-02-20
        ///// What Was Changed: Added de/reactivate button content
        /// </summary>
        public ViewCourseDetails(string currentUserId, CourseVM course)
        {
            _courseManager = new CourseManager();
            _serviceProviderManager = new ServiceProviderManager();
            _currentUserId = currentUserId;
            _course = course;
            InitializeComponent();

            // txtCourseID.Text = _course.CourseID.ToString();
            txtCourseName.Text = _course.CourseName;
            txtCourseCategory.Text = _course.CourseCategory;
            txtCourseDescription.Text = _course.CourseDescription;
            txtCourseSyllabus.Text = _course.CourseSyllabus;
            txtCourseCredits.Text = _course.CourseCredits.ToString();
            txtDateCreated.Text = _course.CreatedAt.ToString();
            txtDateUpdated.Text = _course.UpdatedAt.ToString();
            txtActive.Text = _course.Active ? "Active" : "Inactive";
            PopulateOrganizationDropDown();

            btnDeactivate.Content = _course.Active ? "Deactivate" : "Reactivate";

        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-30
        /// Summary: A method to go back to the previous page
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-19
        /// What Was Changed: Changed "Button" to "btnBack"
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
            {
                this.NavigationService.GoBack();
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-17
        /// Summary: A method to edit the current course
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-17
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            // helper method
            ToggleFieldsForEditMode();

        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-17
        /// Summary: A method to deactivate/activate the current course
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-17
        /// What Was Changed: Initial creation        
        /// </summary>
        private void btnDeactivate_Click(object sender, RoutedEventArgs e)
        {
            if (_courseManager == null)
            {
                MessageBox.Show("_courseManager is null");
                return;
            }

            if (_course != null && _course.Active == true)
            {
                try
                {
                    if (_courseManager.DeactivateCourseByID(_course.CourseID))
                    {
                        MessageBox.Show("Course: " + _course.CourseName + " deactivated.");
                        NavigationService.Navigate(new ViewAllCourses(_currentUserId));
                    }
                }
                catch (Exception ex)
                {
                    throw new ApplicationException("Unable to deactivate course: " + _course.CourseName, ex);
                }
                return;
            }
            else if (_course != null)
            {
                try
                {
                    if (_courseManager.ReactivateCourseByID(_course.CourseID))
                    {
                        MessageBox.Show("Course: " + _course.CourseName + " reactivated.");
                        NavigationService.Navigate(new ViewAllCourses(_currentUserId));
                    }
                }
                catch (Exception ex)
                {
                    throw new ApplicationException("Unable to reactivate course: " + _course.CourseName, ex);
                }
                return;
            }
        } // end deactivate

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-25
        /// Summary: A method to change the form to/from edit mode
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-26
        /// What Was Changed: Changed Description and Sullabus to TextBox inputs        
        /// </summary>
        public void ToggleFieldsForEditMode()
        {
            txtCourseName.IsReadOnly = !txtCourseName.IsReadOnly;
            txtCourseCategory.IsReadOnly = !txtCourseCategory.IsReadOnly;
            txtCourseCredits.IsReadOnly = !txtCourseCredits.IsReadOnly;


            // toggle course input vs display
            txtInputCourseDescription.Text = txtCourseDescription.Text;
            txtInputCourseDescription.Visibility =
                txtInputCourseDescription.Visibility == Visibility.Visible
                    ? Visibility.Hidden : Visibility.Visible;

            txtCourseDescription.Visibility =
                txtCourseDescription.Visibility == Visibility.Hidden
                    ? Visibility.Visible : Visibility.Hidden;

            txtInputCourseSyllabus.Text = txtCourseSyllabus.Text;
            txtInputCourseSyllabus.Visibility =
                txtInputCourseSyllabus.Visibility == Visibility.Visible
                    ? Visibility.Hidden : Visibility.Visible;

            txtCourseSyllabus.Visibility =
                txtCourseSyllabus.Visibility == Visibility.Hidden
                    ? Visibility.Visible : Visibility.Hidden;

            // Toggle btnDeactivate visibility
            btnDeactivate.Visibility =
                btnDeactivate.Visibility == Visibility.Visible
                    ? Visibility.Hidden
                    : Visibility.Visible;

            // Toggle btnSave visibility
            btnSave.Visibility =
                btnSave.Visibility == Visibility.Visible
                    ? Visibility.Hidden
                    : Visibility.Visible;

            // Toggle btnEdit content
            btnEdit.Content =
                btnEdit.Content.ToString() == "Edit"
                    ? "Cancel"
                    : "Edit";

            // focus on Course Name when switching to Edit mode
            if (btnEdit.Content.ToString() == "Cancel")
            {
                txtCourseName.Focus();
            }

        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-25
        /// Summary: A method to validate input from the form
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-25
        /// What Was Changed: Initial Creation  
        /// </summary>
        public void ValidateEdits()
        {
            if (String.IsNullOrWhiteSpace(txtCourseCredits.Text))
            {
                _editedCourse.CourseCredits = 0;
                MessageBox.Show("Course credits set to zero.");
            }
            else
            {
                try
                {
                    _editedCourse.CourseCredits = Int32.Parse(txtCourseCredits.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Course credits must be an integer\n\n" + ex.Message);
                    return;
                }
            }

            if (String.IsNullOrWhiteSpace(_editedCourse.CourseName))
            {
                MessageBox.Show("Course name cannot be empty");
                return;
            }

            if (String.IsNullOrWhiteSpace(_editedCourse.CourseDescription))
            {
                MessageBox.Show("Course description cannot be empty");
                return;
            }

            if (String.IsNullOrWhiteSpace(_editedCourse.CourseSyllabus))
            {
                MessageBox.Show("Course syllabus cannot be empty");
                return;
            }
        }

        private void PopulateOrganizationDropDown()
        {
            try
            {
                // returns ordered by organization name
                _serviceProviders = _serviceProviderManager.GetAllServiceProviders();
            }
            catch (Exception)
            {
                cmbOrganization.Items.Clear();
                cmbOrganization.Items.Add(new ComboBoxItem
                { Content = "Unable to load organizations", IsSelected = true });
                return;
            }

            cmbOrganization.Items.Clear();
            foreach (var sp in _serviceProviders)
            {
                var item = new ComboBoxItem { Content = sp.OrganizationName };
                cmbOrganization.Items.Add(item);

                if (sp.OrganizationName == _course.Organization)
                {
                    // have ot add an actual combobox item, not string
                    cmbOrganization.SelectedItem = item;
                }
            }

            // // select the appropriate organization
            //cmbOrganization.SelectedItem = _serviceProviders.FirstOrDefault(p => p.OrganizationName == _course.Organization);

        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-25
        /// Summary: A method to save changes
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-04-03
        /// What Was Changed: Capture provider id and organization from SelectedItem
        ///     from the TextBox
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            _editedCourse.CourseID = _course.CourseID;

            if (cmbOrganization.SelectedItem != null)
            {
                _editedCourse.Organization = cmbOrganization.SelectedItem.ToString();
            }
            if (cmbOrganization.SelectedItem != null)
            {
                _editedCourse.ServiceProviderID = _serviceProviders.FirstOrDefault(p => p.OrganizationName == _course.Organization).ProviderID;
            }

            _editedCourse.CourseName = txtCourseName.Text.Trim();
            _editedCourse.CourseCategory = txtCourseCategory.Text.Trim();
            // credits assigned in validation?
            _editedCourse.CourseDescription = txtInputCourseDescription.Text.Trim();
            _editedCourse.CourseSyllabus = txtInputCourseSyllabus.Text.Trim();
            _editedCourse.CreatedAt = _course.CreatedAt;


            ValidateEdits();
            try
            {
                if (_courseManager.UpdateCourseByID(_course, _editedCourse))
                {
                    MessageBox.Show("Course " + _editedCourse.CourseName + " updated.");
                    NavigationService.Navigate(new ViewAllCourses(_currentUserId));
                }
                else
                {
                    MessageBox.Show("Unable to update course.");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }


        }

        private void cmbOrganization_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
