using Azure.Core;
using DataDomain;
using LogicLayer;
using Microsoft.Data.SqlClient;
using System;
using System.Buffers;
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
using WpfPresentation.Pages;

namespace WpfPresentation
{
    /// <summary>
    /// Interaction logic for ReceivingRecordList.xaml  John.S@CommunityResource.com
    /// </summary>
    public partial class ReceivingRecordList : Page
    {
        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 02/18/2026
        /// Summary: Default fields 
        /// Last updated by: Caspian Wilson
        /// Last updated: 03/05/2026
        /// Changes: Adding extra fields needed to make sorting, searching, and filtering work.
        /// </summary>
        internal UserVM _accessToken;
        List<ReceivingRecord> _receivingRecordList;
        List<ReceivingRecord> _receivingRecordListWithEmail;
        ReceivingRecordManager _receivingRecordManager;
        UserManager _userManager;

        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 02/18/2026
        /// Summary: Default constructor
        /// Last updated by: Caspian Wilson
        /// Last updated: 03/05/2026
        /// Changes: Adding extra content needed to make sorting, searching, and filtering work.
        /// </summary>
        public ReceivingRecordList(UserVM accessToken)
        {
            try {
                InitializeComponent();
                _receivingRecordList = new List<ReceivingRecord>();
                _receivingRecordManager = new ReceivingRecordManager();
                _userManager = new UserManager();

                cmbSort_ReceivingRecords.SelectedItem = citByID;

                _receivingRecordList = _receivingRecordManager.RetriveAllReceivingRecords();
                _receivingRecordListWithEmail = _receivingRecordList;
                _accessToken = accessToken;


                cmbDonorPicker.Items.Add("null");
                foreach (var i in _receivingRecordList)
                {
                    if (!cmbDonorPicker.Items.Cast<string>().Contains(_userManager.GetUser(i.DonorID).Email))
                    {
                        cmbDonorPicker.Items.Add(_userManager.GetUser(i.DonorID).Email);
                    }
                }
                cmbDonorPicker.SelectedIndex = 0;

                    itemsControl_ReceivingRecordList.ItemsSource = _receivingRecordList;

                    this.Loaded += Page_Loaded;

                }
            catch (Exception ex)
            {
                MessageBox.Show("Could not access database", ex.Message);
                this.NavigationService.GoBack();
            }
        }

        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 03/05/2026
        /// Summary: Constructor made to handle sorting, searching, and filtering 
        /// Last updated by: Caspian Wilson
        /// Last updated: 03/05/2026
        /// Changes: Initial Creation.
        /// </summary>
        public ReceivingRecordList(UserVM accessToken, List<ReceivingRecord> newlist)
        {
            InitializeComponent();
            _receivingRecordList = new List<ReceivingRecord>();
            _receivingRecordManager = new ReceivingRecordManager();
            _userManager = new UserManager();

            
            itemsControl_ReceivingRecordList.ItemsSource = newlist;
            _accessToken = accessToken;

            this.Loaded += Page_Loaded;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ChangeList();
        }

