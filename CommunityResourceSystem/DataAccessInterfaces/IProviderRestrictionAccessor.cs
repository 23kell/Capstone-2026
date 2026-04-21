using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    public interface IProviderRestrictionAccessor
    {
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/22/2026
        /// Summary: The data access interface for getting all restrictions from a given provider.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestrictionVM> GetAllProviderRestrictions(string ProviderID, bool active = true);
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/23/2026
        /// Summary: The data access interface for getting a single restriction by its id.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ProviderRestrictionVM GetARestrictionByID(int restrictionID);
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/24/2026
        /// Summary: The data access interface for getting all restrictions on a given user.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/24/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestrictionVM> GetAllProviderRestrictionsByUserID(string userID, bool active = true);
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/27/2026
        /// Summary: The data access interface for creating a restriction.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/27/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public int CreateProviderRestriction(ProviderRestriction restriction);
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/01/2026
        /// Summary: The data access interface for modifying a restriction record.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ModifyProviderRestriction(ProviderRestriction newRestriction);
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/26/2026
        /// Summary: The data access interface for getting all restriction types.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<String> GetProviderRestrictionTypes();
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: The data access interface for deactivating a restriction.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateProviderRestriction(int restrictionID);
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: The data access interface for getting a filtered list of restrictions.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestrictionVM> GetFilteredListOfProviderRestriction(bool? active, string? restrictionType, string? providerID, DateTime? startDate, DateTime? endDate);
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: The data access interface for getting all expired provider restrictions.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestriction> GetExpiredProviderRestrictions();

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/17/2026
        /// Summary: The data access interface for reactivating a restriction.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivateProviderRestriction(int restrictionID);
    }
}
