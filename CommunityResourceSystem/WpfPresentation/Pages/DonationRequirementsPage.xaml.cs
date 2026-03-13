using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: WPF page for displaying donation requirements to donors.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation - Added for UC-REQ-25 See Requirements for Donation
    /// </summary>
    public partial class DonationRequirementsPage : Page
    {
        private readonly IDonationRequirementManager _requirementManager;
        private List<DonationRequirement> _allRequirements;
        private List<DonationRequirement> _filteredRequirements;
        private MainWindow? _mainWindow;

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Initializes a new instance of the DonationRequirementsPage class.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="mainWindow">The main window reference</param>
        public DonationRequirementsPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;

            // Initialize with fake accessor for development/testing
            _requirementManager = new DonationRequirementManager(new DataAccessFakes.DonationRequirementAccessorFake());

            Loaded += DonationRequirementsPage_Loaded;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Handles the Loaded event of the page, triggers asynchronous loading of requirements.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private async void DonationRequirementsPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadRequirementsAsync();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Asynchronously loads donation requirements from the data source.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private async Task LoadRequirementsAsync()
        {
            try
            {
                txtStatus.Text = "Loading donation requirements...";

                // Load data on background thread
                await Task.Run(() =>
                {
                    _allRequirements = _requirementManager.GetAllDonationRequirements();
                    _filteredRequirements = _allRequirements.ToList();
                });

                // Update UI on main thread
                Dispatcher.Invoke(() =>
                {
                    UpdateCategories();
                    UpdateRequirementsList();
                    txtStatus.Text = $"Loaded {_allRequirements.Count} donation requirements";
                });
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"Error loading donation requirements: {ex.Message}",
                                  "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    txtStatus.Text = "Error loading requirements";
                });
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Updates the category buttons and dropdown with distinct categories from requirements.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void UpdateCategories()
        {
            try
            {
                var categories = _requirementManager.GetDistinctCategories();

                // Clear existing category buttons
                categoryPanel.Children.Clear();

                // Add "All Categories" button
                var allButton = CreateCategoryButton("All Categories", "");
                categoryPanel.Children.Add(allButton);

                // Add category buttons
                foreach (var category in categories.OrderBy(c => c))
                {
                    var button = CreateCategoryButton(category, category);
                    categoryPanel.Children.Add(button);
                }

                // Update category dropdown
                cmbCategory.Items.Clear();
                cmbCategory.Items.Add(new ComboBoxItem { Content = "All Categories", Tag = "", IsSelected = true });

                foreach (var category in categories.OrderBy(c => c))
                {
                    cmbCategory.Items.Add(new ComboBoxItem { Content = category, Tag = category });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Creates a styled category button with hover effects.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="displayName">The text to display on the button</param>
        /// <param name="categoryTag">The category value to store in the button's Tag property</param>
        /// <returns>A configured Button control</returns>
        private Button CreateCategoryButton(string displayName, string categoryTag)
        {
            var button = new Button
            {
                Content = displayName,
                Tag = categoryTag,
                Margin = new Thickness(0, 0, 0, 8),
                Padding = new Thickness(15, 10, 15, 10),
                Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 144, 164)),
                Foreground = System.Windows.Media.Brushes.White,
                BorderThickness = new Thickness(0),
                FontSize = 14,
                Cursor = System.Windows.Input.Cursors.Hand
            };

            button.Click += CategoryButton_Click;

            // Add hover effect
            button.MouseEnter += (s, e) =>
            {
                button.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(58, 142, 187));
            };

            button.MouseLeave += (s, e) =>
            {
                button.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 144, 164));
            };

            return button;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Updates the requirements list display with the current filtered requirements.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void UpdateRequirementsList()
        {
            try
            {
                requirementsList.ItemsSource = _filteredRequirements;
                txtResultsCount.Text = _filteredRequirements.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating requirements list: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Handles category button click events to filter requirements by selected category.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void CategoryButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string category)
            {
                FilterByCategory(category);

                // Update dropdown selection
                foreach (ComboBoxItem item in cmbCategory.Items)
                {
                    if (item.Tag.ToString() == category)
                    {
                        cmbCategory.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Handles category dropdown selection changes to filter requirements.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void cmbCategory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbCategory.SelectedItem is ComboBoxItem selectedItem && selectedItem.Tag is string category)
            {
                FilterByCategory(category);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Filters the requirements list by the specified category.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="category">The category to filter by, or empty string for all categories</param>
        private void FilterByCategory(string category)
        {
            try
            {
                if (_allRequirements == null)
                {
                    return; // Data not loaded yet
                }

                if (string.IsNullOrEmpty(category))
                {
                    _filteredRequirements = _allRequirements.ToList();
                }
                else
                {
                    _filteredRequirements = _allRequirements
                        .Where(r => r.Category != null && r.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                // Apply search filter if exists
                if (!string.IsNullOrEmpty(txtSearch.Text))
                {
                    ApplySearchFilter(txtSearch.Text);
                }
                else
                {
                    UpdateRequirementsList();
                }

                txtStatus.Text = $"Showing {_filteredRequirements.Count} requirements" +
                               (string.IsNullOrEmpty(category) ? "" : $" for {category}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error filtering by category: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Handles text changes in the search box to filter requirements.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                ApplySearchFilter(textBox.Text);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Applies a search filter to the requirements list based on title, description, or requirements text.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="searchTerm">The search term to filter by</param>
        private void ApplySearchFilter(string searchTerm)
        {
            try
            {
                if (_allRequirements == null)
                {
                    return; // Data not loaded yet
                }

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    // If no search term, use current category filter
                    var selectedCategory = cmbCategory.SelectedItem as ComboBoxItem;
                    FilterByCategory(selectedCategory?.Tag?.ToString() ?? "");
                    return;
                }

                var searchLower = searchTerm.ToLower();
                var baseFilter = string.IsNullOrEmpty((cmbCategory.SelectedItem as ComboBoxItem)?.Tag?.ToString())
                    ? _allRequirements
                    : _allRequirements.Where(r => r.Category != null && r.Category.Equals((cmbCategory.SelectedItem as ComboBoxItem)?.Tag?.ToString(), StringComparison.OrdinalIgnoreCase));

                _filteredRequirements = baseFilter
                    .Where(r => r.Title.ToLower().Contains(searchLower) ||
                               r.Description.ToLower().Contains(searchLower) ||
                               (r.Requirements?.ToLower().Contains(searchLower) ?? false))
                    .ToList();

                UpdateRequirementsList();
                txtStatus.Text = $"Found {_filteredRequirements.Count} requirements matching '{searchTerm}'";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error applying search filter: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Handles refresh button click to reload requirements from the data source.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            _ = LoadRequirementsAsync();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Handles view details button click to display detailed information about a requirement.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void ViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string requirementID)
            {
                try
                {
                    var requirement = _requirementManager.GetDonationRequirementByID(requirementID);
                    if (requirement != null)
                    {
                        var detailsWindow = new DonationRequirementDetailsWindow(requirement);
                        detailsWindow.Owner = Application.Current.MainWindow;
                        detailsWindow.ShowDialog();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading requirement details: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Handles download guide button click to initiate guide download.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void DownloadGuide_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string downloadURL)
            {
                try
                {
                    if (!string.IsNullOrEmpty(downloadURL))
                    {
                        // For demo purposes, just show a message
                        MessageBox.Show($"Download guide from: {downloadURL}\n\nIn a production environment, this would download the actual PDF file.",
                                      "Download Guide", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error downloading guide: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: Value converter that returns Visible if the value is not null, Collapsed if null.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class NullToVisibilityConverter : System.Windows.Data.IValueConverter
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Converts a value to Visibility based on whether it is null.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="value">The value to check for null</param>
        /// <returns>Visibility.Visible if value is not null, Visibility.Collapsed if value is null</returns>
        public object Convert(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value == null ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Not implemented - converts back from Visibility to original value.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public object ConvertBack(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new System.NotImplementedException();
        }
    }
}