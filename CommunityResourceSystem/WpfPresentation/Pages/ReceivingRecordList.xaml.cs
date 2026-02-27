using Azure.Core;
using DataDomain;
using LogicLayer;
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
using WpfPresentation.Pages;

namespace WpfPresentation
{
    /// <summary>
    /// Interaction logic for ReceivingRecordList.xaml  John.S@CommunityResource.com
    /// </summary>
    public partial class ReceivingRecordList : Page
    {
        internal UserVM _accessToken;
        List<ReceivingRecord> _receivingRecordList;
        ReceivingRecordManager _receivingRecordManager;
        UserManager _userManager;
        public ReceivingRecordList(UserVM accessToken)
        {
            InitializeComponent();
            _receivingRecordList = new List<ReceivingRecord>();
            _receivingRecordManager = new ReceivingRecordManager();
            _userManager = new UserManager();

            _receivingRecordList = _receivingRecordManager.RetriveAllReceivingRecords();
            itemsControl_ReceivingRecordList.ItemsSource = _receivingRecordList;
            _accessToken = accessToken;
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

        ///<summary>
        /// Creator: Edward Mkeown, Caspian Wilson
        /// Created: 02/18/2026
        /// Summary: Enables the Creating of a receiving record.
        /// Last updated by: Caspian Wilson
        /// Last updated: 
        /// Changes: LogOut Initial Creation.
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
        /// Last updated: 
        /// Changes: LogOut Initial Creation.
        /// </summary>
        private void ReceivingRecordList_btn_edit_click(object sender, RoutedEventArgs e)
        {
            /// Note: This code snippet was originally written by Edward McKeown on 01/31/2026, and modified by Caspian on 02/12/2026
            // Check authentication
            // TODO: Add additional check for accesstoken for privleges.
            ReceivingRecord receiving = new ReceivingRecord();
            Button textBox = (Button)sender;
            int id = ((ReceivingRecord)textBox.DataContext).ReceivingRecordID;
            ReceivingRecord rec = new ReceivingRecord();
            rec = _receivingRecordManager.RetriveReceivingRecord(id);
            var editPage = new CreateEditReceivingRecord(_accessToken, rec, "edit");
            this.NavigationService.Navigate(editPage);

        }

        private void listBox_ReceivingRecordList_Loaded(object sender, RoutedEventArgs e)
        {
 
        }

        private void listBox_ReceivingRecordList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void ReceivingRecordList_btn_delete_click(object sender, RoutedEventArgs e)
        {

        }

        private void Btn_GoBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}
