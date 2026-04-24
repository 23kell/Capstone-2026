using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim (implemented by Antigravity)
    /// Created: 04/17/2026
    /// Summary: Interaction logic for pgViewDropOffAppointments.xaml.
    ///          Allows users to view their active donation drop-off appointments.
    /// </summary>
    public partial class pgViewDropOffAppointments : Page
    {
        private IDonationDropOffTimeManager _manager;
        private UserVM _user;
        private MainWindow _parent;
        private List<DonationDropOffTime> _appointments;

        public pgViewDropOffAppointments(UserVM user, MainWindow parent)
        {
            _user = user;
            _parent = parent;
            _manager = new DonationDropOffTimeManager();
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            try
            {
                _appointments = _manager.GetDropOffTimesByUser(_user.UserID);
                UpdateDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load appointments: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateDataGrid()
        {
            if (_appointments == null) return;

            var filtered = _appointments;
            var selectedItem = cmbStatusFilter.SelectedItem as ComboBoxItem;
            if (selectedItem != null && selectedItem.Content.ToString() != "All")
            {
                filtered = _appointments.Where(a => a.Status == selectedItem.Content.ToString()).ToList();
            }

            dgAppointments.ItemsSource = filtered;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAppointments();
        }

        private void cmbStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDataGrid();
        }

        private void btnCancelAppointment_Click(object sender, RoutedEventArgs e)
        {
            var appointment = (DonationDropOffTime)((Button)sender).Tag;
            if (appointment == null) return;

            if (appointment.Status == "Completed" || appointment.Status == "Cancelled")
            {
                MessageBox.Show("Cannot cancel an appointment that is already " + appointment.Status.ToLower() + ".", "Invalid Action", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to cancel this appointment for " + appointment.DropOffDate.ToShortDateString() + "?", "Confirm Cancel", MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (result == MessageBoxResult.OK)
            {
                try
                {
                    if (_manager.UpdateDropOffTimeStatus(appointment.DropOffTimeID, _user.UserID, "Cancelled"))
                    {
                        MessageBox.Show("Appointment cancelled successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadAppointments();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not cancel appointment: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
