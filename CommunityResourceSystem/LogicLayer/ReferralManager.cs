using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    /// <summary>
    /// Creator:    Celeste Brammer
    /// Created:    3/4/2026
    /// Summary:    Handles the logic for dealing with Referral objects
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 3/4/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public class ReferralManager : IReferralManager
    {
        IReferralAccessor _referralAccessor;
        public ReferralManager()
        {
            _referralAccessor = new ReferralAccessor();
        }

        public ReferralManager(IReferralAccessor referralAccessor)
        {
            _referralAccessor = referralAccessor;
        }

        public int AddReferral(Referral referral)
        {
            int id = 0;

            try
            {
                id = _referralAccessor.InsertReferral(referral);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error while creating referral", ex);
            }

            return id;
        }

        public bool UpdateReferral(Referral referral, int id)
        {
            bool result = false;

            try
            {
                result = 1 == _referralAccessor.UpdateReferral(referral, id);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Error while updating referral", ex);
            }

            return result;
        }
    }
}
