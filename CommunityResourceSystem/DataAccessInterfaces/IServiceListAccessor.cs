using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Emilia Keller
    /// Created: 01/26/2026     
    /// Summary: Holds interfaces for ServiceListAccessor
    /// Last Updated By: Emilia Keller
    /// Last Updated: 01/26/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public interface IServiceListAccessor
    {
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 01/26/2026     
        /// Summary: Data Access Insert interface for service list
        /// Last Updated By: Emilia Keller
        /// Last Updated: 01/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertServiceList(ServiceListVM serviceListVm);


        /// <summary>
        /// Creator: Emilia Keller
        /// Created:  02/07/2026   
        /// Summary: Data Access Update interface for a service list
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/07/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateServiceList(int serviceListID, ServiceListVM serviceListVm);

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/03/2026     
        /// Summary: Data access select all detail interface for service list
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ServiceListVM SelectServiceListDetails(int serviceListID);

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/03/2026     
        /// Summary: Data access select all detail interface for service list
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ServiceListVM> SelectActiveServiceLists(bool active = true);

        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/25/2026     
        /// Summary: Data access select all detail interface for service list 
        /// with more fields for filter purposes
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ServiceListVM> SelectActiveServiceListsForFilter(bool active = true, bool location = false);
        
        /// <summary>
        /// Creator: Emilia Keller
        /// Created: 02/03/2026     
        /// Summary: Data access de/reactivate interface for a service list
        /// Last Updated By: Emilia Keller
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int SetActivationOfAServiceList(int serviceListID, bool deactivate = false);

    }
}
