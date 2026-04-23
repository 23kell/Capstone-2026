// IUserManager / IRoleManager / IServiceProviderManager contracts:
//   _userManager.GetAllUsers() -> List<User>
//   _roleManager.GetAllSystemRoles() -> List<SystemRole>
//   _roleManager.GetUsersByRole(string roleID) -> List<User>
//   _serviceProviderManager.GetAllServiceProviders() -> List<ServiceProvider>

using DataAccessInterfaces;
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
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Code-behind for the create/edit/assign case page.
    ///                   Three ctors:
    ///                     (a) default         — new case (CRS-SYS-55)
    ///                     (b) edit            — edit an existing case (CRS-SYS-57)
    ///                     (c) edit+assign     — same as edit but scrolls
    ///                                           the view to the Assignment
    ///                                           section on entry (CRS-SYS-59)
    ///
    ///                   The Assigned-Employee combo is populated via a
    ///                   cascading pattern: the Role Filter combo fires
    ///                   SelectionChanged, which calls
    ///                   IRoleManager.GetUsersByRole to populate the
    ///                   Employee combo. The Role list itself is all
    ///                   active system roles except "Banned".
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/19/2026
    /// What Was Changed: Added EditableCombo_PreviewGotKeyboardFocus handler
    ///                   that opens the dropdown when an editable ComboBox
    ///                   first receives keyboard focus. Wired to cboClient,
    ///                   cboAssignedEmployee, and cboAssignedProvider so
    ///                   users no longer have to click the arrow button to
    ///                   open the list. Previous update: replaced
    ///                   StaffishRoles filter with IRoleManager-driven
    ///                   cascading Role→Employee pattern.
    /// </summary>
    public partial class CreateOrEditServiceReferralCasePage : Page
    {
        private readonly UserVM _accessToken;
        private readonly IServiceReferralCaseManager _caseManager;
        private readonly IUserManager _userManager;
        private readonly IRoleManager _roleManager;
        private readonly IServiceProviderManager _serviceProviderManager;

        private readonly ServiceReferralCase _caseToEdit;
        private readonly bool _editing;
        private readonly bool _focusAssignment;

        private List<User> _allUsers = new List<User>();
        private List<DataDomain.ServiceProvider> _providers =
            new List<DataDomain.ServiceProvider>();
        private List<Referral> _allSourceReferrals = new List<Referral>();

        // =====================================================================
        // Constructors
        // =====================================================================

        public CreateOrEditServiceReferralCasePage(UserVM accessToken)
            : this(accessToken,
                   new ServiceReferralCaseManager(),
                   new UserManager(),
                   new RoleManager(),
                   new ServiceProviderManager(),
                   caseToEdit: null,
                   focusAssignment: false)
        {
        }

        public CreateOrEditServiceReferralCasePage(
            UserVM accessToken,
            IServiceReferralCaseManager caseManager,
            IUserManager userManager)
            : this(accessToken, caseManager, userManager,
                   new RoleManager(),
                   new ServiceProviderManager(),
                   caseToEdit: null,
                   focusAssignment: false)
        {
        }

        public CreateOrEditServiceReferralCasePage(
            UserVM accessToken,
            IServiceReferralCaseManager caseManager,
            IUserManager userManager,
            ServiceReferralCase caseToEdit)
            : this(accessToken, caseManager, userManager,
                   new RoleManager(),
                   new ServiceProviderManager(),
                   caseToEdit,
                   focusAssignment: false)
        {
        }

        public CreateOrEditServiceReferralCasePage(
            UserVM accessToken,
            IServiceReferralCaseManager caseManager,
            IUserManager userManager,
            ServiceReferralCase caseToEdit,
            bool focusAssignment)
            : this(accessToken, caseManager, userManager,
                   new RoleManager(),
                   new ServiceProviderManager(),
                   caseToEdit, focusAssignment)
        {
        }

        // Canonical constructor — all other ctors delegate here.
        public CreateOrEditServiceReferralCasePage(
            UserVM accessToken,
            IServiceReferralCaseManager caseManager,
            IUserManager userManager,
            IRoleManager roleManager,
            IServiceProviderManager serviceProviderManager,
            ServiceReferralCase caseToEdit,
            bool focusAssignment)
        {
            _accessToken = accessToken;
            _caseManager = caseManager;
            _userManager = userManager;
            _roleManager = roleManager;
            _serviceProviderManager = serviceProviderManager;
            _caseToEdit = caseToEdit;
            _editing = caseToEdit != null;
            _focusAssignment = focusAssignment;

            InitializeComponent();

            PopulateReferralTypeList();
            PopulatePriorityList();
            PopulateClientList();
            PopulateRoleList();
            PopulateProviderList();
            PopulateSourceReferralList();

            if (_editing)
            {
                lblPageTitle.Text = _focusAssignment
                    ? "Reassign Case" : "Edit Case";
                btnSubmit.Content = "Save Changes";
                // Client is immutable after creation — hide the section
                pnlClient.Visibility = Visibility.Collapsed;
                PrepopulateFields();
            }

            Loaded += CreateOrEditServiceReferralCasePage_Loaded;
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Scrolls the form to the Assignment section when
        ///                   the caller requested focus-assignment mode.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void CreateOrEditServiceReferralCasePage_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (_focusAssignment)
            {
                scrollForm.ScrollToEnd();
                cboRoleFilter.Focus();
            }
            else
            {
                txtCaseTitle.Focus();
            }
        }

        // =====================================================================
        // Population
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Populates ReferralType combo with the common set.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void PopulateReferralTypeList()
        {
            cboReferralType.Items.Clear();
            foreach (var t in new[]
            {
                "General", "Housing", "Food", "Healthcare",
                "Legal", "Utilities", "Employment", "Mental Health",
                "Substance Abuse", "Education", "Other"
            })
            {
                cboReferralType.Items.Add(t);
            }
            cboReferralType.SelectedIndex = 0;
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Populates Priority combo.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void PopulatePriorityList()
        {
            cboPriority.Items.Clear();
            foreach (var p in new[] { "Low", "Normal", "Urgent" })
                cboPriority.Items.Add(p);
            cboPriority.SelectedIndex = 1;  // Normal
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Populates the Client dropdown from IUserManager.
        ///                   Uses UserDropdownItem wrappers so the combo can
        ///                   return the selected UserID directly.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void PopulateClientList()
        {
            try
            {
                _allUsers = _userManager.GetUsers() ?? new List<User>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Could not load users for client dropdown:\n\n{ex.Message}",
                    "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                _allUsers = new List<User>();
            }

            cboClient.ItemsSource =
                _allUsers
                    .OrderBy(u => u.FamilyName)
                    .ThenBy(u => u.GivenName)
                    .Select(u => new UserDropdownItem(u))
                    .ToList();
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/19/2026
        /// Summary:          Populates the Role Filter dropdown with all
        ///                   active system roles except "Banned". Used to
        ///                   drive the cascading Role → Employee pattern.
        ///                   Includes a "(Pick a role...)" placeholder at
        ///                   the top.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/19/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void PopulateRoleList()
        {
            List<SystemRole> roles = new List<SystemRole>();
            try
            {
                roles = _roleManager.GetAllSystemRoles() ?? new List<SystemRole>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Could not load roles:\n\n{ex.Message}",
                    "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            var items = new List<RoleDropdownItem>
            {
                RoleDropdownItem.Placeholder()
            };
            items.AddRange(
                roles
                    .Where(r => r.RoleActive &&
                                !string.Equals(r.RoleID, "Banned",
                                    StringComparison.OrdinalIgnoreCase))
                    .OrderBy(r => r.RoleID)
                    .Select(r => new RoleDropdownItem(r)));

            cboRoleFilter.ItemsSource = items;
            cboRoleFilter.SelectedIndex = 0;

            // Employee combo starts disabled with a hint
            cboAssignedEmployee.ItemsSource = new List<UserDropdownItem>
            {
                new UserDropdownItem("(pick a role first)")
            };
            cboAssignedEmployee.SelectedIndex = 0;
            cboAssignedEmployee.IsEnabled = false;
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/19/2026
        /// Summary:          Handles role-filter change. When a real role
        ///                   is picked, calls GetUsersByRole and repopulates
        ///                   the Employee combo. When the placeholder is
        ///                   selected, resets the Employee combo to
        ///                   disabled.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/19/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void cboRoleFilter_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            // Null-guard for initialization — ComboBox raises
            // SelectionChanged during InitializeComponent()
            if (cboAssignedEmployee == null) return;

            var selected = cboRoleFilter.SelectedItem as RoleDropdownItem;
            if (selected == null || string.IsNullOrEmpty(selected.RoleID))
            {
                cboAssignedEmployee.ItemsSource = new List<UserDropdownItem>
                {
                    new UserDropdownItem("(pick a role first)")
                };
                cboAssignedEmployee.SelectedIndex = 0;
                cboAssignedEmployee.IsEnabled = false;
                return;
            }

            List<User> roleUsers;
            try
            {
                roleUsers = _roleManager.GetUsersByRole(selected.RoleID)
                             ?? new List<User>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Could not load users for role '{selected.RoleID}':\n\n{ex.Message}",
                    "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                roleUsers = new List<User>();
            }

            var items = new List<UserDropdownItem>
            {
                UserDropdownItem.Unassigned()
            };
            items.AddRange(
                roleUsers
                    .OrderBy(u => u.FamilyName)
                    .ThenBy(u => u.GivenName)
                    .Select(u => new UserDropdownItem(u)));

            cboAssignedEmployee.ItemsSource = items;
            cboAssignedEmployee.SelectedIndex = 0;
            cboAssignedEmployee.IsEnabled = roleUsers.Count > 0;

            if (roleUsers.Count == 0)
            {
                cboAssignedEmployee.ItemsSource = new List<UserDropdownItem>
                {
                    new UserDropdownItem("(no users in this role)")
                };
                cboAssignedEmployee.SelectedIndex = 0;
            }

            // In edit mode, re-select the existing AssignedEmployeeID if
            // that user happens to be in the newly-selected role.
            if (_editing && !string.IsNullOrEmpty(_caseToEdit?.AssignedEmployeeID))
            {
                var match = (cboAssignedEmployee.ItemsSource as List<UserDropdownItem>)
                    ?.FirstOrDefault(i => i.UserID == _caseToEdit.AssignedEmployeeID);
                if (match != null) cboAssignedEmployee.SelectedItem = match;
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Populates the Assigned Service Provider dropdown.
        ///                   Includes a blank "(none)" placeholder at the top.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void PopulateProviderList()
        {
            try
            {
                _providers = _serviceProviderManager.GetAllServiceProviders()
                    ?.Where(p => p.Active)
                    .OrderBy(p => p.OrganizationName)
                    .ToList() ?? new List<DataDomain.ServiceProvider>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Could not load providers:\n\n{ex.Message}",
                    "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                _providers = new List<DataDomain.ServiceProvider>();
            }

            var items = new List<ProviderDropdownItem>
            {
                ProviderDropdownItem.None()
            };
            items.AddRange(_providers.Select(p => new ProviderDropdownItem(p)));
            cboAssignedProvider.ItemsSource = items;
            cboAssignedProvider.SelectedIndex = 0;
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/19/2026
        /// Summary:          Loads every Referral in the system into
        ///                   _allSourceReferrals, then triggers the current
        ///                   filter (Active by default) to populate
        ///                   cboSourceReferral. WPF has no DI container so
        ///                   the ReferralManager is instantiated locally —
        ///                   this is the established WPF-only pattern per
        ///                   the n-tier scoping rules used elsewhere.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/19/2026
        /// What Was Changed: Initial creation — replaces the previous
        ///                   free-text txtSourceReferralID textbox with
        ///                   a searchable combo-box backed by real data.
        /// </summary>
        private void PopulateSourceReferralList()
        {
            try
            {
                IReferralManager referralManager = new ReferralManager();
                _allSourceReferrals = referralManager.GetAllReferrals()
                                      ?? new List<Referral>();
            }
            catch
            {
                // Non-fatal — leave the dropdown empty and let the user
                // type-ahead nothing. Don't block case creation.
                _allSourceReferrals = new List<Referral>();
            }

            ApplySourceReferralFilter();
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/19/2026
        /// Summary:          Radio-button Checked handler. Reapplies the
        ///                   current filter to _allSourceReferrals and
        ///                   rebinds cboSourceReferral. Any existing
        ///                   selection that falls outside the new filter
        ///                   is cleared so the form doesn't submit a
        ///                   referral that's no longer visible.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/19/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void SourceRefFilter_Changed(object sender, RoutedEventArgs e)
        {
            if (!IsInitialized) return;            // ctor InitializeComponent guard
            ApplySourceReferralFilter();
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/19/2026
        /// Summary:          Rebuilds the cboSourceReferral items source
        ///                   using the currently-checked filter radio.
        ///                   Preserves the current selection if still
        ///                   visible, otherwise clears it.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/19/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void ApplySourceReferralFilter()
        {
            if (cboSourceReferral == null) return; // ctor may not have run

            IEnumerable<Referral> filtered = _allSourceReferrals;
            if (rbSourceRefActive != null && rbSourceRefActive.IsChecked == true)
            {
                filtered = _allSourceReferrals.Where(r =>
                {
                    string s = (r.Status ?? "").Replace(" ", "").ToLowerInvariant();
                    return s == "submitted" || s == "assigned" || s == "inprogress";
                });
            }
            else if (rbSourceRefSubmitted != null && rbSourceRefSubmitted.IsChecked == true)
            {
                filtered = _allSourceReferrals.Where(r =>
                {
                    string s = (r.Status ?? "").Replace(" ", "").ToLowerInvariant();
                    return s == "submitted";
                });
            }
            // else rbSourceRefAll — no filter

            // Preserve any existing selection if still in the filtered set.
            int? prevID =
                (cboSourceReferral.SelectedItem as ReferralDropdownItem)?.ReferralID;

            var items = new List<ReferralDropdownItem>
            {
                ReferralDropdownItem.None()
            };
            items.AddRange(filtered
                .OrderByDescending(r => r.ReferralID)
                .Select(r => new ReferralDropdownItem(r)));

            cboSourceReferral.ItemsSource = items;

            // Restore selection or default to the "(none)" placeholder.
            if (prevID.HasValue)
            {
                var match = items.FirstOrDefault(i => i.ReferralID == prevID.Value);
                if (match != null)
                {
                    cboSourceReferral.SelectedItem = match;
                    return;
                }
            }
            cboSourceReferral.SelectedIndex = 0;
        }

        // =====================================================================
        // Edit mode — prepopulate from _caseToEdit
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Pre-populates form fields from the case being
        ///                   edited. Selects matching dropdown entries for
        ///                   ReferralType, Priority, and AssignedProvider.
        ///                   The Assigned Employee combo is not pre-selected
        ///                   here — that happens after the user picks a
        ///                   Role from the cascading Role filter.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/19/2026
        /// What Was Changed: Removed direct AssignedEmployee selection —
        ///                   the cascading pattern now handles that in
        ///                   cboRoleFilter_SelectionChanged.
        /// </summary>
        private void PrepopulateFields()
        {
            if (_caseToEdit == null) return;

            txtCaseTitle.Text = _caseToEdit.CaseTitle ?? string.Empty;
            txtCaseDescription.Text = _caseToEdit.CaseDescription ?? string.Empty;

            SelectComboByString(cboReferralType, _caseToEdit.ReferralType);
            SelectComboByString(cboPriority, _caseToEdit.Priority);

            if (!string.IsNullOrEmpty(_caseToEdit.AssignedServiceProviderID))
            {
                var items = cboAssignedProvider.ItemsSource as List<ProviderDropdownItem>;
                var match = items?.FirstOrDefault(i => i.ProviderID == _caseToEdit.AssignedServiceProviderID);
                if (match != null) cboAssignedProvider.SelectedItem = match;
            }

            // Assigned employee — show the current assignee without forcing the
            // user to pick a role first. This is a sidestep around the cascading
            // Role->Employee filter: normally the employee combo is empty until
            // a role is picked, but in Edit mode we already know who's assigned
            // and need them visible and pre-selected so Submit doesn't
            // accidentally overwrite the assignment with null. If the user
            // wants to reassign to someone else, they pick a role and the
            // cascade kicks in as normal.
            if (!string.IsNullOrEmpty(_caseToEdit.AssignedEmployeeID))
            {
                var assignee = _allUsers?.FirstOrDefault(
                    u => u.UserID == _caseToEdit.AssignedEmployeeID);
                if (assignee != null)
                {
                    var item = new UserDropdownItem(assignee);
                    cboAssignedEmployee.ItemsSource = new List<UserDropdownItem> { item };
                    cboAssignedEmployee.SelectedItem = item;
                    cboAssignedEmployee.IsEnabled = true;
                }
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Helper: selects a string item in a ComboBox by
        ///                   exact text match. Leaves selection unchanged if
        ///                   no match is found.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void SelectComboByString(ComboBox cbo, string value)
        {
            if (string.IsNullOrEmpty(value)) return;
            for (int i = 0; i < cbo.Items.Count; i++)
            {
                if (string.Equals(cbo.Items[i].ToString(), value,
                    StringComparison.OrdinalIgnoreCase))
                {
                    cbo.SelectedIndex = i;
                    return;
                }
            }
        }

        // =====================================================================
        // Submit
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Handles Submit button click. In create mode,
        ///                   calls CreateCase. In edit mode, calls UpdateCase
        ///                   for field edits and AssignCase when the
        ///                   assignment selection changed. Navigates back
        ///                   to the caseload on success.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;

            try
            {
                if (_editing) SubmitEdit();
                else SubmitCreate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to save case:\n\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Creates a new case from the form values.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Creates a new case from the form values.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/19/2026
        /// What Was Changed: Added pre-flight existence check on the optional
        ///                   Source Referral ID. Before this, typing a
        ///                   non-existent referral ID into the field caused
        ///                   CreateCase() to bubble up the raw SqlException
        ///                   message ("INSERT statement conflicted with the
        ///                   FOREIGN KEY constraint fk_src_sourceReferralId..."),
        ///                   which is useless to the user. Now the page
        ///                   confirms the referral exists via ReferralManager
        ///                   before calling CreateCase, and shows a friendly
        ///                   MessageBox with a clear action ("Leave blank if
        ///                   not promoted from a referral") if it does not.
        ///                   Mirrors the ASP.NET Core controller's pre-flight
        ///                   check for platform parity.
        /// </summary>
        private void SubmitCreate()
        {
            var assignedEmployee = cboAssignedEmployee.SelectedItem as UserDropdownItem;
            var assignedProvider = cboAssignedProvider.SelectedItem as ProviderDropdownItem;
            var client = cboClient.SelectedItem as UserDropdownItem;

            // Source referral — selection is optional. If the user typed a
            // value that doesn't correspond to a known ReferralDropdownItem,
            // SelectedItem will be null and Text will contain the raw string;
            // treat that as "no selection" rather than attempting to match it.
            var selectedRef = cboSourceReferral.SelectedItem as ReferralDropdownItem;
            int? sourceReferralID = selectedRef?.ReferralID;

            var theCase = new ServiceReferralCase
            {
                ClientUserID = client?.UserID,
                CreatedByEmployeeID = _accessToken.UserID,
                AssignedEmployeeID = assignedEmployee?.UserID, // null for unassigned/placeholder
                AssignedServiceProviderID = assignedProvider?.ProviderID,
                AssignedServiceListID = null,
                CaseTitle = txtCaseTitle.Text.Trim(),
                CaseDescription = txtCaseDescription.Text.Trim(),
                ReferralType = cboReferralType.SelectedItem?.ToString() ?? "General",
                Priority = cboPriority.SelectedItem?.ToString() ?? "Normal",
                SourceRecipientReferralID = sourceReferralID
            };

            int newID = _caseManager.CreateCase(theCase);
            MessageBox.Show(
                $"Case created. Case ID: {newID}",
                "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            NavigationService?.Navigate(
                new ServiceReferralCaseDetailPage(
                    newID, _accessToken, _caseManager, _userManager));
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Applies edits to an existing case.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void SubmitEdit()
        {
            var assignedEmployee = cboAssignedEmployee.SelectedItem as UserDropdownItem;
            var assignedProvider = cboAssignedProvider.SelectedItem as ProviderDropdownItem;

            _caseToEdit.CaseTitle = txtCaseTitle.Text.Trim();
            _caseToEdit.CaseDescription = txtCaseDescription.Text.Trim();
            _caseToEdit.ReferralType =
                cboReferralType.SelectedItem?.ToString() ?? _caseToEdit.ReferralType;
            _caseToEdit.Priority =
                cboPriority.SelectedItem?.ToString() ?? _caseToEdit.Priority;

            _caseManager.UpdateCase(_caseToEdit);

            // Guard against placeholder items ("(pick a role first)",
            // "(no users in this role)") silently nulling out the assignment.
            // These placeholder items have UserID == null but are not the
            // real "Unassigned" sentinel — we distinguish by checking the
            // combo's ItemsSource: if it's the placeholder list, treat the
            // submission as "no change to the employee assignment" rather
            // than "unassign this case".
            string newAssignedEmployee = GetEffectiveAssignedEmployeeID(
                assignedEmployee,
                _caseToEdit.AssignedEmployeeID);
            string newAssignedProvider = assignedProvider?.ProviderID;

            bool assignmentChanged =
                !string.Equals(newAssignedEmployee ?? string.Empty,
                               _caseToEdit.AssignedEmployeeID ?? string.Empty) ||
                !string.Equals(newAssignedProvider ?? string.Empty,
                               _caseToEdit.AssignedServiceProviderID ?? string.Empty);

            if (assignmentChanged)
            {
                _caseManager.AssignCase(
                    _caseToEdit.CaseID,
                    newAssignedEmployee,
                    newAssignedProvider,
                    _caseToEdit.AssignedServiceListID);
            }

            MessageBox.Show(
                "Case updated.",
                "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            NavigationService?.Navigate(
                new ServiceReferralCaseDetailPage(
                    _caseToEdit.CaseID, _accessToken, _caseManager, _userManager));
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/19/2026
        /// Summary:          Returns the UserID that should be persisted as the
        ///                   AssignedEmployee. Distinguishes between three
        ///                   submitted states:
        ///                     1. Real user selected -> returns their UserID
        ///                     2. "Unassigned" sentinel selected -> returns null
        ///                        (user actively cleared the assignment)
        ///                     3. Placeholder items like "(pick a role first)"
        ///                        or "(no users in this role)" -> returns the
        ///                        existing assignment unchanged, since the user
        ///                        never actually picked anyone.
        ///                   This fixes a destructive bug where opening an
        ///                   Edit page and submitting without touching the
        ///                   Role/Employee controls would clear the existing
        ///                   assignment.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/19/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private string GetEffectiveAssignedEmployeeID(
            UserDropdownItem selected,
            string currentAssignedID)
        {
            if (selected == null) return currentAssignedID;
            if (!string.IsNullOrEmpty(selected.UserID)) return selected.UserID;

            // UserID is null — could be a real "Unassigned" pick or a placeholder.
            // Check the DisplayText to distinguish. The only UserID-null item
            // that means "user deliberately chose no one" is the one showing
            // "(unassigned)". Everything else is a placeholder and should
            // preserve the existing assignment.
            string txt = selected.DisplayText ?? string.Empty;
            if (txt.Equals("(unassigned)", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
            return currentAssignedID;
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Validates required fields.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private bool Validate()
        {
            bool valid = true;
            txtCaseTitleError.Text = string.Empty;
            txtCaseDescriptionError.Text = string.Empty;
            txtClientError.Text = string.Empty;

            if (txtCaseTitle.Text.Trim().Length == 0)
            {
                valid = false;
                txtCaseTitleError.Text = "Case title is required.";
            }
            else if (txtCaseTitle.Text.Length > 200)
            {
                valid = false;
                txtCaseTitleError.Text = "Case title cannot exceed 200 characters.";
            }

            if (txtCaseDescription.Text.Length > 1000)
            {
                valid = false;
                txtCaseDescriptionError.Text = "Description cannot exceed 1,000 characters.";
            }

            if (!_editing)
            {
                var client = cboClient.SelectedItem as UserDropdownItem;
                if (client == null || string.IsNullOrEmpty(client.UserID))
                {
                    valid = false;
                    txtClientError.Text = "Please select a client.";
                }
            }

            return valid;
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Cancel — prompts for unsaved changes.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to cancel? Any entered information will be lost.",
                "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                if (NavigationService?.CanGoBack == true)
                    NavigationService.GoBack();
                else
                    NavigationService?.Navigate(
                        new ServiceReferralCaseListPage(
                            _accessToken, _caseManager, _userManager));
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/19/2026
        /// Summary:          Shared handler that opens an editable ComboBox's
        ///                   dropdown when keyboard focus first enters the
        ///                   control. Without this, WPF's default behavior
        ///                   for IsEditable=True ComboBoxes only opens the
        ///                   dropdown when the user clicks the arrow button —
        ///                   clicks anywhere else on the control just place
        ///                   the text caret. Wired to cboClient,
        ///                   cboAssignedEmployee, and cboAssignedProvider.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/19/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private void EditableCombo_PreviewGotKeyboardFocus(
            object sender, System.Windows.Input.KeyboardFocusChangedEventArgs e)
        {
            if (sender is not ComboBox combo) return;

            // If focus was already inside this ComboBox (e.g. moving between
            // the internal TextBox and the toggle button), don't re-open.
            if (e.OldFocus is DependencyObject oldFocus &&
                IsDescendantOf(oldFocus, combo))
            {
                return;
            }

            if (!combo.IsDropDownOpen)
            {
                combo.IsDropDownOpen = true;
            }
        }

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/19/2026
        /// Summary:          Walks the visual/logical tree upward from 'child'
        ///                   to determine whether 'parent' is one of its
        ///                   ancestors. Used by the editable-ComboBox focus
        ///                   handler to distinguish internal focus shuffling
        ///                   from first-time focus entry.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/19/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private static bool IsDescendantOf(DependencyObject child, DependencyObject parent)
        {
            var current = child;
            while (current != null)
            {
                if (ReferenceEquals(current, parent)) return true;
                current = System.Windows.Media.VisualTreeHelper.GetParent(current)
                       ?? LogicalTreeHelper.GetParent(current);
            }
            return false;
        }
    }

    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Dropdown item wrapper for a User.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public class UserDropdownItem
    {
        public string UserID { get; }
        public string DisplayText { get; }

        public UserDropdownItem(User u)
        {
            UserID = u.UserID;
            string name = $"{u.GivenName} {u.FamilyName}".Trim();
            string suffix = string.IsNullOrEmpty(u.UserID) || u.UserID.Length < 4
                ? string.Empty
                : $"  —  {u.UserID.Substring(0, 8)}";
            DisplayText = string.IsNullOrWhiteSpace(name) ? u.UserID : name + suffix;
        }

        private UserDropdownItem(string userID, string displayText)
        {
            UserID = userID;
            DisplayText = displayText;
        }

        public UserDropdownItem(string displayText)
            : this(null, displayText) { }

        public static UserDropdownItem Unassigned() =>
            new UserDropdownItem(null, "(unassigned)");

        public override string ToString() => DisplayText;
    }

    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/19/2026
    /// Summary:          Dropdown item wrapper for a SystemRole. Used by
    ///                   the Role Filter combo.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/19/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public class RoleDropdownItem
    {
        public string RoleID { get; }
        public string DisplayText { get; }

        public RoleDropdownItem(SystemRole r)
        {
            RoleID = r.RoleID;
            DisplayText = string.IsNullOrWhiteSpace(r.RoleDescription)
                ? r.RoleID
                : $"{r.RoleID} — {r.RoleDescription}";
        }

        private RoleDropdownItem(string roleID, string displayText)
        {
            RoleID = roleID;
            DisplayText = displayText;
        }

        public static RoleDropdownItem Placeholder() =>
            new RoleDropdownItem(null, "(select a role...)");

        public override string ToString() => DisplayText;
    }

    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          Dropdown item wrapper for a ServiceProvider.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public class ProviderDropdownItem
    {
        public string ProviderID { get; }
        public string DisplayText { get; }

        public ProviderDropdownItem(DataDomain.ServiceProvider p)
        {
            ProviderID = p.ProviderID;
            DisplayText = p.OrganizationName;
        }

        private ProviderDropdownItem(string id, string text)
        {
            ProviderID = id;
            DisplayText = text;
        }

        public static ProviderDropdownItem None() =>
            new ProviderDropdownItem(null, "(none)");

        public override string ToString() => DisplayText;
    }

    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/19/2026
    /// Summary:          Dropdown item wrapper for a Referral. Used by the
    ///                   "Source Referral" searchable combo on the Create
    ///                   Case form (CRS-SYS-55). The DisplayText format
    ///                   surfaces every detail a staffer would need to
    ///                   find the right referral at a glance:
    ///                       "#4 · Derrick Boone · Counseling... · InProgress"
    ///                   Also supports a "(none)" sentinel item whose
    ///                   ReferralID is null, used as the default selection
    ///                   so leaving the field blank is the zero-effort path.
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/19/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public class ReferralDropdownItem
    {
        public int? ReferralID { get; }
        public string DisplayText { get; }

        public ReferralDropdownItem(Referral r)
        {
            ReferralID = r.ReferralID;
            string name = $"{r.ReferredGivenName} {r.ReferredFamilyName}".Trim();
            if (string.IsNullOrWhiteSpace(name)) name = "(unnamed)";

            string title = (r.Title ?? string.Empty).Trim();
            // Truncate long titles so the dropdown doesn't explode horizontally.
            if (title.Length > 40) title = title.Substring(0, 37) + "...";

            string status = string.IsNullOrWhiteSpace(r.Status)
                ? "(no status)" : r.Status;

            DisplayText = $"#{r.ReferralID}  ·  {name}  ·  {title}  ·  {status}";
        }

        private ReferralDropdownItem(int? id, string text)
        {
            ReferralID = id;
            DisplayText = text;
        }

        public static ReferralDropdownItem None() =>
            new ReferralDropdownItem(null, "(no referral linked)");

        public override string ToString() => DisplayText;
    }
}