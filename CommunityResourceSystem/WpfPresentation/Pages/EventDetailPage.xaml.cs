using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Azure.Core;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.Win32;

namespace WpfPresentation
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/10/2026
    /// Summary: This class allows users to view, edit, activate/deactivate,
    ///          and manage detailed information for a selected event,
    ///          including updating event images.
    /// Last Updated By:
    /// Last Updated:
    /// Changes: EventDetailPage Initial creation.
    /// </summary>
    public partial class EventDetailPage : Page
    {
        private IEventManager _eventManager;
        private EventVM _currentEvent;
        private bool _isEditMode = false;
        private byte[] _newImage;
        private string _currentImageFileName; 
        private string _updatedImageFileName;
        private UserVM _accessToken;
        private List<EventVM> _existingEvents;

        public EventDetailPage(int eventId, UserVM accessToken)
        {
            _accessToken = accessToken;
            InitializeComponent();
            _eventManager = new LogicLayer.EventManager();
            LoadGroupsFromEvents();
            LoadEventDetails(eventId);
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method retrieves the selected event details from the data source
        ///          and populates the form with event information.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: LoadEventDetails Initial creation.
        /// </summary>
        private void LoadEventDetails(int eventId)
        {
            try
            {
                var events = _eventManager.GetAllEvents();
                _currentEvent = events.Find(e => e.EventID == eventId);

                if (_currentEvent != null)
                {
                    DisplayEventDetails();
                    UpdateStatusButton();
                }
                else
                {
                    MessageBox.Show("Event not found.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    NavigateBack();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading event details: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                NavigateBack();
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This mothod loads unique group names and IDs from existing events
        ///          and binds them to the group ComboBox.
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

                cboGroup.ItemsSource = uniqueGroups;
                cboGroup.DisplayMemberPath = "GroupName";
                cboGroup.SelectedValuePath = "GroupID";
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
        /// Summary: This mothod displays the selected event’s information in the form
        ///          controls including date, time, status, and image.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: DisplayEventDetails Initial creation.
        /// </summary>
        private void DisplayEventDetails()
        {
            // Display basic info
            txtEventID.Text = _currentEvent.EventID.ToString();
            txtEventName.Text = _currentEvent.EventName;
            cboGroup.SelectedValue = _currentEvent.GroupID;
            txtLocation.Text = _currentEvent.Location;
            txtVolunteersRequested.Text = _currentEvent.VolunteersRequested.ToString();
            txtVolunteersNeeded.Text = _currentEvent.VolunteersNeeded.ToString();
            txtDescription.Text = _currentEvent.Description ?? "";
            txtNotes.Text = _currentEvent.Notes ?? "";

            // Set date and time
            dpEventDate.SelectedDate = _currentEvent.EventDateTime.Date;

            int hour = _currentEvent.EventDateTime.Hour;
            string amPm = "AM";

            if (hour >= 12)
            {
                amPm = "PM";
                if (hour > 12) hour -= 12;
            }
            if (hour == 0)
            {
                hour = 12;
            }

            cboHour.Text = hour.ToString("00");
            cboMinute.Text = _currentEvent.EventDateTime.Minute.ToString("00");
            cboAmPm.Text = amPm;

            // Set status display
            UpdateStatusDisplay();

            // Display image if available
            if (_currentEvent.Image != null && _currentEvent.Image.Length > 0)
            {
                try
                {
                    using (var stream = new MemoryStream(_currentEvent.Image))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.StreamSource = stream;
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        imgEvent.Source = bitmap;
                        btnViewImage.IsEnabled = true;
                    }
                }
                catch
                {
                    imgEvent.Source = null;
                    btnViewImage.IsEnabled = false;
                }
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method updates the visual status indicator to reflect whether
        ///          the event is active or inactive.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: UpdateStatusDisplay Initial creation.
        /// </summary>
        private void UpdateStatusDisplay()
        {
            if (_currentEvent.IsActive)
            {
                borderStatus.Background = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(76, 175, 80)); // Green
                txtStatus.Text = "ACTIVE";
                txtStatusInfo.Text = "Event is visible to volunteers";
            }
            else
            {
                borderStatus.Background = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(244, 67, 54)); // Red
                txtStatus.Text = "INACTIVE";
                txtStatusInfo.Text = "Event is hidden from volunteers";
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method updates the toggle status button text and appearance
        ///          based on the event's active state.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: UpdateStatusButton Initial creation.
        /// </summary>
        private void UpdateStatusButton()
        {
            if (_currentEvent.IsActive)
            {
                btnToggleStatus.Content = "Deactivate";
                btnToggleStatus.Background = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(244, 67, 54)); // Red
            }
            else
            {
                btnToggleStatus.Content = "Activate";
                btnToggleStatus.Background = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(76, 175, 80)); // Green
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method enables or disables edit mode for the form controls
        ///          and updates button visibility accordingly.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: SetEditMode Initial creation.
        /// </summary>
        private void SetEditMode(bool isEditMode)
        {
            _isEditMode = isEditMode;

            if (isEditMode)
            {
                // Enable editing
                txtEventName.IsReadOnly = false;
                cboGroup.IsEnabled = true;
                txtLocation.IsReadOnly = false;
                txtVolunteersRequested.IsReadOnly = false;
                txtVolunteersNeeded.IsReadOnly = false;
                txtDescription.IsReadOnly = false;
                txtNotes.IsReadOnly = false;
                dpEventDate.IsEnabled = true;
                cboHour.IsEnabled = true;
                cboMinute.IsEnabled = true;
                cboAmPm.IsEnabled = true;
                btnChangeImage.IsEnabled = true;

                // Show save/cancel buttons
                btnEdit.Visibility = Visibility.Collapsed;
                btnSave.Visibility = Visibility.Visible;
                btnCancelEdit.Visibility = Visibility.Visible;
            }
            else
            {
                // Disable editing
                txtEventName.IsReadOnly = true;
                cboGroup.IsEnabled = false;
                txtLocation.IsReadOnly = true;
                txtVolunteersRequested.IsReadOnly = true;
                txtVolunteersNeeded.IsReadOnly = true;
                txtDescription.IsReadOnly = true;
                txtNotes.IsReadOnly = true;
                dpEventDate.IsEnabled = false;
                cboHour.IsEnabled = false;
                cboMinute.IsEnabled = false;
                cboAmPm.IsEnabled = false;
                btnChangeImage.IsEnabled = false;

                // Show edit button
                btnEdit.Visibility = Visibility.Visible;
                btnSave.Visibility = Visibility.Collapsed;
                btnCancelEdit.Visibility = Visibility.Collapsed;
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method handles the Edit button click event and enables edit mode.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: btnEdit_Click Initial creation.
        /// </summary>
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            SetEditMode(true);
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary:  This method validates the form and updates the event information
        ///          in the system if all inputs are valid.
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

                // Create updated event
                Event updatedEvent = new Event
                {
                    EventID = _currentEvent.EventID,
                    UserID = _currentEvent.UserID,
                    GroupID = (int)cboGroup.SelectedValue,
                    EventName = txtEventName.Text,
                    Location = txtLocation.Text,
                    EventDateTime = GetSelectedDateTime(),
                    VolunteersRequested = int.Parse(txtVolunteersRequested.Text),
                    VolunteersNeeded = int.Parse(txtVolunteersNeeded.Text),
                    Description = txtDescription.Text,
                    Notes = txtNotes.Text,
                    IsActive = _currentEvent.IsActive,
                    Image = _newImage ?? _currentEvent.Image
                };

                // Use _currentEvent as oldEvent for concurrency
                bool result = _eventManager.EditEvent(updatedEvent, _currentEvent);

                if (result)
                {
                    MessageBox.Show("Event updated successfully!",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Reload event details
                    LoadEventDetails(_currentEvent.EventID);
                    SetEditMode(false);
                }
                else
                {
                    MessageBox.Show("Failed to update event. Please try again.",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating event: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method validates all required fields and ensures business rules
        ///          are satisfied before saving the event.
        /// Last Updated By: 20/10/2026
        /// Last Updated:Make Discription required.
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
        /// Summary: This method cancels edit mode and restores the original event values.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: btnCancelEdit_Click Initial creation.
        /// </summary>
        private void btnCancelEdit_Click(object sender, RoutedEventArgs e)
        {
            // Restore original values
            DisplayEventDetails();
            SetEditMode(false);
            _newImage = null;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method toggles the event status between active and inactive
        ///          after user confirmation.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: btnToggleStatus_Click Initial creation.
        /// </summary>
        private void btnToggleStatus_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string message = _currentEvent.IsActive
                    ? "Are you sure you want to deactivate this event? It will no longer be visible to volunteers."
                    : "Are you sure you want to activate this event? It will become visible to volunteers.";

                MessageBoxResult result = MessageBox.Show(message,
                    "Confirm Status Change", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    bool success;

                    if (_currentEvent.IsActive)
                    {
                        success = _eventManager.DeactivateEvent(_currentEvent.EventID);
                    }
                    else
                    {
                        success = _eventManager.ReactivateEvent(_currentEvent.EventID);
                    }

                    if (success)
                    {
                        // Reload event with updated status
                        LoadEventDetails(_currentEvent.EventID);
                        MessageBox.Show("Event status updated successfully!",
                            "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to update event status.",
                            "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error changing event status: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method allows the user to select a new image, saves it locally,
        ///          and updates the preview.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: btnChangeImage_Click Initial creation.
        /// </summary>
        private void btnChangeImage_Click(object sender, RoutedEventArgs e)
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

                // Read new image into memory
                _newImage = File.ReadAllBytes(filePath);

                string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Images\Events");
                imagesFolder = Path.GetFullPath(imagesFolder);

                // Ensure folder exists
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                // Delete old image (if exists)
                if (!string.IsNullOrWhiteSpace(_currentImageFileName))
                {
                    string oldImagePath = Path.Combine(imagesFolder, _currentImageFileName);
                    if (File.Exists(oldImagePath))
                    {
                        File.Delete(oldImagePath);
                    }
                }

                // Save new image
                _updatedImageFileName = Guid.NewGuid() + Path.GetExtension(filePath);
                string newImagePath = Path.Combine(imagesFolder, _updatedImageFileName);
                File.WriteAllBytes(newImagePath, _newImage);

                // Preview from memory
                BitmapImage bitmap = new BitmapImage();
                using (MemoryStream stream = new MemoryStream(_newImage))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                }

                bitmap.Freeze();
                imgEvent.Source = bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating image:\n" + ex.Message,
                    "Image Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method displays the event image in an overlay viewer
        ///          when the View Image button is clicked.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: btnViewImage_Click Initial creation.
        /// </summary>
        private void btnViewImage_Click(object sender, RoutedEventArgs e)
        {
            if (_currentEvent?.Image != null && _currentEvent.Image.Length > 0)
            {
                using (var stream = new MemoryStream(_currentEvent.Image))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.StreamSource = stream;
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    imgOverlayViewer.Source = bitmap;
                }

                imgOverlay.Visibility = Visibility.Visible; // Show overlay
            }
            else
            {
                MessageBox.Show("No image available.", "View Image",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method closes the image overlay viewer and clears the image source.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: btnCloseOverlay_Click Initial creation.
        /// </summary>
        private void btnCloseOverlay_Click(object sender, RoutedEventArgs e)
        {
            imgOverlay.Visibility = Visibility.Collapsed;
            imgOverlayViewer.Source = null;
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method combines the selected date, hour, minute, and AM/PM
        ///          values into a single DateTime object.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: GetSelectedDateTime Initial creation.
        /// </summary>
        private DateTime GetSelectedDateTime()
        {
            DateTime date = dpEventDate.SelectedDate ?? DateTime.Now;
            int hour = int.Parse(cboHour.Text);
            int minute = int.Parse(cboMinute.Text);
            string amPm = cboAmPm.Text;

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
        /// Summary: This method navigates the user back to the EventsPage.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: NavigateBack Initial creation.
        /// </summary>
        private void NavigateBack()
        {
            EventsPage eventsPage = new EventsPage(_accessToken);
            this.NavigationService.Navigate(eventsPage);
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/10/2026
        /// Summary: This method handles the Back button click event and returns
        ///          the user to the EventsPage.
        /// Last Updated By:
        /// Last Updated:
        /// Changes: btnBack_Click Initial creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigateBack();
        }
    }
}