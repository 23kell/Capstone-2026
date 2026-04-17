using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/11/2026
    /// Summary: Code-behind for CreateSectionPage that collects user input, calls SectionManager to insert or update a section, and navigates back after saving or returning.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 04/03/2026
    /// What Was Changed: added Course dropdown population and selection, added validation to ensure a course is selected before saving, 
    /// </Summary>
    /// </summary>
    public partial class CreateSectionPage : Page
    {
        private readonly ISectionManager _sectionManager;
        private SectionRequest _sectionToEdit;
        private readonly ICourseManager _courseManager = new CourseManager();




        
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/11/2026
        /// Summary: Initializes a new CreateSectionPage for creating a section using the default SectionManager.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Removed direct accessor creation from the presentation layer.
        /// </Summary>
        /// </summary>
        public CreateSectionPage() : this(new SectionManager())
        {
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/28/2026
        /// Summary: Initializes a new CreateSectionPage for creating a section with an injected section manager.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public CreateSectionPage(ISectionManager sectionManager)
        {
            InitializeComponent();
            _sectionManager = sectionManager;
            LoadCourses();
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/11/2026
        /// Summary: Initializes a new CreateSectionPage for editing an existing section, loads its values into the UI, and uses the default SectionManager.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Removed direct accessor creation from the presentation layer.
        /// </Summary>
        /// </summary>
        public CreateSectionPage(SectionRequest section) : this(section, new SectionManager())
        {
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/28/2026
        /// Summary: Initializes a new CreateSectionPage for editing an existing section with an injected section manager and loads the section values into the UI.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public CreateSectionPage(SectionRequest section, ISectionManager sectionManager)
        {
            InitializeComponent();
            _sectionManager = sectionManager;
            _sectionToEdit = section;
            LoadCourses();

            txtSectionSummary.Text = section.SectionSummary;
            txtSectionDetails.Text = section.SectionDetails;

            chkMonday.IsChecked = section.Monday;
            chkTuesday.IsChecked = section.Tuesday;
            chkWednesday.IsChecked = section.Wednesday;
            chkThursday.IsChecked = section.Thursday;
            chkFriday.IsChecked = section.Friday;

            cboCourses.SelectedValue = section.CourseId;

            btnSaveSection.Content = "Update Section";
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 02/11/2026
        /// Summary: Creates or updates a section by collecting UI values, sending them to SectionManager, and displaying any returned errors or success messages.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/03/2026
        /// What Was Changed:Added validation to make sure a course is selected before saving
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/14/2026
        /// What Was Changed: Previous implementation could cause infinite loops, so now just sends user to section list once done editing/creating
        /// </summary>
        private void BtnPost_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MessageBox.Show(
                    object.Equals(_sectionToEdit, null) ? "Creating new section..." : "Updating existing section...",
                    "Info");

                SectionRequest request = new SectionRequest();

                if (!object.Equals(_sectionToEdit, null))
                {
                    request.SectionId = _sectionToEdit.SectionId;
                }

                
                if (cboCourses.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Please select a course for the section.",
                        "Course Required",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                
                request.CourseId = (int)cboCourses.SelectedValue;
               
                //
                if (!object.Equals(_sectionToEdit, null))
                {
                    request.SectionId = _sectionToEdit.SectionId;
                }
                request.CourseId = (int)cboCourses.SelectedValue;

                request.SectionSummary = txtSectionSummary.Text;
                request.SectionDetails = txtSectionDetails.Text;
                request.Active = true;

                request.IsOnlineOnly = false;
                request.UserCapacity = 30;
                request.SectionStartDate = DateTime.Today;
                request.SectionEndDate = DateTime.Today.AddMonths(3);
                request.LastDayToDrop = null;

                request.Monday = chkMonday.IsChecked == true;
                request.Tuesday = chkTuesday.IsChecked == true;
                request.Wednesday = chkWednesday.IsChecked == true;
                request.Thursday = chkThursday.IsChecked == true;
                request.Friday = chkFriday.IsChecked == true;

                string[] errors;

                try
                {
                    if (object.Equals(_sectionToEdit, null))
                    {
                        errors = _sectionManager.CreateSection(request);
                    }
                    else
                    {
                        errors = _sectionManager.UpdateSection(request);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to save section.\n" + ex.Message,
                        "Section Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    return;
                }

                if (errors.Length > 0)
                {
                    MessageBox.Show(
                        string.Join("\n", errors),
                        "Fix These",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                MessageBox.Show(
                    "Section saved successfully.\nReturning to list.",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                NavigationService?.Navigate(new SectionListPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An unexpected error occurred.\n" + ex.Message,
                    "Crash Details",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 02/11/2026
        /// Summary: Returns the user to the previous page when navigation history exists.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/11/2026
        /// What Was Changed: Initial Creation
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/14/2026
        /// What Was Changed: Previous implementation could cause infinite loops, so now just sends user to the section's details
        ///                   if editing a section, or back to Hub if creating
        /// </summary>
        private void BtnReturn_Click(object sender, RoutedEventArgs e)
        {
            if (_sectionToEdit != null)
            {
                NavigationService?.Navigate(new ViewSection(_sectionToEdit));
            }
            else
            {
                NavigationService?.Navigate(new ClassProvidersHubPage());
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 04/03/2026
        /// Summary: Loads all active courses from the manager and binds them to the course ComboBox.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/03/2026
        /// What Was Changed: Creating it
        /// </Summary>

        private void LoadCourses()
        {
            try
            {
               
                var courses = _courseManager.GetAllActiveCourses();

                
                foreach (var course in courses)
                {
                    cboCourses.Items.Add(course);
                }

                
                cboCourses.DisplayMemberPath = "CourseName";
                cboCourses.SelectedValuePath = "CourseID";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load courses.\n" + ex.Message,
                    "Course Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
  }
