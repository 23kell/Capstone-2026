using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Emilia Keller
    /// Created: 01/27/2026     
    /// Summary: Holds methods for handling servicelist objects
    /// Last Updated By: Emilia Keller
    /// Last Updated: 01/28/2026
    /// What Was Changed: created AddServiceList()
    /// </summary>
    public class ServiceListManager : IServiceListManager
    {
        private IServiceListAccessor _serviceListAccessor;
        public ServiceListManager()
        {
            _serviceListAccessor = new ServiceListAccessor();
        }
        public ServiceListManager(IServiceListAccessor serviceListAccessor)
        {
            _serviceListAccessor = serviceListAccessor;
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 01/28/2026     
        /// Summary: Adds servicelist method sending to data access
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/10/2026
        /// What Was Changed: Added messages to thrown exceptions
        /// </summary>
        public bool AddServiceList(ServiceList serviceList)
        {
            bool result = false;

            ServiceListVM serviceListVM = (ServiceListVM)serviceList;
            try
            {
                result = (1 <= _serviceListAccessor.InsertServiceList(serviceListVM));
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Unable to add service.", ex);
            }

            return result;
        }


        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/08/2026     
        /// Summary: Edit servicelist method sending to data access
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool EditServiceList(int serviceListID, ServiceListVM serviceListVm)
        {
            bool result = false;

            ServiceListVM _serviceListVM = serviceListVm;
            try
            {
                result = (1 <= _serviceListAccessor.UpdateServiceList(serviceListID, _serviceListVM));
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Unable to edit service.", ex);
            }

            return result;
        }


        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/03/2026     
        /// Summary: get servicelist method sending to data access to retreive list of servicelistVMs.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ServiceListVM> GetActiveServiceLists(bool active = true)
        {
            List<ServiceListVM> serviceListVMs = null;
            try
            {
                serviceListVMs = _serviceListAccessor.SelectActiveServiceLists(active);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Data not available", ex);
            }

            return serviceListVMs;
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/26/2026     
        /// Summary: get servicelist method sending to data access 
        /// to retreive list of servicelistVMs for use w/ filters.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ServiceListVM> GetActiveServiceListsWithDetailsForFilters(bool active = true, bool location = false)
        {
            List<ServiceListVM> serviceListVMs = null;
            try
            {
                serviceListVMs = _serviceListAccessor.SelectActiveServiceListsForFilter(active, location);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Data not available", ex);
            }

            return serviceListVMs;
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/08/2026     
        /// Summary: get all servicelist info by id method sending to data access
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ServiceListVM GetDetailsForServiceList(int serviceListID)
        {
            ServiceListVM serviceListVM = null;
            try
            {
                serviceListVM = _serviceListAccessor.SelectServiceListDetails(serviceListID);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Data not available", ex);
            }

            return serviceListVM;
        }

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/03/2026     
        /// Summary: de/reactivate servicelist method sending to data access to set activation.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool SetActvationOnServiceList(int serviceListID, bool setActive = false)
        {
            bool result = false;

            try
            {
                result = (1 == _serviceListAccessor.SetActivationOfAServiceList(serviceListID, setActive));
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Data not available", ex);
            }

            return result;
        }
    }
}
