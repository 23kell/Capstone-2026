using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
using Azure.Core;
using DataDomain;
using LogicLayer;
using System.Windows.Navigation;
using LogicLayerInterfaces;

namespace WpfPresentation
{
    /// <summary>
    /// Creator: Emilia Keller
    /// Created: 01/26/2026     
    /// Summary: cs file for the create edit service area page
    /// Last Updated By: Emilia Keller
    /// Last Updated: 01/29/2026
    /// What Was Changed: Validation and creation of service list
    /// </summary>
    public partial class CreateEditServiceAreaPage : Page
    {
        ServiceListManager _serviceListManager;
        private bool _result = false;
        private UserVM _accessToken = null;
        private ServiceListVM _existingServiceListVM;
        private bool _isEdit = false;

        public CreateEditServiceAreaPage(UserVM accessToken)
        {
            _serviceListManager = new ServiceListManager();
            _accessToken = accessToken;
            InitializeComponent();
        }

        public CreateEditServiceAreaPage(UserVM accessToken, ServiceListVM existingServiceListVM, bool isEdit = false)
        {
            _serviceListManager = new ServiceListManager();
            _accessToken = accessToken;
            _existingServiceListVM = existingServiceListVM;
            _isEdit = isEdit;
            InitializeComponent();
            PrefilFieldsWithServiceListVM();
        }


        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/08/2026     
        /// Summary: Prefills fields with passed in servicelistvm from the constructor.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void PrefilFieldsWithServiceListVM()
        {
            txtAddress.Text = _existingServiceListVM.Address;
            txtCity.Text = _existingServiceListVM.City;
            txtEmail.Text = _existingServiceListVM.Email;
            txtGeneralAvailability.Text = _existingServiceListVM.GeneralAvailability;
            txtListingRequirements.Text = _existingServiceListVM.ListingRequirements;
            txtPhoneNumber.Text = _existingServiceListVM.Phone;
            txtServiceDescription.Text = _existingServiceListVM.ServiceDescription;
            txtServiceName.Text = _existingServiceListVM.ServiceName;
            txtWebsiteLink.Text = _existingServiceListVM.WebsiteLink;
            txtZipCode.Text = _existingServiceListVM.ZipCode;
            if (_existingServiceListVM.USState != null)
            {
                foreach (var state in cbxState.Items)
                {
                    if (state.ToString().Substring((state.ToString().IndexOf("(") + 1), 2) == _existingServiceListVM.USState)
                    {
                        cbxState.SelectedItem = state;
                    }
                }
            }
            SetEditOrView();
        }
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/08/2026     
        /// Summary: After a servicelist is passed in, if edit mode set fields to not read only and dont hide edit button
        /// otherwise set to read only and hide edit button.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void SetEditOrView()
        {
            if (!_isEdit)
            {
                txtAddress.IsReadOnly = true;
                txtCity.IsReadOnly = true;
                txtEmail.IsReadOnly = true;
                txtGeneralAvailability.IsReadOnly = true;
                txtListingRequirements.IsReadOnly = true;
                txtPhoneNumber.IsReadOnly = true;
                txtServiceDescription.IsReadOnly = true;
                txtServiceName.IsReadOnly = true;
                txtWebsiteLink.IsReadOnly = true;
                txtZipCode.IsReadOnly = true;
                cbxState.IsReadOnly = true;
                btnAddEditServiceList.Visibility = Visibility.Hidden;
                btnCancel.Content = "Return to Service Area List";
                txbHeader.Text = "View information for " + _existingServiceListVM.ServiceName;
            }
            else
            {
                txtAddress.IsReadOnly = false;
                txtCity.IsReadOnly = false;
                txtEmail.IsReadOnly = false;
                txtGeneralAvailability.IsReadOnly = false;
                txtListingRequirements.IsReadOnly = false;
                txtPhoneNumber.IsReadOnly = false;
                txtServiceDescription.IsReadOnly = false;
                txtServiceName.IsReadOnly = false;
                txtWebsiteLink.IsReadOnly = false;
                txtZipCode.IsReadOnly = false;
                cbxState.IsReadOnly = false;
                btnAddEditServiceList.Visibility = Visibility.Visible;
                btnAddEditServiceList.Content = "Edit";
                btnCancel.Content = "Cancel";
                txbHeader.Text = "Edit information for " + _existingServiceListVM.ServiceName;
            }
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 01/26/2026     
        /// Summary: Collapses and opens service overview stackpanel
        /// Last Updated By: Emilia Keller
        /// Last Updated: 01/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void tgbServiceOverview_Click(object sender, RoutedEventArgs e)
        {
            if (grdServiceOverview.Height == 0)
            {
                grdServiceOverview.Height = 150;
            }
            else
            {
                grdServiceOverview.Height = 0;
            }
        }


        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 01/26/2026     
        /// Summary: Collapses and opens Location and Contact Info  stackpanel
        /// Last Updated By: Emilia Keller
        /// Last Updated: 01/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void tgbLocationContactInfo_Click(object sender, RoutedEventArgs e)
        {
            if (grdLocationContactInfo.Height == 0)
            {
                grdLocationContactInfo.Height = 200;
            }
            else
            {
                grdLocationContactInfo.Height = 0;
            }
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 01/26/2026     
        /// Summary: Collapses and opens Elegability Requirements stackpanel
        /// Last Updated By: Emilia Keller
        /// Last Updated: 01/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void tgbElegabilityRequirements_Click(object sender, RoutedEventArgs e)
        {
            if (grdElegabilityRequirements.Height == 0)
            {
                grdElegabilityRequirements.Height = 100;
            }
            else
            {
                grdElegabilityRequirements.Height = 0;
            }
        }

        

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 01/29/2026     
        /// Summary: Handles validation of the fields as well as creating objects to send down the Project stack
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/08/2026
        /// What Was Changed: added handling of edit functionality
        /// </summary>
        private void btnAddEditServiceList_Click(object sender, RoutedEventArgs e)
        {
            ServiceListVM serviceListVM = null;
            bool _error = false;
            string _errorMsg = "";
            string _state = "";


            // validation for ServiceList attributes
            if (txtServiceName.Text.Length == 0)
            {
                _error = true;
                _errorMsg += "Add a Service Name";
                txtServiceName.Focus();
            }
            else if (txtServiceName.Text.Length > 250)
            {
                _error = true;
                _errorMsg += "Service Name Length Exceeded";
                txtServiceName.Focus();
            }

            if (txtServiceDescription.Text.Length == 0)
            {
                _error = true;
                _errorMsg += "\nAdd a Service Description";
                txtServiceDescription.Focus();
            }
            else if (txtServiceDescription.Text.Length > 400)
            {
                _error = true;
                _errorMsg += "\nService Description Length Exceeded";
                txtServiceDescription.Focus();
            }


            if (txtListingRequirements.Text.Length == 0)
            {
                _error = true;
                _errorMsg += "\nAdd The Listing Requirements and Elegability";
                txtListingRequirements.Focus();
            }
            else if (txtListingRequirements.Text.Length > 400)
            {
                _error = true;
                _errorMsg += "\nListing Requirements Length Exceeded";
                txtListingRequirements.Focus();
            }

            if (txtWebsiteLink.Text.Length == 0)
            {
                _error = true;
                _errorMsg += "\nAdd a Website Link";
                txtWebsiteLink.Focus();
            }
            // regex from https://uibakery.io/regex-library/url
            else if (!Regex.IsMatch(txtWebsiteLink.Text, "^https?:\\/\\/(?:www\\.)?[-a-zA-Z0-9@:%._\\+~#=]{1,256}\\.[a-zA-Z0-9()]{1,6}\\b(?:[-a-zA-Z0-9()@:%_\\+.~#?&\\/=]*)$")
                && !Regex.IsMatch(txtWebsiteLink.Text, "^[-a-zA-Z0-9@:%._\\+~#=]{1,256}\\.[a-zA-Z0-9()]{1,6}\\b(?:[-a-zA-Z0-9()@:%_\\+.~#?&\\/=]*)$"))
            {
                _error = true;
                _errorMsg += "\nWebsite must be in a Proper Format";
                txtWebsiteLink.Focus();
            }
            else if (txtWebsiteLink.Text.Length > 250)
            {
                _error = true;
                _errorMsg += "\nWebsite Link Length Exceeded";
                txtWebsiteLink.Focus();
            }



            if (txtGeneralAvailability.Text.Length == 0)
            {
                _error = true;
                _errorMsg += "\nAdd Days and Times Available";
                txtGeneralAvailability.Focus();
            }
            else if (txtGeneralAvailability.Text.Length > 400)
            {
                _error = true;
                _errorMsg += "\nAvailability Description Length Exceeded";
                txtGeneralAvailability.Focus();
            }

            if (txtEmail.Text.Length > 100)
            {
                _error = true;
                txtEmail.Focus();
            }
            else if (txtEmail.Text.Length != 0 && (!Regex.IsMatch(txtEmail.Text, "[^@ \\t\\r\\n]+@[^@ \\t\\r\\n]+\\.[^@ \\t\\r\\n]+")))
            {
                _error = true;
                _errorMsg += "\nEmail is in improper format";
                txtEmail.Focus();
            }

            // regex from https://ihateregex.io/expr/email
            else if (txtEmail.Text.Length != 0 && (!Regex.IsMatch(txtEmail.Text, "[^@ \\t\\r\\n]+@[^@ \\t\\r\\n]+\\.[^@ \\t\\r\\n]+")))
            {
                _error = true;
                _errorMsg += "\nEmail is in improper format";
                txtEmail.Focus();
            }


            if (txtPhoneNumber.Text.Length > 20)
            {
                _error = true;
                _errorMsg += "\nPhone Number Length Exceeded";
                txtPhoneNumber.Focus();
            }
            // regex from https://ihateregex.io/expr/email
            else if (txtPhoneNumber.Text.Length != 0 && (!Regex.IsMatch(txtPhoneNumber.Text, "^[\\+]?[(]?[0-9]{3}[)]?[-\\s\\.]?[0-9]{3}[-\\s\\.]?[0-9]{4,6}$")))
            {
                _error = true;
                _errorMsg += "\nPhone Number is in improper format";
                txtPhoneNumber.Focus();
            }
            if (_errorMsg.Length != 0 && _error)
            {
                MessageBox.Show(_errorMsg);
            }
            else
            {

                // email and phone attributes are optional
                if (txtEmail.Text.Length == 0)
                {
                    txtEmail.Text = null;
                }
                if (txtPhoneNumber.Text.Length == 0)
                {
                    txtPhoneNumber.Text = null;
                }



                _state = cbxState.SelectedItem.ToString();
                //_state = _state.Substring()
                // if no location info is given, skip it. Address info is optional
                if (_state == "System.Windows.Controls.ComboBoxItem: Pick A State"
                        && txtAddress.Text.Length == 0
                        && txtCity.Text.Length == 0
                        && txtZipCode.Text.Length == 0)
                {
                    serviceListVM = new ServiceListVM()
                    {
                        ServiceName = txtServiceName.Text,
                        ServiceDescription = txtServiceDescription.Text,
                        ListingRequirements = txtListingRequirements.Text,
                        WebsiteLink = txtWebsiteLink.Text,
                        Email = txtEmail.Text,
                        Phone = txtPhoneNumber.Text,
                        GeneralAvailability = txtGeneralAvailability.Text
                    };
                }
                else
                {
                    // recheck length because we know that one has info
                    if (_state == "System.Windows.Controls.ComboBoxItem: Pick A State")
                    {
                        _error = true;
                        _errorMsg += "\nCannot Leave State Blank";
                        cbxState.Focus();
                    }
                    else
                    {
                        _state = _state.Substring(
                            (_state.IndexOf("(") + 1), 2);
                    }

                    if (txtZipCode.Text.Length == 0)
                    {
                        _error = true;
                        _errorMsg += "\nCannot Leave ZipCode Blank";
                        txtZipCode.Focus();
                    }
                    else if (txtZipCode.Text.Length != 5 && !Regex.IsMatch(txtZipCode.Text, "^[0-9]{5}(?:-[0-9]{4})?$"))
                    {
                        _error = true;
                        _errorMsg += "\nCannot Have ZipCode in improper format";
                        txtZipCode.Focus();
                    }

                    if (txtAddress.Text.Length == 0)
                    {
                        _error = true;
                        _errorMsg += "\nCannot Leave Address Blank";
                        txtAddress.Focus();
                    }
                    else if (txtAddress.Text.Length > 100)
                    {
                        _error = true;
                        _errorMsg += "\nAddress is too long";
                        txtAddress.Focus();
                    }

                    if (txtCity.Text.Length == 0)
                    {
                        _error = true;
                        _errorMsg += "\nCannot Leave City Name Blank";
                        txtCity.Focus();
                    }
                    else if (txtCity.Text.Length > 60)
                    {
                        _error = true;
                        _errorMsg += "\nCity name is too long";
                        txtCity.Focus();
                    }
                    if (_errorMsg.Length != 0 && _error)
                    {
                        MessageBox.Show(_errorMsg);

                    }
                    else
                    {
                        serviceListVM = new ServiceListVM()
                        {
                            ServiceName = txtServiceName.Text,
                            ServiceDescription = txtServiceDescription.Text,
                            ListingRequirements = txtListingRequirements.Text,
                            WebsiteLink = txtWebsiteLink.Text,
                            Email = txtEmail.Text,
                            Phone = txtPhoneNumber.Text,
                            GeneralAvailability = txtGeneralAvailability.Text,
                            City = txtCity.Text,
                            USState = _state,
                            Address = txtAddress.Text,
                            ZipCode = txtZipCode.Text,
                        };
                    }

                }
                if (!_error)
                {
                    try
                    {
                        if ((string)btnAddEditServiceList.Content == "Edit")
                        {
                            _result = _serviceListManager.EditServiceList(_existingServiceListVM.ServiceListID, serviceListVM);
                            if (_result)
                            {
                                MessageBox.Show("Service List " + serviceListVM.ServiceName + " edited.");
                            }
                        }
                        else 
                        {
                            _result = _serviceListManager.AddServiceList(serviceListVM);
                            if (_result)
                            {
                                MessageBox.Show("Service List " + serviceListVM.ServiceName + " added");
                            }
                        }   
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message);
                    }
                    // goes to list view to the new record.
                    NavigationService?.Navigate(new ViewListOfServiceAreasPage(_accessToken,serviceListVM));
                }
            }
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/07/2026     
        /// Summary: Sends user back to list view
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/07/2026
        /// What Was Changed: Inital Creation
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ViewListOfServiceAreasPage(_accessToken));
        }
    }

}

