using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Ryan VandenBerg
    /// Created: 04/15/2026
    /// Summary: This class provides interaction logic for SectionUserPage.xaml.
    /// Last updated by: Ryan VandenBerg
    /// Last updated: 04/15/2026
    /// Changes: SectionUserPage Initial Creation.
    /// </summary>
    public partial class SectionUserPage : Page
    {
        private readonly ISectionUserManager _sectionUserManager;
        private List<SectionUser> _allSectionUsers;

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Initializes the SectionUserPage component and instantiates the section user manager.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Constructor Initial Creation.
        /// </summary>
        public SectionUserPage()
        {
            InitializeComponent();
            _sectionUserManager = new SectionUserManager();
            _allSectionUsers = new List<SectionUser>();
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Event handler for when the page is loaded. Fetches section user data and populates UI elements.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _allSectionUsers = _sectionUserManager.GetSectionUsers();
                PopulateGradeFilter();
                RefreshDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load section users: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Populates the grade filter combobox with standard hard-coded grades.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Converted to use hard-coded grades ('A', 'B', 'C', 'D', 'F', '*') instead of dynamic list scanning.
        /// </summary>
        private void PopulateGradeFilter()
        {
            // Clear existing items except the first default "All Grades" item
            while (cmbGradeFilter.Items.Count > 1)
            {
                cmbGradeFilter.Items.RemoveAt(1);
            }

            // Define hard-coded grades
            char[] standardGrades = { 'A', 'B', 'C', 'D', 'F', '*' };

            // Add the standard grades to the combo box
            foreach (char grade in standardGrades)
            {
                cmbGradeFilter.Items.Add(new ComboBoxItem { Content = grade.ToString() });
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Refreshes the datagrid based on the selected filters and search text.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void RefreshDataGrid()
        {
            if (_allSectionUsers == null) return;

            var filteredList = _allSectionUsers.AsEnumerable();

            // Status Filter
            if (cmbStatusFilter.SelectedIndex == 1) // Active Only
            {
                filteredList = filteredList.Where(su => su.Active);
            }
            else if (cmbStatusFilter.SelectedIndex == 2) // Inactive Only
            {
                filteredList = filteredList.Where(su => !su.Active);
            }

            // Grade Filter
            if (cmbGradeFilter.SelectedIndex > 0) 
            {
                if (char.TryParse(((ComboBoxItem)cmbGradeFilter.SelectedItem).Content.ToString(), out char selectedGrade))
                {
                    filteredList = filteredList.Where(su => su.LetterGrade == selectedGrade);
                }
            }

            // Search Bar Filter
            string searchText = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchText) && searchText != "Search by Section ID or User ID")
            {
                filteredList = filteredList.Where(su => 
                    (su.SectionID != null && su.SectionID.Contains(searchText, StringComparison.OrdinalIgnoreCase)) ||
                    (su.UserID != null && su.UserID.Contains(searchText, StringComparison.OrdinalIgnoreCase)));
            }

            grdSectionUserData.ItemsSource = filteredList.ToList();
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Event handler for the search button click. Triggers a datagrid refresh.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            RefreshDataGrid();
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Event handler for when a filter combobox selection changes. Triggers a datagrid refresh.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void cmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshDataGrid();
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Event handler for the clear filters button. Resets filters and search box to default state.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            cmbGradeFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndex = 0;
            
            txtSearch.Text = "Search by Section ID or User ID";
            txtSearch.Foreground = Brushes.Gray;
            
            RefreshDataGrid();
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Event handler for when the search text box gains focus. Removes placeholder text.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtSearch.Text == "Search by Section ID or User ID")
            {
                txtSearch.Text = "";
                txtSearch.Foreground = Brushes.Black;
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Event handler for when the search text box loses focus. Restores placeholder text if empty.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void txtSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Search by Section ID or User ID";
                txtSearch.Foreground = Brushes.Gray;
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Event handler for double clicking a data grid row. Navigates to the details page for the selected record.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void grdSectionUserData_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (grdSectionUserData.SelectedItem is SectionUser selectedSectionUser)
            {
                // If you have a UserManager, you could fetch the full "User" object here using selectedSectionUser.UserID
                // User userProfile = _userManager.GetUserById(selectedSectionUser.UserID);
                
                // Navigate to the Detail Page, passing the clicked SectionUser payload
                // NavigationService handles the frame change
                NavigationService?.Navigate(new SectionUserDetailPage(selectedSectionUser));
            }
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: Event handler for the add button click. Navigates to AddEditSectionUserPage in 'Add' mode.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: Initial Creation.
        /// </summary>
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AddEditSectionUserPage());
        }
    }
}
