// Creator:        Mouftaou Orou Dramani
// Created:        04/23/2026
// Summary:        Code-behind for MyAppointmentsPage.xaml.
//                 Implements SR-UC-22 (Cancel an Appointment) and SR-UC-23 (View
//                 Upcoming Appointment Details). On load it retrieves the logged-in
//                 user's upcoming confirmed appointments via IAppointmentManager and
//                 binds them to a DataGrid. Selecting a row opens a detail panel with
//                 service, date, time, location, and provider contact information.
//                 The Cancel Appointment button prompts the user to confirm, then calls
//                 IAppointmentManager.CancelAppointment and refreshes the list.
// Last Updated By: Mouftaou Orou Dramani
// Last Updated:   04/23/2026
// What Was Changed: Initial Creation

using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/23/2026
    /// Summary: Interaction logic for the My Appointments page. Allows the authenticated
    ///          user to view all upcoming confirmed appointments (SR-UC-23) and cancel
    ///          any of them with an optional reason (SR-UC-22).
    /// </summary>
    public partial class MyAppointmentsPage : Page
    {
        private readonly MainWindow _parent;
        private readonly UserVM _user;
        private readonly IAppointmentManager _appointmentManager;

        private List<AppointmentSlotVM> _appointments = new();
        private AppointmentSlotVM? _selectedAppointment;

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Constructs the page, initialises the appointment manager, and loads
        ///          upcoming appointments for the logged-in user.
        /// </summary>
        public MyAppointmentsPage(MainWindow parent, UserVM user)
        {
            InitializeComponent();
            _parent = parent;
            _user   = user ?? throw new ArgumentNullException(nameof(user));
            _appointmentManager = new AppointmentManager();

            LoadAppointments();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Retrieves upcoming confirmed appointments from the logic layer and
        ///          binds them to the DataGrid. Shows an empty-state message when the
        ///          user has no upcoming appointments.
        /// </summary>
        private void LoadAppointments()
        {
            try
            {
                _appointments = _appointmentManager.GetUpcomingAppointmentsByUserID(_user.UserID!);
                dgAppointments.ItemsSource = _appointments;

                if (_appointments.Count == 0)
                {
                    txtNoAppointments.Visibility = Visibility.Visible;
                }
                else
                {
                    txtNoAppointments.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load your appointments.\n\n" + ex.Message,
                    "Load Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Reveals the detail panel and populates it when a row is selected.
        /// </summary>
        private void dgAppointments_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedAppointment = dgAppointments.SelectedItem as AppointmentSlotVM;

            if (_selectedAppointment == null)
            {
                HideDetailPanel();
                return;
            }

            txtDetailService.Text =
                _selectedAppointment.ServiceName;

            txtDetailDateTime.Text =
                $"Date:  {_selectedAppointment.SlotDateDisplay}  ·  Time: {_selectedAppointment.SlotTimeDisplay}";

            txtDetailDuration.Text =
                _selectedAppointment.DurationMinutes.HasValue
                    ? $"Duration:  {_selectedAppointment.DurationMinutes} minutes"
                    : "Duration:  N/A";

            txtDetailType.Text =
                $"Service Type:  {_selectedAppointment.ServiceType}";

            txtDetailLocation.Text =
                $"Location:  {_selectedAppointment.LocationDisplay}";

            txtDetailProviderPhone.Text =
                string.IsNullOrWhiteSpace(_selectedAppointment.ProviderPhone)
                    ? "Phone:  N/A"
                    : $"Phone:  {_selectedAppointment.ProviderPhone}";

            txtDetailProviderEmail.Text =
                string.IsNullOrWhiteSpace(_selectedAppointment.ProviderEmail)
                    ? "Email:  N/A"
                    : $"Email:  {_selectedAppointment.ProviderEmail}";

            txtDetailNotes.Text =
                string.IsNullOrWhiteSpace(_selectedAppointment.Notes)
                    ? "(none)"
                    : _selectedAppointment.Notes;

            txtCancelReason.Clear();
            pnlDetail.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Confirms the cancellation with the user, then calls
        ///          IAppointmentManager.CancelAppointment. Refreshes the list on success.
        /// </summary>
        private void btnCancelAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedAppointment == null) return;

            MessageBoxResult confirm = MessageBox.Show(
                $"Are you sure you want to cancel your appointment?\n\n" +
                $"  Service:  {_selectedAppointment.ServiceName}\n" +
                $"  Date:     {_selectedAppointment.SlotDateDisplay}\n" +
                $"  Time:     {_selectedAppointment.SlotTimeDisplay}\n\n" +
                "This action cannot be undone.",
                "Confirm Cancellation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                string? reason = string.IsNullOrWhiteSpace(txtCancelReason.Text)
                    ? null
                    : txtCancelReason.Text.Trim();

                _appointmentManager.CancelAppointment(
                    _selectedAppointment.BookingID,
                    _user.UserID!,
                    reason);

                MessageBox.Show(
                    $"Your appointment for \"{_selectedAppointment.ServiceName}\" on " +
                    $"{_selectedAppointment.SlotDateDisplay} has been cancelled.",
                    "Appointment Cancelled",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                HideDetailPanel();
                dgAppointments.SelectedItem = null;
                LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The appointment could not be cancelled.\n\n" + ex.Message,
                    "Cancellation Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Hides the detail panel and clears the current selection.
        /// </summary>
        private void btnCloseDetail_Click(object sender, RoutedEventArgs e)
        {
            dgAppointments.SelectedItem = null;
            HideDetailPanel();
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Navigates back to the previous page (Home).
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            _parent.FeatureFrame.Navigate(new HomePage(_user));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Hide the detail panel.
        /// </summary>
        private void HideDetailPanel()
        {
            pnlDetail.Visibility = Visibility.Collapsed;
            _selectedAppointment = null;
        }
    }
}
