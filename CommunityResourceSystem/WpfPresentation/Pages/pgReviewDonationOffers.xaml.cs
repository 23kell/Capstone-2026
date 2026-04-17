using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

// Alias to resolve ambiguity between DataDomain.UserVM and any other UserVM
using UserVM = DataDomain.UserVM;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/15/2026
    /// Summary: Code-behind for Review Donation Offers page. Implements UC-ADO-01
    ///          allowing Receiving Clerk and Storage Manager to approve/decline offers.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/15/2026
    /// What Was Changed: Initial Creation - UC-ADO-01 WPF Review Donation Offers
    /// </summary>
    public partial class pgReviewDonationOffers : Page
    {
        private IDonationManager _donationManager;
        private IItemManager _itemManager;
        private INotificationManager _notificationManager;
        private List<DonationOfferViewModel> _pendingOffers;
        private List<DonationOfferViewModel> _approvedOffers;
        private List<DonationOfferViewModel> _declinedOffers;
        private UserVM _user;
        private MainWindow _mainWindow;
        private string _currentTab = "Pending";

        /// <summary>
        /// Constructor
        /// </summary>
        public pgReviewDonationOffers(UserVM user, MainWindow mainWindow)
        {
            InitializeComponent();
            _user = user;
            _mainWindow = mainWindow;
            _donationManager = new DonationManager();
            _itemManager = new ItemManager();
            _notificationManager = new NotificationManager();
            _pendingOffers = new List<DonationOfferViewModel>();
            _approvedOffers = new List<DonationOfferViewModel>();
            _declinedOffers = new List<DonationOfferViewModel>();
        }

        /// <summary>
        /// Page load event
        /// </summary>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOffers();
            ShowPendingTab();
        }

        /// <summary>
        /// Loads all donation offers
        /// </summary>
        private void LoadOffers()
        {
            try
            {
                _pendingOffers.Clear();
                _approvedOffers.Clear();
                _declinedOffers.Clear();

                var donations = _donationManager.GetAllDonations();
                var items = _itemManager.GetAllItems();

                foreach (var donation in donations.Where(d => d.Active))
                {
                    var offer = CreateOfferViewModel(donation, items);
                    if (offer != null)
                    {
                        switch (donation.Status)
                        {
                            case "Pending":
                                _pendingOffers.Add(offer);
                                break;
                            case "Approved":
                                _approvedOffers.Add(offer);
                                break;
                            case "Declined":
                                _declinedOffers.Add(offer);
                                break;
                        }
                    }
                }

                // Update counts
                txtPendingCount.Text = _pendingOffers.Count.ToString();
                txtApprovedCount.Text = _approvedOffers.Count.ToString();
                txtDeclinedCount.Text = _declinedOffers.Count.ToString();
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
                    QuantityRemaining = totalQuantity
                };
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Shows the pending tab content
        /// </summary>
        private void ShowPendingTab()
        {
            _currentTab = "Pending";
            UpdateTabStyles();
            spContent.Children.Clear();

            if (_pendingOffers.Any())
            {
                foreach (var offer in _pendingOffers)
                {
                    spContent.Children.Add(CreateOfferRow(offer, true));
                }
            }
            else
            {
                ShowEmptyState("No pending offers to review", "All donation offers have been processed.");
            }
        }

        /// <summary>
        /// Shows the approved tab content
        /// </summary>
        private void ShowApprovedTab()
        {
            _currentTab = "Approved";
            UpdateTabStyles();
            spContent.Children.Clear();

            if (_approvedOffers.Any())
            {
                foreach (var offer in _approvedOffers)
                {
                    spContent.Children.Add(CreateOfferRow(offer, false));
                }
            }
            else
            {
                ShowEmptyState("No approved offers", "No donation offers have been approved yet.");
            }
        }

        /// <summary>
        /// Shows the declined tab content
        /// </summary>
        private void ShowDeclinedTab()
        {
            _currentTab = "Declined";
            UpdateTabStyles();
            spContent.Children.Clear();

            if (_declinedOffers.Any())
            {
                foreach (var offer in _declinedOffers)
                {
                    spContent.Children.Add(CreateOfferRow(offer, false));
                }
            }
            else
            {
                ShowEmptyState("No declined offers", "No donation offers have been declined.");
            }
        }

        /// <summary>
        /// Updates tab button styles
        /// </summary>
        private void UpdateTabStyles()
        {
            btnTabPending.Tag = _currentTab == "Pending" ? "Active" : null;
            btnTabApproved.Tag = _currentTab == "Approved" ? "Active" : null;
            btnTabDeclined.Tag = _currentTab == "Declined" ? "Active" : null;
        }

        /// <summary>
        /// Creates an offer row for the list
        /// </summary>
        private Border CreateOfferRow(DonationOfferViewModel offer, bool showActions)
        {
            var row = new Border
            {
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(224, 230, 237)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(20),
                Margin = new Thickness(0, 0, 0, 10)
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(200) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // ID
            var txtId = new TextBlock
            {
                Text = offer.DonationID,
                FontFamily = new FontFamily("Consolas"),
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(127, 140, 141)),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(txtId, 0);
            grid.Children.Add(txtId);

            // Description
            var txtDesc = new TextBlock
            {
                Text = offer.DonationDescription,
                FontSize = 13,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(44, 62, 80)),
                TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(txtDesc, 1);
            grid.Children.Add(txtDesc);

            // Donor
            var spDonor = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spDonor.Children.Add(new TextBlock
            {
                Text = offer.DisplayName,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(44, 62, 80))
            });
            spDonor.Children.Add(new TextBlock
            {
                Text = offer.Email,
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(127, 140, 141))
            });
            Grid.SetColumn(spDonor, 2);
            grid.Children.Add(spDonor);

            // Items
            var spItems = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            spItems.Children.Add(new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(74, 144, 164)),
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(8, 4, 8, 4),
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = new TextBlock
                {
                    Text = $"{offer.OfferLines.Count} types",
                    FontSize = 11,
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.SemiBold
                }
            });
            spItems.Children.Add(new TextBlock
            {
                Text = $"{offer.TotalQuantityAvailable} items",
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(127, 140, 141)),
                Margin = new Thickness(0, 3, 0, 0)
            });
            Grid.SetColumn(spItems, 3);
            grid.Children.Add(spItems);

            // Date
            var txtDate = new TextBlock
            {
                Text = offer.DonationDate.ToString("MMM d, yyyy"),
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(127, 140, 141)),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(txtDate, 4);
            grid.Children.Add(txtDate);

            // Actions
            if (showActions)
            {
                var spActions = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Center
                };

                var btnApprove = new Button
                {
                    Content = "✓ Approve",
                    Style = (Style)FindResource("ApproveButton"),
                    Margin = new Thickness(0, 0, 8, 0)
                };
                btnApprove.Click += (s, e) => ApproveOffer(offer);

                var btnDecline = new Button
                {
                    Content = "✗ Decline",
                    Style = (Style)FindResource("DeclineButton")
                };
                btnDecline.Click += (s, e) => DeclineOffer(offer);

                spActions.Children.Add(btnApprove);
                spActions.Children.Add(btnDecline);

                Grid.SetColumn(spActions, 5);
                grid.Children.Add(spActions);
            }
            else
            {
                var spStatus = new StackPanel
                {
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Center
                };
                spStatus.Children.Add(new Border
                {
                    Background = offer.Status == "Approved"
                        ? new SolidColorBrush(Color.FromRgb(40, 167, 69))
                        : new SolidColorBrush(Color.FromRgb(220, 53, 69)),
                    CornerRadius = new CornerRadius(5),
                    Padding = new Thickness(8, 4, 8, 4),
                    Child = new TextBlock
                    {
                        Text = offer.Status,
                        FontSize = 11,
                        Foreground = Brushes.White,
                        FontWeight = FontWeights.SemiBold
                    }
                });
                Grid.SetColumn(spStatus, 5);
                grid.Children.Add(spStatus);
            }

            row.Child = grid;
            return row;
        }

        /// <summary>
        /// Shows empty state message
        /// </summary>
        private void ShowEmptyState(string title, string message)
        {
            var sp = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(50)
            };
            sp.Children.Add(new TextBlock
            {
                Text = "📦",
                FontSize = 64,
                HorizontalAlignment = HorizontalAlignment.Center
            });
            sp.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 18,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(44, 62, 80)),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 15, 0, 5)
            });
            sp.Children.Add(new TextBlock
            {
                Text = message,
                FontSize = 13,
                Foreground = new SolidColorBrush(Color.FromRgb(127, 140, 141)),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center
            });
            spContent.Children.Add(sp);
        }

        /// <summary>
        /// Approves a donation offer
        /// </summary>
        private void ApproveOffer(DonationOfferViewModel offer)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to approve donation offer {offer.DonationID}?\n\n" +
                $"This will make the items available for users to request.",
                "Confirm Approval",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    bool success = _donationManager.ApproveDonation(offer.DonationID);

                    if (success)
                    {
                        // Notify donor
                        _notificationManager.CreateCustomNotification(
                            offer.Email,
                            "Donation Offer Approved",
                            $"Your donation offer ({offer.DonationID}) has been approved and is now available for users in need to request.",
                            "DonationOffer"
                        );

                        MessageBox.Show(
                            $"Donation offer {offer.DonationID} has been approved.",
                            "Approval Successful",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        // Refresh
                        LoadOffers();
                        ShowPendingTab();
                    }
                    else
                    {
                        MessageBox.Show("Failed to approve donation offer.", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error approving offer: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Declines a donation offer
        /// </summary>
        private void DeclineOffer(DonationOfferViewModel offer)
        {
            // Show input dialog for reason
            var dialog = new InputDialog("Decline Donation Offer",
                $"Are you sure you want to decline donation offer {offer.DonationID}?\n\n" +
                "Please provide a reason (optional):");

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    bool success = _donationManager.DeclineDonation(offer.DonationID);

                    if (success)
                    {
                        // Build message
                        string message = $"Your donation offer ({offer.DonationID}) has been declined.";
                        if (!string.IsNullOrEmpty(dialog.ResponseText))
                        {
                            message += $" Reason: {dialog.ResponseText}";
                        }

                        // Notify donor
                        _notificationManager.CreateCustomNotification(
                            offer.Email,
                            "Donation Offer Declined",
                            message,
                            "DonationOffer"
                        );

                        MessageBox.Show(
                            $"Donation offer {offer.DonationID} has been declined.",
                            "Decline Successful",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        // Refresh
                        LoadOffers();
                        ShowPendingTab();
                    }
                    else
                    {
                        MessageBox.Show("Failed to decline donation offer.", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error declining offer: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Tab button click handlers
        /// </summary>
        private void btnTabPending_Click(object sender, RoutedEventArgs e) => ShowPendingTab();
        private void btnTabApproved_Click(object sender, RoutedEventArgs e) => ShowApprovedTab();
        private void btnTabDeclined_Click(object sender, RoutedEventArgs e) => ShowDeclinedTab();
    }

    /// <summary>
    /// Simple input dialog for decline reason
    /// </summary>
    public class InputDialog : Window
    {
        private TextBox txtInput;
        public string ResponseText { get; private set; }

        public InputDialog(string title, string message)
        {
            Title = title;
            Width = 400;
            Height = 250;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ResizeMode = ResizeMode.NoResize;

            var sp = new StackPanel { Margin = new Thickness(20) };

            sp.Children.Add(new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 15)
            });

            txtInput = new TextBox
            {
                Height = 60,
                TextWrapping = TextWrapping.Wrap,
                AcceptsReturn = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            };
            sp.Children.Add(txtInput);

            var btnPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 15, 0, 0)
            };

            var btnOk = new Button
            {
                Content = "Decline",
                Width = 80,
                Margin = new Thickness(0, 0, 10, 0),
                Background = new SolidColorBrush(Color.FromRgb(220, 53, 69)),
                Foreground = Brushes.White,
                Padding = new Thickness(5)
            };
            btnOk.Click += (s, e) =>
            {
                ResponseText = txtInput.Text;
                DialogResult = true;
                Close();
            };

            var btnCancel = new Button
            {
                Content = "Cancel",
                Width = 80,
                Padding = new Thickness(5)
            };
            btnCancel.Click += (s, e) =>
            {
                DialogResult = false;
                Close();
            };

            btnPanel.Children.Add(btnOk);
            btnPanel.Children.Add(btnCancel);
            sp.Children.Add(btnPanel);

            Content = sp;
        }
    }
}
