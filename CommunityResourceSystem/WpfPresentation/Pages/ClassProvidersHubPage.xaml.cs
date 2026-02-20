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
    /// Last Updated: 02/11/2026
    /// What Was Changed: Initial Creation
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
            NavigationService?.Navigate(new CreateSectionPage());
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
            NavigationService?.Navigate(new SectionListPage());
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
    }
}
