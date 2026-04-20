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
    public class ProviderRestrictionManager : IProviderRestrictionManager
    {
        IProviderRestrictionAccessor _providerRestrictionAccessor;
        public ProviderRestrictionManager() {
            _providerRestrictionAccessor = new ProviderRestrictionAccessor();
        }
        public ProviderRestrictionManager(IProviderRestrictionAccessor providerRestrictionAccessor)
        {
            _providerRestrictionAccessor = providerRestrictionAccessor;
        }

        /// Creator: Lawson Brandenburg
        /// Created: 02/25/2026
        /// Summary: A method for adding a ProviderRestriction by passing a ProviderRestriction object to the data access layer 
        ///     then returning the newly created provider restriction through its id.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/25/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int AddProviderRestriction(ProviderRestriction providerRestriction)
        {
            int newProviderRestrictionID;

            try
            {
                newProviderRestrictionID = _providerRestrictionAccessor.CreateProviderRestriction(providerRestriction);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("An error was encoutner while adding a provider restriction " + ex);
            }
            return newProviderRestrictionID;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: The manager method for deactivating a providerrestriciton and returning
        ///     if it was a success or not..
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeactivateProviderRestriction(int restrictionID)
        {
            bool deactivationSuccess;

            try
            {
                deactivationSuccess = (1 == _providerRestrictionAccessor.DeactivateProviderRestriction(restrictionID));
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was an error deactvating a restriction. " + ex);
            }

            return deactivationSuccess;
        }

        /// Creator: Lawson Brandenburg
        /// Created: 02/22/2026
        /// Summary: A calling the data access layer and returning a list of ProviderRestrictionVMs by provider and active.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/22/2026
        /// Changes: Initial Creation.
        /// </summary>
        public List<ProviderRestrictionVM> GetAllProviderRestrictionsByActive(string ProviderID, bool active = true)
        {
            List<ProviderRestrictionVM> providerRestrictions = new List<ProviderRestrictionVM> ();

            try
            {
                providerRestrictions = _providerRestrictionAccessor.GetAllProviderRestrictions(ProviderID, active);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("No provider restrictions found "+ ex);
            }

            return providerRestrictions;
        }

        /// Creator: Lawson Brandenburg
        /// Created: 02/23/2026
        /// Summary: A method for calling the data access layer and returning a list of ProviderRestrictionVMs based on a userID.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/23/2026
        /// Changes: Initial Creation.
        /// </summary>
        public List<ProviderRestrictionVM> GetAllProviderRestrictionsByUserID(string UserID, bool active = true)
        {
            List<ProviderRestrictionVM> providerRestrictionVMs = new List<ProviderRestrictionVM>();

            try
            {
                providerRestrictionVMs = _providerRestrictionAccessor.GetAllProviderRestrictionsByUserID(UserID, active);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Something has gone wrong getting all restrictions by user id. " + ex);
            }
            return providerRestrictionVMs;
        }

        /// Creator: Lawson Brandenburg
        /// Created: 02/24/2026
        /// Summary: A method for calling the data access layer and getting a single ProviderRestrictionVM by its ID.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/24/2026
        /// Changes: Initial Creation.
        /// </summary>
        public ProviderRestrictionVM GetAProviderRestrictionByID(int restrictionID)
        {
            ProviderRestrictionVM providerRestrictionVM = new ProviderRestrictionVM();
            try
            {
                providerRestrictionVM = _providerRestrictionAccessor.GetARestrictionByID(restrictionID);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("That provider restriction can't be found " + ex);
            }
            return providerRestrictionVM;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/03/2026
        /// Summary: The manager method for calling tha data access layer and getting
        ///     all restrictions that have expired.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestriction> GetExpiredProviderRestrictions()
        {
            List<ProviderRestriction> providerRestrictions = new List<ProviderRestriction>();
            try
            {
                providerRestrictions = _providerRestrictionAccessor.GetExpiredProviderRestrictions();
            }
            catch (Exception ex)
            {

                throw new ApplicationException("There was an issue getting all expired restrictions, " + ex);
            }
            return providerRestrictions;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: The manager method for calling tha data access layer and returning a filtered
        ///     list of providerrestricitonVMs
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestrictionVM> GetFilteredListOfProviderRestrictionVMs(bool? active, string? restrictionType, string? providerID, DateTime? startDate, DateTime? endDate)
        {
            List<ProviderRestrictionVM> providerRestrictionVMs = new List<ProviderRestrictionVM>();

            try
            {
                providerRestrictionVMs = _providerRestrictionAccessor.GetFilteredListOfProviderRestriction(active, restrictionType, providerID, startDate, endDate);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Something has gone wrong getting all restrictions by user id. " + ex);
            }
            return providerRestrictionVMs;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/25/2026
        /// Summary: The manager method for calling the data access layer to get a list of
        ///     RestrictionTypes so that they can be used.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/25/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public List<String> GetProviderRestrictionTypes()
        {
            List<String> restrictionTypes = new List<String>();

            try
            {
                restrictionTypes = _providerRestrictionAccessor.GetProviderRestrictionTypes();
            }
            catch (Exception ex)
            {

                throw new ApplicationException("There was an issue in getting the restriction types, " + ex);
            }

            return restrictionTypes;
        }

        /// Creator: Lawson Brandenburg
        /// Created: 03/01/2026
        /// Summary: A method for modifying a provider restriction.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 03/01/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int ModifyProviderRestriction(ProviderRestriction newRestriction)
        {
            int rowsAffected = 0;
            try
            {
                rowsAffected = _providerRestrictionAccessor.ModifyProviderRestriction(newRestriction);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("There was an issue editting a restriction record, " + ex);
            }
            return rowsAffected;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/17/2026
        /// Summary: The manager method for reactivating a providerrestriciton and returning
        ///     if it was a success or not.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool ReactivateProviderRestriction(int restrictionID)
        {
            bool reactivationSuccess;

            try
            {
                reactivationSuccess = (1 == _providerRestrictionAccessor.ReactivateProviderRestriction(restrictionID));
            }
            catch (Exception ex)
            {
                throw new ApplicationException("There was an error deactvating a restriction. " + ex);
            }

            return reactivationSuccess;
        }
    }
}
