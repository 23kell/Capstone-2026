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
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/06/2026
    /// Summary: Code behind for pgManageDonationDrives.xaml (UC-7.3.7).
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/06/2026



    /// </summary>
    public partial class pgManageDonationDrives : Page
    {
        private MainWindow _parent;
        private IDonationDriveManager _driveManager;
        private List<DonationDrive> _allDrives;

        public pgManageDonationDrives(MainWindow parent)
        {
            InitializeComponent();
            _parent = parent;
            _driveManager = new DonationDriveManager();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshDrives();
        }

        private void RefreshDrives()
        {
            try
            {
                _allDrives = _driveManager.GetAllDonationDrives();
                PopulateLocations();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading donation drives.\n" + ex.Message, "Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PopulateLocations()
        {
            var selectedLoc = cboLocationFilter.SelectedItem as ComboBoxItem;
            string selectedText = selectedLoc?.Content.ToString() ?? "All Locations";

            cboLocationFilter.Items.Clear();
            cboLocationFilter.Items.Add(new ComboBoxItem { Content = "All Locations", IsSelected = (selectedText == "All Locations") });

            var locations = _allDrives.Select(d => d.Location).Distinct().OrderBy(l => l);
            foreach (var loc in locations)
            {
                cboLocationFilter.Items.Add(new ComboBoxItem { Content = loc, IsSelected = (selectedText == loc) });
            }
        }

        private void ApplyFilter()
        {
            if (_allDrives == null) return;

            var selectedLocItem = cboLocationFilter.SelectedItem as ComboBoxItem;
            string selectedLoc = selectedLocItem?.Content.ToString() ?? "All Locations";

            if (selectedLoc == "All Locations")
            {
                dgDrives.ItemsSource = _allDrives;
            }
            else
            {
                dgDrives.ItemsSource = _allDrives.Where(d => d.Location == selectedLoc).ToList();
            }
        }

        private void cboLocationFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void btnEditTotal_Click(object sender, RoutedEventArgs e)
        {
            OpenEditDialog();
        }

        private void dgDrives_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            OpenEditDialog();
        }

        private void OpenEditDialog()
        {
            var selectedDrive = dgDrives.SelectedItem as DonationDrive;
            if (selectedDrive == null)
            {
                MessageBox.Show("Please select a donation drive to edit.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // check if drive started (alt flow 3a)
            if (selectedDrive.StartDate > DateTime.Today)
            {
                MessageBox.Show("This drive has not yet started. There is not a total donation amount.", "Drive Not Started", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Open popup/window for editing
            var editWindow = new frmEditDriveTotal(selectedDrive, _driveManager);
            bool? result = editWindow.ShowDialog();

            if (result == true)
            {
                RefreshDrives();
            }
        }
    }
}
