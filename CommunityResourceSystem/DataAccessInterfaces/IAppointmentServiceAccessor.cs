using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-16
    /// Summary: Interface for AppointmentServices
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-03-23
    /// What Was Changed: Added SelectAppointmentServicePaginated
    /// </summary>
    public interface IAppointmentServiceAccessor
    {
        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Selects a single AppointmentService from the database
        ///          where the appointmentSlotIDs match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Initial Creation
        /// </summary>
        public AppointmentService SelectAppointmentServiceByID(int appointmentSlotID);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Selects AppointmentServices that are active,
        ///          have not passed and are the same type as the parameter
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<AppointmentServiceVM> SelectRelatedAppointmentServices(int appointmentSlotID,string serviceType);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Selects a PaginatedResult list of AppointmentServiceVMs
        ///          where the providerIDs match in the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Inital Creation
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> SelectAppointmentServiceByProviderPaginated(string providerID, string status = "All", string serviceType = "All", int pageNumber = 1, int pageSize = 20);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-23
        /// Summary: Selects a PaginatedResult list of AppointmentServiceVMs
        ///          for all providers
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-23
        /// What Was Changed: Inital Creation
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> SelectAppointmentServicePaginated(string status = "All", string serviceType = "All", int pageNumber = 1, int pageSize = 20);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Selects a list of ServiceTypes a provider has
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<string> SelectServiceTypesByProviderID(string providerID);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Selects a list of ServiceTypes 
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<string> SelectAppointmentServiceTypes();

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Selects a list of Statuses from the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<string> SelectStatuses();

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-27
        /// Summary: Inserts a new AppointmentSerivce into the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-27
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertAppointmentService(AppointmentService appointmentService);


        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-03
        /// Summary: Updates an existing Appointment Service in the database where the 
        ///          AppointmentSlotID, ServiceName, ServiceType,SlotDate, SlotTime match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-03
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateAppointmentService(AppointmentService newAppointmentService, AppointmentService oldAppointmentService);

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-04
        /// Summary: Deactivate the service where the AppointmentSlotIDs match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-04
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateAppointmentService(int appointmentSlotID, string reason, string? notes = null, string timing = "Immediate");

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-04
        /// Summary: Reactivate the service where the AppointmentSlotIDs match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-04
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivateAppointmentService(int appointmentSlotID);
    }
}
