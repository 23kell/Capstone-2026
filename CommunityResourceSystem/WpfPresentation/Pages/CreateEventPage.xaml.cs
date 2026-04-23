using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.Win32;

namespace WpfPresentation
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/10/2026
    /// Summary: This class allows users to create new events, including selecting
    ///          groups, entering event details, and uploading an event image.
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 04/21/2026
    /// Changes: Added brackets to if statement to meet coding standards
    /// </summary>
    public partial class CreateEventPage : Page
    {
        private IEventManager _eventManager;
        private byte[] _selectedImage;
        private string _savedImageFileName;
        private List<EventVM> _existingEvents;
        private UserVM _accessToken;

        public CreateEventPage(UserVM accessToken)
        {
            _accessToken = accessToken;
            InitializeComponent();
            _eventManager = new LogicLayer.EventManager();
            InitializeForm();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: Initializes form controls with default values.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: InitializeForm Initial creation.
        /// </summary>
        private void InitializeForm()
        {
            try
            {
                // Set default date to tomorrow
                dpEventDate.SelectedDate = DateTime.Now.AddDays(1);

                // Set default time to 9:00 AM
                cboHour.SelectedIndex = 8; // 09
                cboMinute.SelectedIndex = 0; // 00
                cboAmPm.SelectedIndex = 0; // AM

                // Load existing events to get unique groups
                LoadGroupsFromEvents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing form: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method loads unique groups from existing events 
        ///          and populates the group ComboBox, becuase we don't have groups data yet.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: LoadGroupsFromEvents Initial creation.
        /// </summary>
        private void LoadGroupsFromEvents()
        {
            try
            {
                _existingEvents = _eventManager.GetAllEvents();

                var uniqueGroups = _existingEvents
                    .Where(e => e.GroupID != 0 &&
                                !string.IsNullOrWhiteSpace(e.GroupName))
                    .Select(e => new
                    {
                        e.GroupID,
                        e.GroupName
                    })
                    .Distinct()
                    .OrderBy(g => g.GroupName)
                    .ToList();

                // Add a placeholder item at the top
                uniqueGroups.Insert(0, new { GroupID = 100000, GroupName = "Choose a group" });

                cboGroup.ItemsSource = uniqueGroups;
                cboGroup.DisplayMemberPath = "GroupName";
                cboGroup.SelectedValuePath = "GroupID";

                if (uniqueGroups.Count > 0)
                {
                    cboGroup.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading groups: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method returns the DateTime combining the selected date and time from the form.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: GetSelectedDateTime Initial creation.
        /// </summary>
        private DateTime GetSelectedDateTime()
        {
            DateTime date = dpEventDate.SelectedDate ?? DateTime.Now.AddDays(1);
            int hour = int.Parse((cboHour.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "9");
            int minute = int.Parse((cboMinute.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "0");
            string amPm = (cboAmPm.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "AM";

            // Convert to 24-hour format
            if (amPm == "PM" && hour < 12)
            {
                hour += 12;
            }

            if (amPm == "AM" && hour == 12)
            {
                hour = 0;
            }
            return new DateTime(date.Year, date.Month, date.Day, hour, minute, 0);
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method handles the Browse Image button click, allowing the user to select
        ///          an image for the event, preview it, and save it to the Images folder.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: btnBrowseImage_Click Initial creation.
        /// </summary>
        private void btnBrowseImage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
                };

                if (openFileDialog.ShowDialog() != true)
                {
                    return;
                }

                string filePath = openFileDialog.FileName;

                // Show filename in textbox
                txtImagePath.Text = Path.GetFileName(filePath);

                // Read image into memory
                _selectedImage = File.ReadAllBytes(filePath);

                string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Images\Events");
                imagesFolder = Path.GetFullPath(imagesFolder);

                // Ensure Images folder exists
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                // Delete old image if exists
                if (!string.IsNullOrWhiteSpace(_savedImageFileName))
                {
                    string oldImagePath = Path.Combine(imagesFolder, _savedImageFileName);
                    if (File.Exists(oldImagePath))
                    {
                        File.Delete(oldImagePath);
                    }
                }

                // Save new image
                _savedImageFileName = Guid.NewGuid() + Path.GetExtension(filePath);
                string newImagePath = Path.Combine(imagesFolder, _savedImageFileName);
                File.WriteAllBytes(newImagePath, _selectedImage);

                // Preview image from memory
                BitmapImage bitmap = new BitmapImage();
                using (MemoryStream stream = new MemoryStream(_selectedImage))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                }
                bitmap.Freeze();
                imgPreview.Source = bitmap;

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading image:\n" + ex.Message,
                    "Image Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }


        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method handles the Save button click, validates the form, creates a new event,
        ///          saves it via the EventManager, and navigates back to the events page.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: btnSave_Click Initial creation.
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateForm())
                {
                    return;
                }

                // Get selected group from ComboBox
                dynamic selectedGroup = cboGroup.SelectedItem;
                int groupId = selectedGroup.GroupID;

                Event newEvent = new Event
                {
                    UserID = GetCurrentUserId(),
                    GroupID = groupId,
                    EventName = txtEventName.Text,
                    Location = txtLocation.Text,
                    EventDateTime = GetSelectedDateTime(),
                    VolunteersRequested = int.Parse(txtVolunteersRequested.Text),
                    VolunteersNeeded = int.Parse(txtVolunteersNeeded.Text),
                    Description = txtDescription.Text,
                    Notes = txtNotes.Text,
                    IsActive = chkIsActive.IsChecked ?? true,
                    Image = _selectedImage
                };

                int eventId = _eventManager.AddEvent(newEvent);

                if (eventId > 0)
                {
                    MessageBox.Show($"Event created successfully! Event ID: {eventId}",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Navigate back to events page
                    EventsPage eventsPage = new EventsPage(_accessToken);
                    this.NavigationService.Navigate(eventsPage);
                }
                else
                {
                    MessageBox.Show("Failed to create event. Please try again.",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating event: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method validates all form fields to ensure required information is provided.
        /// Last Updated:Make Discription required.
        /// Last Updated:
        /// Changes: ValidateForm Initial creation.
        /// </summary>
        private bool ValidateForm()
        {
            txtValidationMessage.Text = "";

            if (string.IsNullOrWhiteSpace(txtEventName.Text))
            {
                txtValidationMessage.Text = "Event Name is required.";
                return false;
            }

            if (cboGroup.SelectedItem == null)
            {
                txtValidationMessage.Text = "Please select a Group.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                txtValidationMessage.Text = "Location is required.";
                return false;
            }

            if (dpEventDate.SelectedDate == null)
            {
                txtValidationMessage.Text = "Please select a date.";
                return false;
            }

            DateTime selectedDateTime = GetSelectedDateTime();
            if (selectedDateTime < DateTime.Now)
            {
                txtValidationMessage.Text = "Event date cannot be in the past.";
                return false;
            }

            if (!int.TryParse(txtVolunteersRequested.Text, out int requested) || requested <= 0)
            {
                txtValidationMessage.Text = "Volunteers Requested must be a positive number.";
                return false;
            }

            if (!int.TryParse(txtVolunteersNeeded.Text, out int needed) || needed <= 0)
            {
                txtValidationMessage.Text = "Volunteers Needed must be a positive number.";
                return false;
            }

            if (needed > requested)
            {
                txtValidationMessage.Text = "Volunteers Needed cannot exceed Volunteers Requested.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                txtValidationMessage.Text = "Descriptions are required.";
                return false;
            }

            return true;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method retrieves the current user's ID from the access token.
        /// Last Updated By: Cameron Bredberg
        /// Last Updated:04/21/2026
        /// Changes: Added brackets to the if statement to meet coding standards
        /// </summary>
        private string GetCurrentUserId()
        {
            try
            {
                if (_accessToken == null)
                {
                    throw new InvalidOperationException("Access token is missing. User must be logged in.");
                }

                return _accessToken.UserID;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting current user ID: " + ex.Message,
                                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method handles the Cancel button click and navigates back to the events page.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: btnCancel_Click Initial creation.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigateBack();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method handles the Back button click and navigates back to the events page.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: btnBack_Click Initial creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigateBack();
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method navigates the user back to the main events page.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: NavigateBack Initial creation.
        /// </summary>
        private void NavigateBack()
        {
            EventsPage eventsPage = new EventsPage(_accessToken);
            this.NavigationService.Navigate(eventsPage);
        }
    }
}