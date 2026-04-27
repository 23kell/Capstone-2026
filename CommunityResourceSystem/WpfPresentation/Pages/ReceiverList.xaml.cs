using Azure.Core;
using DataDomain;
using LogicLayer;
using Microsoft.Data.SqlClient;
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
    /// Interaction logic for ReceiverList.xaml
    /// </summary>
    public partial class ReceiverList : Page
    {
        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 04/03/2026
        /// Summary: Default fields 
        /// Last updated by: Caspian Wilson
        /// Last updated: 04/03/2026
        /// Changes: Adding extra fields needed to make sorting, searching, and filtering work.
        /// </summary>
        internal UserVM _accessToken;
        List<ReceivingRecordVM> _receivingRecordListVM;
        ReceivingRecordManager _receivingRecordManager;
        UserManager _userManager;

        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 04/03/2026
        /// Summary: Default constructor
        /// Last updated by: Caspian Wilson
        /// Last updated: 04/03/2026
        /// Changes: Initial Creation
        /// </summary>
        public ReceiverList(UserVM accessToken)
        {
            try
            {
                InitializeComponent();
                _receivingRecordListVM = new List<ReceivingRecordVM>();
                _receivingRecordManager = new ReceivingRecordManager();
                _userManager = new UserManager();
                _accessToken = accessToken;

                ReceiverAssembler(_receivingRecordListVM);

                cmbSort_Receivers.SelectedItem = citByReceivngID;

                _receivingRecordListVM = new List<ReceivingRecordVM>();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not access database", ex.Message);
                this.NavigationService.GoBack();
            }
        }
        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 04/09/2026
        /// Summary: Helper method only useful in this file that will make a list of receivers
        /// Last updated by: Caspian Wilson
        /// Last updated: 03/05/2026
        /// Changes: Initial Creation.
        /// </summary>
        public List<ReceivingRecordVM> ReceiverAssembler(List<ReceivingRecordVM> receivingRecordList)
        {
            List<ReceivingRecordVM> templist = _receivingRecordManager.RetriveAllReceivingRecordsVM();
            

            foreach (var t in templist)
            {
                int weenis = 0;
                foreach (var r in receivingRecordList)
                {
                    if (r.Email.Contains(t.Email))
                    {
                        weenis++;
                        t.ReceivingRecordID = r.ReceivingRecordID;
                    }
                }
                if (weenis <= 0)
                {
                    receivingRecordList.Add(t);
                }
            }

            itemsControl_ReceivierList.ItemsSource = receivingRecordList;

            return receivingRecordList;
        }

        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 03/05/2026
        /// Summary: Constructor made to handle sorting, searching, and filtering 
        /// Last updated by: Caspian Wilson
        /// Last updated: 03/05/2026
        /// Changes: Initial Creation.
        /// </summary>
        public ReceiverList(UserVM accessToken, List<ReceivingRecordVM> newlist)
        {
            InitializeComponent();
            _receivingRecordListVM = new List<ReceivingRecordVM>();
            _receivingRecordManager = new ReceivingRecordManager();
            _userManager = new UserManager();


            itemsControl_ReceivierList.ItemsSource = newlist;
            _accessToken = accessToken;
        }


        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 04/10/2026
        /// Summary: Fires off when the selection changes
        /// Last updated by: Caspian Wilson
        /// Last updated: 04/10/2026
        /// Changes: Initial Creation
        /// </summary>
        private void btn_view_record_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                /// Note: This code snippet was originally written by Edward McKeown on 01/31/2026, and modified by Caspian on 04/10/2026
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
        /// Creator: Caspian Wilson
        /// Created: 04/09/2026
        /// Summary: Fires off when view user button is clicked
        /// Last updated by: Caspian Wilson
        /// Last updated: 04/09/2026
        /// Changes: Initial Creation
        /// </summary>
        private void btn_view_user_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                /// Note: This code snippet was originally written by Edward McKeown on 01/31/2026, and modified by Caspian on 04/04/2026
                // Check authentication
                Button textBox = (Button)sender;
                string? rid = "";
                User user = new User();

                if (((ReceivingRecord)textBox.DataContext).ReceivingUserID != null)
                {
                    rid = ((ReceivingRecord)textBox.DataContext).ReceivingUserID;
                    user = _userManager.GetUser(rid);
                }
                else
                {
                    MessageBox.Show("That user is null or dosen't exist");
                    this.NavigationService.GoBack();
                }
                var editPage = new SelectUserAdminPage(user);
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
        /// Created: 04/09/2026
        /// Summary: Sorts, Filters, And Searches the list when needed.
        /// Last updated by: Caspian Wilson
        /// Last updated: 04/09/2026
        /// Changes: Initial Creation
        /// </summary>
        private void ChangeList()
        {
            try
            {
                ReceiverAssembler(_receivingRecordListVM);

                // Sort Sector
                if (cmbSort_Receivers.SelectedItem.Equals(citByReceivngID))
                {
                    _receivingRecordListVM = _receivingRecordListVM.OrderBy(x => x.ReceivingRecordID).ToList();
                }
                if (cmbSort_Receivers.SelectedItem.Equals(citSortByEmail))
                {
                    _receivingRecordListVM = _receivingRecordListVM.OrderBy(x => x.Email).ToList();
                }
                if (cmbSort_Receivers.SelectedItem.Equals(citByUserID))
                {
                    _receivingRecordListVM = _receivingRecordListVM.OrderBy(x => x.ReceivingUserID).ToList();
                }

                //Search Sector
                if (!tbxReceivingRecordSearchbyID.Text.Equals(""))
                {
                    _receivingRecordListVM = _receivingRecordListVM.Where(s => s.ReceivingRecordID.ToString().StartsWith(tbxReceivingRecordSearchbyID.Text)).ToList();
                }
                if (!tbxReceivingRecordSearchbyEmail.Text.Equals(""))
                {
                    _receivingRecordListVM = _receivingRecordListVM.Where(s => s.Email.StartsWith
                    (tbxReceivingRecordSearchbyEmail.Text)).ToList();
                }

                //Filter Sector
                if (!tbxReceivingRecordFilterOutID.Text.Equals(""))
                {
                    _receivingRecordListVM = _receivingRecordListVM.Where(s => !s.ReceivingRecordID.ToString().StartsWith(tbxReceivingRecordFilterOutID.Text)).ToList();
                }
                if (!tbxReceivingRecordFilterOutEmail.Text.Equals(""))
                {
                    _receivingRecordListVM = _receivingRecordListVM.Where(s => !s.Email.ToString().StartsWith
                    (tbxReceivingRecordFilterOutEmail.Text)).ToList();
                }


                itemsControl_ReceivierList.ItemsSource = _receivingRecordListVM;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Could not access database", ex.Message);
                this.NavigationService.GoBack();
            }
        }

        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 04/09/2026
        /// Summary: Fires off when the selection changes
        /// Last updated by: Caspian Wilson
        /// Last updated: 04/09/2026
        /// Changes: Initial Creation
        /// </summary>
        private void cmbSort_ReceiverList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ChangeList();
        }

        private void btn_view_record_list_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button textBox = (Button)sender;
                int id = ((ReceivingRecord)textBox.DataContext).ReceivingRecordID;
                ReceivingRecord rec = new ReceivingRecord();
                rec = _receivingRecordManager.RetriveReceivingRecord(id);
                var editPage = new ReceivingRecordList(_accessToken);
                // var editPage = new ReceivingRecordList(_accessToken, rec); This is commented out for now to avoid app breaking
                this.NavigationService.Navigate(editPage);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not access database", ex.Message);
                this.NavigationService.GoBack();
            }
        }

        private void Btn_Go_Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }


        ///<summary>
        /// Creator: Caspian Wilson
        /// Created: 04/10/2026
        /// Summary: Fires off when search button pushed
        /// Last updated by: Caspian Wilson
        /// Last updated: 04/10/2026
        /// Changes: Initial Creation
        /// </summary>
        private void btnReceivingRecordSearch_Click(object sender, RoutedEventArgs e)
        {
            ChangeList();
        }
    }
}
