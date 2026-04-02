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
    /// Creator: Edward McKeown
    /// Created: 03/21/2026
    /// Summary: Code-behind for ResourceUpdateManagePage. Handles three states:
    ///          Create  — blank form, saves via CreateResourceUpdate (CRS-SP-44)
    ///          Edit    — pre-populated form, saves via ModifyResourceUpdate (CRS-SP-48)
    ///          Deactivate — confirmation panel, calls RemoveResourceUpdate (CRS-SP-49)
    ///          Staff/Admin only. ServiceList dropdown only shown in Create state.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/21/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public partial class ResourceUpdateManagePage : Page
    {
        public enum PageState { Create, Edit, Deactivate }

        private readonly IResourceUpdateManager _manager;
        private readonly UserVM _accessToken;
        private readonly PageState _state;
        private readonly ResourceUpdate? _existing;

        // ── Constructors ─────────────────────────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Create constructor (CRS-SP-44) — blank form.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ResourceUpdateManagePage(UserVM accessToken)
        {
            _accessToken = accessToken;
            _state = PageState.Create;
            _manager = new ResourceUpdateManager();
            InitializeComponent();
            Loaded += Page_Loaded;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Edit/Deactivate constructor (CRS-SP-48/49) — pre-populated.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ResourceUpdateManagePage(
            UserVM accessToken,
            ResourceUpdate existing,
            PageState state,
            IResourceUpdateManager manager)
        {
            _accessToken = accessToken;
            _existing = existing;
            _state = state;
            _manager = manager;
            InitializeComponent();
            Loaded += Page_Loaded;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Dispatches page setup to the appropriate method based on
        ///          the current PageState (Create, Edit, or Deactivate).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            switch (_state)
            {
                case PageState.Create:
                    SetupCreate();
                    break;
                case PageState.Edit:
                    SetupEdit();
                    break;
                case PageState.Deactivate:
                    SetupDeactivate();
                    break;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Create constructor accepting an injected manager instance.
        ///          Used when navigating from the list page which already has a manager.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ResourceUpdateManagePage(
            UserVM accessToken,
            IResourceUpdateManager manager)
        {
            _accessToken = accessToken;
            _state = PageState.Create;
            _manager = manager;
            InitializeComponent();
            Loaded += Page_Loaded;
        }

        // ── Setup methods ─────────────────────────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Configures page for Create state (CRS-SP-44).
        ///          Loads ServiceList dropdown, shows blank form.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void SetupCreate()
        {
            txtPageTitle.Text = "Create Resource Update";
            btnSave.Content = "Save Update";
            gridServiceList.Visibility = Visibility.Visible;
            LoadServiceListDropdown();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Configures page for Edit state (CRS-SP-48).
        ///          Pre-populates fields from existing record, hides ServiceList.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void SetupEdit()
        {
            txtPageTitle.Text = "Edit Resource Update";
            btnSave.Content = "Save Changes";
            btnDeactivate.Visibility = Visibility.Visible;
            gridServiceList.Visibility = Visibility.Collapsed;

            if (_existing != null)
            {
                txtTitle.Text = _existing.UpdateTitle;
                txtBody.Text = _existing.UpdateBody;
                // set type dropdown
                foreach (ComboBoxItem item in cmbUpdateType.Items)
                    if (item.Content.ToString() == _existing.UpdateType)
                    { cmbUpdateType.SelectedItem = item; break; }
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Configures page for Deactivate state (CRS-SP-49).
        ///          Shows confirmation panel, hides form.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void SetupDeactivate()
        {
            txtPageTitle.Text = "Deactivate Resource Update";
            pnlForm.Visibility = Visibility.Collapsed;
            pnlDeactivate.Visibility = Visibility.Visible;
            btnSave.Visibility = Visibility.Collapsed;
            txtDeactivateMessage.Text =
                $"CONFIRM DEACTIVATION OF RESOURCE LISTING\n\n\"{_existing?.UpdateTitle}\"";
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Fetches active service programs via ServiceListManager and
        ///          populates the ServiceList ComboBox. Used only in Create state.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadServiceListDropdown()
        {
            try
            {
                var svc = new ServiceListManager();
                var all = svc.GetActiveServiceLists();
                cmbServiceList.ItemsSource = all;
                if (all?.Count > 0) cmbServiceList.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading service programs:\n{ex.Message}",
                    "Load Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // ── Button handlers ───────────────────────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Handles Save for both Create (CRS-SP-44) and Edit (CRS-SP-48).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string body = txtBody.Text.Trim();
            string type = (cmbUpdateType.SelectedItem as ComboBoxItem)?
                            .Content?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Title is required.", "Validation",
                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtTitle.Focus(); return;
            }

            if (string.IsNullOrWhiteSpace(body))
            {
                MessageBox.Show("Body is required.", "Validation",
                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtBody.Focus(); return;
            }

            try
            {
                if (_state == PageState.Create)
                {
                    if (cmbServiceList.SelectedItem is not ServiceList sl)
                    {
                        MessageBox.Show("Please select a service program.",
                        "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    int newID = _manager.CreateResourceUpdate(
                        sl.ServiceListID, title, body, type);
                    MessageBox.Show("Resource update created successfully!",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigateBack();
                }
                else // Edit
                {
                    _manager.ModifyResourceUpdate(
                        _existing!.ResourceUpdateID, title, body, type);
                    MessageBox.Show("Resource update saved successfully!",
                        "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigateBack();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving resource update:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Switches page to Deactivate confirmation state.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnDeactivate_Click(object sender, RoutedEventArgs e)
        {
            SetupDeactivate();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Confirms deactivation (CRS-SP-49 Normal Flow step 5-8).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnConfirmDeactivate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _manager.RemoveResourceUpdate(_existing!.ResourceUpdateID);
                MessageBox.Show(
                    "Resource update successfully deactivated.",
                    "Deactivated",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                // Navigate back to list
                NavigationService?.Navigate(
                    new ResourceUpdateListPage(_accessToken, _manager));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deactivating update:\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Cancels the deactivation confirmation and returns the page to
        ///          Edit state, restoring the form and Save button.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnCancelDeactivate_Click(object sender, RoutedEventArgs e)
        {
            // Return to edit state
            pnlDeactivate.Visibility = Visibility.Collapsed;
            pnlForm.Visibility = Visibility.Visible;
            btnSave.Visibility = Visibility.Visible;
            SetupEdit();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Cancels the current Create or Edit operation and navigates back
        ///          without saving.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
                    => NavigateBack();

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Returns to the previous page in the frame stack, or falls back
        ///          to ResourceUpdateListPage if no back entry is available.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void NavigateBack()
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
            else
                NavigationService?.Navigate(
                    new ResourceUpdateListPage(_accessToken, _manager));
        }
    }
}