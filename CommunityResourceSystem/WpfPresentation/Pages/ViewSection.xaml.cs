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
    /// Creator: Celeste Brammer
    /// Created: 04/10/2026
    /// Summary: Code for the ViewSection.xaml page
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 04/10/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public partial class ViewSection : Page
    {
        ISectionManager _sectionManager;
        SectionRequest _currentSection;
        ICourseManager _courseManager;
        CourseVM _sectionCourse;

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Constructor for the ViewSection page
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public ViewSection(SectionRequest section)
        {
            _sectionManager = new SectionManager();
            _courseManager = new CourseManager();
            _currentSection = section;
            _sectionCourse = new CourseVM();

            InitializeComponent();

            LoadCourse();
            ShowData();
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Sets _sectionCourse to the current section's course
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void LoadCourse()
        {
            try
            {
                _sectionCourse = _courseManager.GetCourseVMByID(_currentSection.CourseId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                _sectionCourse.CourseName = "an unknown course";
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Displays the properties of the chosen section to the page
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void ShowData()
        {
            txtHeader.Text = "Section for course " + _sectionCourse.CourseName;
            txtSectionDetails.Text = _currentSection.SectionDetails;
            txtSectionSummary.Text = _currentSection.SectionSummary;
            chkMonday.IsChecked = _currentSection.Monday;
            chkTuesday.IsChecked = _currentSection.Tuesday;
            chkWednesday.IsChecked= _currentSection.Wednesday;
            chkThursday.IsChecked= _currentSection.Thursday;
            chkFriday.IsChecked = _currentSection.Friday;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Navigates user to edit the selected section
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnEditSection_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new CreateSectionPage(_currentSection));
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Navigates user to the section list page
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnReturn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new SectionListPage());
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/17/2026
        /// Summary: Asks the user for confirmation, then deactivates the chosen section. If deactivated, sends user back to list
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private void btnDeactivate_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to deactivate this section?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result.Equals(MessageBoxResult.Yes))
            {
                try
                {
                    _sectionManager.DeactivateSection(_currentSection.SectionId);
                    btnReturn_Click(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + (ex.InnerException == null ? "" : "\n\n" + ex.InnerException.Message));
                }
            }
        }
    }
}
