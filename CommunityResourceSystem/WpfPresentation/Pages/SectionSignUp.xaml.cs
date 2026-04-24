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
    /// Creator: Abraham Kidane
    /// Created: 04/14/2026
    /// Summary: Code-behind for SectionSignUp that loads available sections for Education Seekers, allows signing up for a selected section, and supports navigation back to the user's signed-up sections page.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 04/14/2026
    /// What Was Changed: Removed cancel functionality, updated wording from "class" to "section", and fixed navigation.
    /// </summary>
    public partial class SectionSignUp : Page
    {
        private readonly ISectionManager _sectionManager;
        private readonly UserVM _accessToken;
        private readonly ICourseManager _courseManager;
        private List<Course> _courses;

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Initializes the section sign-up page, creates the section manager, and stores the current user's access token.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added constructor documentation.
        /// </summary>
        public SectionSignUp(UserVM accessToken)
        {
            InitializeComponent();
            _sectionManager = new SectionManager();
            _accessToken = accessToken;
            _courseManager = new CourseManager();
            _courses = new List<Course>();
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Event handler that runs when the page loads and retrieves all available sections.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadSections();
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Loads all available sections from the manager and binds them to the ListView.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private void LoadSections()
        {
            try
            {
                List<SectionRequest> sections = _sectionManager.SelectSections();
                _courses = _courseManager.GetAllCourses();
                lvSections.ItemsSource = sections;

                if (sections == null || sections.Count == 0)
                {
                    MessageBox.Show(
                        "No sections were found.",
                        "Section Sign Up",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while loading sections.\n" + ex.Message,
                    "Section Sign Up",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Retrieves the selected section from the ListView and ensures a selection has been made.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private SectionRequest GetSelectedSection()
        {
            SectionRequest selected = lvSections.SelectedItem as SectionRequest;

            if (object.Equals(selected, null))
            {
                MessageBox.Show(
                    "Please select a section first.",
                    "Section Sign Up",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }

            return selected;
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Retrieves the current user's ID from the access token and ensures the user is logged in.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private string GetCurrentUserId()
        {
            if (_accessToken == null || string.IsNullOrWhiteSpace(_accessToken.UserID))
            {
                MessageBox.Show(
                    "Please log in before signing up for sections.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return null;
            }

            return _accessToken.UserID;
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Handles the sign-up button click, signs the user up for the selected section, and displays the result.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private void BtnSignUp_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SectionRequest selected = GetSelectedSection();
                if (object.Equals(selected, null))
                {
                    return;
                }

                string userId = GetCurrentUserId();
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return;
                }

                int rowsAffected = _sectionManager.SignUpUserForSection(selected.SectionId, userId);

                if (rowsAffected > 0)
                {
                    MessageBox.Show(
                        "You have successfully signed up for the section.",
                        "Section Sign Up",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(
                        "The section sign-up was not completed.",
                        "Section Sign Up",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while signing up for the section.\n" + ex.Message,
                    "Section Sign Up",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Navigates the user back to the MySignedUpSectionsPage.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private void BtnReturn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService?.Navigate(new MySignedUpSectionsPage(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to return to your sections page.\n" + ex.Message,
                    "Navigation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Handles section selection changes, enabling or disabling the sign-up button depending on whether the user is already signed up.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private void lvSections_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                SectionRequest selected = lvSections.SelectedItem as SectionRequest;

                if (object.Equals(selected, null))
                {
                    btnSignUp.IsEnabled = false;
                    btnSignUp.Content = "Sign Up";
                    return;
                }

                string userId = GetCurrentUserId();

                if (string.IsNullOrWhiteSpace(userId))
                {
                    btnSignUp.IsEnabled = false;
                    btnSignUp.Content = "Sign Up";
                    return;
                }

                bool alreadySignedUp = _sectionManager.IsUserSignedUpForSection(selected.SectionId, userId);

                if (alreadySignedUp)
                {
                    btnSignUp.IsEnabled = false;
                    btnSignUp.Content = "Already Signed Up";
                }
                else
                {
                    btnSignUp.IsEnabled = true;
                    btnSignUp.Content = "Sign Up";
                }
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;

                if (ex.InnerException != null)
                {
                    errorMessage += "\n\nInner Error: " + ex.InnerException.Message;
                }

                MessageBox.Show(
                    "An error occurred while signing up for the section.\n" + errorMessage,
                    "Section Sign Up",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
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

                textBlock.Text = course != null ? course.CourseName : "Unknown Course";
            }
        }
    }
}