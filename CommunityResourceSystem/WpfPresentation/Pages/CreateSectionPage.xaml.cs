using DataAccessLayer;
using DataDomain;
using LogicLayer;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.Win32;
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
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/11/2026
    /// Summary: Code-behind for CreateSectionPage that collects user input, calls SectionManager to insert or update a section, and navigates back after saving or returning.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 02/11/2026
    /// What Was Changed: Initial Creation
    /// </Summary>
    /// </summary>
    public partial class CreateSectionPage : Page
    {
        /**/
        private SectionRequest _sectionToEdit;
        /**/

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/11/2026
        /// Summary: Initializes the CreateSectionPage for creating a new section and loads its UI components.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/11/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public CreateSectionPage()
        {
            InitializeComponent();
        }



        // -------- Save Section --------
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/03/2026
        /// Summary: Builds a SectionRequest from the UI, then calls SectionManager to insert or update the section and returns validation errors or success feedback.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/11/2026
        /// What Was Changed: deleted redundant code and added error handling
        /// </Summary>
        /// </summary>
        private void BtnPost_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MessageBox.Show(object.Equals(_sectionToEdit, null) ? "Creating new section..." : "Updating existing section...", "Info");

                SectionRequest request = new SectionRequest();

                // text fields
                request.CourseId = Int32.Parse(txtCourseId.Text);
                request.SectionSummary = txtSectionSummary.Text;
                request.SectionDetails = txtSectionDetails.Text;

                // id logic
                if (!object.Equals(_sectionToEdit, null))
                {
                    request.SectionId = _sectionToEdit.SectionId;
                }

                request.Active = true;

                SectionAccessor accessor = new SectionAccessor();
                SectionManager manager = new SectionManager(accessor);

                string[] errors;

                if (object.Equals(_sectionToEdit, null))
                {
                    errors = manager.CreateSection(request);
                }
                else
                {
                    errors = manager.UpdateSection(request);
                }

                if (errors.Length > 0)
                {
                    MessageBox.Show(string.Join("\n", errors), "Fix These");
                    return;
                }

                MessageBox.Show("Saved.", "Success");

                if (NavigationService != null && NavigationService.CanGoBack)
                {
                    NavigationService.GoBack();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "CRASH DETAILS");
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/02/2026
        /// Summary: Navigates back to the previous page when possible; otherwise displays a message indicating there is no navigation history.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/04/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void BtnReturn_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
                return;
            }

            // Fallback if there is no back stack
            MessageBox.Show(
                "No previous page to return to.\n" +
                "Please use the main navigation.",
                "Return",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // -------- Helper --------
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/03/2026
        /// Summary: Retrieves an ImageSource from the clipboard when an image is present; otherwise returns null.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/11/2026
        /// What Was Changed: deleted but readded because sections were not saving
        /// </Summary>
        /// </summary>
        private ImageSource GetClipboardImage()
        {
            if (!Clipboard.ContainsImage())
            {
                return null;
            }

            return Clipboard.GetImage();
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/03/2026
        /// Summary: Initializes the CreateSectionPage for editing an existing section by loading the provided SectionRequest values into the UI and updating the save button text.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/08/2026
        /// What Was Changed: added update section constructor and logic to load section values into the UI
        /// </Summary>
        /// </summary>
        public CreateSectionPage(SectionRequest section)
        {
            InitializeComponent();

            _sectionToEdit = section;

            txtCourseId.Text = section.CourseId.ToString();
            txtSectionSummary.Text = section.SectionSummary;
            txtSectionDetails.Text = section.SectionDetails;

            btnSaveSection.Content = "Update Section";
        }
    }
}