        ///<summary>
        /// Creator: Edward Mkeown, Caspian Wilson
        /// Created: 02/12/2026
        /// Summary: Enables the viewing of a receiving record.
        /// Last updated by: Caspian Wilson
        /// Last updated: 
        /// Changes: LogOut Initial Creation.
        /// </summary>
        private void ReceivingRecordList_btn_view_click(object sender, RoutedEventArgs e)
        {
            try {
                /// Note: This code snippet was originally written by Edward McKeown on 01/31/2026, and modified by Caspian on 02/12/2026
                // Check authentication
                ReceivingRecord receiving = new ReceivingRecord();
                Button textBox = (Button)sender;
                int id = ((ReceivingRecord)textBox.DataContext).ReceivingRecordID;
                ReceivingRecord rec = new ReceivingRecord();
                rec = _receivingRecordManager.RetriveReceivingRecord(id);
                var editPage = new CreateEditReceivingRecord(_accessToken, rec, "view");
                this.NavigationService.Navigate(editPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not access database", ex.Message);
                this.NavigationService.GoBack();
            }

}

        ///<summary>
        /// Creator: Edward Mkeown, Caspian Wilson
        /// Created: 02/18/2026
        /// Summary: Enables the Creating of a receiving record.
        /// Last updated by: Caspian Wilson
        /// Last updated: 02/18/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void Btn_Create_Click(object sender, RoutedEventArgs e)
        {
            /// Note: This code snippet was originally written by Edward McKeown on 01/31/2026, and modified by Caspian on 02/12/2026
            // Check authentication
            // TODO: Add additional check for accesstoken for privleges.
            ReceivingRecord receiving = new ReceivingRecord();
            Button textBox = (Button)sender;
            var createPage = new CreateEditReceivingRecord(_accessToken);
            this.NavigationService.Navigate(createPage);

        }

        ///<summary>
        /// Creator: Edward Mkeown, Caspian Wilson
        /// Created: 02/18/2026
        /// Summary: Enables the Updating of a receiving record.
        /// Last updated by: Caspian Wilson
        /// Last updated: 02/18/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void ReceivingRecordList_btn_edit_click(object sender, RoutedEventArgs e)
        {
            /// Note: This code snippet was originally written by Edward McKeown on 01/31/2026, and modified by Caspian on 02/12/2026
            // Check authentication
            // TODO: Add additional check for accesstoken for privleges.
            try
            {
                ReceivingRecord receiving = new ReceivingRecord();
                Button textBox = (Button)sender;
                int id = ((ReceivingRecord)textBox.DataContext).ReceivingRecordID;
                ReceivingRecord rec = new ReceivingRecord();
                rec = _receivingRecordManager.RetriveReceivingRecord(id);
                var editPage = new CreateEditReceivingRecord(_accessToken, rec, "edit");
                this.NavigationService.Navigate(editPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not access database", ex.Message);
                this.NavigationService.GoBack();
            }

        }
        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 02/18/2026
        /// Summary: Placeholder
        /// Last updated by: Caspian Wilson
        /// Last updated: 02/18/2026
        /// Changes: Initial Creation
        /// </summary>
        private void listBox_ReceivingRecordList_Loaded(object sender, RoutedEventArgs e)
        {
 
        }
        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 02/18/2026
        /// Summary: Placeholder
        /// Last updated by: Caspian Wilson
        /// Last updated: 02/18/2026
        /// Changes: Initial Creation
        /// </summary>
        private void listBox_ReceivingRecordList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 03/27/2026
        /// Summary: Button designed to offer the deletion or restoration of an item.
        /// Last updated by: Caspian Wilson
        /// Last updated: 03/27/2026
        /// Changes: Initial Creation
        /// </summary>
        private void ReceivingRecordList_btn_delete_click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure?", "This action is not permanent", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                Button textBox = (Button)sender;
                if (txt_deleteRestore.Text.Equals("Delete"))
                {
                    _receivingRecordManager.ToggleReceivingRecord(((ReceivingRecord)textBox.DataContext).ReceivingRecordID, false);
                    ChangeList();
                }
                else
                {
                    _receivingRecordManager.ToggleReceivingRecord(((ReceivingRecord)textBox.DataContext).ReceivingRecordID, true);
                    ChangeList();
                }
            }
        }

        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 02/28/2026
        /// Summary: Button designed to allow people to go back.
        /// Last updated by: Caspian Wilson
        /// Last updated: 02/28/2026
        /// Changes: Initial Creation
        /// </summary>
        private void Btn_GoBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 03/06/2026
        /// Summary: Sorts, Filters, And Searches the list when needed.
        /// Last updated by: Caspian Wilson
        /// Last updated: 03/06/2026
        /// Changes: Initial Creation
        /// </summary>
        private void ChangeList()
        {
            try
            {
                List<ReceivingRecord> templist = new List<ReceivingRecord>();
                templist = _receivingRecordManager.RetriveAllReceivingRecords();

                foreach (var i in templist)
                {
                    i.ReceivingUserID = _userManager.GetUser(i.ReceivingUserID).Email;
                    i.DonorID = _userManager.GetUser(i.DonorID).Email;
                }



                //Active Filter Section
                List<ReceivingRecord> filterlist = new List<ReceivingRecord>();

                if (btn_DeletedList.Content.Equals("See Deleted List"))
                {
                    foreach (var i in templist)
                    {
                        if (i.Active == true)
                        {
                            filterlist.Add(i);
                        }
                    }
                    templist = filterlist;
                }
                else
                {
                    foreach (var i in templist)
                    {
                        if (i.Active == false)
                        {
                            filterlist.Add(i);
                        }
                    }
                    templist = filterlist;
                }

                // Date Filter Sector
                List<ReceivingRecord> newlist = new List<ReceivingRecord>();
                try
                {
                    foreach (var r in templist)
                    {
                        if (DateTime.Compare(r.DateReceived, dtpDatePicker.SelectedDate ?? DateTime.MinValue) >= 0)
                        {
                            newlist.Add(r);
                        }
                    }
                    templist = newlist;
                }
                catch (NullReferenceException e)
                {
                    //continue
                }

                // Donor Filter Selector

                if (cmbDonorPicker.SelectedIndex > 0)
                {

                    templist = templist.Where(s =>
                    s.DonorID != null &&
                    s.DonorID.Equals(_userManager.GetUserByEmail((string)cmbDonorPicker.SelectedItem).Email)).
                    ToList();
                }

                // Sort Sector
                if (cmbSort_ReceivingRecords.SelectedItem.Equals(citSortByItem))
                {
                    templist = templist.OrderBy(x => x.ItemID).ToList();
                }
                if (cmbSort_ReceivingRecords.SelectedItem.Equals(citSortByDate))
                {
                    templist = templist.OrderBy(x => x.DateReceived).ToList();
                }
                if (cmbSort_ReceivingRecords.SelectedItem.Equals(citByID))
                {
                    templist = templist.OrderBy(x => x.ReceivingRecordID).ToList();
                }


                //Search Sector
                if (!tbxReceivingRecordSearch.Text.Equals(""))
                {
                    templist = templist.Where(s => s.ReceivingRecordID.ToString().StartsWith(tbxReceivingRecordSearch.Text)).ToList();
                }

                /*
                 // Figure this one out if needed, for now, it breaks the entire program
                if (changer == true)
                {
                    templist.RemoveAll(s => s.ReceivingRecordID == _haunting_record.ReceivingRecordID);
                    _receivingRecordList.Add(_haunting_record);

                    templist.AddRange(_receivingRecordList);
                    _receivingRecordList = templist;
                }
                else
                {
                    _receivingRecordList = templist;
                }
                */
                _receivingRecordList = templist;
                itemsControl_ReceivingRecordList.ItemsSource = _receivingRecordList;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not access database", ex.Message);
                this.NavigationService.GoBack();
            }
        }

        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 03/06/2026
        /// Summary: A method stating to change the list when something is changed in the sorting combobox
        /// Last updated by: Caspian Wilson
        /// Last updated: 03/06/2026
        /// Changes: Initial Creation
        /// </summary>
        private void cmbSort_ReceivingRecords_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ChangeList();
        }

        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 03/06/2026
        /// Summary: A method stating to change the list when something is changed in the searching combobox
        /// Last updated by: Caspian Wilson
        /// Last updated: 03/06/2026
        /// Changes: Initial Creation
        /// </summary>
        private void btnReceivingRecordSearch_Click(object sender, RoutedEventArgs e)
        {
            ChangeList();
        }

        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 04/12/2026
        /// Summary: A method for calling the delete receiving record when needed.
        /// Last updated by: Caspian Wilson
        /// Last updated: 03/06/2026
        /// Changes: Initial Creation
        /// </summary>
        private void Btn_Delete_Click(object sender, RoutedEventArgs e)
        {
            if (btn_DeletedList.Content.Equals("See Deleted List"))
            {
                btn_DeletedList.Content = "See Normal List";
                txt_deleteRestore.Text = "Restore";
            }
            else
            {
                btn_DeletedList.Content = "See Deleted List";
                txt_deleteRestore.Text = "Delete";
            }
            ChangeList();
        }

        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 04/03/2026
        /// Summary: Receiver List Access Function
        /// Last updated by: Caspian Wilson
        /// Last updated: 04/03/2026
        /// Changes: Initial Creation
        /// </summary>
        private void Btn_ReceiverList_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var editPage = new ReceiverList(_accessToken);
                this.NavigationService.Navigate(editPage);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not access database", ex.Message);
                this.NavigationService.GoBack();
            }
        }
    }
}
