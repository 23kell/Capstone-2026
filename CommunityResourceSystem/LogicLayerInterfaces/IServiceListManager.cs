
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Emilia Keller
    /// Created: 01/26/2026     
    /// Summary: Holds interfaces for ServiceListManager
    /// Last Updated By: Emilia Keller
    /// Last Updated: 01/26/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public interface IServiceListManager
    {
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 01/26/2026     
        /// Summary: Logic Create interface for service list
        /// Last Updated By: Emilia Keller
        /// Last Updated: 01/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool AddServiceList(ServiceList serviceList);

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/03/2026     
        /// Summary: Logic List view interface for service list
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ServiceListVM> GetActiveServiceLists(bool active = true);

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/25/2026     
        /// Summary: Logic List view interface for service list for filtering
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ServiceListVM> GetActiveServiceListsWithDetailsForFilters(bool active = true, bool location = false);

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/03/2026     
        /// Summary: Logic List SetActivation interface for service list
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool SetActvationOnServiceList(int serviceListID, bool setActive = false);


        /// <summary>
        /// Creator: Emilia Keller
        /// Created:  02/07/2026   
        /// Summary: Logic Update interface for a service list
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/07/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool EditServiceList(int serviceListID, ServiceListVM serviceListVm);

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/03/2026     
        /// Summary: Data access select all detail interface for service list
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ServiceListVM GetDetailsForServiceList(int serviceListID);
    }
}
