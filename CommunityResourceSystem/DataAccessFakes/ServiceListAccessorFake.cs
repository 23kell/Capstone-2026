using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Reflection.Emit;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;
namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Emilia Keller
    /// Created: 01/27/2026     
    /// Summary: Fake Accessor for ServiceList for testing
    /// Last Updated By: Emilia Keller
    /// Last Updated: 02/06/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class ServiceListAccessorFake : IServiceListAccessor
    {
        List<ServiceList> _serviceLists = new List<ServiceList>();
        List<ServiceListVM> _serviceListVMs = new List<ServiceListVM>();
        public ServiceListAccessorFake()
        {
            _serviceLists.Add(new ServiceList()
            {
                ServiceListID = 99100,
                ServiceName = "NameTest1",
                ServiceDescription = "DescriptionTest1",
                ListingRequirements = "ListingRequirements1",
                WebsiteLink = "www.website1.com",
                Email = "joanne@company.com",
                Phone = "800-555-5551",
                GeneralAvailability = "GeneralAvalibility1",
                Active = true
            });
            _serviceLists.Add(new ServiceList()
            {
                ServiceListID = 99101,
                ServiceName = "NameTest2",
                ServiceDescription = "DescriptionTest2",
                ListingRequirements = "ListingRequirements2",
                WebsiteLink = "www.website2.com",
                Email = "robert@company.com",
                Phone = "800-555-5552",
                GeneralAvailability = "GeneralAvalibility2",
                Active = false
            });
            _serviceLists.Add(new ServiceList()
            {
                ServiceListID = 99102,
                ServiceName = "NameTest3",
                ServiceDescription = "DescriptionTest3",
                ListingRequirements = "ListingRequirements3",
                WebsiteLink = "www.website3.com",
                Email = null,
                Phone = null,
                GeneralAvailability = "GeneralAvalibility3"
            });
            _serviceLists.Add(new ServiceList()
            {
                ServiceListID = 99103,
                ServiceName = "NameTest4",
                ServiceDescription = "DescriptionTest4",
                ListingRequirements = "ListingRequirements4",
                WebsiteLink = "www.website4.com",
                Email = "jimbo@company.com",
                Phone = "800-555-5554",
                GeneralAvailability = "GeneralAvalibility4",
                Active = false
            });
            _serviceLists.Add(new ServiceList()
            {
                ServiceListID = 99104,
                ServiceName = "NameTest5",
                ServiceDescription = "DescriptionTest5",
                ListingRequirements = "ListingRequirements5",
                WebsiteLink = "www.website5.com",
                Email = "ned@company.com",
                Phone = "800-555-5555",
                GeneralAvailability = "GeneralAvalibility5",
                Active = true

            });

            _serviceListVMs.Add(new ServiceListVM()
            {
                ServiceListID = _serviceLists[0].ServiceListID,
                ServiceName = _serviceLists[0].ServiceName,
                ServiceDescription = _serviceLists[0].ServiceDescription,
                ListingRequirements = _serviceLists[0].ListingRequirements,
                WebsiteLink = _serviceLists[0].WebsiteLink,
                Email = _serviceLists[0].Email,
                Phone = _serviceLists[0].Phone,
                GeneralAvailability = _serviceLists[0].GeneralAvailability,
                Active = _serviceLists[0].Active,
                USState = "NM",
                City = "Albeuquerque",
                ZipCode = "52302",
                Address = "308 Negra Arroyo Lane"
            });
            _serviceListVMs.Add(new ServiceListVM()
            {
                ServiceListID = _serviceLists[1].ServiceListID,
                ServiceName = _serviceLists[1].ServiceName,
                ServiceDescription = _serviceLists[1].ServiceDescription,
                ListingRequirements = _serviceLists[1].ListingRequirements,
                WebsiteLink = _serviceLists[1].WebsiteLink,
                Email = _serviceLists[1].Email,
                Phone = _serviceLists[1].Phone,
                GeneralAvailability = _serviceLists[1].GeneralAvailability,
                Active = _serviceLists[1].Active,
                USState = null,
                City = null,
                ZipCode = null,
                Address = "197 Lambda Lane"
            });
            _serviceListVMs.Add(new ServiceListVM()
            {
                ServiceListID = _serviceLists[2].ServiceListID,
                ServiceName = _serviceLists[2].ServiceName,
                ServiceDescription = _serviceLists[2].ServiceDescription,
                ListingRequirements = _serviceLists[2].ListingRequirements,
                WebsiteLink = _serviceLists[2].WebsiteLink,
                Email = _serviceLists[2].Email,
                Phone = _serviceLists[2].Phone,
                GeneralAvailability = _serviceLists[2].GeneralAvailability,
                Active = _serviceLists[2].Active,
                USState = null,
                City = null,
                ZipCode = null,
                Address = null
            });

        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 01/27/2026     
        /// Summary: test Insert a service list.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 01/27/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertServiceList(ServiceListVM serviceListVM)
        {
            int result = 0;

            if (serviceListVM.Phone != null)
            {
                // regex from https://ihateregex.io/expr/phone/
                if (!Regex.IsMatch(serviceListVM.Phone, "^[\\+]?[(]?[0-9]{3}[)]?[-\\s\\.]?[0-9]{3}[-\\s\\.]?[0-9]{4,6}$"))
                {
                    throw new ArgumentException("Phone Number is in non valid format");
                }
                if (serviceListVM.Phone.Length > 20)
                {
                    throw new ArgumentException(" information Length Exceeded.");
                }
            }
            if (serviceListVM.Email != null)
            {
                // regex from https://ihateregex.io/expr/email
                if (!Regex.IsMatch(serviceListVM.Email, "[^@ \\t\\r\\n]+@[^@ \\t\\r\\n]+\\.[^@ \\t\\r\\n]+"))
                {
                    throw new ArgumentException("Email is in non valid format");
                }
                if (serviceListVM.Email.Length > 100)
                {
                    throw new ArgumentException(" information Length Exceeded.");
                }
            }
            // regex from https://ihateregex.io/expr/email
            if (!Regex.IsMatch(serviceListVM.WebsiteLink, "^https?:\\/\\/(?:www\\.)?[-a-zA-Z0-9@:%._\\+~#=]{1,256}\\.[a-zA-Z0-9()]{1,6}\\b(?:[-a-zA-Z0-9()@:%_\\+.~#?&\\/=]*)$")
                && !Regex.IsMatch(serviceListVM.WebsiteLink, "^[-a-zA-Z0-9@:%._\\+~#=]{1,256}\\.[a-zA-Z0-9()]{1,6}\\b(?:[-a-zA-Z0-9()@:%_\\+.~#?&\\/=]*)$"))
            {
                throw new ArgumentException("Website is in non valid format");
            }


            if (serviceListVM.ServiceName.Length > 250
                || serviceListVM.ServiceDescription.Length > 400
                || serviceListVM.ListingRequirements.Length > 400
                || serviceListVM.WebsiteLink.Length > 250
                || serviceListVM.GeneralAvailability.Length > 400
                )
            {
                throw new ArgumentException(" information Length Exceeded.");
            }
            else if (serviceListVM.ServiceName == null
                    || serviceListVM.ServiceDescription == null
                    || serviceListVM.ListingRequirements == null
                    || serviceListVM.WebsiteLink == null
                    || serviceListVM.GeneralAvailability == null
                    )
            {
                throw new ArgumentException("All required Information must be entered.");
            }
            else
            {
                if (serviceListVM.USState == null
                    && serviceListVM.City == null
                    && serviceListVM.ZipCode == null
                    && serviceListVM.Address == null
                )
                {
                    result += 1;
                }
                else if (serviceListVM.USState != null
                    && serviceListVM.City != null
                    && serviceListVM.ZipCode != null
                    && serviceListVM.Address != null
                )
                {
                    // regex from https://uibakery.io/regex-library/zip-code
                    // for us zipcodes
                    if (!Regex.IsMatch(serviceListVM.ZipCode, "^[0-9]{5}(?:-[0-9]{4})?$"))
                    {
                        throw new ArgumentException("Zipcode is in non valid format");
                    }
                    if (serviceListVM.USState.Length != 2
                    || (serviceListVM.ZipCode.Length != 5
                    && serviceListVM.ZipCode.Length != 10)
                    || serviceListVM.City.Length > 60
                    || serviceListVM.Address.Length > 100)
                    {
                        throw new ArgumentException("Address information Length Exceeded.");
                    }
                    else
                    {
                        result += 2;
                    }
                }
                else
                {
                    throw new ArgumentException("Address information cannot be partially filled");
                }
            }
            return result;
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 01/27/2026     
        /// Summary: test select service lists by activation.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 01/27/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ServiceListVM> SelectActiveServiceLists(bool active = true)
        {
            List<ServiceListVM> serviceListVMs = new List<ServiceListVM>();

            foreach (var slvm in _serviceListVMs)
            {
                if (slvm.Active == active)
                {
                    serviceListVMs.Add(new ServiceListVM
                    {
                        ServiceListID = slvm.ServiceListID,
                        ServiceName = slvm.ServiceName,
                        WebsiteLink = slvm.WebsiteLink,
                        Email = slvm.Email,
                        Phone = slvm.Phone,
                    });
                }
            }
            return serviceListVMs;
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/27/2026     
        /// Summary: test select service lists by activation and for filter purposes.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/27/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ServiceListVM> SelectActiveServiceListsForFilter(bool active = true, bool location = false)
        {
            List<ServiceListVM> serviceListVMs = new List<ServiceListVM>();

            if (!location)
            {
                foreach (var slvm in _serviceListVMs)
                {
                    if (slvm.Active == active && slvm.City == null &&
                        slvm.ZipCode == null && slvm.USState == null && slvm.Address == null)
                    {
                        serviceListVMs.Add(new ServiceListVM
                        {
                            ServiceListID = slvm.ServiceListID,
                            ServiceName = slvm.ServiceName,
                            ServiceDescription = slvm.ServiceDescription,
                            ListingRequirements = slvm.ListingRequirements,
                            WebsiteLink = slvm.WebsiteLink,
                            Email = slvm.Email,
                            Phone = slvm.Phone,
                            GeneralAvailability = slvm.GeneralAvailability,
                            Active = slvm.Active
                        });
                    }
                }
            }
            else
            {
                foreach (var slvm in _serviceListVMs)
                {
                    if (slvm.Active == active)
                    {
                        serviceListVMs.Add(new ServiceListVM
                        {
                            ServiceListID = slvm.ServiceListID,
                            ServiceName = slvm.ServiceName,
                            ServiceDescription = slvm.ServiceDescription,
                            ListingRequirements = slvm.ListingRequirements,
                            WebsiteLink = slvm.WebsiteLink,
                            Email = slvm.Email,
                            Phone = slvm.Phone,
                            GeneralAvailability = slvm.GeneralAvailability,
                            Active = slvm.Active,
                            City = slvm.City,
                            Address = slvm.Address,
                            USState = slvm.USState,
                            ZipCode = slvm.ZipCode,
                        });
                    }
                }
            }

            return serviceListVMs;
        }


        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/07/2026 
        /// Summary: test get full service list vm by service list id.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/07/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ServiceListVM SelectServiceListDetails(int serviceListID)
        {
            ServiceListVM serviceListVM = new ServiceListVM();
            foreach (var slvm in _serviceListVMs)
            {
                if (slvm.ServiceListID == serviceListID)
                {
                    serviceListVM = (new ServiceListVM
                    {
                        ServiceListID = slvm.ServiceListID,
                        ServiceName = slvm.ServiceName,
                        ServiceDescription = slvm.ServiceDescription,
                        ListingRequirements = slvm.ListingRequirements,
                        WebsiteLink = slvm.WebsiteLink,
                        Email = slvm.Email,
                        Phone = slvm.Phone,
                        GeneralAvailability = slvm.GeneralAvailability,
                        Active = slvm.Active,
                        USState = slvm.USState,
                        City = slvm.City,
                        ZipCode = slvm.ZipCode,
                        Address = slvm.Address
                    });

                }
            }
            return serviceListVM;
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/03/2026     
        /// Summary: Data access fake de/reactivate for a service list
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int SetActivationOfAServiceList(int serviceListID, bool deactivate = false)
        {
            int count = 0;
            foreach (var slvm in _serviceListVMs)
            {
                if (slvm.ServiceListID == serviceListID && slvm.Active != deactivate)
                {
                    slvm.Active = deactivate;
                    count++;
                }
            }
            return count;
        }
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/08/2026     
        /// Summary: fake update servicelist method for unit testing
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateServiceList(int serviceListID, ServiceListVM serviceListVM)
        {
            ServiceListVM _serviceListVMOld = SelectServiceListDetails(serviceListID);
            ServiceListVM serviceListVMNew = serviceListVM;
            int result = 0;
            if (serviceListVMNew.Phone != null)
            {
                // regex from https://ihateregex.io/expr/phone/
                if (!Regex.IsMatch(serviceListVM.Phone, "^[\\+]?[(]?[0-9]{3}[)]?[-\\s\\.]?[0-9]{3}[-\\s\\.]?[0-9]{4,6}$"))
                {
                    throw new ArgumentException("Phone Number is in non valid format");
                }
                if (serviceListVMNew.Phone.Length > 20)
                {
                    throw new ArgumentException(" information Length Exceeded.");
                }
            }
            if (serviceListVMNew.Email != null)
            {
                // regex from https://ihateregex.io/expr/email
                if (!Regex.IsMatch(serviceListVMNew.Email, "[^@ \\t\\r\\n]+@[^@ \\t\\r\\n]+\\.[^@ \\t\\r\\n]+"))
                {
                    throw new ArgumentException("Email is in non valid format");
                }
                if (serviceListVMNew.Email.Length > 100)
                {
                    throw new ArgumentException(" information Length Exceeded.");
                }
            }
            // regex from https://ihateregex.io/expr/email
            if (!Regex.IsMatch(serviceListVMNew.WebsiteLink, "^https?:\\/\\/(?:www\\.)?[-a-zA-Z0-9@:%._\\+~#=]{1,256}\\.[a-zA-Z0-9()]{1,6}\\b(?:[-a-zA-Z0-9()@:%_\\+.~#?&\\/=]*)$")
                && !Regex.IsMatch(serviceListVMNew.WebsiteLink, "^[-a-zA-Z0-9@:%._\\+~#=]{1,256}\\.[a-zA-Z0-9()]{1,6}\\b(?:[-a-zA-Z0-9()@:%_\\+.~#?&\\/=]*)$"))
            {
                throw new ArgumentException("Website is in non valid format");
            }


            if (serviceListVMNew.ServiceName.Length > 250
                || serviceListVMNew.ServiceDescription.Length > 400
                || serviceListVMNew.ListingRequirements.Length > 400
                || serviceListVMNew.WebsiteLink.Length > 250
                || serviceListVMNew.GeneralAvailability.Length > 400
                )
            {
                throw new ArgumentException(" information Length Exceeded.");
            }
            else if (serviceListVMNew.ServiceName == null
                    || serviceListVMNew.ServiceDescription == null
                    || serviceListVMNew.ListingRequirements == null
                    || serviceListVMNew.WebsiteLink == null
                    || serviceListVMNew.GeneralAvailability == null
                    )
            {
                throw new ArgumentException("All required Information must be entered.");
            }
            else
            {
                if (serviceListVMNew.USState == null
                    && serviceListVMNew.City == null
                    && serviceListVMNew.ZipCode == null
                    && serviceListVMNew.Address == null
                )
                {
                    _serviceListVMOld.USState = serviceListVMNew.USState;
                    _serviceListVMOld.City = serviceListVMNew.City;
                    _serviceListVMOld.ZipCode = serviceListVMNew.ZipCode;
                    _serviceListVMOld.Address = serviceListVMNew.Address;
                    result += 1;
                }
                else if (serviceListVMNew.USState != null
                    && serviceListVMNew.City != null
                    && serviceListVMNew.ZipCode != null
                    && serviceListVMNew.Address != null
                )
                {
                    // regex from https://uibakery.io/regex-library/zip-code
                    // for us zipcodes
                    if (!Regex.IsMatch(serviceListVMNew.ZipCode, "^[0-9]{5}(?:-[0-9]{4})?$"))
                    {
                        throw new ArgumentException("Zipcode is in non valid format");
                    }
                    if (serviceListVMNew.USState.Length != 2
                    || (serviceListVMNew.ZipCode.Length != 5
                    && serviceListVMNew.ZipCode.Length != 10)
                    || serviceListVMNew.City.Length > 60
                    || serviceListVMNew.Address.Length > 100)
                    {
                        throw new ArgumentException("Address information Length Exceeded.");
                    }
                    else
                    {
                        _serviceListVMOld.ServiceName = serviceListVMNew.ServiceName;
                        _serviceListVMOld.ServiceDescription = serviceListVMNew.ServiceDescription;
                        _serviceListVMOld.WebsiteLink = serviceListVMNew.WebsiteLink;
                        _serviceListVMOld.Phone = serviceListVMNew.Phone;
                        _serviceListVMOld.Email = serviceListVMNew.Email;
                        _serviceListVMOld.ListingRequirements = serviceListVMNew.ListingRequirements;
                        _serviceListVMOld.GeneralAvailability = serviceListVMNew.GeneralAvailability;

                        result += 2;
                    }
                }
                else
                {
                    throw new ArgumentException("Address information cannot be partially filled");
                }
            }


            return result;
        }
    }
}
