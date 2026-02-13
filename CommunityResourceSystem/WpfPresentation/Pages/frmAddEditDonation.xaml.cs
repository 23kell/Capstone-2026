using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Text.RegularExpressions;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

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
        /// </summary>
        public frmAddEditDonation(MainWindow parent)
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
            _donationManager = new DonationManager();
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

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Constructor for adding a donation to a specific service provider.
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
        /// </summary>
        public frmAddEditDonation(Donation existingDonation, MainWindow parent)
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
            _donationManager = new DonationManager();
            _organization_manager_init();
            _existingDonation = existingDonation;
            _isAddMode = false;
            LoadUsers();
            SetupEditMode();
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
        /// </summary>
        private void SetupEditMode()
        {
            lblTitle.Text = "Edit Donation";

            // Prevent UpdateDescription from running while we populate fields so we don't overwrite the saved description.
            _suppressDescriptionUpdate = true;

            cboUsers.SelectedValue = _existingDonation.UserID;
            // Populating Summary instead of Description
            txtSummary.Text = _existingDonation.DonationDescription;

            // Attempt to parse Notes and Delivery Type from existing description
            if (!string.IsNullOrEmpty(_existingDonation.DonationDescription))
            {
                // check for Notes
                var parts = _existingDonation.DonationDescription.Split(new[] { "\nNotes: " }, StringSplitOptions.None);
                if (parts.Length > 1)
                {
                    txtNotes.Text = parts[1];
                }

                // Check for Delivery Type in the main part
                // The pattern is "... scheduled for {type}..."
                string mainPart = parts[0];
                if (mainPart.Contains(" scheduled for Delivery"))
                {
                    // finding the ComboBoxItem via index because items are hardcoded content
                    cboDeliveryType.SelectedIndex = 1;
                }
                else
                {
                    cboDeliveryType.SelectedIndex = 0;
                }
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

            // 4. Summary/Description Validation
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
                    string providerID = _serviceProvider?.ProviderID ?? "SP-001"; // Use providerID
                    // Adding the donation header
                    string newId = _donationManager.AddDonationV2(userId, description, DateTime.Now, providerID);

                    // Also adding a single donation line so it persists in details
                    _donationManager.AddDonationLine(new DonationLine
                    {
                        DonationID = newId,
                        ItemQuantity = quantity,
                        LineDescription = itemName,
                        Perishable = chkIsPerishable.IsChecked ?? false
                    });

                    MessageBox.Show("Donation added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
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
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new pgManageDonations(_parent));
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Validates that a string is not null/whitespace and within length bounds.
        /// </summary>
        private bool IsValidString(string? value, int min, int max)
        {
            return !string.IsNullOrWhiteSpace(value) && value.Length >= min && value.Length <= max;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Validates that a string can be parsed as a positive integer.
        /// </summary>
        private bool IsValidQuantity(string? value, out int quantity)
        {
            return int.TryParse(value, out quantity) && quantity > 0;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/10/2026
        /// Summary: Prevent non-digit characters during typing.
        /// </summary>
        private void TxtQuantity_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = _nonDigitRegex.IsMatch(e.Text);
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/10/2026
        /// Summary: Prevent non-digit characters during Pasting.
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
        /// </summary>
        private void TxtQuantity_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }
    }
}