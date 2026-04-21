using Azure.Core;
using DataDomain;
using LogicLayer;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
using WpfPresentation.Helpers;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Interaction logic for CreateEditReceivingRecord.xaml
    
    /// </summary>
    public partial class CreateEditReceivingRecord : Page
    {
        private UserVM _accessToken = null;
        private ReceivingRecordManager _receivingRecordManager;
        private BatchManager _batchManager;
        private ItemManager _itemManager;
        private UserManager _userManager;
        private string _indicator;
        private static readonly Regex _numbersOnlyRegex = new Regex("[^0-9.-]+");
        private ReceivingRecord _receivingRecord;
        private List<PerishableBatch> _perishableBatches;
        private List<string> _items;
        private List<User> _users;


        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: Disables all input related to adding data, and enables the simple data display cases.
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/27/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public CreateEditReceivingRecord(UserVM accessToken)
        {
            _accessToken = accessToken;
            _indicator = "create";
            _receivingRecord = new ReceivingRecord();
            _receivingRecordManager = new ReceivingRecordManager();
            _batchManager = new BatchManager();
            _itemManager = new ItemManager();
            _userManager = new UserManager();
            InitializeComponent();

            try {
                _perishableBatches = _batchManager.GetAllPerishableBatches();
                _items = _itemManager.GetAllItemIDs();
                _users = _userManager.GetUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not access database", ex.Message);
                this.NavigationService.GoBack(); ;
            }


            EnableCreate();
            
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: Constructor for Viewing and Editing
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/27/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        public CreateEditReceivingRecord(UserVM accessToken, ReceivingRecord receivingRecord, string indicator)
        {
            _accessToken = accessToken;
            _indicator = indicator;
            _receivingRecord = receivingRecord;
            _receivingRecordManager = new ReceivingRecordManager();
            _batchManager = new BatchManager();
            _itemManager = new ItemManager();
            _userManager = new UserManager();
            InitializeComponent();

            if (_indicator.Equals("view"))
            {
                EnableReadOnly();
            }
            if (_indicator.Equals("edit"))
            {
                EnableEdit();
            }
            if (_indicator.Equals("create"))
            {
                EnableCreate();
            }

        }

        

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/13/2026   
        /// Summary: Disables all input related to adding data, and enables the simple data display cases.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 3/8/2026
        /// What Was Changed: Added Category field
        /// </summary>
        private void EnableReadOnly()
        {
            txtDisplay_Text.Text = "File in Read Only Mode";

            try
            {
                btn_Submit.Visibility = Visibility.Collapsed;

                ReceivingRecordID_Display.Visibility = Visibility.Visible;
                ReceivingRecordID_WarningLabel.Visibility = Visibility.Collapsed;
                ReceivingRecordID_Display_Border.Visibility = Visibility.Visible;
                ReceivingRecordID_Display.Text = _receivingRecord.ReceivingRecordID.ToString();

                PerishableBatchID_Input.Visibility = Visibility.Collapsed;
                PerishableBatchID_Display.Visibility = Visibility.Visible;
                PerishableBatchID_Display_Border.Visibility = Visibility.Visible;
                PerishableBatchID_WarningLabel.Visibility = Visibility.Collapsed;
                PerishableBatchID_Display.Text = _receivingRecord.PerishableBatchID?.ToString() ?? "";

                ItemID_Input.Visibility = Visibility.Collapsed;
                ItemID_Display.Visibility = Visibility.Visible;
                ItemID_Display_Border.Visibility = Visibility.Visible;
                ItemID_WarningLabel.Visibility = Visibility.Collapsed;
                ItemID_Display.Text = _receivingRecord.ItemID;

                DonorID_Input.Visibility = Visibility.Collapsed;
                DonorID_Display.Visibility = Visibility.Visible;
                DonorID_Display_Border.Visibility = Visibility.Visible;
                DonorID_WarningLabel.Visibility = Visibility.Collapsed;
                DonorID_Display.Text = _userManager.GetUser(_receivingRecord.DonorID).Email;

                ReceivingUserID_Input.Visibility = Visibility.Collapsed;
                ReceivingUserID_Display.Visibility = Visibility.Visible;
                ReceivingUserID_Display_Border.Visibility = Visibility.Visible;
                ReceivingUserID_WarningLabel.Visibility = Visibility.Collapsed;
                ReceivingUserID_Display.Text = _userManager.GetUser(_receivingRecord.ReceivingUserID).Email;

                DateReceived_Input.Visibility = Visibility.Collapsed;
                DateReceived_Display.Visibility = Visibility.Visible;
                DateReceived_Display_Border.Visibility = Visibility.Visible;
                DateReceived_WarningLabel.Visibility = Visibility.Collapsed;
                DateReceived_Display.Text = _receivingRecord.DateReceived.ToString();

                Notes_Input.Visibility = Visibility.Collapsed;
                Notes_Display.Visibility = Visibility.Visible;
                Notes_Display_Border.Visibility = Visibility.Visible;
                Notes_WarningLabel.Visibility = Visibility.Collapsed;
                Notes_Display.Text = _receivingRecord.Notes;

                Unit_Input.Visibility = Visibility.Collapsed;
                Unit_Display.Visibility = Visibility.Visible;
                Unit_Display_Border.Visibility = Visibility.Visible;
                Unit_WarningLabel.Visibility = Visibility.Collapsed;
                Unit_Display.Text = _receivingRecord.Unit;

                Category_Input.Visibility = Visibility.Collapsed;
                pnlCategoryTags.Visibility = Visibility.Collapsed;
                Category_Display.Visibility = Visibility.Visible;
                Category_Display_Border.Visibility = Visibility.Visible;
                Category_Display.Text = _receivingRecord.Category ?? "None";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not access database", ex.Message);
                this.NavigationService.GoBack();
            }
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary: Disables all display related to displaying data, and enables editing data.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 3/8/2026
        /// What Was Changed: Added Category field
        
    /// </summary>
        private void EnableEdit()
        {
            txtDisplay_Text.Text = "Leave default and/or blank to leave unchanged";

            try {
                _perishableBatches = _batchManager.GetAllPerishableBatches();
                _items = _itemManager.GetAllItemIDs();
                _users = _userManager.GetUsers();

                // This sector disables the viewing abilities and enables the text input abilities, as well as ensuring the labels are collapsed.

                ReceivingRecordID_Display.Visibility = Visibility.Visible;
                ReceivingRecordID_WarningLabel.Visibility = Visibility.Collapsed;
                ReceivingRecordID_Display_Border.Visibility = Visibility.Visible;
                ReceivingRecordID_Display.Text = _receivingRecord.ReceivingRecordID.ToString();

                PerishableBatchID_Input.Visibility = Visibility.Visible;
                PerishableBatchID_Display.Visibility = Visibility.Collapsed;
                PerishableBatchID_Display_Border.Visibility = Visibility.Collapsed;
                PerishableBatchID_WarningLabel.Visibility = Visibility.Collapsed;
                foreach (var i in _perishableBatches)
                {
                    PerishableBatchID_Input.Items.Add(i.PerishableBatchID);
                }
                PerishableBatchID_Input.IsTextSearchEnabled = true;
                PerishableBatchID_Input.Text = _receivingRecord.PerishableBatchID.ToString();

                ItemID_Input.Visibility = Visibility.Visible;
                ItemID_Display.Visibility = Visibility.Collapsed;
                ItemID_Display_Border.Visibility = Visibility.Collapsed;
                ItemID_WarningLabel.Visibility = Visibility.Collapsed;
                foreach (var i in _items)
                {
                    ItemID_Input.Items.Add(i);
                }
                ItemID_Input.IsTextSearchEnabled = true;
                ItemID_Input.Text = _receivingRecord.ItemID;

                DonorID_Input.Visibility = Visibility.Visible;
                DonorID_Display.Visibility = Visibility.Collapsed;
                DonorID_Display_Border.Visibility = Visibility.Collapsed;
                DonorID_WarningLabel.Visibility = Visibility.Collapsed;
                foreach (var i in _users)
                {
                    DonorID_Input.Items.Add(_userManager.GetUser(i.UserID).Email);
                }
                DonorID_Input.IsTextSearchEnabled = true;
                DonorID_Input.Text = _userManager.GetUser(_receivingRecord.DonorID).Email;

                ReceivingUserID_Input.Visibility = Visibility.Visible;
                ReceivingUserID_Display.Visibility = Visibility.Collapsed;
                ReceivingUserID_Display_Border.Visibility = Visibility.Collapsed;
                ReceivingUserID_WarningLabel.Visibility = Visibility.Collapsed;
                foreach (var i in _users)
                {
                    ReceivingUserID_Input.Items.Add(_userManager.GetUser(i.UserID).Email);
                }
                ReceivingUserID_Input.IsTextSearchEnabled = true;
                ReceivingUserID_Input.Text = _userManager.GetUser(_receivingRecord.ReceivingUserID).Email;

                DateReceived_Input.Visibility = Visibility.Visible;
                DateReceived_Display.Visibility = Visibility.Collapsed;
                DateReceived_Display_Border.Visibility = Visibility.Collapsed;
                DateReceived_WarningLabel.Visibility = Visibility.Collapsed;
                DateReceived_Input.Text = _receivingRecord.DateReceived.ToString();

                Notes_Input.Visibility = Visibility.Visible;
                Notes_Display.Visibility = Visibility.Collapsed;
                Notes_Display_Border.Visibility = Visibility.Collapsed;
                Notes_WarningLabel.Visibility = Visibility.Collapsed;
                Notes_Input.Text = _receivingRecord.Notes;

                Unit_Input.Visibility = Visibility.Visible;
                Unit_Display.Visibility = Visibility.Collapsed;
                Unit_Display_Border.Visibility = Visibility.Collapsed;
                Unit_WarningLabel.Visibility = Visibility.Collapsed;
                Unit_Input.Text = _receivingRecord.Unit;

                Category_Input.Visibility = Visibility.Visible;
                
                pnlCategoryTags.Visibility = Visibility.Visible;
                Category_Input.Text = _receivingRecord.Category;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not access database", ex.Message);
                this.NavigationService.GoBack();
            }
        }

        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/27/2026   
        /// Summary:  Disables all display related to displaying data, and enables adding data.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 3/8/2026
        /// What Was Changed: Added Category field
        
    /// </summary>
        private void EnableCreate()
        {
            // This sector disables the viewing abilities and enables the text input abilities, as well as ensuring the labels are collapsed.

            txtDisplay_Text.Text = "Leave blank to leave unchanged";

            try {
            ReceivingRecordID_Display.Visibility = Visibility.Visible;
            ReceivingRecordID_WarningLabel.Visibility = Visibility.Collapsed;
            ReceivingRecordID_Display_Border.Visibility = Visibility.Visible;
            ReceivingRecordID_Display.Text = "Automatic";

            PerishableBatchID_Input.Visibility = Visibility.Visible;
            PerishableBatchID_Display.Visibility = Visibility.Collapsed;
            PerishableBatchID_Display_Border.Visibility = Visibility.Collapsed;
            PerishableBatchID_WarningLabel.Visibility = Visibility.Collapsed;
            foreach (var i in _perishableBatches)
            {
                PerishableBatchID_Input.Items.Add(i.PerishableBatchID);
            }
            PerishableBatchID_Input.IsTextSearchEnabled = true;

               

            ItemID_Input.Visibility = Visibility.Visible;
            ItemID_Display.Visibility = Visibility.Collapsed;
            ItemID_Display_Border.Visibility = Visibility.Collapsed;
            ItemID_WarningLabel.Visibility = Visibility.Collapsed;
            foreach (var i in _items)
            {
                ItemID_Input.Items.Add(i);
            }
            ItemID_Input.IsTextSearchEnabled = true;
            ItemID_Input.Text = _receivingRecord.ItemID;

            DonorID_Input.Visibility = Visibility.Visible;
            DonorID_Display.Visibility = Visibility.Collapsed;
            DonorID_Display_Border.Visibility = Visibility.Collapsed;
            DonorID_WarningLabel.Visibility = Visibility.Collapsed;
            foreach(var i in _users)
            {
                DonorID_Input.Items.Add(_userManager.GetUser(i.UserID).Email);
            }
            DonorID_Input.IsTextSearchEnabled = true;

            ReceivingUserID_Input.Visibility = Visibility.Visible;
            ReceivingUserID_Display.Visibility = Visibility.Collapsed;
            ReceivingUserID_Display_Border.Visibility = Visibility.Collapsed;
            ReceivingUserID_WarningLabel.Visibility = Visibility.Collapsed;
            
            foreach (var i in _users)
            {
                ReceivingUserID_Input.Items.Add(_userManager.GetUser(i.UserID).Email);
            }
            ReceivingUserID_Input.IsTextSearchEnabled = true;

            DateReceived_Input.Visibility = Visibility.Visible;
            DateReceived_Display.Visibility = Visibility.Collapsed;
            DateReceived_Display_Border.Visibility = Visibility.Collapsed;
            DateReceived_WarningLabel.Visibility = Visibility.Collapsed;
            DateReceived_Input.Text = DateTime.Now.ToString();

            Notes_Input.Visibility = Visibility.Visible;
            Notes_Display.Visibility = Visibility.Collapsed;
            Notes_Display_Border.Visibility = Visibility.Collapsed;
            Notes_WarningLabel.Visibility = Visibility.Collapsed;
            Notes_Input.Text = _receivingRecord.Notes;

            Unit_Input.Visibility = Visibility.Visible;
            Unit_Display.Visibility = Visibility.Collapsed;
            Unit_Display_Border.Visibility = Visibility.Collapsed;
            Unit_WarningLabel.Visibility = Visibility.Collapsed;
            Unit_Input.Text = _receivingRecord.Unit;

            Category_Input.Visibility = Visibility.Visible;
            pnlCategoryTags.Visibility = Visibility.Visible;
            Category_Input.Text = _receivingRecord.Category;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not access database", ex.Message);
                this.NavigationService.GoBack();
            }
        }



        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/13/2026   
        /// Summary: Simple if condition to detect whether the receiving input contains only numbers, then warning the user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 3/8/2026
        /// What Was Changed: Added Category field
        
    /// </summary>
        private void PerishableBatchID_Input_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = _numbersOnlyRegex.IsMatch(e.Text);
        }
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/13/2026   
        /// Summary: Placeholder, just in case.
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/13/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        private void ItemID_Input_TextChanged(object sender, TextChangedEventArgs args)
        {
            
        }
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/13/2026   
        /// Summary: Detects to Ensure this isn't left as null
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/13/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        private void DonorID_Input_TextChanged(object sender, TextChangedEventArgs args)
        {
            
        }
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/13/2026   
        /// Summary: Detects to Ensure this isn't left as null
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/13/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        private void ReceivingUserID_Input_TextChanged(object sender, TextChangedEventArgs args)
        {
            
        }
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/13/2026   
        /// Summary: Placeholder, just in case.
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/13/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        private void Notes_Input_TextChanged(object sender, TextChangedEventArgs args)
        {
           
        }
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/13/2026   
        /// Summary: Placeholder, just in case.
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/13/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        private void Unit_Input_TextChanged(object sender, TextChangedEventArgs args)
        {
            
        }
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026   
        /// Summary: Placeholder, just in case.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 3/8/2026
        /// What Was Changed: Added Category field
        
    /// </summary>

        private void TagButton_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                Category_Input.Text = btn.Content.ToString();
            }
        }
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/13/2026   
        /// Summary: Function for going back
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 2/13/2026
        /// What Was Changed: Initial Creation
        
    /// </summary>
        private void Btn_GoBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.Navigate(new ReceivingRecordList(_accessToken));

            }
        }
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 02/13/2026   
        /// Summary: Function for Submit Button
        /// Last Updated By: Yahya Halim
        /// Last Updated: 3/8/2026
        /// What Was Changed: Added Category field
        
    /// </summary>
        private void btn_Submit_Click(object sender, RoutedEventArgs e)
        {

            // Proving Grounds
            switch (_indicator)
            {
                
                case "edit":
                    if (ReceivingUserID_Input.Text == null)
                    {
                        ReceivingUserID_WarningLabel.Visibility = Visibility.Visible;
                        MessageBox.Show("Receiving User ID: Input must not be null");
                        break;
                    }
                    if (DonorID_Input.Text == null)
                    {
                        DonorID_WarningLabel.Visibility = Visibility.Visible;
                        MessageBox.Show("Donor ID: Input must not be null");
                        break;
                    }
                    if (DateReceived_Input.DisplayDate.Equals(null))
                    {
                        DateReceived_WarningLabel.Visibility = Visibility.Visible;
                        MessageBox.Show("Date Received: Input must not be null");
                        break;
                    }
                    if (Unit_Input.Text == null)
                    {
                        DonorID_WarningLabel.Visibility = Visibility.Visible;
                        MessageBox.Show("Input must not be null");
                        break;
                    }
                    if (ReceivingUserID_Input.Text.Equals(DonorID_Input.SelectedItem))
                    {
                        ReceivingUserID_WarningLabel.Visibility = Visibility.Visible;
                        MessageBox.Show("Donors cannot donate to themselves");
                        break;
                    }

                    //Final Say
                    if ((ReceivingUserID_Input.SelectedItem != null) &&
                       (DonorID_Input.SelectedItem != null) &&
                       (DateReceived_Input.DisplayDate != null) &&
                       (Unit_Input.Text != null) &&
                       (!ReceivingUserID_Input.SelectedItem.Equals(DonorID_Input.SelectedItem)))
                    {

                        if (ItemID_Input.SelectedItem.Equals("null"))
                        {
                            ItemID_Input.Text.Equals(null);
                        }
                        try
                        {
                            int? editBatchId = int.TryParse(PerishableBatchID_Input.Text, out int editParsedBatch) ? editParsedBatch : null;
                            _receivingRecordManager.EditReceivingRecord(
                                Convert.ToInt32(ReceivingRecordID_Display.Text),
                                editBatchId,
                                ItemID_Input.Text,
                                Convert.ToString(_userManager.GetUserByEmail(ReceivingUserID_Input.Text).UserID),
                                Convert.ToString(_userManager.GetUserByEmail(DonorID_Input.Text).UserID),
                                DateReceived_Input.DisplayDate,
                                Notes_Input.Text,
                                Unit_Input.Text,
                                Category_Input.Text);
                            MessageBox.Show("Updated");
                            this.NavigationService.GoBack();
                        } catch (SqlException ex)
                        {
                            MessageBox.Show("Could not access database", ex.Message);
                            this.NavigationService.GoBack();
                        }
                        }
                    break;

                case "create":
                    if (ReceivingUserID_Input.Text == null)
                    {
                        ReceivingUserID_WarningLabel.Visibility = Visibility.Visible;
                        MessageBox.Show("Receiving User ID: Input must not be null");
                        break;
                    }
                    if (DonorID_Input.Text == null)
                    {
                        DonorID_WarningLabel.Visibility = Visibility.Visible;
                        MessageBox.Show("Donor ID: Input must not be null");
                        break;
                    }
                    if (DateReceived_Input.DisplayDate == null)
                    {
                        DateReceived_WarningLabel.Visibility = Visibility.Visible;
                        MessageBox.Show("Date Received: Input must not be null");
                        break;
                    }
                    if (Unit_Input.Text == null)
                    {
                        Unit_WarningLabel.Visibility = Visibility.Visible;
                        MessageBox.Show("Unit: Input must not be null");
                        break;
                    }
                    if (ReceivingUserID_Input.Text.Equals(DonorID_Input.SelectedItem))
                    {
                        ReceivingUserID_WarningLabel.Visibility = Visibility.Visible;
                        MessageBox.Show("Donors cannot donate to themselves");
                        break;
                    }

                    //Final Say
                    try {
                    if ((ReceivingUserID_Input.SelectedItem != null) &&
                       (DonorID_Input.SelectedItem != null) &&
                       (DateReceived_Input.DisplayDate != null) &&
                       (Unit_Input.Text != null) &&
                       (!ReceivingUserID_Input.SelectedItem.Equals(DonorID_Input.SelectedItem)))
                    {

                        if (ItemID_Input.SelectedItem.Equals("null"))
                        {
                            ItemID_Input.Text.Equals(null);
                        }
                        int? createBatchId = int.TryParse(PerishableBatchID_Input.Text, out int createParsedBatch) ? createParsedBatch : null;
                        _receivingRecordManager.AddReceivingRecord(
                            createBatchId,
                            ItemID_Input.Text,
                            Convert.ToString(_userManager.GetUserByEmail(ReceivingUserID_Input.Text).UserID),
                            Convert.ToString(_userManager.GetUserByEmail(DonorID_Input.Text).UserID),
                            DateReceived_Input.DisplayDate,
                            Notes_Input.Text,
                            Unit_Input.Text,
                            Category_Input.Text);
                        MessageBox.Show("Created!");
                            this.NavigationService.GoBack();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Could not access database", ex.Message);
                        this.NavigationService.GoBack();
                    }
                    break;
            }
        }
    }
}

