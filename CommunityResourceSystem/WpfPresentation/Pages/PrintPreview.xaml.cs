using System;
using System.Printing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Navigation;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 03/16/2026
    /// Summary: This class represents the interaction logic for PrintPreview.xaml.
    ///          Users can preview, zoom, select printer, set copies,
    ///          and print directly without the Windows dialog.
    /// Last Updated By: Mohmed Ahmed
    /// Last Updated: 03/29/2026
    /// Changes: Added direct printing without Windows dialog.
    /// </summary>
    public partial class PrintPreview : Page
    {
        private FlowDocument _document;

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/16/2026
        /// Summary: Constructor initializes page and loads document for preview.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/29/2026
        /// Changes: Load printer list.
        /// </summary>
        public PrintPreview(FlowDocument document)
        {
            InitializeComponent();

            _document = document;
            docViewer.Document = _document;

            LoadPrinters();
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/29/2026
        /// Summary: Loads installed printers into the dropdown.
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/21/2026
        /// Changes: Added brackets to if statement to meet coding standards
        /// </summary>
        private void LoadPrinters()
        {
            try
            {
                LocalPrintServer server = new LocalPrintServer();
                var printers = server.GetPrintQueues();

                foreach (var printer in printers)
                {
                    cboPrinters.Items.Add(printer.Name);
                }

                if (cboPrinters.Items.Count > 0)
                {
                    cboPrinters.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading printers: " + ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/29/2026
        /// Summary: Prints the document directly to the selected printer without showing Windows dialog.
        ///          After printing, automatically navigates back to the previous page.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/29/2026
        /// Changes: Direct printing implementation.
        /// </summary>
        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cboPrinters.SelectedItem == null)
                {
                    MessageBox.Show(
                        "Please select a printer.",
                        "Validation Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(txtCopies.Text, out int copies) || copies <= 0)
                {
                    MessageBox.Show(
                        "Invalid number of copies.",
                        "Validation Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                string printerName = cboPrinters.SelectedItem.ToString();

                // Use PrintQueue for direct printing
                LocalPrintServer server = new LocalPrintServer();
                PrintQueue queue = server.GetPrintQueue(printerName);

                PrintTicket ticket = queue.DefaultPrintTicket;
                ticket.CopyCount = copies;

                // Create XpsDocumentWriter for printing
                var writer = PrintQueue.CreateXpsDocumentWriter(queue);

                IDocumentPaginatorSource paginator = _document;

                // Send document directly to printer
                for (int i = 0; i < copies; i++)
                {
                    writer.Write(paginator.DocumentPaginator);
                }

                // Navigate back automatically after printing
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Printing failed: " + ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/29/2026
        /// Summary: Zooms in the document preview.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/29/2026
        /// Changes: Initial creation.
        /// </summary>
        private void btnZoomIn_Click(object sender, RoutedEventArgs e)
        {
            docViewer.Zoom += 10;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/29/2026
        /// Summary: Zooms out the document preview.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/29/2026
        /// Changes: Initial creation.
        /// </summary>
        private void btnZoomOut_Click(object sender, RoutedEventArgs e)
        {
            if (docViewer.Zoom > 20)
                docViewer.Zoom -= 10;
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/16/2026
        /// Summary: Navigates back to previous page.
        /// Last Updated By: Mohmed Ahmed
        /// Last Updated: 03/16/2026
        /// Changes: Initial creation.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}