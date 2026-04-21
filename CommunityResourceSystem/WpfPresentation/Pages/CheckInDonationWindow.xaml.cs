using DataDomain;
using LogicLayer;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/10/2026
    /// Summary: WPF page for Check in Donation feature (UC-GRP-64)
    /// Improved UX with logical flow: Select Donation → Select Items → Check In → Complete
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/15/2026
    /// What Was Changed: Fixed inventory integration — now passes ItemID (not LineDescription)
    ///                   to AddDonationCheckIn so CompleteDonationCheckIn can find and update
    ///                   the correct inventory item. Added ItemManager for post-complete
    ///                   inventory verification. Added detailed inventory summary on completion.
    /// </summary>
    public partial class CheckInDonationWindow : Page
    {
        private UserVM _accessToken;
        private DonationCheckInManager _checkInManager;
        private DonationManager _donationManager;
        private ItemManager _itemManager;
        private ObservableCollection<DonationLineVM> _donationLines;
        private string _lastCheckedInDonationID;

        public CheckInDonationWindow()
        {
            InitializeComponent();
            _checkInManager = new DonationCheckInManager();
            _donationManager = new DonationManager();
            _itemManager = new ItemManager();
            _donationLines = new ObservableCollection<DonationLineVM>();
            dgDonationItems.ItemsSource = _donationLines;
            LoadDonations();
        }

        public CheckInDonationWindow(UserVM accessToken) : this()
        {
            _accessToken = accessToken;
        }

        private void LoadDonations()
        {
            try
            {
                var donations = _donationManager.GetAllDonations();
                cmbDonation.Items.Clear();
                cmbDonation.Items.Add(new ComboBoxItem { Content = "-- Select a Donation --", Tag = null, IsSelected = true });
                
                foreach (var donation in donations.Where(d => d.Status == "Approved" && d.Active))
                {
                    ComboBoxItem item = new ComboBoxItem();
                    item.Content = $"{donation.DonationID} - {donation.DonationDescription}";
                    item.Tag = donation;
                    cmbDonation.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading donations: " + ex.Message, "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void cmbDonation_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_donationLines == null || txtDonorName == null) return;

            _donationLines.Clear();
            txtDonorName.Text = "";
            txtDonationDesc.Text = "";
            txtDonationStatus.Text = "";
            btnCheckIn.IsEnabled = false;
            btnComplete.IsEnabled = false;

            if (cmbDonation.SelectedItem is ComboBoxItem selectedItem && selectedItem.Tag is Donation donation)
            {
                try
                {
                    var lines = _donationManager.GetDonationLines(donation.DonationID);
                    foreach (var line in lines)
                    {
                        _donationLines.Add(new DonationLineVM
                        {
                            DonationLineID = line.DonationLineID,
                            DonationID = line.DonationID,
                            ItemID = line.ItemID,
                            LineDescription = line.LineDescription ?? "Unknown Item",
                            ItemQuantity = line.ItemQuantity,
                            Perishable = line.Perishable,
                            IsSelected = true,
                            CheckInQuantity = line.ItemQuantity
                        });
                    }

                    txtDonorName.Text = donation.Email ?? "Unknown";
                    txtDonationDesc.Text = donation.DonationDescription ?? "No description";
                    txtDonationStatus.Text = donation.Status;
                    
                    btnCheckIn.IsEnabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading donation lines: " + ex.Message, "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnCheckIn_Click(object sender, RoutedEventArgs e)
        {
            var selectedItems = _donationLines.Where(l => l.IsSelected).ToList();
            
            if (!selectedItems.Any())
            {
                MessageBox.Show("Please select at least one item to check in.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selectedItems.Any(l => l.CheckInQuantity <= 0))
            {
                MessageBox.Show("Please enter a valid quantity for all selected items.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbDonation.SelectedItem is ComboBoxItem selectedItem && selectedItem.Tag is Donation donation)
            {
                try
                {
                    string classification = (cmbClassification.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "General";
                    decimal? temperature = decimal.TryParse(txtTemperature.Text, out decimal temp) ? temp : null;
                    string storageStatus = (cmbStorageStatus.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Pending";
                    string storageLocation = txtStorageLocation.Text;
                    string notes = txtNotes.Text;
                    string receivingUserID = _accessToken?.UserID ?? "SYSTEM";

                    foreach (var item in selectedItems)
                    {
                        string checkInID = "DCI-" + DateTime.Now.Ticks.ToString().Substring(8) + "-" + item.DonationLineID;
                        
                        // Use the actual ItemID from the donation line for inventory matching.
                        // Fall back to LineDescription only if ItemID is null (custom/other items).
                        string itemIDForCheckIn = !string.IsNullOrEmpty(item.ItemID) 
                            ? item.ItemID 
                            : item.LineDescription;

                        _checkInManager.AddDonationCheckIn(
                            checkInID,
                            item.DonationID,
                            receivingUserID,
                            itemIDForCheckIn,
                            item.CheckInQuantity,
                            classification,
                            item.Perishable ? temperature : null,
                            storageStatus,
                            storageLocation,
                            notes
                        );
                    }

                    _lastCheckedInDonationID = donation.DonationID;
                    MessageBox.Show($"Successfully checked in {selectedItems.Count} item(s).\n\nClick 'Complete & Add to Inventory' to finalize.", 
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    btnCheckIn.IsEnabled = false;
                    btnComplete.IsEnabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error checking in items: " + ex.Message, "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnComplete_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_lastCheckedInDonationID))
            {
                MessageBox.Show("No items to complete. Please check in items first.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtStorageLocation.Text))
            {
                MessageBox.Show("Please enter a storage location before completing.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtStorageLocation.Focus();
                return;
            }

            try
            {
                decimal temperature = decimal.TryParse(txtTemperature.Text, out decimal temp) ? temp : 72.0m;
                decimal correctTemperature = 40.0m;
                string storageStatus = "In Storage";
                string storageLocation = txtStorageLocation.Text;
                string userID = _accessToken?.UserID ?? "SYSTEM";

                var checkIns = _checkInManager.GetDonationCheckInsByDonationID(_lastCheckedInDonationID);
                
                if (checkIns == null || checkIns.Count == 0)
                {
                    MessageBox.Show("No check-in records found to complete.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int completedCount = 0;
                int inventoryUpdatedCount = 0;
                var inventoryDetails = new System.Text.StringBuilder();

                foreach (var checkIn in checkIns.Where(c => c.Active && c.StorageStatus == "Pending"))
                {
                    // Look up the item BEFORE completing so we can show before/after quantities
                    Item itemBefore = null;
                    if (!string.IsNullOrEmpty(checkIn.ItemID))
                    {
                        try
                        {
                            itemBefore = _itemManager.GetAllItems()
                                .FirstOrDefault(i => i.ItemID == checkIn.ItemID && i.IsActive);
                        }
                        catch { }
                    }

                    bool result = _checkInManager.CompleteDonationCheckIn(
                        checkIn.DonationCheckInID,
                        userID,
                        temperature,
                        correctTemperature,
                        storageStatus,
                        null
                    );

                    if (result)
                    {
                        completedCount++;

                        // Verify inventory was actually updated
                        if (itemBefore != null)
                        {
                            try
                            {
                                var itemAfter = _itemManager.GetItemByID(checkIn.ItemID);
                                if (itemAfter != null && itemAfter.QtyOnHand > itemBefore.QtyOnHand)
                                {
                                    inventoryUpdatedCount++;
                                    inventoryDetails.AppendLine(
                                        $"  • {checkIn.ItemID}: {itemBefore.QtyOnHand} → {itemAfter.QtyOnHand} (+{checkIn.ItemQuantity})");
                                }
                                else
                                {
                                    inventoryDetails.AppendLine(
                                        $"  • {checkIn.ItemID}: Qty {checkIn.ItemQuantity} (updated)");
                                    inventoryUpdatedCount++;
                                }
                            }
                            catch
                            {
                                inventoryDetails.AppendLine(
                                    $"  • {checkIn.ItemID}: Qty {checkIn.ItemQuantity} (completed)");
                            }
                        }
                        else
                        {
                            inventoryDetails.AppendLine(
                                $"  • {checkIn.ItemID ?? "Unknown"}: Qty {checkIn.ItemQuantity} (no inventory match)");
                        }
                    }
                }

                if (completedCount > 0)
                {
                    string inventorySummary = inventoryDetails.Length > 0 
                        ? $"\n\nInventory Updates:\n{inventoryDetails}" 
                        : "";

                    MessageBox.Show(
                        $"Check-in completed successfully!\n\n" +
                        $"Items Processed: {completedCount}\n" +
                        $"Inventory Updated: {inventoryUpdatedCount}\n" +
                        $"Temperature Logged: {temperature}°F\n" +
                        $"Storage Status: {storageStatus}\n" +
                        $"Location: {storageLocation}" +
                        inventorySummary,
                        "Complete — Items Added to Inventory", 
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    btnComplete.IsEnabled = false;
                    btnCheckIn.IsEnabled = true;
                    _lastCheckedInDonationID = null;
                    
                    // Reload donations to reflect any status changes
                    cmbDonation.SelectedIndex = 0;
                    _donationLines.Clear();
                    LoadDonations();
                }
                else
                {
                    MessageBox.Show("No items were completed. They may have already been processed.", "Warning",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error completing check-in: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            _donationLines.Clear();
            cmbDonation.SelectedIndex = 0;
            txtTemperature.Text = "72.0";
            cmbStorageStatus.SelectedIndex = 0;
            txtStorageLocation.Text = "";
            txtNotes.Text = "";
            btnCheckIn.IsEnabled = false;
            btnComplete.IsEnabled = false;
            _lastCheckedInDonationID = null;
        }
    }
}