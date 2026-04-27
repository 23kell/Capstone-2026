using Azure.Core;
using DataAccessLayer;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfPresentation.Controls;
using WpfPresentation.Features.DonationRequest;
using WpfPresentation.Features.MODULE;
using WpfPresentation.Navigation;
using WpfPresentation.Pages;
using WpfPresentation.Themes;

namespace WpfPresentation
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 01/23/2026
    /// Summary: Main window class that provides the primary user interface for the Community Support System,
    ///          including navigation, authentication, and access to service provider management features.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/22/2026
    /// What was Changed: Nav-bar sizing pass — BuildNavBar now lays out buttons in a
    ///                   UniformGrid (navButtonGrid in XAML) instead of a WrapPanel.
    ///                   Grid.Columns is set to the button count each rebuild so every
    ///                   nav category gets an equal slice of the row. Each button stretches
    ///                   to fill its cell (HorizontalAlignment=Stretch, MaxWidth=180 to keep
    ///                   the 3-button guest view from bloating). Buttons grew to 56px tall
    ///                   so the emoji + two-line label breathe properly within the 65px
    ///                   navRow. The notification bell stays outside the grid, docked right.
    ///                   Merged repo handlers: mnuPosts_Click, mnuMySignedUpSections_Click,
    ///                   mnuNoticeSettings_Click, mnuViewAllRequestsCoordinator_Click.
    ///                   Removed mnuWalkInSearchNearby_Click (duplicate of mnuWalkInSearch_Click).
    ///                   Added btnSignUp_Click, mnuSubmitTicket_Click,
    ///                   mnuCreateCoordinatorGroup_Click, mnuEditCoordinatorGroup_Click,
    ///                   mnuApplyAsProvider_Click, mnuProviderApplications_Click,
    ///                   mnuSupportTickets_Click, mnuUserWarningHistory_Click.
    ///                   Added btnSignUp show/hide in LogOut() and SetUpUI().
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/27/2026
    /// What Was Changed: Added LoadSidebarAppointments() to load up to 3 upcoming confirmed
    ///                   appointments into the My Appointments sidebar expander, mirroring
    ///                   the LoadSidebarAnnouncements() pattern. Added btnSidebarAppointment_Click
    ///                   and btnViewAllAppointments_Click handlers — both navigate to
    ///                   MyAppointmentsPage. Added LoadSidebarAppointments() calls to both
    ///                   SetUpUI() and LogOut() so the sidebar refreshes on login and logout.
    /// </summary>
    public partial class MainWindow : Window
    {
        private IUserManager _userManager;
        internal UserVM _accessToken = null;
        private bool _isBannedMode = false;
        private IDonationManager _donationManager;
        private IAnnouncementManager _announcementManager;
        private IProviderRestrictionManager _providerRestrictionManager;
        private IVolunteerManager _volunteerManager;

        // ── Breadcrumb history (Phase 4 / Option A) ──────────────────────────────────
        private readonly Stack<string> _navHistory = new();

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/05/2026
        /// Summary: Stores a pending page factory and navigates to the login page.
        ///          After successful login, LoginPage will invoke the factory and navigate
        ///          to the originally requested page.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        internal Func<Page> _pendingNavigation = null;

        internal void RequireLoginThenNavigate(Func<Page> pageFactory)
        {
            _pendingNavigation = pageFactory;
            FeatureFrame.Navigate(new LoginPage(this));
        }

        public MainWindow()
        {
            _userManager = new UserManager();
            _announcementManager = new AnnouncementManager();
            _providerRestrictionManager = new ProviderRestrictionManager();
            _volunteerManager = new VolunteerManager();
            InitializeComponent();
            FeatureFrame.NavigationFailed += FeatureFrame_NavigationFailed;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LogOut();
            try
            {
                List<ProviderRestriction> expiredRestrictions = _providerRestrictionManager.GetExpiredProviderRestrictions();
                foreach (var restriction in expiredRestrictions)
                {
                    _providerRestrictionManager.DeactivateProviderRestriction(restriction.RestrictionID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("There was an error disabling some restrictions, " + ex);
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        // ════════════════════════════════════════════════════════════════════════════
        // PHASE 2 — Auth / role helpers
        // ════════════════════════════════════════════════════════════════════════════

        private bool HasRole(string role) =>
            _accessToken?.Roles?.Contains(role) == true;

        private bool IsLoggedIn => _accessToken != null;

        private List<ServiceProvider> GetMyProviders()
        {
            if (_accessToken == null) return new List<ServiceProvider>();
            try
            {
                return new ServiceProviderManager()
                    .GetServiceProvidersByUserId(_accessToken.UserID);
            }
            catch
            {
                return new List<ServiceProvider>();
            }
        }

        // ════════════════════════════════════════════════════════════════════════════
        // PHASE 2 — BuildNavItems() — complete role map (single source of truth)
        // ════════════════════════════════════════════════════════════════════════════

        private List<NavItem> BuildNavItems()
        {
            var items = new List<NavItem>();

            items.Add(new NavItem
            {
                Label = "Home",
                Emoji = "🏠",
                OnClick = () => FeatureFrame.Navigate(new HomePage(_accessToken))
            });

            var forClientsChildren = new List<NavChild>
            {
                new NavChild { Label = "Featured Services", Emoji = "⭐",
                    OnClick = () => FeatureFrame.Navigate(new FeaturedServicesPage()) },
                new NavChild { Label = "Walk-In Services", Emoji = "🚶",
                    OnClick = () => FeatureFrame.Navigate(new WalkInSearchPage()) },
            };

            if (IsLoggedIn)
            {
                forClientsChildren.Add(new NavChild { IsSeparator = true });
                forClientsChildren.AddRange(new List<NavChild>
                {
                    new NavChild { Label = "Schedule Appointment", Emoji = "🗓️",
                        OnClick = () => FeatureFrame.Navigate(new ViewAllServiceProvidersPage(_accessToken)) },
                    new NavChild { Label = "My Appointments", Emoji = "📅",
                        OnClick = () => FeatureFrame.Navigate(new ViewAllAppointmentServices()) },
                    new NavChild { Label = "My Requests", Emoji = "📋",
                        OnClick = () => FeatureFrame.Navigate(
                            new ViewAllRequestsRecipientPage(_accessToken.UserID)) },
                    new NavChild { Label = "My Referrals", Emoji = "🔗",
                        OnClick = () => FeatureFrame.Navigate(new ReferralListPage(_accessToken)) },
                    new NavChild { Label = "Announcement Subscriptions", Emoji = "📢",
                        OnClick = () => FeatureFrame.Navigate(
                            new SubscribeAnnouncementsPage(_accessToken)) },
                    new NavChild { Label = "Donation Requests", Emoji = "💝",
                        OnClick = () => FeatureFrame.Navigate(
                            new ViewDonationRequestsForUser(_accessToken)) },
                    new NavChild { Label = "My Profile", Emoji = "👤",
                        OnClick = () => FeatureFrame.Navigate(new ProfileImagePage(_accessToken)) },
                });
            }

            items.Add(new NavItem
            {
                Label = "For\nClients",
                Emoji = "👥",
                Children = forClientsChildren
            });

            items.Add(new NavItem
            {
                Label = "How\nto Help",
                Emoji = "🆘",
                Children = new List<NavChild>
                {
                    new NavChild { Label = "Where to Donate", Emoji = "🎁",
                        OnClick = () => FeatureFrame.Navigate(new pgWhereToDonate(this)) },
                    new NavChild { Label = "Volunteer Opportunities", Emoji = "🤝",
                        OnClick = () => FeatureFrame.Navigate(new EventsPage(_accessToken)) },
                }
            });

            if (HasRole("Volunteer") || HasRole("Manager") || HasRole("Admin"))
            {
                items.Add(new NavItem
                {
                    Label = "Ops",
                    Emoji = "🚛",
                    Children = new List<NavChild>
                    {
                        new NavChild { Label = "My Accepted Requests", Emoji = "✅",
                            OnClick = () => NavigateToAcceptedRequests() },
                        new NavChild { Label = "Events", Emoji = "🎉",
                            OnClick = () => FeatureFrame.Navigate(new EventsPage(_accessToken)) },
                        new NavChild { IsSeparator = true },
                        new NavChild { Label = "Shipments", Emoji = "📦",
                            OnClick = () => FeatureFrame.Navigate(new ShipmentPage(_accessToken)) },
                        new NavChild { Label = "Receiving Records", Emoji = "📋",
                            OnClick = () => FeatureFrame.Navigate(new ReceivingRecordList(_accessToken)) },
                        new NavChild { Label = "Waste Logs", Emoji = "🗑️",
                            OnClick = () => FeatureFrame.Navigate(new ManageWasteLogPage()) },
                        new NavChild { Label = "Vehicles", Emoji = "🚐",
                            OnClick = () => FeatureFrame.Navigate(
                                new VehicleListPage(new VehicleManager(), _accessToken)) },
                        new NavChild { Label = "Sponsors", Emoji = "🤝",
                            OnClick = () => FeatureFrame.Navigate(new SponsorPage()) },
                    }
                });
            }

            if (HasRole("ServiceProvider") || HasRole("Manager") || HasRole("Admin"))
            {
                var myProviders = GetMyProviders();
                var providerChildren = new List<NavChild>();

                if (myProviders.Count == 0)
                {
                    providerChildren.Add(new NavChild
                    {
                        Label = "Create My Provider Profile",
                        Emoji = "➕",
                        OnClick = () =>
                        {
                            var p = new ManageServiceProviderPage();
                            p.CurrentUserId = _accessToken.UserID;
                            FeatureFrame.Navigate(p);
                        }
                    });
                }
                else if (myProviders.Count == 1)
                {
                    providerChildren.AddRange(BuildSingleProviderChildren(myProviders[0]));
                }
                else
                {
                    foreach (var prov in myProviders)
                    {
                        providerChildren.Add(new NavChild
                        {
                            Label = $"── {prov.OrganizationName} ──",
                            Emoji = "🏢",
                            OnClick = () => FeatureFrame.Navigate(
                                new ServiceProviderDetailPage(prov.ProviderID, _accessToken))
                        });
                        providerChildren.AddRange(BuildSingleProviderChildren(prov));
                        providerChildren.Add(new NavChild { IsSeparator = true });
                    }
                }

                items.Add(new NavItem
                {
                    Label = "My\nProviders",
                    Emoji = "🏢",
                    Children = providerChildren
                });
            }

            if (HasRole("Manager") || HasRole("Admin"))
            {
                items.Add(new NavItem
                {
                    Label = "Mgmt",
                    Emoji = "👔",
                    Children = new List<NavChild>
                    {
                        new NavChild { Label = "All Service Providers", Emoji = "🔍",
                            OnClick = () => FeatureFrame.Navigate(new ViewAllServiceProvidersPage(_accessToken)) },
                        new NavChild { Label = "Create Provider Account", Emoji = "➕",
                            OnClick = () =>
                            {
                                var p = new ManageServiceProviderPage();
                                p.CurrentUserId = _accessToken.UserID;
                                FeatureFrame.Navigate(p);
                            }
                        },
                        new NavChild { IsSeparator = true },
                        new NavChild { Label = "Donation Approval Queue", Emoji = "✅",
                            OnClick = () => FeatureFrame.Navigate(new pgDonationApproval(this)) },
                        new NavChild { Label = "Post Announcement", Emoji = "📢",
                            OnClick = () => FeatureFrame.Navigate(
                                new AnnouncementAddEditViewPage(_announcementManager)) },
                        new NavChild { IsSeparator = true },
                        new NavChild { Label = "Item Locations", Emoji = "📍",
                            OnClick = () => FeatureFrame.Navigate(new ViewItemLocations(_accessToken)) },
                        new NavChild { Label = "Perishable Locations", Emoji = "🧊",
                            OnClick = () => FeatureFrame.Navigate(
                                new ViewPerishableLocations(_accessToken)) },
                        new NavChild { Label = "Inventory", Emoji = "📊",
                            OnClick = () => FeatureFrame.Navigate(new ViewInventory()) },
                    }
                });
            }

            if (HasRole("Admin") || HasRole("Manager") ||
                HasRole("Coordinator") || HasRole("Staff"))
            {
                var caseChildren = new List<NavChild>
                {
                    new NavChild { Label = "My Caseload", Emoji = "📋",
                        OnClick = () => FeatureFrame.Navigate(
                            new ServiceReferralCaseListPage(_accessToken)) },
                    new NavChild { Label = "Open New Case", Emoji = "➕",
                        OnClick = () => FeatureFrame.Navigate(
                            new CreateOrEditServiceReferralCasePage(_accessToken)) },
                };

                if (HasRole("Admin") || HasRole("Manager"))
                {
                    caseChildren.Add(new NavChild { IsSeparator = true });
                    caseChildren.Add(new NavChild
                    {
                        Label = "Case Reports",
                        Emoji = "📊",
                        OnClick = () => FeatureFrame.Navigate(
                            new ServiceReferralCaseReportPage(_accessToken))
                    });
                }

                items.Add(new NavItem
                {
                    Label = "Case\nMgmt",
                    Emoji = "🗂️",
                    Children = caseChildren
                });
            }

            if (HasRole("Admin"))
            {
                items.Add(new NavItem
                {
                    Label = "Admin",
                    Emoji = "⚙️",
                    Children = new List<NavChild>
                    {
                        new NavChild { Label = "Admin Panel", Emoji = "🛡️",
                            OnClick = () => FeatureFrame.Navigate(
                                new AdminPanelPage(this, _accessToken)) },
                        new NavChild { IsSeparator = true },
                        new NavChild { Label = "Manage Users", Emoji = "👤",
                            OnClick = () => FeatureFrame.Navigate(new SelectUsersAdminPage()) },
                        new NavChild { Label = "Manage Bans", Emoji = "🚫",
                            OnClick = () => FeatureFrame.Navigate(new pgManageBans(this)) },
                        new NavChild { Label = "System Roles", Emoji = "🔑",
                            OnClick = () => FeatureFrame.Navigate(new RoleListPage()) },
                        new NavChild { Label = "Modify Roles", Emoji = "✏️",
                            OnClick = () => FeatureFrame.Navigate(new ModifySystemRoles()) },
                        new NavChild { Label = "Dependency Groups", Emoji = "🔗",
                            OnClick = () => FeatureFrame.Navigate(new ModifyDependencyGroups()) },
                        new NavChild { IsSeparator = true },
                        new NavChild { Label = "Meetings", Emoji = "📅",
                            OnClick = () => FeatureFrame.Navigate(new MeetingList(_accessToken)) },
                        new NavChild { Label = "Create Meeting", Emoji = "➕",
                            OnClick = () => FeatureFrame.Navigate(
                                new CreateOrEditMeetingPage(_accessToken)) },
                        new NavChild { Label = "Education / Courses", Emoji = "📚",
                            OnClick = () => FeatureFrame.Navigate(new EducationList()) },
                        new NavChild { Label = "View Notices", Emoji = "📝",
                            OnClick = () => FeatureFrame.Navigate(new ViewNoticesPage(_accessToken)) },
                        new NavChild { Label = "Create Notice", Emoji = "✏️",
                            OnClick = () => FeatureFrame.Navigate(
                                new CreateNoticePage(_accessToken,
                                    new NoticeManager(new NoticeAccessor()))) },
                        new NavChild { Label = "Service Areas", Emoji = "🗺️",
                            OnClick = () => FeatureFrame.Navigate(
                                new ViewListOfServiceAreasPage(_accessToken)) },
                    }
                });
            }

            return items;
        }

        private List<NavChild> BuildSingleProviderChildren(ServiceProvider prov)
        {
            return new List<NavChild>
            {
                new NavChild { Label = "Provider Profile", Emoji = "📋",
                    OnClick = () => FeatureFrame.Navigate(
                        new ServiceProviderDetailPage(prov.ProviderID, _accessToken)) },
                new NavChild { Label = "Walk-In Periods", Emoji = "🚶",
                    OnClick = () => FeatureFrame.Navigate(
                        new WalkInPeriodListPage(prov.ProviderID)) },
                new NavChild { Label = "Manage Walk-In Period", Emoji = "✏️",
                    OnClick = () => FeatureFrame.Navigate(
                        new ManageWalkInPeriodPage(prov.ProviderID)) },
                new NavChild { Label = "Appointment Services", Emoji = "📅",
                    OnClick = () => FeatureFrame.Navigate(new ViewAppointmentServices(prov)) },
                new NavChild { Label = "Create Appointment Service", Emoji = "➕",
                    OnClick = () => FeatureFrame.Navigate(
                        new CreateAppointmentServicePage(prov.ProviderID)) },
                new NavChild { Label = "Provider Restrictions", Emoji = "🚫",
                    OnClick = () => FeatureFrame.Navigate(
                        new ViewAllProviderRestrictions(_accessToken)) },
                new NavChild { Label = "Resource Updates", Emoji = "📰",
                    OnClick = () => FeatureFrame.Navigate(
                        new ResourceUpdateListPage(_accessToken)) },
            };
        }

        // ════════════════════════════════════════════════════════════════════════════
        // PHASE 3 — BuildNavBar() builder method
        // ════════════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/2026
        /// Summary: Clears navButtonGrid and rebuilds it from BuildNavItems().
        ///          Sets UniformGrid.Columns to the item count so every button gets an
        ///          equal slice of the available width. Buttons stretch-fill their cell
        ///          up to MaxWidth=180 (the per-button cap keeps the 3-button guest
        ///          view from bloating). Buttons with Children use a ContextMenu; buttons
        ///          without Children navigate directly. Called from SetUpUI() and LogOut().
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Switched from WrapPanel (navButtonPanel) to UniformGrid
        ///                   (navButtonGrid). Dynamically set Columns = item count.
        ///                   Added HorizontalAlignment=Stretch and MaxWidth=180 per button.
        ///                   Vertical stack for content so emoji and wrapped label share
        ///                   the cell width properly.
        /// </summary>
        private void BuildNavBar()
        {
            navButtonGrid.Children.Clear();
            var navItems = BuildNavItems();

            navButtonGrid.Columns = Math.Max(navItems.Count, 1);
            navButtonGrid.Rows = 1;

            foreach (var item in navItems)
            {
                var btn = new Button
                {
                    Style = (Style)FindResource("ModernNavButton"),
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    VerticalAlignment = VerticalAlignment.Stretch,
                    MaxWidth = 180
                };

                var content = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                content.Children.Add(new TextBlock
                {
                    Text = item.Emoji,
                    Style = (Style)FindResource("EmojiTextStyle"),
                    FontSize = 20,
                    Margin = new Thickness(0, 0, 8, 0),
                    VerticalAlignment = VerticalAlignment.Center
                });
                content.Children.Add(new TextBlock
                {
                    Text = item.Children.Any() ? $"{item.Label} ▾" : item.Label,
                    TextAlignment = TextAlignment.Left,
                    LineHeight = 16,
                    LineStackingStrategy = LineStackingStrategy.BlockLineHeight,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontSize = 12
                });
                btn.Content = content;

                if (item.Children.Any())
                {
                    var menu = new ContextMenu();
                    foreach (var child in item.Children)
                    {
                        if (child.IsSeparator) { menu.Items.Add(new Separator()); continue; }

                        var mi = new MenuItem { Header = child.Label };
                        if (!string.IsNullOrEmpty(child.Emoji))
                            mi.Icon = new TextBlock
                            {
                                Text = child.Emoji,
                                Style = (Style)FindResource("EmojiTextStyle"),
                                FontSize = 14
                            };
                        var action = child.OnClick;
                        mi.Click += (_, _) => action?.Invoke();
                        menu.Items.Add(mi);
                    }

                    btn.ContextMenu = menu;
                    btn.Click += (_, _) =>
                    {
                        btn.ContextMenu.PlacementTarget = btn;
                        btn.ContextMenu.Placement = PlacementMode.Bottom;
                        btn.ContextMenu.IsOpen = true;
                    };
                }
                else
                {
                    var action = item.OnClick;
                    btn.Click += (_, _) => action?.Invoke();
                }

                navButtonGrid.Children.Add(btn);
            }
        }

        // ════════════════════════════════════════════════════════════════════════════
        // PHASE 4b — Breadcrumb (Option A)
        // ════════════════════════════════════════════════════════════════════════════

        private void UpdateBreadcrumb(Page navigatedPage)
        {
            var name = navigatedPage?.GetType().Name switch
            {
                nameof(HomePage) => "Home",
                nameof(FeaturedServicesPage) => "Featured Services",
                nameof(WalkInSearchPage) => "Walk-In Services",
                nameof(ViewAllServiceProvidersPage) => "All Providers",
                nameof(AdminPanelPage) => "Admin Panel",
                nameof(SelectUsersAdminPage) => "Manage Users",
                nameof(pgManageBans) => "Manage Bans",
                nameof(RoleListPage) => "System Roles",
                nameof(SearchResultsPage) => "Search Results",
                nameof(UserSettingsPage) => "Settings",
                nameof(LoginPage) => "Log In",
                nameof(ServiceReferralCaseListPage) => "My Caseload",
                nameof(ServiceReferralCaseDetailPage) => "Case Detail",
                nameof(CreateOrEditServiceReferralCasePage) => "Case Form",
                nameof(ServiceReferralCaseReportPage) => "Case Reports",
                _ => navigatedPage?.GetType().Name
                         .Replace("Page", "")
                         .Replace("xaml", "") ?? "..."
            };

            _navHistory.Push(name);

            breadcrumbPanel.Children.Clear();
            var crumbs = _navHistory.Take(4).Reverse().ToList();

            for (int i = 0; i < crumbs.Count; i++)
            {
                breadcrumbPanel.Children.Add(new TextBlock
                {
                    Text = crumbs[i],
                    FontSize = 11,
                    Foreground = i == crumbs.Count - 1
                        ? (Brush)FindResource("HeaderForegroundBrush")
                        : Brushes.Gray,
                    VerticalAlignment = VerticalAlignment.Center
                });

                if (i < crumbs.Count - 1)
                    breadcrumbPanel.Children.Add(new TextBlock
                    {
                        Text = "  >  ",
                        FontSize = 11,
                        Foreground = Brushes.Gray,
                        VerticalAlignment = VerticalAlignment.Center
                    });
            }
        }

        // ════════════════════════════════════════════════════════════════════════════
        // PHASE 6 — Sidebar role-gating
        // ════════════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/2026
        /// Summary: Sets visibility on role-gated sidebar controls.
        ///          The Post New Announcement button is shown for
        ///          ServiceProvider / Manager / Admin (matches the role
        ///          list used by AnnouncementListPage for the same action).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Renamed the gated button to match the new
        ///                   sidebar XAML (btnSidebarPostAnnouncement).
        ///                   Added ServiceProvider to the allowed role list.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: No logic changes. Summary updated to reflect that
        ///                   lblMyAppointments visibility is controlled here and
        ///                   its content is populated by LoadSidebarAppointments().
        /// </summary>
        private void UpdateSidebarRoles()
        {
            btnSidebarPostAnnouncement.Visibility =
                (HasRole("ServiceProvider") || HasRole("Manager") || HasRole("Admin"))
                    ? Visibility.Visible
                    : Visibility.Collapsed;

            lblMyAppointments.Visibility =
                IsLoggedIn ? Visibility.Visible : Visibility.Collapsed;
        }

        // ════════════════════════════════════════════════════════════════════════════
        // PHASE 7 — Menu visibility role-gating
        // ════════════════════════════════════════════════════════════════════════════

        private void UpdateMenuVisibility()
        {
            mnuMyAccount.Visibility = IsLoggedIn
                ? Visibility.Visible : Visibility.Collapsed;

            mnuClient.Visibility = HasRole("Client") || HasRole("Manager") || HasRole("Admin")
                ? Visibility.Visible : Visibility.Collapsed;

            mnuVolunteer.Visibility = HasRole("Volunteer") || HasRole("Manager") || HasRole("Admin")
                ? Visibility.Visible : Visibility.Collapsed;

            mnuProvider.Visibility = HasRole("ServiceProvider") || HasRole("Manager") || HasRole("Admin")
                ? Visibility.Visible : Visibility.Collapsed;

            mnuManager.Visibility = HasRole("Manager") || HasRole("Admin")
                ? Visibility.Visible : Visibility.Collapsed;

            mnuCaseManagement.Visibility =
                HasRole("Admin") || HasRole("Manager") ||
                HasRole("Coordinator") || HasRole("Staff")
                    ? Visibility.Visible : Visibility.Collapsed;

            mnuCaseReports.Visibility =
                HasRole("Admin") || HasRole("Manager")
                    ? Visibility.Visible : Visibility.Collapsed;

            mnuAdminMenu.Visibility = HasRole("Admin")
                ? Visibility.Visible : Visibility.Collapsed;
        }

        // ════════════════════════════════════════════════════════════════════════════
        // PHASE 8 — Navigation helpers
        // ════════════════════════════════════════════════════════════════════════════

        private void NavigateToWalkInPeriodList()
        {
            try
            {
                var providers = new ServiceProviderManager()
                    .GetServiceProvidersByUserId(_accessToken.UserID);
                if (providers == null || providers.Count == 0)
                {
                    MessageBox.Show(
                        "No service provider profile found for your account.\nPlease create a provider profile first.",
                        "No Provider Found", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                FeatureFrame.Navigate(new WalkInPeriodListPage(providers[0].ProviderID));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading provider information:\n\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NavigateToManageWalkInPeriod()
        {
            try
            {
                var providers = new ServiceProviderManager()
                    .GetServiceProvidersByUserId(_accessToken.UserID);
                if (providers == null || providers.Count == 0)
                {
                    MessageBox.Show(
                        "No service provider profile found for your account.\nPlease create a provider profile first.",
                        "No Provider Found", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                FeatureFrame.Navigate(new ManageWalkInPeriodPage(providers[0].ProviderID));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading provider information:\n\n{ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NavigateToAcceptedRequests()
        {
            try
            {
                var volunteer = _volunteerManager.GetVolunteerByUserID(_accessToken.UserID);
                FeatureFrame.Navigate(new ViewAcceptedRequestList(_accessToken, volunteer));
            }
            catch (AuthenticationException)
            {
                MessageBox.Show("You must be a volunteer to view this page.");
                FeatureFrame.Navigate(new HomePage(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException != null
                    ? ex.Message + "\n\n" + ex.InnerException.Message
                    : ex.Message);
                FeatureFrame.Navigate(new HomePage(_accessToken));
            }
        }

        // ════════════════════════════════════════════════════════════════════════════
        // PHASE 5 — SetUpUI() and LogOut()
        // ════════════════════════════════════════════════════════════════════════════

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (btnLogin.Content.ToString().Equals("Log Out"))
            {
                LogOut();
            }
            else
            {
                FeatureFrame.Navigate(new LoginPage(this));
            }
        }

        ///<summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: Handles the Sign Up button click in the MainWindow header.
        ///          Navigates to AddEditUserAccount in create mode (no access token).
        ///          Only visible when no user is logged in.
        /// Last updated by: Edward McKeown
        /// Last updated: 04/08/2026
        /// Changes: Initial Creation.
        ///</summary>
        private void btnSignUp_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new AddEditUserAccount(this));
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: Logs the current user out of the application and resets the UI to its default state.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Added BuildNavBar/UpdateMenuVisibility/UpdateSidebarRoles calls.
        ///                   Added breadcrumb clear. Resets theme to light/medium for next user.
        ///                   Added btnSignUp visibility reset.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Added LoadSidebarAppointments() call so the My Appointments
        ///                   sidebar resets to the "No upcoming appointments" state on logout.
        /// </summary>
        public void LogOut()
        {
            _accessToken = null;
            btnLogin.Content = "Log In";
            btnSignUp.Visibility = Visibility.Visible;
            btnLogin.IsDefault = true;
            txtStatusMessage.Text = "Welcome. Please Sign in to continue.";

            // CRS-SYS-103: Reset appearance to defaults on logout.
            ThemeManager.ApplyTheme("light");
            FontSizeManager.ApplyFontSize("medium");

            ResetUIMode();

            _navHistory.Clear();
            breadcrumbPanel.Children.Clear();

            BuildNavBar();
            UpdateMenuVisibility();
            UpdateSidebarRoles();
            LoadSidebarAnnouncements();
            LoadSidebarAppointments();

            FeatureFrame.Navigate(new HomePage());

            while (FeatureFrame.CanGoBack)
            {
                FeatureFrame.RemoveBackEntry();
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 01/29/2026
        /// Summary: Configures the UI based on the authenticated user's roles and applies
        ///          their saved theme/font-size settings from the database.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Added BuildNavBar/UpdateMenuVisibility/UpdateSidebarRoles calls.
        ///                   CRS-SYS-103 theme reload from database.
        ///                   Added btnSignUp hide.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Added LoadSidebarAppointments() call so the My Appointments
        ///                   sidebar populates with the user's upcoming bookings after login
        ///                   and after any navigation that triggers a UI refresh.
        /// </summary>
        private void SetUpUI()
        {
            btnLogin.Content = "Log Out";
            btnSignUp.Visibility = Visibility.Collapsed;

            // ── CRS-SYS-103: Reload user's saved theme from database after login ──
            try
            {
                var settingsManager = new UserSettingsManager();
                var settings = settingsManager.GetOrCreateUserSettings(_accessToken.UserID);
                ThemeManager.ApplyTheme(settings.Theme);
                FontSizeManager.ApplyFontSize(settings.FontSize);
                AppPreferences.Save(settings.Theme, settings.FontSize);
            }
            catch (Exception)
            {
                ThemeManager.ApplyTheme(AppPreferences.LoadTheme());
                FontSizeManager.ApplyFontSize(AppPreferences.LoadFontSize());
            }

            if (_accessToken == null || _accessToken.Roles == null || _accessToken.Roles.Count == 0)
            {
                txtStatusMessage.Text = "No roles assigned.";
                return;
            }

            if (_accessToken.Roles.Contains("Banned"))
            {
                ShowBannedUserMode();
                return;
            }
            else
            {
                ResetUIMode();
            }

            var banManager = new BanManager();
            var activeRestrictions = banManager.GetActiveRestrictions(_accessToken.UserID);
            string warningMessage = "";
            if (activeRestrictions != null && activeRestrictions.Any(r => r.RestrictionType == "Warning"))
            {
                var warning = activeRestrictions.First(r => r.RestrictionType == "Warning");
                warningMessage = $" [WARNING: {warning.RestrictionReason}]";
            }

            if (_accessToken != null)
            {
                notificationCenter.SetCurrentUser(_accessToken.UserID);
            }

            BuildNavBar();
            UpdateMenuVisibility();
            UpdateSidebarRoles();
            LoadSidebarAnnouncements();
            LoadSidebarAppointments();

            string roleList = "";
            for (int i = 0; i < _accessToken.Roles.Count; i++)
            {
                roleList += _accessToken.Roles[i];
                if (i < _accessToken.Roles.Count - 2)
                    roleList += ", ";
                else if (i == _accessToken.Roles.Count - 2)
                {
                    if (_accessToken.Roles.Count > 2)
                        roleList += ", ";
                    roleList += "and ";
                }
            }
            txtStatusMessage.Text = "Hi, " + _accessToken.GivenName + "." +
                " You are signed in as: " + roleList + "." + warningMessage;
        }

        private void FeatureFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (_accessToken != null)
            {
                SetUpUI();
            }

            if (e.Content is Page navigatedPage)
            {
                UpdateBreadcrumb(navigatedPage);
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/18/2026
        /// Summary: Hides and disables all navigation when a banned user is logged in.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: navRow height updated to 70 to match XAML.
        /// </summary>
        public void ShowBannedUserMode()
        {
            _isBannedMode = true;
            mainMenu.Visibility = Visibility.Collapsed;
            headerGrid.Visibility = Visibility.Collapsed;
            navBar.Visibility = Visibility.Collapsed;
            sidebarBorder.Visibility = Visibility.Collapsed;

            menuRow.Height = new GridLength(0);
            headerRow.Height = new GridLength(0);
            navRow.Height = new GridLength(0);
            sidebarColumn.Width = new GridLength(0);
            tabsetRow.Height = new GridLength(0);

            txtStatusMessage.Text = "Account Restricted. Access to application features is disabled.";
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/18/2026
        /// Summary: Resets the UI components to their default visible/enabled state.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: navRow height updated to 70 to match XAML.
        /// </summary>
        public void ResetUIMode()
        {
            _isBannedMode = false;
            mainMenu.Visibility = Visibility.Visible;
            headerGrid.Visibility = Visibility.Visible;
            navBar.Visibility = Visibility.Visible;
            sidebarBorder.Visibility = Visibility.Visible;

            menuRow.Height = new GridLength(25);
            headerRow.Height = new GridLength(70);
            navRow.Height = new GridLength(70);
            sidebarColumn.Width = new GridLength(250);
            tabsetRow.Height = new GridLength(45);
        }

        // ════════════════════════════════════════════════════════════════════════════
        // SEARCH — header search bar
        // ════════════════════════════════════════════════════════════════════════════

        private void btnSearch_Click(object sender, RoutedEventArgs e) => ExecuteSearch();

        private void txtSearch_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
                ExecuteSearch();
        }

        private void ExecuteSearch()
        {
            var query = txtSearch?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Please enter a search term.", "Search",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var serviceProviderManager = new ServiceProviderManager();
            var serviceListManager = new ServiceListManager();

            FeatureFrame.Navigate(
                new SearchResultsPage(query, serviceProviderManager, serviceListManager));
        }

        // ════════════════════════════════════════════════════════════════════════════
        // FILE MENU HANDLERS
        // ════════════════════════════════════════════════════════════════════════════

        private void mnuHome_Click(object sender, RoutedEventArgs e)
            => FeatureFrame.Navigate(new HomePage(_accessToken));

        private void mnuSearch_Click(object sender, RoutedEventArgs e) => txtSearch?.Focus();

        private void mnuExit_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();

        private void mnuWhereToDonate_Click(object sender, RoutedEventArgs e)
            => FeatureFrame.Navigate(new pgWhereToDonate(this));

        // ════════════════════════════════════════════════════════════════════════════
        // MY ACCOUNT MENU HANDLERS
        // ════════════════════════════════════════════════════════════════════════════

        private void mnuChangePassword_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to change your password.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ChangePassword(_accessToken, _userManager));
                return;
            }
            FeatureFrame.Navigate(new ChangePassword(_accessToken, _userManager));
        }

        private void mnuSettings_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to access your settings.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                    new UserSettingsPage(_accessToken, new UserSettingsManager()));
                return;
            }
            FeatureFrame.Navigate(new UserSettingsPage(_accessToken, new UserSettingsManager()));
        }

        private void mnuPreferences_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to access preferences.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                    new UserSettingsPage(_accessToken, new UserSettingsManager()));
                return;
            }
            FeatureFrame.Navigate(new UserSettingsPage(_accessToken, new UserSettingsManager()));
        }

        private void mnuProfileImage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_accessToken == null)
                {
                    MessageBox.Show("Please log in to manage your profile image.",
                        "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                    FeatureFrame.Navigate(new LoginPage(this));
                    return;
                }
                FeatureFrame.Navigate(new ProfileImagePage(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while navigating to the Profile Image page.\n\n" + ex.Message,
                    "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void mnuAccountRecovery_Click(object sender, RoutedEventArgs e)
        {
            ModalHost.Content = new AccountRecoveryControl(new PasswordResetTokenManager());
            ModalHost.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Navigates to MySignedUpSectionsPage. Any logged-in member.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuMySignedUpSections_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                FeatureFrame.Navigate(new MySignedUpSectionsPage(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open your signed-up sections page.\n" + ex.Message,
                    "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/14/2026
        /// Summary: Navigates to NoticeSettingsPage. Any logged-in member.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/14/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuNoticeSettings_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                FeatureFrame.Navigate(new NoticeSettingsPage(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Notice Settings.\n" + ex.Message,
                    "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ════════════════════════════════════════════════════════════════════════════
        // HELP / LEGAL
        // ════════════════════════════════════════════════════════════════════════════

        private void mnuAbout_Click(object sender, RoutedEventArgs e)
        {
            var aboutWindow = new AboutWindow();
            aboutWindow.Owner = this;
            aboutWindow.ShowDialog();
        }

        private void mnuContactUs_Click(object sender, RoutedEventArgs e)
        {
            var contactWindow = new ContactWindow();
            contactWindow.Owner = this;
            contactWindow.ShowDialog();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Navigates to CreateSupportTicketPage (CRS-SYS-40). Requires authentication.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuSubmitTicket_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to submit a support ticket.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new CreateSupportTicketPage(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new CreateSupportTicketPage(_accessToken));
        }

        private void mnuPrivacyPolicy_Click(object sender, RoutedEventArgs e)
            => MessageBox.Show("Privacy Policy is available on the CRS web portal.",
                "Privacy Policy", MessageBoxButton.OK, MessageBoxImage.Information);

        private void mnuTermsAndConditions_Click(object sender, RoutedEventArgs e)
            => MessageBox.Show("Terms and Conditions are available on the CRS web portal.",
                "Terms and Conditions", MessageBoxButton.OK, MessageBoxImage.Information);

        // ════════════════════════════════════════════════════════════════════════════
        // SERVICES MENU HANDLERS
        // ════════════════════════════════════════════════════════════════════════════

        private void mnuWalkInSearch_Click(object sender, RoutedEventArgs e)
            => FeatureFrame.Navigate(new WalkInSearchPage());

        private void mnuFeaturedServices_Click(object sender, RoutedEventArgs e)
            => FeatureFrame.Navigate(new FeaturedServicesPage());

        private void mnuAddAccount_Click(object sender, RoutedEventArgs e)
            => FeatureFrame.Navigate(new AddEditUserAccount(this));

        // ════════════════════════════════════════════════════════════════════════════
        // CLIENT MENU HANDLERS
        // ════════════════════════════════════════════════════════════════════════════

        private void mnuViewMyRequests_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view your requests.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewAllRequestsRecipientPage(_accessToken!.UserID));
                return;
            }
            FeatureFrame.Navigate(new ViewAllRequestsRecipientPage(_accessToken.UserID));
        }

        private void mnuMyReferrals_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view your referrals.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ReferralListPage(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new ReferralListPage(_accessToken));
        }

        private void mnuViewDonationRequests_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view donation requests.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewDonationRequestsForUser(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new ViewDonationRequestsForUser(_accessToken));
        }

        private void mnuCreateDonationRequest_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to create a donation request.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new CreateDonationRequestPage(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new CreateDonationRequestPage(_accessToken));
        }

        private void mnuCreateReferral_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_accessToken == null)
                {
                    MessageBox.Show("Please log in to create a referral.",
                        "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                    RequireLoginThenNavigate(() => new CreateReferralRecord(_accessToken));
                    return;
                }
                FeatureFrame.Navigate(new CreateReferralRecord(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Referral Page: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void mnuAnnouncementSubscription_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to access Announcement Subscriptions.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new SubscribeAnnouncementsPage(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new SubscribeAnnouncementsPage(_accessToken));
        }

        private void mnuDonationOffers_Click(object sender, RoutedEventArgs e)
            => FeatureFrame.Navigate(new pgDonationOffers(_accessToken, this));

        private void mnuScheduleDropOff_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to schedule a drop-off time.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new pgScheduleDropOff(_accessToken, this));
                return;
            }
            FeatureFrame.Navigate(new pgScheduleDropOff(_accessToken, this));
        }

        private void mnuViewDropOffAppointments_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view your drop-off appointments.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new pgViewDropOffAppointments(_accessToken, this));
                return;
            }
            FeatureFrame.Navigate(new pgViewDropOffAppointments(_accessToken, this));
        }

        // ════════════════════════════════════════════════════════════════════════════
        // VOLUNTEER MENU HANDLERS
        // ════════════════════════════════════════════════════════════════════════════

        private void mnuAcceptedRequestList_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view accepted requests.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    NavigateToAcceptedRequests();
                    return FeatureFrame.Content as Page ?? new HomePage(_accessToken);
                });
                return;
            }
            NavigateToAcceptedRequests();
        }

        private void mnuShipment_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_accessToken == null)
                {
                    MessageBox.Show("Please log in to view shipments.",
                        "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                    RequireLoginThenNavigate(() => new ShipmentPage(_accessToken));
                    return;
                }
                FeatureFrame.Navigate(new ShipmentPage(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Shipments Page: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void mnuViewReceivingRecordList_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view the receiving record list.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ReceivingRecordList(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new ReceivingRecordList(_accessToken));
        }
        /// <summary>
        /// Creator: Caspian Wilson
        /// Created: 03/06/2026
        /// Summary: This method handles the navigation to the modify dependency groups page. It checks if the user is authentic
        /// Last Updated By: Caspian Wilson
        /// Last Updated: 03/06/2026
        /// What was Changed: Initial Creation.
        /// </summary>
        private void mnuVolunteerRequestList_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view the receiving record list.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!_accessToken.Roles.Contains("Admin")
                        && !_accessToken.Roles.Contains("Coordinator"))
                    {
                        MessageBox.Show(
                        "You need proper privileges to view this page.",
                        "Volunteer List Access Not Permitted",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                        return new HomePage();
                    }
                    else
                    {
                        return new ViewVolunteerRequests();
                    }
                });
                return;
            }
            else
            {
                if (!_accessToken.Roles.Contains("Admin")
                    && !_accessToken.Roles.Contains("Coordinator"))
                {
                    MessageBox.Show(
                    "You need proper privileges to view this page.",
                    "Volunteer List Access Not Permitted",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                    FeatureFrame.Navigate(new HomePage());
                }
                else
                {
                    FeatureFrame.Navigate(new ViewVolunteerRequests());
                }
            }
        }

        private void mnuCheckInDonation_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to check in donations.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            FeatureFrame.Navigate(new CheckInDonationWindow(_accessToken));
        }

        private void mnuManageWasteLogs_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to manage waste logs.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ManageWasteLogPage());
                return;
            }
            FeatureFrame.Navigate(new ManageWasteLogPage());
        }

        private void mnuVehicles_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view vehicles.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new VehicleListPage(new VehicleManager(), _accessToken));
                return;
            }
            FeatureFrame.Navigate(new VehicleListPage(new VehicleManager(), _accessToken));
        }

        private void mnuViewSponsors_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view sponsors.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new SponsorPage());
                return;
            }
            FeatureFrame.Navigate(new SponsorPage());
        }

        private void mnuViewInventory_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view inventory.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewInventory());
                return;
            }
            FeatureFrame.Navigate(new ViewInventory());
        }

        private void mnuPosts_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view posts.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new PostListPage(new PostManager(), _accessToken));
                return;
            }
            FeatureFrame.Navigate(new PostListPage(new PostManager(), _accessToken));
        }

        // ════════════════════════════════════════════════════════════════════════════
        // PROVIDER MENU HANDLERS
        // ════════════════════════════════════════════════════════════════════════════

        private void mnuViewAllProviders_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view providers.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewAllServiceProvidersPage(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new ViewAllServiceProvidersPage(_accessToken));
        }

        private void mnuWalkInPeriodListPage_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view walk-in periods.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    NavigateToWalkInPeriodList();
                    return FeatureFrame.Content as Page ?? new HomePage(_accessToken);
                });
                return;
            }
            NavigateToWalkInPeriodList();
        }

        private void mnuManageWalkInPeriodPage_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to manage walk-in periods.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    NavigateToManageWalkInPeriod();
                    return FeatureFrame.Content as Page ?? new HomePage(_accessToken);
                });
                return;
            }
            NavigateToManageWalkInPeriod();
        }

        private void mnuAppointmentServices_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view your appointment slots.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    var providers = new ServiceProviderManager()
                        .GetServiceProvidersByUserId(_accessToken.UserID);
                    return new ViewAppointmentServices(providers[0]);
                });
                return;
            }
            var providerList = new ServiceProviderManager()
                .GetServiceProvidersByUserId(_accessToken.UserID);
            FeatureFrame.Navigate(new ViewAppointmentServices(providerList[0]));
        }

        private void mnuCreateAppointmentService_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to create an appointment.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    var providers = new ServiceProviderManager()
                        .GetServiceProvidersByUserId(_accessToken.UserID);
                    return new CreateAppointmentServicePage(providers[0].ProviderID);
                });
                return;
            }
            var providerList2 = new ServiceProviderManager()
                .GetServiceProvidersByUserId(_accessToken.UserID);
            FeatureFrame.Navigate(new CreateAppointmentServicePage(providerList2[0].ProviderID));
        }

        private void mnuViewAllProviderRestrictions_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view provider restrictions.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewAllProviderRestrictions(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new ViewAllProviderRestrictions(_accessToken));
        }

        private void mnuResourceUpdates_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view resource updates.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ResourceUpdateListPage(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new ResourceUpdateListPage(_accessToken));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/29/2026
        /// Summary: Handles the "Apply as Service Provider" menu click (CRS-SP-81).
        ///          Any authenticated, non-banned user may apply.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/29/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuApplyAsProvider_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to apply as a service provider.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new SubmitProviderApplicationPage(_accessToken));
                return;
            }
            if (HasRole("Banned"))
            {
                MessageBox.Show("Your account is currently restricted. You cannot submit an application.",
                    "Access Restricted", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FeatureFrame.Navigate(new SubmitProviderApplicationPage(_accessToken));
        }

        // ════════════════════════════════════════════════════════════════════════════
        // MANAGER MENU HANDLERS
        // ════════════════════════════════════════════════════════════════════════════

        private void mnuCreateProvider_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to create a provider account.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    var page = new ManageServiceProviderPage();
                    page.CurrentUserId = _accessToken.UserID;
                    return page;
                });
                return;
            }
            var createPage = new ManageServiceProviderPage();
            createPage.CurrentUserId = _accessToken.UserID;
            FeatureFrame.Navigate(createPage);
        }

        private void mnuDonationApproval_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to manage donation approvals.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!HasRole("Manager") && !HasRole("Admin"))
                    {
                        MessageBox.Show("Access denied. Manager or Admin role required.",
                            "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return new HomePage(_accessToken);
                    }
                    return new pgDonationApproval(this);
                });
                return;
            }
            if (!HasRole("Manager") && !HasRole("Admin"))
            {
                MessageBox.Show("Access denied. Manager or Admin role required.",
                    "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            FeatureFrame.Navigate(new pgDonationApproval(this));
        }

        private void mnuReviewDonationOffers_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to review donation offers.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new pgReviewDonationOffers(_accessToken, this));
                return;
            }
            if (!HasRole("Manager") && !HasRole("Admin") && !HasRole("Receiving Clerk"))
            {
                MessageBox.Show(
                    "Access denied. Manager, Admin, or Receiving Clerk role required.",
                    "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            FeatureFrame.Navigate(new pgReviewDonationOffers(_accessToken, this));
        }

        private void mnuProcessExpiredRequests_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to process expired requests.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (!HasRole("Manager") && !HasRole("Admin"))
            {
                MessageBox.Show("Access denied. Manager or Admin role required.",
                    "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            try
            {
                var expirationService = new DonationRequestExpirationService();
                int processedCount = expirationService.ProcessExpiredDonationRequests(30);
                MessageBox.Show(
                    $"Successfully processed {processedCount} expired donation request(s). Email notifications have been sent.",
                    "Process Complete", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing expired requests: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void mnuItemLocation_Checked(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view storage locations.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewItemLocations(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new ViewItemLocations(_accessToken));
        }

        private void mnuPreishableLocation_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view storage locations.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewPerishableLocations(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new ViewPerishableLocations(_accessToken));
        }

        private void mnuManageShipTo_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to Manage Your Shipping Addresses",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                FeatureFrame.Navigate(new LoginPage(this));
                return;
            }
            FeatureFrame.Navigate(new ManageShipTo(_accessToken));
        }

        // ════════════════════════════════════════════════════════════════════════════
        // CASE MANAGEMENT HANDLERS
        // ════════════════════════════════════════════════════════════════════════════

        private void mnuMyCaseload_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view your caseload.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ServiceReferralCaseListPage(_accessToken));
                return;
            }
            if (!HasRole("Admin") && !HasRole("Manager") &&
                !HasRole("Coordinator") && !HasRole("Staff"))
            {
                MessageBox.Show("Case management is restricted to staff users.",
                    "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FeatureFrame.Navigate(new ServiceReferralCaseListPage(_accessToken));
        }

        private void mnuOpenNewCase_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to open a new case.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new CreateOrEditServiceReferralCasePage(_accessToken));
                return;
            }
            if (!HasRole("Admin") && !HasRole("Manager") &&
                !HasRole("Coordinator") && !HasRole("Staff"))
            {
                MessageBox.Show("Case creation is restricted to staff users.",
                    "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FeatureFrame.Navigate(new CreateOrEditServiceReferralCasePage(_accessToken));
        }

        private void mnuCaseReports_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view case reports.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ServiceReferralCaseReportPage(_accessToken));
                return;
            }
            if (!HasRole("Admin") && !HasRole("Manager"))
            {
                MessageBox.Show("Case reports are restricted to managers and admins.",
                    "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FeatureFrame.Navigate(new ServiceReferralCaseReportPage(_accessToken));
        }

        private void mnuViewAllRequestsCoordinator_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view all requests.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewAllVolunteerRequestsPage(_accessToken));
                return;
            }
            if (!HasRole("Admin") && !HasRole("Manager") && !HasRole("Coordinator"))
            {
                MessageBox.Show("Access denied. Coordinator, Manager, or Admin role required.",
                    "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FeatureFrame.Navigate(new ViewAllVolunteerRequestsPage(_accessToken));
        }

        // ════════════════════════════════════════════════════════════════════════════
        // ADMIN MENU HANDLERS
        // ════════════════════════════════════════════════════════════════════════════

        private void mnuAdminPanelPage_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to access the Admin Panel.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!HasRole("Admin"))
                    {
                        MessageBox.Show("You do not have permission to access the Admin Panel.",
                            "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return new HomePage(_accessToken);
                    }
                    return new AdminPanelPage(this, _accessToken);
                });
                return;
            }
            if (!HasRole("Admin"))
            {
                MessageBox.Show("You do not have permission to access the Admin Panel.",
                    "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FeatureFrame.Navigate(new AdminPanelPage(this, _accessToken));
        }

        private void mnuSelectUsersAdminPage_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to access the user admin page.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new SelectUsersAdminPage());
                return;
            }
            FeatureFrame.Navigate(new SelectUsersAdminPage());
        }

        private void mnuViewUsersDetails_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view user details.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!HasRole("Admin"))
                    {
                        MessageBox.Show("Access denied. Admin role required.",
                            "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return new HomePage(_accessToken);
                    }
                    return new SelectUsersAdminPage();
                });
                return;
            }
            if (!HasRole("Admin"))
            {
                MessageBox.Show("Access denied. Admin role required.",
                    "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            FeatureFrame.Navigate(new SelectUsersAdminPage());
        }

        private void mnuViewSectionUsers_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view section users.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new SectionUserPage());
                return;
            }
            FeatureFrame.Navigate(new SectionUserPage());
        }

        private void mnuDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to delete a user.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new DeleteUser(_userManager, _accessToken));
                return;
            }
            if (!HasRole("Admin"))
            {
                MessageBox.Show("You must be an Admin to delete a user.",
                    "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FeatureFrame.Navigate(new DeleteUser(_userManager, _accessToken));
        }

        private void mnuBan_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to access ban management.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!HasRole("Admin"))
                    {
                        MessageBox.Show("Access denied. Admin role required to manage bans.",
                            "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return new HomePage(_accessToken);
                    }
                    return new pgManageBans(this);
                });
                return;
            }
            if (!HasRole("Admin"))
            {
                MessageBox.Show("Access denied. Admin role required to manage bans.",
                    "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            FeatureFrame.Navigate(new pgManageBans(this));
        }

        private void mnuSystemRoles_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to access System Roles.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new RoleListPage());
                return;
            }
            if (!HasRole("Admin"))
            {
                MessageBox.Show("You must be an Admin to access System Roles.",
                    "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FeatureFrame.Navigate(new RoleListPage());
        }

        private void mnuModifySystemRoles_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to modify system roles.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!HasRole("Admin"))
                    {
                        MessageBox.Show("Access denied. Admin role required.",
                            "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return new HomePage(_accessToken);
                    }
                    return new ModifySystemRoles();
                });
                return;
            }
            if (!HasRole("Admin"))
            {
                MessageBox.Show("Access denied. Admin role required.",
                    "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            FeatureFrame.Navigate(new ModifySystemRoles());
        }

        private void mnuModifyDependencyGroups_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("You need to be logged in to access this page.");
                return;
            }
            if (!HasRole("Admin"))
            {
                MessageBox.Show("You need to have Admin privileges to access this page.");
                return;
            }
            FeatureFrame.Navigate(new ModifyDependencyGroups());
        }

        private void mnuCreateMeeting_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to create a meeting.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!HasRole("Admin"))
                    {
                        MessageBox.Show("Access denied. Admin role required.",
                            "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return new HomePage(_accessToken);
                    }
                    return new CreateOrEditMeetingPage(_accessToken);
                });
                return;
            }
            if (!HasRole("Admin"))
            {
                MessageBox.Show("Access denied. Admin role required.",
                    "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            FeatureFrame.Navigate(new CreateOrEditMeetingPage(_accessToken));
        }

        private void mnuViewMeetings_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view meetings.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new MeetingList(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new MeetingList(_accessToken));
        }

        private void mnuViewMeetingDetail_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view meeting details.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewDetailMeetingPage());
                return;
            }
            FeatureFrame.Navigate(new ViewDetailMeetingPage());
        }

        private void mnuViewAllEducation_Click(object sender, RoutedEventArgs e)
            => FeatureFrame.Navigate(new EducationList());

        private void mnuViewAllCourses_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view all courses.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewAllCourses(_accessToken.UserID));
                return;
            }
            FeatureFrame.Navigate(new ViewAllCourses(_accessToken.UserID));
        }

        private void mnuAddACourse_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to add a new course.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new AddACourse(_accessToken.UserID));
                return;
            }
            FeatureFrame.Navigate(new AddACourse(_accessToken.UserID));
        }

        private void mnuNoticePage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_accessToken == null)
                {
                    MessageBox.Show("Please log in to create notices.",
                        "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                    FeatureFrame.Navigate(new LoginPage(this));
                    return;
                }
                FeatureFrame.Navigate(new CreateNoticePage(_accessToken, new NoticeManager(new NoticeAccessor())));
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while navigating to the Create Notice page.\n\n" + ex.Message,
                    "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void mnuViewNoticesPage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_accessToken == null)
                {
                    MessageBox.Show("Please log in to view notifications.",
                        "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                    FeatureFrame.Navigate(new LoginPage(this));
                    return;
                }
                FeatureFrame.Navigate(new ViewNoticesPage(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while navigating to the View Notices page.\n\n" + ex.Message,
                    "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void mnuServiceAreaList_Click(object sender, RoutedEventArgs e)
            => FeatureFrame.Navigate(new ViewListOfServiceAreasPage(_accessToken));

        private void mnuCreateServiceArea_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null || !HasRole("Admin"))
                FeatureFrame?.Navigate(new ViewListOfServiceAreasPage(_accessToken));
            else
                FeatureFrame.Navigate(new CreateEditServiceAreaPage(_accessToken));
        }

        private void mnuClassProvidersHub_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to access the Class Providers Hub.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ClassProvidersHubPage());
                return;
            }
            FeatureFrame.Navigate(new ClassProvidersHubPage());
        }

        private void mnuAddSponsors_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to add or edit a sponsor.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    var createPage = new AddEditSponsorPage();
                    createPage.UserId = _accessToken.UserID;
                    return createPage;
                });
                return;
            }
            var page = new AddEditSponsorPage();
            page.UserId = _accessToken.UserID;
            FeatureFrame.Navigate(page);
        }

        private void mnuDonation_Click(object sender, RoutedEventArgs e)
            => FeatureFrame.Navigate(new pgManageDonations(this));

        private void mnuAcceptedDonationList_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view accepted donations.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new AcceptedDonationList(_accessToken));
                return;
            }
            FeatureFrame.Navigate(new AcceptedDonationList(_accessToken));
        }

        private void mnuAllAppointmentServices_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view all appointment services.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new ViewAllAppointmentServices());
                return;
            }
            FeatureFrame.Navigate(new ViewAllAppointmentServices());
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/29/2026
        /// Summary: Handles the "Review Provider Applications" menu click (CRS-SYS-104).
        ///          Admin role required.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/29/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuProviderApplications_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to review provider applications.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!HasRole("Admin"))
                    {
                        MessageBox.Show("You must be an Admin to review provider applications.",
                            "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return new HomePage(_accessToken);
                    }
                    return new ProviderApplicationListPage(_accessToken);
                });
                return;
            }
            if (!HasRole("Admin"))
            {
                MessageBox.Show("You must be an Admin to review provider applications.",
                    "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FeatureFrame.Navigate(new ProviderApplicationListPage(_accessToken));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/29/2026
        /// Summary: Navigates to SupportTicketListPage. Admin only. CRS-SYS-111.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/29/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuSupportTickets_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to access support tickets.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!HasRole("Admin"))
                    {
                        MessageBox.Show("You must be an Admin to access support tickets.",
                            "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return new HomePage(_accessToken);
                    }
                    return new SupportTicketListPage(_accessToken);
                });
                return;
            }
            if (!HasRole("Admin"))
            {
                MessageBox.Show("You must be an Admin to access support tickets.",
                    "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FeatureFrame.Navigate(new SupportTicketListPage(_accessToken));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/29/2026
        /// Summary: Navigates to SelectUsersAdminPage for warning history lookup.
        ///          Admin only. CRS-SYS-116.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/29/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuUserWarningHistory_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view warning history.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!HasRole("Admin"))
                    {
                        MessageBox.Show("You must be an Admin to view warning history.",
                            "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return new HomePage(_accessToken);
                    }
                    return new SelectUsersAdminPage();
                });
                return;
            }
            if (!HasRole("Admin"))
            {
                MessageBox.Show("You must be an Admin to view warning history.",
                    "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FeatureFrame.Navigate(new SelectUsersAdminPage());
        }

        // ════════════════════════════════════════════════════════════════════════════
        // COORDINATOR GROUP HANDLERS
        // ════════════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Handles the Create Coordinator Group menu item click (CRS-VT-74).
        ///          VolunteerCoordinator / Manager / Admin role required.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuCreateCoordinatorGroup_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to create a coordinator group.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!HasRole("VolunteerCoordinator") && !HasRole("Admin"))
                    {
                        MessageBox.Show("Access denied. Volunteer Coordinator role required.",
                            "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return new HomePage(_accessToken);
                    }
                    return new CreateCoordinatorGroupPage(_accessToken);
                });
                return;
            }
            if (!HasRole("VolunteerCoordinator") && !HasRole("Admin"))
            {
                MessageBox.Show("Access denied. Volunteer Coordinator role required.",
                    "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            FeatureFrame.Navigate(new CreateCoordinatorGroupPage(_accessToken));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Handles the Edit Coordinator Group menu item click (CRS-VT-75).
        ///          VolunteerCoordinator / Manager / Admin role required.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuEditCoordinatorGroup_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to edit a coordinator group.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    if (!HasRole("VolunteerCoordinator") && !HasRole("Admin"))
                    {
                        MessageBox.Show("Access denied. Volunteer Coordinator role required.",
                            "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return new HomePage(_accessToken);
                    }
                    return new EditCoordinatorGroupPage(_accessToken);
                });
                return;
            }
            if (!HasRole("VolunteerCoordinator") && !HasRole("Admin"))
            {
                MessageBox.Show("Access denied. Volunteer Coordinator role required.",
                    "Authorization Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            FeatureFrame.Navigate(new EditCoordinatorGroupPage(_accessToken));
        }

        // ════════════════════════════════════════════════════════════════════════════
        // MISC / SHARED HELPERS
        // ════════════════════════════════════════════════════════════════════════════

        public void NavigateToHome()
        {
            FeatureFrame.NavigationUIVisibility = NavigationUIVisibility.Hidden;
            FeatureFrame.Navigate(new HomePage());
        }

        

        private void mnuUpdateProvider_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to update providers.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    MessageBox.Show("Please select a provider from the list to update.",
                        "Select Provider", MessageBoxButton.OK, MessageBoxImage.Information);
                    return new ViewAllServiceProvidersPage(_accessToken);
                });
                return;
            }
            MessageBox.Show("Please select a provider from the list to update.",
                "Select Provider", MessageBoxButton.OK, MessageBoxImage.Information);
            FeatureFrame.Navigate(new ViewAllServiceProvidersPage(_accessToken));
        }

        private void mnuDeactivateProvider_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to deactivate providers.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    MessageBox.Show("Please select a provider from the list to deactivate.",
                        "Select Provider", MessageBoxButton.OK, MessageBoxImage.Information);
                    return new ViewAllServiceProvidersPage(_accessToken);
                });
                return;
            }
            MessageBox.Show("Please select a provider from the list to deactivate.",
                "Select Provider", MessageBoxButton.OK, MessageBoxImage.Information);
            FeatureFrame.Navigate(new ViewAllServiceProvidersPage(_accessToken));
        }

        private void mnuEditAccount_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to edit your account.",
                    "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new AddEditUserAccount(this, _accessToken));
                return;
            }
            FeatureFrame.Navigate(new AddEditUserAccount(this, _accessToken));
        }

        private void mnuEvents_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_accessToken == null)
                {
                    MessageBox.Show("Please log in to view events.",
                        "Authentication Required", MessageBoxButton.OK, MessageBoxImage.Information);
                    RequireLoginThenNavigate(() => new EventsPage(_accessToken));
                    return;
                }
                FeatureFrame.Navigate(new EventsPage(_accessToken));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening Events Page: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Opens the announcement list page (CRS-SP-63 / CRS-SP-64).
        ///          Anyone may view; auth gating is handled by the LoginPage redirect
        ///          pattern so that the original navigation target is honored after
        ///          a successful login.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuViewAnnouncements_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view announcements.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new AnnouncementListPage(_accessToken, _announcementManager));
                return;
            }
            FeatureFrame.Navigate(new AnnouncementListPage(_accessToken, _announcementManager));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Opens the announcement create page (CRS-SP-62). Role-gated to
        ///          ServiceProvider, Manager, and Admin per the planning Q&amp;A.
        ///          Falls through to the LoginPage redirect pattern when not signed in.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuPostAnnouncement_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to post an announcement.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new AnnouncementAddEditViewPage(_announcementManager));
                return;
            }

            bool canPost = HasRole("ServiceProvider")
                        || HasRole("Manager")
                        || HasRole("Admin");

            if (!canPost)
            {
                MessageBox.Show(
                    "Only Service Providers, Managers, and Administrators can post announcements.",
                    "Access Denied",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            FeatureFrame.Navigate(new AnnouncementAddEditViewPage(_announcementManager));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Fetches up to 3 currently-active announcements and
        ///          binds them to the three sidebar title buttons. Each
        ///          button's Content is the title and its DataContext is
        ///          the full Announcement domain object, so the shared
        ///          click handler can navigate to detail without another
        ///          fetch. Handles the empty case by showing the
        ///          "No announcements" TextBlock.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadSidebarAnnouncements()
        {
            // Default all three buttons hidden, no-announcements hidden.
            btnAnnouncement1.Visibility = Visibility.Collapsed;
            btnAnnouncement2.Visibility = Visibility.Collapsed;
            btnAnnouncement3.Visibility = Visibility.Collapsed;
            btnAnnouncement1.DataContext = null;
            btnAnnouncement2.DataContext = null;
            btnAnnouncement3.DataContext = null;
            txtNoAnnouncements.Visibility = Visibility.Collapsed;

            List<Announcement> recent;
            try
            {
                recent = _announcementManager.GetRecentAnnouncements(3);
            }
            catch
            {
                // Never block sidebar rendering on a data-layer hiccup.
                recent = new List<Announcement>();
            }

            if (recent == null || recent.Count == 0)
            {
                txtNoAnnouncements.Visibility = Visibility.Visible;
                return;
            }

            Button[] slots = { btnAnnouncement1, btnAnnouncement2, btnAnnouncement3 };

            for (int i = 0; i < slots.Length && i < recent.Count; i++)
            {
                slots[i].Content = recent[i].AnnouncementTitle;
                slots[i].ToolTip = BuildSidebarTooltip(recent[i]);
                slots[i].DataContext = recent[i];
                slots[i].Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/27/2026
        /// Summary: Fetches up to 3 upcoming confirmed appointments for the logged-in
        ///          user and binds them to the three sidebar appointment buttons.
        ///          Each button's Content is the service name + date and its DataContext
        ///          is the full AppointmentSlotVM so the click handler can navigate to
        ///          MyAppointmentsPage. Shows the "No upcoming appointments" TextBlock
        ///          when the user has no confirmed future bookings or is not logged in.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void LoadSidebarAppointments()
        {
            btnSidebarAppointment1.Visibility = Visibility.Collapsed;
            btnSidebarAppointment2.Visibility = Visibility.Collapsed;
            btnSidebarAppointment3.Visibility = Visibility.Collapsed;
            btnSidebarAppointment1.DataContext = null;
            btnSidebarAppointment2.DataContext = null;
            btnSidebarAppointment3.DataContext = null;
            txtNoAppointments.Visibility = Visibility.Collapsed;

            if (_accessToken == null)
            {
                txtNoAppointments.Visibility = Visibility.Visible;
                return;
            }

            List<AppointmentSlotVM> upcoming;
            try
            {
                var appointmentManager = new AppointmentManager();
                upcoming = appointmentManager.GetUpcomingAppointmentsByUserID(_accessToken.UserID);
            }
            catch
            {
                upcoming = new List<AppointmentSlotVM>();
            }

            if (upcoming == null || upcoming.Count == 0)
            {
                txtNoAppointments.Visibility = Visibility.Visible;
                return;
            }

            Button[] slots = { btnSidebarAppointment1, btnSidebarAppointment2, btnSidebarAppointment3 };

            for (int i = 0; i < slots.Length && i < upcoming.Count; i++)
            {
                slots[i].Content = $"{upcoming[i].ServiceName}\n{upcoming[i].SlotDate:MMM d} at {upcoming[i].SlotTime:hh\\:mm tt}";
                slots[i].DataContext = upcoming[i];
                slots[i].Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/27/2026
        /// Summary: Shared click handler for the three sidebar appointment buttons.
        ///          Navigates to MyAppointmentsPage so the user can see full details
        ///          and cancel if needed.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnSidebarAppointment_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new MyAppointmentsPage(this, _accessToken));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/27/2026
        /// Summary: View My Appointments sidebar button. Navigates to MyAppointmentsPage.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/27/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnViewAllAppointments_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new MyAppointmentsPage(this, _accessToken));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Shared click handler for the three sidebar title buttons.
        ///          The sender's DataContext holds the Announcement to open.
        ///          Same navigation pattern as AnnouncementListPage — opens
        ///          AnnouncementAddEditViewPage in view/edit mode.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnSidebarAnnouncement_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Announcement announcement)
            {
                FeatureFrame.Navigate(
                    new AnnouncementAddEditViewPage(_announcementManager, announcement));
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: View All Announcements — navigates to AnnouncementListPage.
        ///          Open to all users, including anonymous visitors, since
        ///          announcements are public-facing content.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnViewAllAnnouncements_Click(object sender, RoutedEventArgs e)
        {
            FeatureFrame.Navigate(new AnnouncementListPage(_accessToken, _announcementManager));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Post New Announcement sidebar button. Role-gated via
        ///          UpdateSidebarRoles() at the Visibility level; this
        ///          handler re-checks defensively.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void btnSidebarPostAnnouncement_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to post an announcement.",
                    "Authentication Required",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                    new AnnouncementAddEditViewPage(_announcementManager));
                return;
            }

            if (!(HasRole("ServiceProvider") || HasRole("Manager") || HasRole("Admin")))
            {
                MessageBox.Show(
                    "Only Service Providers, Managers, and Administrators can post announcements.",
                    "Access Denied",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            FeatureFrame.Navigate(new AnnouncementAddEditViewPage(_announcementManager));
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Builds a multi-line tooltip for a sidebar announcement
        ///          button. Shows importance, location, and a short date
        ///          range so admins hovering have extra context without
        ///          clicking through.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private string BuildSidebarTooltip(Announcement a)
        {
            if (a == null) return string.Empty;

            string importance = string.IsNullOrWhiteSpace(a.Importance)
                ? "" : $"[{a.Importance}] ";
            string location = string.IsNullOrWhiteSpace(a.Location)
                ? "" : $"\n{a.Location}";
            string dates = "";
            if (a.BeginDisplayAt.HasValue && a.EndDisplayAt.HasValue)
            {
                dates = $"\n{a.BeginDisplayAt:MMM d} – {a.EndDisplayAt:MMM d, yyyy}";
            }

            return $"{importance}{a.AnnouncementTitle}{location}{dates}";
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Centralized helper for sending the user to the shared
        ///          ErrorPage with an optional friendly message + detail.
        ///          Safe to call from any catch block. Mirrors the web
        ///          "RedirectToAction Error" pattern so recoverable errors
        ///          get a consistent UX on both platforms.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public void NavigateToErrorPage(
            string friendlyMessage = null,
            string referenceId = null,
            string technicalDetail = null)
        {
            try
            {
                FeatureFrame.Navigate(new ErrorPage(
                    this,
                    friendlyMessage,
                    referenceId,
                    technicalDetail));
            }
            catch
            {
                // If the ErrorPage itself can't be shown, fall back to a
                // plain MessageBox so the user still gets some feedback.
                MessageBox.Show(
                    string.IsNullOrWhiteSpace(friendlyMessage)
                        ? "An unexpected error occurred. Please return to the home page and try again."
                        : friendlyMessage,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Handles any navigation-time exception that isn't caught
        ///          by an individual menu click handler. Marks the event as
        ///          handled so WPF doesn't rethrow, then routes the user to
        ///          ErrorPage with the exception message as technical detail.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void FeatureFrame_NavigationFailed(
            object sender, NavigationFailedEventArgs e)
        {
            e.Handled = true;
            NavigateToErrorPage(
                friendlyMessage: "We couldn't open that page. Please try again, or return to the Home page.",
                referenceId: null,
                technicalDetail: e.Exception?.ToString());
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/19/2026
        /// Summary: Navigates to the read-only View My Account page (CRS-SYS-121).
        ///          Shows the signed-in user's identity, contact info, roles,
        ///          and account status. Requires authentication.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private void mnuViewMyAccount_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show("Please log in to view your account.",
                    "Authentication Required",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                    new ViewAccountPage(this, _accessToken));
                return;
            }
            FeatureFrame.Navigate(new ViewAccountPage(this, _accessToken));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Navigates to MyAppointmentsPage where the authenticated user can view
        ///          upcoming confirmed appointments (SR-UC-23) and cancel them (SR-UC-22).
        /// </summary>
        private void mnuMyAppointments_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view your appointments.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new MyAppointmentsPage(this, _accessToken));
                return;
            }

            FeatureFrame.Navigate(new MyAppointmentsPage(this, _accessToken));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Navigates the logged-in volunteer to the Sign Up to Volunteer page.
        ///          Retrieves the volunteer profile using IVolunteerManager and passes
        ///          the VolunteerID to the page. Catches AuthenticationException if the
        ///          user is not a registered volunteer.
        /// </summary>
        private void mnuVolunteerSignUp_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to sign up to volunteer.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    try
                    {
                        var volunteer = _volunteerManager.GetVolunteerByUserID(_accessToken.UserID);
                        return (Page)new VolunteerSignUpPage(volunteer.VolunteerID);
                    }
                    catch (AuthenticationException)
                    {
                        MessageBox.Show("You must be a registered volunteer to access this page.");
                        return new HomePage(_accessToken);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.InnerException != null
                            ? ex.Message + "\n\n" + ex.InnerException.Message
                            : ex.Message);
                        return new HomePage(_accessToken);
                    }
                });
                return;
            }
            try
            {
                var volunteer = _volunteerManager.GetVolunteerByUserID(_accessToken.UserID);
                FeatureFrame.Navigate(new VolunteerSignUpPage(volunteer.VolunteerID));
            }
            catch (AuthenticationException)
            {
                MessageBox.Show("You must be a registered volunteer to access this page.");
                FeatureFrame.Navigate(new HomePage(_accessToken));
            }
            catch (Exception ex)
            {
                string detail = ex.InnerException != null
                    ? ex.Message + "\n\n" + ex.InnerException.Message
                    : ex.Message;
                MessageBox.Show("Unable to open the Volunteer Sign Up page.\n\n" + detail,
                    "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/22/2026
        /// Summary: Navigates the logged-in volunteer to the View Open Requests page
        ///          where they can accept or decline community requests.
        ///          Retrieves the volunteer profile using IVolunteerManager and passes
        ///          the VolunteerID to the page.
        /// </summary>
        private void mnuVolunteerRequestDecisions_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view volunteer request decisions.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() =>
                {
                    try
                    {
                        var volunteer = _volunteerManager.GetVolunteerByUserID(_accessToken.UserID);
                        return (Page)new ViewOpenRequestsPage(volunteer.VolunteerID);
                    }
                    catch (AuthenticationException)
                    {
                        MessageBox.Show("You must be a registered volunteer to access this page.");
                        return new HomePage(_accessToken);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.InnerException != null
                            ? ex.Message + "\n\n" + ex.InnerException.Message
                            : ex.Message);
                        return new HomePage(_accessToken);
                    }
                });
                return;
            }
            try
            {
                var volunteer = _volunteerManager.GetVolunteerByUserID(_accessToken.UserID);
                FeatureFrame.Navigate(new ViewOpenRequestsPage(volunteer.VolunteerID));
            }
            catch (AuthenticationException)
            {
                MessageBox.Show("You must be a registered volunteer to access this page.");
                FeatureFrame.Navigate(new HomePage(_accessToken));
            }
            catch (Exception ex)
            {
                string detail = ex.InnerException != null
                    ? ex.Message + "\n\n" + ex.InnerException.Message
                    : ex.Message;
                MessageBox.Show("Unable to open the Volunteer Request Decisions page.\n\n" + detail,
                    "Navigation Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Navigates to VolunteerTasksPage where the authenticated user can browse
        ///          upcoming active tasks and filter by date, location, or type.
        ///          Implements CRS-VT-81, CRS-VT-23, and CRS-VT-24.
        /// </summary>
        private void mnuVolunteerTasks_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to view volunteer tasks.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new Pages.VolunteerTasksPage(this, _accessToken));
                return;
            }

            FeatureFrame.Navigate(new Pages.VolunteerTasksPage(this, _accessToken));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Navigates to SetTaskPreferencesPage where the authenticated user can
        ///          select the task types they prefer. Implements CRS-VT-86.
        /// </summary>
        private void mnuTaskPreferences_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null)
            {
                MessageBox.Show(
                    "Please log in to set your task preferences.",
                    "Authentication Required",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                RequireLoginThenNavigate(() => new Pages.SetTaskPreferencesPage(this, _accessToken));
                return;
            }

            FeatureFrame.Navigate(new Pages.SetTaskPreferencesPage(this, _accessToken));
        }

        /// <summary>
        /// Creator: Mouftaou Orou Dramani
        /// Created: 04/23/2026
        /// Summary: Navigates to AdminResetPasswordPage so the admin can search for
        ///          a user and set a new password on their behalf.
        /// </summary>
        private void mnuAdminResetPassword_Click(object sender, RoutedEventArgs e)
        {
            if (_accessToken == null || !_accessToken.Roles.Contains("Admin"))
            {
                MessageBox.Show(
                    "You must be logged in as an Admin to reset user passwords.",
                    "Access Denied",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            FeatureFrame.Navigate(new Pages.AdminResetPasswordPage(this, _accessToken));
        }
    }
}