using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Text.RegularExpressions;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using DataAccessFakes;
using DataAccessLayer;

namespace WpfPresentation.Pages
{
    public partial class frmAddEditDonation : Page
    {
        private IDonationManager _donationManager;
        private IServiceProviderManager _serviceProviderManager;
        private Donation _existingDonation;
        private ServiceProvider _serviceProvider;
        private bool _isAddMode;
        private MainWindow _parent;

        // When true, Input_Changed will skip calling UpdateDescription.
        // Used to prevent programmatic field population from overwriting an existing saved description.
        private bool _suppressDescriptionUpdate = false;

        private static Regex _nonDigitRegex = new("[^0-9]+");

        public class SimpleUserViewModel
        {
            public string UserId { get; set; }
            public string FullDisplayName { get; set; }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Default constructor for adding a new donation.
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        public frmAddEditDonation(MainWindow parent)
        {
            try
            {
                _parent = parent;

                // Check if user is banned
                if (_parent._accessToken != null && !string.IsNullOrEmpty(_parent._accessToken.UserID))
                {
                    var banManager = new BanManager();
                    if (banManager.IsUserRestricted(_parent._accessToken.UserID))
                    {
                        var activeRestrictions = banManager.GetActiveRestrictions(_parent._accessToken.UserID);
                        _parent.FeatureFrame.Navigate(new BannedUserPage(_parent, activeRestrictions));
                        return;
                    }
                }

                InitializeComponent();
                var accessor = new DonationAccessor();
                var notificationManager = new NotificationManager();
                _donationManager = new DonationManager(accessor, notificationManager);
                _serviceProviderManager = new ServiceProviderManager();
                _isAddMode = true;
                LoadUsers();

                // Default quantity to 1 for new donations
                if (txtQuantity != null)
                {
                    txtQuantity.Text = "1";
                }

                // Disable IME for numeric-only input
                InputMethod.SetIsInputMethodEnabled(txtQuantity, false);

                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing donation form: " + ex.Message, 
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Constructor for adding a donation to a specific service provider.
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        public frmAddEditDonation(ServiceProvider serviceProvider, MainWindow parent) : this(parent)
        {
            _serviceProvider = serviceProvider;
            txtOrganization.Text = _serviceProvider.OrganizationName;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Constructor for editing an existing donation.
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        public frmAddEditDonation(Donation existingDonation, MainWindow parent)
        {
            try
            {
                _parent = parent;

                // Check if user is banned
                if (_parent._accessToken != null && !string.IsNullOrEmpty(_parent._accessToken.UserID))
                {
                    var banManager = new BanManager();
                    if (banManager.IsUserRestricted(_parent._accessToken.UserID))
                    {
                        var activeRestrictions = banManager.GetActiveRestrictions(_parent._accessToken.UserID);
                        _parent.FeatureFrame.Navigate(new BannedUserPage(_parent, activeRestrictions));
                        return;
                    }
                }

                InitializeComponent();
                var accessor = new DonationAccessor();
                var notificationManager = new NotificationManager();
                _donationManager = new DonationManager(accessor, notificationManager);
                _serviceProviderManager = new ServiceProviderManager();
                _existingDonation = existingDonation;
                _isAddMode = false;
                LoadUsers();
                SetupEditMode();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing donation form: " + ex.Message, 
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // helper to initialize service provider manager
        private void _organization_manager_init()
        {
            _serviceProviderManager = new ServiceProviderManager();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/10/2026
        /// Summary: Loads the current user into the dropdown selection.
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        private void LoadUsers()
        {
            if (_parent._accessToken != null)
            {
                var users = new List<SimpleUserViewModel>
                {
                    new SimpleUserViewModel {
                        UserId = _parent._accessToken.UserID,
                        FullDisplayName = _parent._accessToken.GivenName + " " + _parent._accessToken.FamilyName
                    }
                };
                cboUsers.ItemsSource = users;
                cboUsers.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/10/2026
        /// Summary: Configures the form for editing an existing donation.
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        private void SetupEditMode()
        {
            // Check if donation is deactivated - if so, prevent editing
            if (!_existingDonation.Active)
            {
                MessageBox.Show("This donation has been deactivated and cannot be edited.\n\nDeactivated donations can only be viewed.", 
                    "Cannot Edit Deactivated Donation", MessageBoxButton.OK, MessageBoxImage.Warning);
                
                // Navigate to view-only details page instead
                _parent.FeatureFrame.Navigate(new frmDonationDetails(_existingDonation, _parent));
                return;
            }

            lblTitle.Text = "Edit Donation";

            // Prevent UpdateDescription from running while we populate fields so we don't overwrite the saved description.
            _suppressDescriptionUpdate = true;

            cboUsers.SelectedValue = _existingDonation.UserID;
            // Populating Summary instead of Description
            txtSummary.Text = _existingDonation.DonationDescription;

            // Attempt to parse Notes from existing description
            if (!string.IsNullOrEmpty(_existingDonation.DonationDescription))
            {
                // check for Notes
                var parts = _existingDonation.DonationDescription.Split(new[] { "\nNotes: " }, StringSplitOptions.None);
                if (parts.Length > 1)
                {
                    txtNotes.Text = parts[1];
                }
            }

            // Set Delivery Type from property
            if (_existingDonation.HandoffType == "Pick-up" || _existingDonation.HandoffType == "Pickup")
            {
                cboDeliveryType.SelectedIndex = 0;
            }
            else
            {
                cboDeliveryType.SelectedIndex = 1;
            }

            // Fetch the line item into the fields
            try
            {
                if (!string.IsNullOrEmpty(_existingDonation.ProviderID))
                {
                    var provider = _serviceProviderManager.GetServiceProviderById(_existingDonation.ProviderID);
                    txtOrganization.Text = provider.OrganizationName;
                }

                var lines = _donationManager.GetDonationLines(_existingDonation.DonationID);
                if (lines != null && lines.Count > 0)
                {
                    var firstLine = lines[0];
                    // set the fields programmatically; because _suppressDescriptionUpdate is true,
                    // the TextChanged handlers won't overwrite txtSummary.
                    txtItemName.Text = firstLine.LineDescription;
                    txtQuantity.Text = firstLine.ItemQuantity.ToString();
                    chkIsPerishable.IsChecked = firstLine.Perishable;
                }
            }
            catch (Exception ex)
            {
                // Non-critical, just won't populate fields
                Console.WriteLine("Could not fetch donation lines: " + ex.Message);
            }
            finally
            {
                // Restore normal behavior after initialization
                _suppressDescriptionUpdate = false;
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/10/2026
        /// Summary: Handles input changes to update the donation summary.
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        private void Input_Changed(object sender, RoutedEventArgs e)
        {
            if (_suppressDescriptionUpdate) return;
            UpdateSummary();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/10/2026
        /// Summary: Updates the summary text based on current form values.
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        private void UpdateSummary()
        {
            if (txtQuantity == null || cboDeliveryType == null || txtSummary == null || txtItemName == null || txtNotes == null) return;

            string itemName = txtItemName.Text.Trim();
            if (string.IsNullOrEmpty(itemName)) itemName = "items";

            string qty = txtQuantity.Text.Trim();
            if (string.IsNullOrWhiteSpace(qty)) qty = "0";

            string type = (cboDeliveryType.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Pickup";
            string notes = txtNotes.Text.Trim();

            // Example result: "5 Canned Beans scheduled for Pickup\nNotes: Leave on porch"
            string summary = $"{qty} {itemName} scheduled for {type}";
            if (!string.IsNullOrEmpty(notes))
            {
                summary += $"\nNotes: {notes}";
            }

            txtSummary.Text = summary;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/10/2026
        /// Summary: Saves the donation to the database.
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // 1. User Validation
            if (cboUsers.SelectedValue == null)
            {
                MessageBox.Show("Please select a user.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Item Name Validation
            string itemName = txtItemName.Text.Trim();
            if (!IsValidString(itemName, 2, 100))
            {
                MessageBox.Show("Please enter a valid item name (2-100 characters).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtItemName.Focus();
                return;
            }

            // 3. Quantity Validation
            if (!IsValidQuantity(txtQuantity.Text, out int quantity))
            {
                MessageBox.Show("Please enter a valid positive number for quantity.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtQuantity.Focus();
                return;
            }

            // 4. Organization Validation
            string organization = txtOrganization.Text.Trim();
            if (!IsValidString(organization, 2, 100))
            {
                MessageBox.Show("Please enter a valid organization name (2-100 characters).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtOrganization.Focus();
                return;
            }

            // 5. Summary/Description Validation
            // Because Summary is generated, we validate it (length) but focus inputs if failed?
            // Actually, Description max length is 500.
            string description = txtSummary.Text.Trim();
            if (!IsValidString(description, 5, 500))
            {
                // If it's too long, it's likely the Notes.
                if (description.Length > 500)
                {
                    MessageBox.Show("The generated summary is too long (max 500 chars). Please shorten your notes.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtNotes.Focus();
                }
                else
                {
                    // Too short? "0 items scheduled for Pickup" is > 5 chars.
                    MessageBox.Show("The generated summary is invalid.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                return;
            }

            string userId = cboUsers.SelectedValue.ToString();

            try
            {
                if (_isAddMode)
                {
                    string providerID = _serviceProvider?.ProviderID;
                    if (string.IsNullOrEmpty(providerID))
                    {
                        MessageBox.Show("Please select a service provider for your donation on the 'Where to Donate' page.", "Service Provider Required", MessageBoxButton.OK, MessageBoxImage.Information);
                        
                        // Navigate back to the "Where to Donate" page to select a provider
                        _parent.FeatureFrame.Navigate(new pgWhereToDonate(_parent));
                        return;
                    }
                    
                    string handoffType = (cboDeliveryType.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Drop-off";
                    // Standardize naming to match DB (Drop-off, Pick-up)
                    if (handoffType == "Delivery") handoffType = "Drop-off";
                    if (handoffType == "Pickup") handoffType = "Pick-up";

                    // Validate that the provider exists in the database before creating donation
                    try
                    {
                        var serviceProvider = _serviceProviderManager.GetServiceProviderById(providerID);
                        if (serviceProvider == null || !serviceProvider.Active)
                        {
                            MessageBox.Show("The selected service provider is not valid or is inactive. Please select a different provider.", "Invalid Provider", MessageBoxButton.OK, MessageBoxImage.Warning);
                            _parent.FeatureFrame.Navigate(new pgWhereToDonate(_parent));
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error validating service provider: {ex.Message}", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // Adding the donation header
                    string newId;
                    try
                    {
                        newId = _donationManager.AddDonationV2(userId, _parent._accessToken.Email, description, DateTime.Now, providerID, handoffType);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error creating donation: {ex.Message}\n\nInner Exception: {ex.InnerException?.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // Also adding a single donation line so it persists in details
                    try
                    {
                        _donationManager.AddDonationLine(new DonationLine
                        {
                            DonationID = newId,
                            ItemQuantity = quantity,
                            LineDescription = itemName,
                            Perishable = chkIsPerishable.IsChecked ?? false
                        });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error adding donation line: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    MessageBox.Show("Donation added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Create notification for the user about successful donation
                    try
                    {
                        var notificationManager = new NotificationManager();
                        notificationManager.CreateDonationConfirmationNotification(newId);
                        System.Diagnostics.Debug.WriteLine($"Donation notification created for: {newId}");
                    }
                    catch (Exception notifEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to create donation notification: {notifEx.Message}");
                    }
                    
                    // Show donation receipt as pop-up window after successful donation creation
                    try
                    {
                        // Create the receipt page as a pop-up window
                        var receiptWindow = new Window
                        {
                            Title = "Donation Receipt",
                            Content = new frmDonationReceipt(_parent, newId),
                            Width = 800,
                            Height = 700,
                            WindowStartupLocation = WindowStartupLocation.CenterScreen,
                            ResizeMode = ResizeMode.CanResize,
                            ShowInTaskbar = true
                        };
                        
                        receiptWindow.Owner = _parent; // Set owner to center on main window
                        receiptWindow.ShowDialog(); // Show as modal dialog
                        
                        System.Diagnostics.Debug.WriteLine($"Receipt pop-up shown for donation {newId}");
                    }
                    catch (Exception popupEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error showing receipt pop-up: {popupEx.Message}");
                        // If pop-up fails, show a simple message
                        MessageBox.Show($"Your donation receipt has been generated!\n\nDonation ID: {newId}\n\nYou can access your receipt from the Receipts page.", "Receipt Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    _donationManager.EditDonation(
                        _existingDonation.DonationID,
                        _existingDonation.Email ?? "",
                        userId,
                        _existingDonation.DonationDescription,
                        description
                    );

                    // Try to update the first donation line if it exists
                    var lines = _donationManager.GetDonationLines(_existingDonation.DonationID);
                    if (lines != null && lines.Count > 0)
                    {
                        var oldLine = lines[0];
                        var newLine = new DonationLine
                        {
                            DonationID = _existingDonation.DonationID,
                            ItemQuantity = quantity,
                            LineDescription = itemName,
                            Perishable = chkIsPerishable.IsChecked ?? false
                        };
                        _donationManager.EditDonationLine(oldLine, newLine);
                    }

                    MessageBox.Show("Donation updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                _parent.FeatureFrame.Navigate(new pgManageDonations(_parent));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving donation: " + ex.Message, "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/10/2026
        /// Summary: Cancels the operation and returns to Donation Management page.
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new pgManageDonations(_parent));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Validates that a string is not null/whitespace and within length bounds.
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        private bool IsValidString(string? value, int min, int max)
        {
            return !string.IsNullOrWhiteSpace(value) && value.Length >= min && value.Length <= max;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Validates that a string can be parsed as a positive integer.
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        private bool IsValidQuantity(string? value, out int quantity)
        {
            return int.TryParse(value, out quantity) && quantity > 0;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/10/2026
        /// Summary: Prevent non-digit characters during typing.
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        private void TxtQuantity_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = _nonDigitRegex.IsMatch(e.Text);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/10/2026
        /// Summary: Prevent non-digit characters during Pasting.
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        private void TxtQuantity_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(DataFormats.Text))
            {
                var pastedText = (e.DataObject.GetData(DataFormats.Text) as string) ?? string.Empty;
                if (_nonDigitRegex.IsMatch(pastedText))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/10/2026
        /// Summary: Block space key for quantity field.
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        private void TxtQuantity_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/26/2026
        /// Summary: Handles increase quantity button click
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        private void BtnIncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (int.TryParse(txtQuantity.Text, out int currentValue))
                {
                    // Increase by 1, with a reasonable maximum (you can adjust this)
                    int newValue = currentValue + 1;
                    if (newValue <= 9999) // Optional maximum limit
                    {
                        txtQuantity.Text = newValue.ToString();
                    }
                }
                else if (string.IsNullOrEmpty(txtQuantity.Text))
                {
                    // If empty, set to 1
                    txtQuantity.Text = "1";
                }

                // Move focus back to textbox for better UX
                txtQuantity.Focus();
                txtQuantity.CaretIndex = txtQuantity.Text.Length;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adjusting quantity: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/26/2026
        /// Summary: Handles decrease quantity button click
        /// Last Updated By: 
        /// Last Updated: 
    
    

    /// </summary>
        private void BtnDecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (int.TryParse(txtQuantity.Text, out int currentValue))
                {
                    // Decrease by 1, but don't go below 1 (since quantity must be positive)
                    if (currentValue > 1)
                    {
                        txtQuantity.Text = (currentValue - 1).ToString();
                    }
                }
                else if (string.IsNullOrEmpty(txtQuantity.Text))
                {
                    // If empty, set to 1
                    txtQuantity.Text = "1";
                }

                // Move focus back to textbox for better UX
                txtQuantity.Focus();
                txtQuantity.CaretIndex = txtQuantity.Text.Length;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adjusting quantity: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
