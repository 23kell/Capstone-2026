using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 02/22/2026
    /// Summary: The Provider Restriction Manager Interface.
    /// Last Updated By: Lawson Brandenburg
    /// Last Updated: 02/22/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public interface IProviderRestrictionManager
    {
        /// Creator: Lawson Brandenburg
        /// Created: 02/22/2026
        /// Summary: The interface for getting all restrictions by their providerID and active field.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/22/2026
        /// Changes: Initial Creation.
        /// </summary>
        public List<ProviderRestrictionVM> GetAllProviderRestrictionsByActive(string ProviderID, bool active = true);
        /// Creator: Lawson Brandenburg
        /// Created: 02/24/2026
        /// Summary: The interface for getting a restriction by a passed in ID.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/24/2026
        /// Changes: Initial Creation.
        /// </summary>
        public ProviderRestrictionVM GetAProviderRestrictionByID(int restrictionID);
        /// Creator: Lawson Brandenburg
        /// Created: 02/23/2026
        /// Summary: The interface for getting all restrictions on a given user.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/23/2026
        /// Changes: Initial Creation.
        /// </summary>
        public List<ProviderRestrictionVM> GetAllProviderRestrictionsByUserID(string UserID, bool active = true);
        /// Creator: Lawson Brandenburg
        /// Created: 02/25/2026
        /// Summary: A interface for adding a new restriction.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/25/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int AddProviderRestriction(ProviderRestriction providerRestriction);
        /// Creator: Lawson Brandenburg
        /// Created: 03/01/2026
        /// Summary: The interface for modifying a provider restriction.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 03/01/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int ModifyProviderRestriction(ProviderRestriction newRestriction);
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/25/2026
        /// Summary: The interface used to get restrictiontypes
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/25/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public List<String> GetProviderRestrictionTypes();
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: The interface for deactivating a provider restriction.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeactivateProviderRestriction(int restrictionID);
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: The interface for getting a filtered list of restrictions.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestrictionVM> GetFilteredListOfProviderRestrictionVMs(bool? active, string? restrictionType, string? providerID, DateTime? startDate, DateTime? endDate);
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/03/2026
        /// Summary: The interface for getting all restrictions which dates have expired.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestriction> GetExpiredProviderRestrictions();

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/17/2026
        /// Summary: The interface for reactivating a provider restriction.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool ReactivateProviderRestriction(int restrictionID);
    }
}
