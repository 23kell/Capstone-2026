using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Linq;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Abraham Kidane
    /// Created: 04/08/2026
    /// Summary: Code-behind for MySignedUpSectionsPage that loads the current user's signed-up sections, supports canceling a sign-up, and allows navigation to the browse classes page.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 04/08/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class MySignedUpSectionsPage : Page
    {
        private readonly ISectionManager _sectionManager;
        private readonly UserVM _accessToken;
        private readonly ICourseManager _courseManager;
        private List<Course> _courses;

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Initializes the page, sets up the SectionManager, and stores the current user's access token.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added constructor documentation.
        /// </summary>
        public MySignedUpSectionsPage(UserVM accessToken)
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
        /// Summary: Event handler that runs when the page loads and triggers loading of the user's signed-up sections.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadSignedUpSections();
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Retrieves the current user's ID from the access token. Displays a message if the user is not logged in.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private string GetCurrentUserId()
        {
            if (_accessToken == null || string.IsNullOrWhiteSpace(_accessToken.UserID))
            {
                MessageBox.Show(
                    "Please log in before managing your classes.",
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
        /// Summary: Loads the list of sections the current user is signed up for and binds them to the ListView.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private void LoadSignedUpSections()
        {
            try
            {
                string userId = GetCurrentUserId();

                if (string.IsNullOrWhiteSpace(userId))
                {
                    return;
                }
                _courses = _courseManager.GetAllCourses();
                List<SectionRequest> sections = _sectionManager.GetSignedUpSectionsForUser(userId);
                lvSignedUpSections.ItemsSource = sections;

                if (sections == null || sections.Count == 0)
                {
                    MessageBox.Show(
                        "You are not currently signed up for any classes.",
                        "My Classes",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while loading your signed-up classes.\n" + ex.Message,
                    "My Classes",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Retrieves the currently selected section from the ListView and ensures a selection was made.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private SectionRequest GetSelectedSection()
        {
            SectionRequest selected = lvSignedUpSections.SelectedItem as SectionRequest;

            if (object.Equals(selected, null))
            {
                MessageBox.Show(
                    "Please select a class first.",
                    "My Classes",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }

            return selected;
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Navigates the user to the section sign-up page to browse available classes.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private void BtnBrowseClasses_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new SectionSignUp(_accessToken));
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Cancels the user's sign-up for the selected section and refreshes the list.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
        /// </summary>
        private void BtnCancelSignUp_Click(object sender, RoutedEventArgs e)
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

                int rowsAffected = _sectionManager.CancelUserFromSection(selected.SectionId, userId);

                if (rowsAffected > 0)
                {
                    MessageBox.Show(
                        "You have successfully cancelled your class sign-up.",
                        "Cancel Sign-Up",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    LoadSignedUpSections();
                }
                else
                {
                    MessageBox.Show(
                        "Your class sign-up was not cancelled.",
                        "Cancel Sign-Up",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred while cancelling your class sign-up.\n" + ex.Message,
                    "Cancel Sign-Up",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Navigates back to the previous page if possible, otherwise displays a message.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added method documentation.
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