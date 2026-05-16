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
using System.Xml.Linq;
using DataDomain;
using LogicLayerInterfaces;
using Xceed.Wpf.Toolkit;



namespace WpfPresentation.Features.MODULE
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 02/05/2026
    /// Summary: The class definition for the AnnouncementAddEditViewPage.xaml
    /// Last Updated By: Former Team Member
    /// Last Updated: 02/05/2026
    /// What was Changed: Initial
    /// </summary>
    public partial class AnnouncementAddEditViewPage : Page
    {
        private enum AnnouncementPageState
        {
            Add,
            ViewEdit
        }


        IAnnouncementManager _announcementManager;
        Announcement _announcement;
        private AnnouncementPageState _pageState;


        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/05/2026
        /// Summary: The Add Constructor for AnnouncementAddEditViewPage.xaml
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/05/2026
        /// What was Changed: Modifed State Logic to better reflect .NET 2 Labs
        /// </summary>
        public AnnouncementAddEditViewPage(IAnnouncementManager announcementManager)
        {
            _announcementManager = announcementManager;
            _announcement = new Announcement();
            _pageState = AnnouncementPageState.Add;

            InitializeComponent();

            // TODO: Initialize your managers here
            // Example:
            // _appointmentManager = new AppointmentManager();
        }


        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/05/2026
        /// Summary: The Detail and Edit constructor for AnnouncementAddEditViewPage.xaml
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/05/2026
        /// What was Changed: Modifed State Logic to better reflect .NET 2 Labs
        /// </summary>
        public AnnouncementAddEditViewPage(IAnnouncementManager announcementManager, Announcement announcement)
        {
            _announcementManager = announcementManager;
            _announcement = announcement;
            _pageState = AnnouncementPageState.ViewEdit;

            InitializeComponent();
        }
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            // Navigates to the previous page
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }


        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/08/2026
        /// Summary: This method contains logic for the action button events on AnnouncementAddEditViewPage.xaml
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnAction_Click(object sender, RoutedEventArgs e)
        {
            switch (_pageState)
            {
                case AnnouncementPageState.ViewEdit:
                    HandleViewEditAction();
                    break;
                case AnnouncementPageState.Add:
                    HandleAddAction();
                    break;
            }
        }


        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/08/2026
        /// Summary: Locks the fields on the page from being edited -> Extracted from Window_Loaded
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void lockFields(bool readOnly)
        {
            txtAnnouncementTitle.IsEnabled = !readOnly;
            txtAnnouncementDetails.IsEnabled = !readOnly;
            cmbAnnouncementType.IsEnabled = !readOnly;
            cmbImportance.IsEnabled = !readOnly;
            txtLocation.IsEnabled = !readOnly;
            datePkrBeginsOn.IsEnabled = !readOnly;
            datePkrEndsOn.IsEnabled = !readOnly;
            datePkrImportantDateTime.IsEnabled = !readOnly;
            txtGroupsName.IsEnabled = !readOnly;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/08/2026
        /// Summary: Populates the fields on the page -> Extracted from Window_Loaded
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void populateFields()
        {
            txtAnnouncementTitle.Text = _announcement.AnnouncementTitle;
            txtAnnouncementDetails.Text = _announcement.AnnouncementDetails;
            txtLocation.Text = _announcement.Location;
            cmbImportance.SelectedItem = _announcement.Importance;
            cmbAnnouncementType.SelectedItem = _announcement.AnnouncementType;
            txtGroupsName.Text = _announcement.GroupsName;
            datePkrBeginsOn.Value = _announcement.BeginDisplayAt;
            datePkrEndsOn.Value = _announcement.EndDisplayAt;
            datePkrImportantDateTime.Value = _announcement.ImportantDateTime;

        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/08/2026
        /// Summary: This method contains logic for the viewing and editing announcements on AnnouncementAddEditViewPage.xaml
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>

        private void HandleViewEditAction()
        {
            // If currently viewing → switch to edit
            if (btnAction.Content.ToString() == "Edit")
            {
                txtBxPageTitle.Text = "Edit Existing Announcement";
                lockFields(false);
                btnAction.Content = "Save";
                return;
            }

            // Saving edits
            if (!ValidateAnnouncementForm())
            {
                return;
            }
            try
            {
                Announcement updatedAnnouncement = new Announcement()
                {
                    AnnouncementTitle = txtAnnouncementTitle.Text.ToString().Trim(),
                    AnnouncementDetails = txtAnnouncementDetails.Text.ToString().Trim(),
                    AnnouncementType = cmbAnnouncementType.SelectedValue.ToString().Trim(),
                    Importance = cmbImportance.SelectedValue.ToString().Trim(),
                    Location = txtLocation.Text.ToString().Trim(),
                    BeginDisplayAt = datePkrBeginsOn?.Value ?? DateTime.Now,
                    EndDisplayAt = datePkrEndsOn?.Value ?? DateTime.Now.AddDays(7),
                    ImportantDateTime = datePkrImportantDateTime?.Value,
                    GroupsName = txtGroupsName.Text.ToString().Trim(),


                };

                _announcementManager.EditAnnouncement(
                     _announcement.AnnouncementID,

                    _announcement.AnnouncementTitle,
                    _announcement.AnnouncementDetails,
                    _announcement.AnnouncementType,
                    _announcement.Importance,
                    _announcement.Location,
                    _announcement.BeginDisplayAt,
                    _announcement.EndDisplayAt,
                    _announcement.ImportantDateTime,
                    _announcement.GroupsName,

                    updatedAnnouncement.AnnouncementTitle,
                    updatedAnnouncement.AnnouncementDetails,
                    updatedAnnouncement.AnnouncementType,
                    updatedAnnouncement.Importance,
                    updatedAnnouncement.Location,
                    updatedAnnouncement.BeginDisplayAt,
                    updatedAnnouncement.EndDisplayAt,
                    updatedAnnouncement.ImportantDateTime,
                    updatedAnnouncement.GroupsName
                    );
                // Success Message
                System.Windows.MessageBox.Show("Announcement updated successfully!");

                // Update local announcement using DB version
                updatedAnnouncement = _announcementManager.GetAnnouncementByID(_announcement.AnnouncementID);
                _announcement = updatedAnnouncement;

                populateFields();
                lockFields(true);
                btnAction.Content = "Edit";
                txtBxPageTitle.Text = "View Announcement Details";

            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message + "\n\n" + ex.InnerException.Message);
            }
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/08/2026
        /// Summary: This method contains logic for the adding announcements on AnnouncementAddEditViewPage.xaml
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void HandleAddAction()
        {
            if (!ValidateAnnouncementForm())
            {
                return;
            }

            Announcement newAnnouncement = new Announcement()
            {
                AnnouncementTitle = txtAnnouncementTitle.Text.ToString().Trim(),
                AnnouncementDetails = txtAnnouncementDetails.Text.ToString().Trim(),
                AnnouncementType = cmbAnnouncementType.SelectedValue.ToString().Trim(),
                Importance = cmbImportance.SelectedValue.ToString().Trim(),
                Location = txtLocation.Text.ToString().Trim(),
                BeginDisplayAt = datePkrBeginsOn?.Value ?? DateTime.Now,
                EndDisplayAt = datePkrEndsOn?.Value ?? DateTime.Now.AddDays(7),
                ImportantDateTime = datePkrImportantDateTime?.Value,
                GroupsName = txtGroupsName.Text.ToString().Trim(),
            };

            try
            {

                _announcementManager.AddAnnouncement
                    (
                        newAnnouncement.AnnouncementTitle,
                        newAnnouncement.AnnouncementDetails,
                        newAnnouncement.AnnouncementType,
                        newAnnouncement.Importance,
                        newAnnouncement.Location,
                        newAnnouncement.BeginDisplayAt,
                        newAnnouncement.EndDisplayAt,
                        newAnnouncement.ImportantDateTime,
                        newAnnouncement.GroupsName
                    );

                System.Windows.MessageBox.Show("Announcement created successfully!");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message + "\n\n" + ex.InnerException.Message);
            }
        }
        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/08/2026
        /// Summary: This method contains form validation logic for the AnnouncementAddEditViewPage.xaml
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private bool ValidateAnnouncementForm()
        {
            // Validate Title is not empty
            if (string.IsNullOrWhiteSpace(txtAnnouncementTitle.Text))
            {
                System.Windows.MessageBox.Show(
                    "Title is required.",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                txtAnnouncementTitle.Focus();
                return false;
            }
            else if (txtAnnouncementTitle.Text.Trim().Length > 100)
            {
                System.Windows.MessageBox.Show(
                    "Title is too long",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                txtAnnouncementTitle.Focus();
                return false;
            }


            // Validate location is not empty
            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                System.Windows.MessageBox.Show(
                    "Location is required.",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                txtLocation.Focus();
                return false;
            }
            else if (txtLocation.Text.Trim().Length > 100)
            {
                System.Windows.MessageBox.Show(
                    "Location is too long",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                txtLocation.Focus();
                return false;
            }

            // Validate Importance Combo-Box is not empty
            if (cmbImportance.SelectedIndex == -1)
            {
                cmbImportance.SelectedIndex = cmbImportance.Items.Count - 1;
            }

            // Check if date begins is not set, then set to now
            if (!datePkrBeginsOn.Value.HasValue)
            {
                datePkrBeginsOn.Value = DateTime.Now;
            }

            // Check if date ends is not set, then set to now + 7 days
            if (!datePkrEndsOn.Value.HasValue)
            {
                datePkrEndsOn.Value = DateTime.Now.AddDays(7);
            }

            // Validate Ends Date 
            if (datePkrEndsOn.Value.Value < datePkrBeginsOn.Value.Value)
            {
                System.Windows.MessageBox.Show(
                    "End date cannot be before start date.",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                datePkrEndsOn.Focus();
                return false;
            }

            // Check if Important Date is currently set between the beginning and end dates
            if (
                (datePkrImportantDateTime.Value.HasValue)
                && (datePkrImportantDateTime.Value.Value < datePkrBeginsOn.Value.Value || datePkrImportantDateTime.Value.Value > datePkrEndsOn.Value.Value)
                )
            {
                System.Windows.MessageBox.Show(
                    "The Important Date needs to be between the display dates.",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                datePkrImportantDateTime.Focus();
                return false;
            }

            // Input validations Passed
            return true;
        }
        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/08/2026
        /// Summary: Initilization Method that includes state logic for the AnnouncementAddEditViewPage.xaml
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            {
                switch (_pageState)
                {
                    case AnnouncementPageState.Add:
                        txtBxPageTitle.Text = "Add New Announcement";
                        datePkrBeginsOn.Value = DateTime.Now;
                        datePkrEndsOn.Value = DateTime.Now.AddDays(7);
                        btnAction.Content = "Add";
                        break;

                    case AnnouncementPageState.ViewEdit:
                        txtBxPageTitle.Text = "View Announcement Details";
                        populateFields();
                        lockFields(true);
                        btnAction.Content = "Edit";
                        break;
                }
            }
        }
    }
}
