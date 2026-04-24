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
using System.Windows.Shapes;
using DataDomain;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/06/2026
    /// Summary: Code behind for frmEditDriveTotal.xaml (UC-7.3.7).
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/06/2026



    /// </summary>
    public partial class frmEditDriveTotal : Window
    {
        private DonationDrive _drive;
        private IDonationDriveManager _driveManager;

        public frmEditDriveTotal(DonationDrive drive, IDonationDriveManager driveManager)
        {
            InitializeComponent();
            _drive = drive;
            _driveManager = driveManager;
            lblDriveName.Text = _drive.DriveName;
            txtTotal.Text = _drive.TotalDonationAmount.ToString("F2");
        }

        private void btnConfirm_Click(object sender, RoutedEventArgs e)
        {
            decimal newTotal;
            if (!decimal.TryParse(txtTotal.Text, out newTotal))
            {
                MessageBox.Show("Please enter a valid numeric total.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_driveManager.UpdateDriveTotal(_drive.DriveID, _drive.TotalDonationAmount, newTotal))
                {
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Update failed. Data may have been updated by another user.", "Update Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating drive total.\n" + ex.Message, "Update Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
