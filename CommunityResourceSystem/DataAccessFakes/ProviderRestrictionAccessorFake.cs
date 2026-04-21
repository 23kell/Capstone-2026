using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;
using Microsoft.IdentityModel.Tokens;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Lawson Brandenburg
    /// Created: 02/22/2026
    /// Summary: The fake implementation for provider restrictions.
    /// Last Updated By: Lawson Brandenburg
    /// Last Updated: 02/22/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class ProviderRestrictionAccessorFake : IProviderRestrictionAccessor
    {
        List<ProviderRestrictionVM> _restrictionsViews;
        List<ProviderRestriction> _restrictions;
        List<String> _restrictionTypes;

        public ProviderRestrictionAccessorFake()
        {
            _restrictionsViews = new List<ProviderRestrictionVM>();
            _restrictions = new List<ProviderRestriction>();
            _restrictionTypes = new List<String>();
            

            _restrictionsViews.Add(new ProviderRestrictionVM()
            {
                RestrictionID = 1,
                FullName = "John Doe",
                ProviderID = "1",
                UserID = "1",
                RestrictionType = "Complete",
                RestrictionReason = "Fraud",
                RestrictionDuration = null,
                CreatedAt = DateTime.Now,
                Active = true
            });
            _restrictionsViews.Add(new ProviderRestrictionVM()
            {
                RestrictionID = 2,
                FullName = "Jane Doe",
                ProviderID = "2",
                UserID = "2",
                RestrictionType = "None",
                RestrictionReason = "Fraud",
                RestrictionDuration = null,
                CreatedAt = DateTime.Now,
                Active = true
            });

            _restrictionTypes.Add("Complete");
            _restrictionTypes.Add("All");

            _restrictions.Add(new ProviderRestriction()
            {
                RestrictionID = 1,
                ProviderID = "1",
                UserID = "1",
                RestrictionType = "None",
                RestrictionReason = "Fraud",
                RestrictionDuration = null,
                Active = true
            });
            _restrictions.Add(new ProviderRestriction()
            {
                RestrictionID = 2,
                ProviderID = "1",
                UserID = "1",
                RestrictionType = "None",
                RestrictionReason = "Fraud",
                RestrictionDuration = DateTime.Today.AddDays(-2),
                Active = false
            });
        }

        /// Creator: Lawson Brandenburg
        /// Created: 02/25/2026
        /// Summary: The method for faking the Add functionality for provider restrictions.
        /// Last updated by: Lawson Brandenburg
        /// Last updated: 02/25/2026
        /// Changes: Initial Creation.
        /// </summary>
        public int CreateProviderRestriction(ProviderRestriction restriction)
        {
            int newRestrictionID;

            var newProviderRestriction = new ProviderRestriction()
            {
                RestrictionID = restriction.RestrictionID,
                RestrictionDuration = restriction.RestrictionDuration,
                RestrictionReason = restriction.RestrictionReason,
                RestrictionType = restriction.RestrictionType,
                ProviderID = restriction.ProviderID,
                UserID = restriction.UserID,
                AdditionalNotes = restriction.AdditionalNotes

            };

            if(newProviderRestriction.UserID == null)
            {
                throw new ApplicationException("UserID can not be null");
            }

            newRestrictionID = newProviderRestriction.RestrictionID;

            return newRestrictionID;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: The method for faking the deactivation of a restriction record.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateProviderRestriction(int restrictionID)
        {
            int count = 0;
            if(restrictionID > _restrictions.Count)
            {
                throw new ApplicationException("No such restriction exists.");
            }
            foreach (ProviderRestriction rst in _restrictions)
            {
                if (rst.RestrictionID == restrictionID)
                {
                    rst.Active = false;
                    count++;
                }
            }
            return count;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/22/2026
        /// Summary: The method for faking the GetAll of provider restrictions.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestrictionVM> GetAllProviderRestrictions(string ProviderID, bool active = true)
        {
            List<ProviderRestrictionVM> providerRestrictions = new List<ProviderRestrictionVM>();
            foreach (ProviderRestrictionVM rst in _restrictionsViews)
            {
                if (rst.ProviderID == ProviderID)
                {
                    providerRestrictions.Add(rst);
                }
            }
            return providerRestrictions;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/24/2026
        /// Summary: The method for faking the getting restrictions for a given user.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/24/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestrictionVM> GetAllProviderRestrictionsByUserID(string userID, bool active = true)
        {
            List<ProviderRestrictionVM> providerRestrictions = new List<ProviderRestrictionVM>();
            foreach (ProviderRestrictionVM rst in _restrictionsViews)
            {
                if (rst.UserID == userID)
                {
                    providerRestrictions.Add(rst);
                }
            }
            return providerRestrictions;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/23/2026
        /// Summary: The method for faking getting a single record.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ProviderRestrictionVM GetARestrictionByID(int restrictionID)
        {
            ProviderRestrictionVM providerRestriction = new ProviderRestrictionVM();
            foreach (ProviderRestrictionVM rst in _restrictionsViews)
            {
                if (rst.RestrictionID == restrictionID)
                {
                    providerRestriction = rst;
                }
            }
            if (providerRestriction.ProviderID.IsNullOrEmpty())
            {
                throw new ApplicationException("No such restrictions exist.");
            }
            else
            {
                return providerRestriction;
            }
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/03/2026
        /// Summary: The method for faking getting a list of expired provider restrictions.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestriction> GetExpiredProviderRestrictions()
        {
            List<ProviderRestriction> providerRestrictions = new List<ProviderRestriction>();
            foreach (ProviderRestriction rst in _restrictions)
            {
                if (rst.RestrictionDuration <= DateTime.Now)
                {
                    providerRestrictions.Add(rst);
                }
            }
            return providerRestrictions;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: The method for faking getting a filtered list of restrictions.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestrictionVM> GetFilteredListOfProviderRestriction(bool? active, string? restrictionType, string? providerID, DateTime? startDate, DateTime? endDate)
        {
            List<ProviderRestrictionVM> providerRestrictions = new List<ProviderRestrictionVM>();
            foreach (ProviderRestrictionVM rst in _restrictionsViews)
            {
                if (rst.RestrictionType.Equals(restrictionType))
                {
                    providerRestrictions.Add(rst);
                }
            }
            return providerRestrictions;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/26/2026
        /// Summary: The method for faking getting all restrictiontypes.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<String> GetProviderRestrictionTypes()
        {
            List<String> providerRestrictions = new List<String>();
            foreach (string rst in _restrictionTypes)
            {
                providerRestrictions.Add(rst);
            }
            return providerRestrictions;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: The method for faking modifing a restriction record.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ModifyProviderRestriction(ProviderRestriction newRestriction)
        {
            int rowsAffected = 0;

            for (int i = 0; i < _restrictions.Count; i++)
            {
                if (newRestriction.RestrictionID == _restrictions[i].RestrictionID)
                {
                    _restrictions[i] = newRestriction;
                    rowsAffected = 1;
                }
            }
            if (rowsAffected == 0)
            {
                throw new ApplicationException("Failed to update");
            }

            return rowsAffected;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/17/2026
        /// Summary: The method for faking the reactivation of a restriction record.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivateProviderRestriction(int restrictionID)
        {
            int count = 0;
            if (restrictionID > _restrictions.Count)
            {
                throw new ApplicationException("No such restriction exists.");
            }
            foreach (ProviderRestriction rst in _restrictions)
            {
                if (rst.RestrictionID == restrictionID)
                {
                    rst.Active = true;
                    count++;
                }
            }
            return count;
        }
    }
}
