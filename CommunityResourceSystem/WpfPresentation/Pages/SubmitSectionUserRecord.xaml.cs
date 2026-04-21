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
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 04/17/2026
    /// Summary: Handles logic for the page submit section user record
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 04/17/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class SubmitSectionUserRecord : Page
    {
        private ISectionUserRecordManager _sectionUserRecordManager;
        private ISectionUserManager _sectionUserManager;
        private SectionUser _sectionUser;

        public SubmitSectionUserRecord(SectionUser sectionUser)
        {
            _sectionUser = sectionUser;
            _sectionUserManager = new SectionUserManager();
            _sectionUserRecordManager = new SectionUserRecordManager();
            InitializeComponent();
            PopulateFields();
        }

        public SubmitSectionUserRecord(SectionUser sectionUser, ISectionUserManager sectionUserManager, ISectionUserRecordManager sectionUserRecordManager)
        {
            _sectionUser = sectionUser;
            _sectionUserManager = sectionUserManager;
            _sectionUserRecordManager = sectionUserRecordManager;
            InitializeComponent();
            PopulateFields();

        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Populates the fields for a section user
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void PopulateFields()
        {
            txtSectionID.Text = _sectionUser.SectionID;
            txtUserID.Text = _sectionUser.UserID;
            cmbLetterGrade.SelectedItem = _sectionUser.LetterGrade;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Logic for submitting a section user record.
        ///          This deactivates the related section user as well.
        ///          A section user record is the final grade/result of 
        ///          taking a class.
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (cmbLetterGrade.SelectedItem == null || cmbResult.SelectedItem == null)
            {
                MessageBox.Show("Please complete all required fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                SectionUserRecord record = new SectionUserRecord
                {
                    SectionID = txtSectionID.Text.Trim(),
                    UserID = txtUserID.Text.Trim(),
                    LetterGrade = cmbLetterGrade.Text.ToString().Trim()[0],
                    FinishedOn = DateOnly.FromDateTime(DateTime.Now),
                    Result = cmbResult.Text.ToString().Trim()
                };
                bool result = _sectionUserRecordManager.AddSectionUserRecord(record);
                bool deactivatedRelatedRecord = _sectionUserManager.DeactivateSectionUser(_sectionUser);
                if (!result)
                {
                    MessageBox.Show("Failed to create a new section user record.", "Server Error", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService?.GoBack();
                }
                else if (!deactivatedRelatedRecord)
                {
                    MessageBox.Show("Created section user record but failed to deactivate related section user.", "Server Error", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService?.GoBack();
                }
                else
                {
                    NavigationService.Navigate(new SectionUserPage());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An error occured while submitting the section user record: {ex.Message}",
                    "Application Error", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Error);
                return;
            }
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Handles logic for returning to the previous page
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}
