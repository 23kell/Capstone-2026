using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;

// Alias to resolve ambiguity between DataDomain.UserVM and any other UserVM
using UserVM = DataDomain.UserVM;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/15/2026
    /// Summary: Code-behind for Donation Offers catalog page. Provides shopping-like
    ///          interface for browsing and requesting donation offers.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/15/2026
    /// What Was Changed: Initial Creation - UC-ADO-01 WPF Donation Offers
    /// </summary>
    public partial class pgDonationOffers : Page
    {
        private IDonationManager _donationManager;
        private IItemManager _itemManager;
        private List<DonationOfferViewModel> _allOffers;
        private UserVM _user;
        private MainWindow _mainWindow;

        /// <summary>
        /// Constructor for pgDonationOffers
        /// </summary>
        public pgDonationOffers(UserVM user, MainWindow mainWindow)
        {
            InitializeComponent();
            _user = user;
            _mainWindow = mainWindow;
            _donationManager = new DonationManager();
            _itemManager = new ItemManager();
            _allOffers = new List<DonationOfferViewModel>();
        }

        /// <summary>
        /// Page load event - loads donation offers
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadFilters();
            LoadDonationOffers();
        }

        /// <summary>
        /// Loads filter dropdowns
        /// </summary>
        private void LoadFilters()
        {
            // Item type filter
            cmbItemType.Items.Add("All Types");
            var items = _itemManager.GetAllItems();
            foreach (var type in items.Select(i => i.ItemTypeID).Distinct())
            {
                cmbItemType.Items.Add(type);
            }
            cmbItemType.SelectedIndex = 0;

            // Status filter
            cmbStatus.Items.Add("All Status");
            cmbStatus.Items.Add("Available Now");
            cmbStatus.Items.Add("Coming Soon");
            cmbStatus.SelectedIndex = 0;
        }

        /// <summary>
        /// Loads and displays donation offers
        /// </summary>
        private void LoadDonationOffers()
        {
            try
            {
                wpAvailableOffers.Children.Clear();
                wpPendingOffers.Children.Clear();

                var donations = _donationManager.GetAllDonations();
                var items = _itemManager.GetAllItems();

                _allOffers.Clear();

                foreach (var donation in donations.Where(d => d.Active))
                {
                    var offer = CreateOfferViewModel(donation, items);
                    if (offer != null)
                    {
                        _allOffers.Add(offer);
                    }
                }

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading donation offers: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creates a view model from donation data
        /// </summary>
        private DonationOfferViewModel CreateOfferViewModel(Donation donation, List<Item> items)
        {
            try
            {
                var lines = _donationManager.GetDonationLines(donation.DonationID);
                if (lines == null || !lines.Any()) return null;

                var offerLines = new List<DonationOfferLineViewModel>();
                int totalQuantity = 0;

                foreach (var line in lines.Where(l => l.Active))
                {
                    var item = items.FirstOrDefault(i => i.ItemID == line.ItemID);
                    offerLines.Add(new DonationOfferLineViewModel
                    {
                        DonationLineID = line.DonationLineID,
                        ItemID = line.ItemID,
                        LineDescription = line.LineDescription ?? "Unknown Item",
                        ItemQuantity = line.ItemQuantity,
                        Perishable = line.Perishable,
                        ItemType = item?.ItemTypeID ?? "General"
                    });
                    totalQuantity += line.ItemQuantity;
                }

                if (!offerLines.Any()) return null;

                return new DonationOfferViewModel
                {
                    DonationID = donation.DonationID,
                    ProviderID = donation.ProviderID,
                    Email = donation.Email,
                    GivenName = donation.GivenName,
                    FamilyName = donation.FamilyName,
                    DonationDescription = donation.DonationDescription,
                    DonationDate = donation.DonationDate,
                    Status = donation.Status,
                    HandoffType = donation.HandoffType,
                    Notes = donation.Notes,
                    OfferLines = offerLines,
                    TotalQuantityAvailable = totalQuantity,
                    QuantityRemaining = totalQuantity // Would be adjusted based on requests
                };
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Applies filters and displays offers
        /// </summary>
        private void ApplyFilters()
        {
            var filtered = _allOffers.AsEnumerable();

            // Search filter
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                var search = txtSearch.Text.ToLower();
                filtered = filtered.Where(o =>
                    (o.DonationDescription?.ToLower().Contains(search) ?? false) ||
                    o.OfferLines.Any(l => l.DisplayName.ToLower().Contains(search)) ||
                    (o.DisplayName?.ToLower().Contains(search) ?? false));
            }

            // Item type filter
            if (cmbItemType.SelectedIndex > 0)
            {
                var type = cmbItemType.SelectedItem.ToString();
                filtered = filtered.Where(o => o.OfferLines.Any(l => l.ItemType == type));
            }

            // Status filter
            if (cmbStatus.SelectedIndex == 1) // Available Now
            {
                filtered = filtered.Where(o => o.Status == "Approved" && o.QuantityRemaining > 0);
            }
            else if (cmbStatus.SelectedIndex == 2) // Coming Soon
            {
                filtered = filtered.Where(o => o.Status == "Pending");
            }

            var offers = filtered.ToList();
            var available = offers.Where(o => o.IsAvailable).ToList();
            var pending = offers.Where(o => o.Status == "Pending" && !o.IsAvailable).ToList();

            // Update count
            txtAvailableCount.Text = available.Count.ToString();

            // Display offers
            foreach (var offer in available)
            {
                wpAvailableOffers.Children.Add(CreateOfferCard(offer, true));
            }

            foreach (var offer in pending.Take(4))
            {
                wpPendingOffers.Children.Add(CreateOfferCard(offer, false));
            }

            // Show/hide no results
            borderNoResults.Visibility = (available.Count == 0 && pending.Count == 0) 
                ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// Creates an offer card UI element
        /// </summary>
        private Border CreateOfferCard(DonationOfferViewModel offer, bool isAvailable)
        {
            var card = new Border
            {
                Style = (Style)FindResource("OfferCardStyle"),
                Width = 280,
                Cursor = Cursors.Hand,
                Opacity = isAvailable ? 1.0 : 0.7
            };

            var stack = new StackPanel();

            // Handoff badge
            var handoffBorder = new Border
            {
                Background = new SolidColorBrush(Colors.White),
                CornerRadius = new CornerRadius(15),
                Padding = new Thickness(8, 4, 8, 4),
                HorizontalAlignment = HorizontalAlignment.Right,
                Effect = new DropShadowEffect { ShadowDepth = 1, BlurRadius = 4, Opacity = 0.1 }
            };
            handoffBorder.Child = new TextBlock
            {
                Text = offer.HandoffType == "Drop-off" ? "📦 Drop-off" : "🚚 Pick-up",
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(58, 122, 148))
            };
            stack.Children.Add(handoffBorder);

            // Image placeholder
            var imageBorder = new Border
            {
                Background = new LinearGradientBrush(
                    Color.FromRgb(213, 238, 245), 
                    Color.FromRgb(74, 144, 164), 
                    new Point(0, 0), new Point(1, 1)),
                Height = 120,
                CornerRadius = new CornerRadius(8),
                Margin = new Thickness(0, 10, 0, 15)
            };
            imageBorder.Child = new TextBlock
            {
                Text = "🎁",
                FontSize = 48,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = new SolidColorBrush(Colors.White)
            };
            stack.Children.Add(imageBorder);

            // Title
            stack.Children.Add(new TextBlock
            {
                Text = offer.DonationDescription,
                FontSize = 15,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(44, 62, 80)),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 8)
            });

            // Donor
            stack.Children.Add(new TextBlock
            {
                Text = $"From: {offer.DisplayName}",
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(127, 140, 141)),
                Margin = new Thickness(0, 0, 0, 10)
            });

            // Items summary
            var itemsPanel = new WrapPanel { Margin = new Thickness(0, 0, 0, 12) };
            foreach (var line in offer.OfferLines.Take(3))
            {
                itemsPanel.Children.Add(new Border
                {
                    Background = new SolidColorBrush(Color.FromRgb(247, 249, 250)),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(213, 216, 220)),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(6, 3, 6, 3),
                    Margin = new Thickness(0, 0, 5, 5),
                    Child = new TextBlock
                    {
                        Text = line.DisplayName,
                        FontSize = 11,
                        Foreground = new SolidColorBrush(Color.FromRgb(90, 108, 125))
                    }
                });
            }
            if (offer.OfferLines.Count > 3)
            {
                itemsPanel.Children.Add(new TextBlock
                {
                    Text = $"+{offer.OfferLines.Count - 3} more",
                    FontSize = 11,
                    Foreground = new SolidColorBrush(Color.FromRgb(74, 144, 164)),
                    VerticalAlignment = VerticalAlignment.Center
                });
            }
            stack.Children.Add(itemsPanel);

            // Footer with availability and button
            var footerGrid = new Grid();
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Availability badge
            var availBorder = new Border
            {
                Style = (Style)FindResource("AvailabilityBadge"),
                Background = offer.QuantityRemaining > 5 
                    ? new SolidColorBrush(Color.FromRgb(40, 167, 69))  // Green
                    : offer.QuantityRemaining > 0 
                        ? new SolidColorBrush(Color.FromRgb(255, 193, 7))  // Yellow
                        : new SolidColorBrush(Color.FromRgb(220, 53, 69)), // Red
                Child = new TextBlock
                {
                    Text = offer.AvailabilityText,
                    Foreground = new SolidColorBrush(offer.QuantityRemaining > 0 && offer.QuantityRemaining <= 5 
                        ? Colors.Black : Colors.White)
                }
            };
            Grid.SetColumn(availBorder, 0);
            footerGrid.Children.Add(availBorder);

            // View button
            if (isAvailable)
            {
                var btnView = new Button
                {
                    Content = "View Details →",
                    Style = (Style)FindResource("PrimaryButton"),
                    HorizontalAlignment = HorizontalAlignment.Right
                };
                btnView.Click += (s, e) => ViewOfferDetails(offer);
                Grid.SetColumn(btnView, 1);
                footerGrid.Children.Add(btnView);
            }
            else
            {
                var txtPending = new TextBlock
                {
                    Text = "Pending Review",
                    FontSize = 12,
                    Foreground = new SolidColorBrush(Color.FromRgb(127, 140, 141)),
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(txtPending, 1);
                footerGrid.Children.Add(txtPending);
            }

            stack.Children.Add(footerGrid);
            card.Child = stack;

            // Click event for the whole card
            card.MouseLeftButtonDown += (s, e) => 
            { 
                if (isAvailable) ViewOfferDetails(offer); 
            };

            return card;
        }

        /// <summary>
        /// Navigates to offer details page
        /// </summary>
        private void ViewOfferDetails(DonationOfferViewModel offer)
        {
            NavigationService?.Navigate(new pgDonationOfferDetails(offer, _user, _mainWindow));
        }

        /// <summary>
        /// Search text changed event
        /// </summary>
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Item type filter changed
        /// </summary>
        private void cmbItemType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Status filter changed
        /// </summary>
        private void cmbStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Clear filters button click
        /// </summary>
        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            cmbItemType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            ApplyFilters();
        }
    }

    /// <summary>
    /// ViewModel for donation offers in WPF
    /// </summary>
    public class DonationOfferViewModel
    {
        public string DonationID { get; set; } = string.Empty;
        public string? ProviderID { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? GivenName { get; set; }
        public string? FamilyName { get; set; }
        public string? DonationDescription { get; set; }
        public DateTime DonationDate { get; set; }
        public string Status { get; set; } = "Pending";
        public string HandoffType { get; set; } = "Drop-off";
        public string? Notes { get; set; }
        public List<DonationOfferLineViewModel> OfferLines { get; set; } = new();
        public int TotalQuantityAvailable { get; set; }
        public int QuantityRemaining { get; set; }
        public bool IsAvailable => QuantityRemaining > 0 && Status == "Approved";
        public string DisplayName => !string.IsNullOrEmpty(GivenName) ? $"{GivenName} {FamilyName}" : Email;
        public string AvailabilityText => IsAvailable ? $"{QuantityRemaining} left" : "Not Available";
    }

    /// <summary>
    /// ViewModel for donation offer line items
    /// </summary>
    public class DonationOfferLineViewModel
    {
        public int DonationLineID { get; set; }
        public string? ItemID { get; set; }
        public string LineDescription { get; set; } = string.Empty;
        public int ItemQuantity { get; set; }
        public bool Perishable { get; set; }
        public string? ItemType { get; set; }
        public string DisplayName => !string.IsNullOrEmpty(ItemID) ? ItemID : LineDescription;
    }
}
