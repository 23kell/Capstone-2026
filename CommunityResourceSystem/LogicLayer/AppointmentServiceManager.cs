using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using Microsoft.Identity.Client;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-16
    /// Summary: Manages AppointmentServices for get, and storing data
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-03-23
    /// What Was Changed: Added implementation for GetAppointmentServicePaginated
    /// </summary>
    public class AppointmentServiceManager : IAppointmentServiceManager
    {
        IAppointmentServiceAccessor _dataAccessor;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Default constructor to initialize the DataAccess Layer
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Inital Creation
        /// </summary>
        public AppointmentServiceManager()
        {
            _dataAccessor = new AppointmentServiceAccessor();
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Takes in any IAppointmentServiceDataAccessor
        ///          then sets the _dataAccessor to it
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Inital Creation
        /// </summary>
        public AppointmentServiceManager(IAppointmentServiceAccessor dataAccessor)
        {
            _dataAccessor = dataAccessor;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Gets an AppointmentService with a matching appointmentSlotID
        ///          Returns a null AppointmentService if none is found
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Inital Creation
        /// </summary>
        public AppointmentService GetAppointmentServiceByID(int appointmentSlotID)
        {
            AppointmentService appointmentService = null;

            try
            {
                appointmentService = _dataAccessor.SelectAppointmentServiceByID(appointmentSlotID);

                if (appointmentService == null)
                {
                    throw new Exception("Object returned was null");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Could not find an appointment service with id {appointmentSlotID}",ex);
            }

            return appointmentService;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Gets a list of Related AppointmentServices
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<AppointmentServiceVM> GetRelatedAppointmentServices(int appointmentSlotID, string serviceType)
        {
            List<AppointmentServiceVM> results = new List<AppointmentServiceVM>();

            if (serviceType == null)
            {
                throw new ArgumentNullException("serviceType cannot be null");
            }

            try
            {
                results = _dataAccessor.SelectRelatedAppointmentServices(appointmentSlotID, serviceType);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Failed to retrieve a list of related services with service type {serviceType}.",ex);
            }

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Gets a PaginatedResults List of AppointmentServiceVMs
        ///          for a single provider based on the providerID
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Initial Creation
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> GetAppointmentServiceByProviderPaginated(string providerID, string status = "All", string serviceType = "All", int pageNumber = 1, int pageSize = 20)
        {
            // Initialize all components of the results to avoid a null object returning
            PaginatedResult<AppointmentServiceVM> results = new PaginatedResult<AppointmentServiceVM>();
            results.Item = new List<AppointmentServiceVM>();

            if (providerID == null)
            {
                throw new ArgumentNullException("providerID cannot be null");
            }
            if (status == null)
            {
                throw new ArgumentNullException("status cannot be null");
            }
            if (serviceType == null)
            {
                throw new ArgumentNullException("serviceType cannot be null");
            }

            try
            {
                results = _dataAccessor.SelectAppointmentServiceByProviderPaginated(providerID,status,serviceType,pageNumber,pageSize);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve a list of appointment services by provider id.",ex);
            }

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-23
        /// Summary: Gets a PaginatedResults List of AppointmentServiceVMs
        ///          of all providers
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-23
        /// What Was Changed: Initial Creation
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> GetAppointmentServicePaginated(string status = "All", string serviceType = "All", int pageNumber = 1, int pageSize = 20)
        {
            // Initialize all components of the results to avoid a null object returning
            PaginatedResult<AppointmentServiceVM> results = new PaginatedResult<AppointmentServiceVM>();
            results.Item = new List<AppointmentServiceVM>();

            if (status == null)
            {
                throw new ArgumentNullException("status cannot be null");
            }
            if (serviceType == null)
            {
                throw new ArgumentNullException("serviceType cannot be null");
            }

            try
            {
                results = _dataAccessor.SelectAppointmentServicePaginated(status, serviceType, pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve a list of appointment services.", ex);
            }

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Gets distinct ServiceTypes connected to the providerID
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<string> GetServiceTypesByProviderID(string providerID)
        {
            List<string> results;

            if (providerID == null)
            { 
                throw new ArgumentNullException("providerID cannot be null");
            }

            try
            {
                results = _dataAccessor.SelectServiceTypesByProviderID(providerID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve a list of ServiceTypes.", ex);
            }

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Selects distinct Status from throughout the whole AppointmentServices table
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<string> GetStatuses()
        {
            List<string> results;

            try
            {
                results = _dataAccessor.SelectStatuses();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve a list of Statues.", ex);
            }

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Gets distinct ServiceTypes
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<string> GetAppointmentServiceTypes()
        {
            List<string> results = new List<string>();

            try
            {
                results = _dataAccessor.SelectAppointmentServiceTypes();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve a list of ServiceTypes.",ex);
            }

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Adds a new AppointmentService to the database
        ///          returns the new AppointmentService's AppointmentSlotID
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Inital Creation
        /// </summary>
        public int AddAppointmentService(AppointmentService appointmentService)
        {
            int newID = 0;

            if (appointmentService == null)
            {
                throw new ArgumentNullException("appointmentService cannot be null.");
            }

            try
            {
                newID = _dataAccessor.InsertAppointmentService(appointmentService);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to add the appointment service.",ex);
            }

            return newID;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-03
        /// Summary: Edits an existing Appointment Service to change the old
        ///          service to the new service
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-03
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool EditAppointmentService(AppointmentService newAppointmentService, AppointmentService oldAppointmentService)
        {
            bool wasEdited = true;

            if (newAppointmentService == null)
            {
                throw new ArgumentNullException("newAppointmentService cannot be null.");
            }
            if (oldAppointmentService == null)
            {
                throw new ArgumentNullException("oldAppointmentService cannot be null.");
            }

            try
            {
                wasEdited = (1 == _dataAccessor.UpdateAppointmentService(newAppointmentService,oldAppointmentService));
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Failed to update the appointment service {oldAppointmentService.ServiceName}.",ex);
            }

            return wasEdited;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-03
        /// Summary: Deactivate the service from the _appointmentService list
        ///          where the AppointmentSlotIDs match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-03
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeactivateAppointmentService(int appointmentSlotID, string reason, string? notes = null, string timing = "Immediate")
        {
            bool wasDeactivated = false;

            try
            {
                wasDeactivated = (1 == _dataAccessor.DeactivateAppointmentService(appointmentSlotID,reason,notes,timing));
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to deactivate your appointment.",ex);
            }
            
            return wasDeactivated;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-03
        /// Summary: Reactivate the service from the _appointmentService list
        ///          where the AppointmentSlotIDs match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-03
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool ReactivateAppointmentService(int appointmentSlotID)
        {
            bool wasDeactivated = false;

            try
            {
                wasDeactivated = (1 == _dataAccessor.ReactivateAppointmentService(appointmentSlotID));
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to reactivate your appointment.",ex);
            }
            
            return wasDeactivated;
        }
    }
}
