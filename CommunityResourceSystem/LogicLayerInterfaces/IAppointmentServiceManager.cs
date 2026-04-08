using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-16
    /// Summary: Interface to manage AppointmentServices
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-03-23
    /// What Was Changed: Added GetAppointmentServicePaginated
    /// </summary>
    public interface IAppointmentServiceManager
    {
        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Get a single AppointmentService where the appointmentSlotIDs match
        ///          Returns a null AppointmentService if none is found
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Initial Creation
        /// </summary>
        public AppointmentService GetAppointmentServiceByID(int appointmentSlotID);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Gets AppointmentServices that are active,
        ///          have not passed and are the same type as the parameter
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<AppointmentServiceVM> GetRelatedAppointmentServices(int appointmentSlotID, string serviceType);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Gets a PaginatedResult List of AppointmentServiceVMs
        ///          by the provider's id
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Initial Creation
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> GetAppointmentServiceByProviderPaginated(string providerID, string status = "All", string serviceType = "All", int pageNumber = 1, int pageSize = 20);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-23
        /// Summary: Gets a PaginatedResult List of AppointmentServiceVMs
        ///          of all providers
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-23
        /// What Was Changed: Initial Creation
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> GetAppointmentServicePaginated(string status = "All", string serviceType = "All", int pageNumber = 1, int pageSize = 20);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Gets a list of ServiceTypes a provider has
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<string> GetServiceTypesByProviderID(string providerID);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Gets a list of ServiceTypes
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<string> GetAppointmentServiceTypes();

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Gets a list of Statuses from the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<string> GetStatuses();

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-27
        /// Summary: Adds a new AppointmentSerivce into the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-27
        /// What Was Changed: Initial Creation
        /// </summary>
        public int AddAppointmentService(AppointmentService appointmentService);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-03
        /// Summary: Edits an existing Appointment Service to change the old
        ///          service to the new service
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-03
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool EditAppointmentService(AppointmentService newAppointmentService, AppointmentService oldAppointmentService);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-04
        /// Summary: Deactivate the service where the AppointmentSlotIDs match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-04
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeactivateAppointmentService(int appointmentSlotID, string reason, string? notes = null, string timing = "Immediate");

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-04
        /// Summary: Reactivate the service where the AppointmentSlotIDs match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-04
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool ReactivateAppointmentService(int appointmentSlotID);
    }
}
