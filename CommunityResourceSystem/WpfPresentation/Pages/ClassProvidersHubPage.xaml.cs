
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

namespace WpfPresentation.Pages
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/11/2026
    /// Summary: Code-behind for the ClassProvidersHubPage that handles navigation to create section, edit sections, and return-to-home views.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/05/2026
    /// What Was Changed: Added Frame fallback navigation when NavigationService is null to prevent silent navigation failures.
    /// </Summary>
    /// </summary>
    public partial class ClassProvidersHubPage : Page
    {
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Initializes the ClassProvidersHubPage and loads its UI components.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public ClassProvidersHubPage()
        {
            InitializeComponent();
        }
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Navigates to the CreateSectionPage when the Create Class Section button is clicked.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void BtnCreateSection_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new CreateSectionPage());
        }
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Navigates to the SectionListPage when the Edit Existing Sections button is clicked.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void BtnEditSections_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new SectionListPage());
        }
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/08/2026
        /// Summary: Returns the user to the home view by calling the MainWindow navigation method.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void BtnReturnHome_Click(object sender, RoutedEventArgs e)
        {
            Window parentWindow = Window.GetWindow(this);

            if (parentWindow is MainWindow mainWindow)
            {
                mainWindow.NavigateToHome();
            }
        }

        /// <summary>
        /// Navigates using NavigationService when available; otherwise finds the hosting Frame and navigates it.
        /// </summary>
        private void NavigateToPage(Page page)
        {
            // 1) Normal WPF navigation (works when this page was loaded by Frame.Navigate)
            if (NavigationService != null)
            {
                NavigationService.Navigate(page);
                return;
            }

            // 2) Fallback (works when pages are loaded by setting Frame.Content)
            Frame hostFrame = FindAncestorFrame(this);
            if (hostFrame != null)
            {
                hostFrame.Navigate(page);
                return;
            }

            MessageBox.Show(
                "Could not find a navigation host (NavigationService/Frame).",
                "Navigation Error",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }

        private Frame FindAncestorFrame(DependencyObject current)
        {
            while (current != null)
            {
                if (current is Frame frame)
                {
                    return frame;
                }

                current = VisualTreeHelper.GetParent(current);
            }

            return null;
        }
    }
}
