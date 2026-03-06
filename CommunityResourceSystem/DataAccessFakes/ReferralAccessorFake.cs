using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator:    Celeste Brammer
    /// Created:    3/4/2026
    /// Summary:    Class for mocking a database connection for testing
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 3/4/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public class ReferralAccessorFake : IReferralAccessor
    {
        public List<Referral> _referrals;


        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/4/2026
        /// Summary:    Default constructor
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/4/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public ReferralAccessorFake()
        {
            _referrals = new List<Referral>();
            _referrals.Add(new Referral()
            {
                ReferralID = 0
            });
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/4/2026
        /// Summary:    Mocks the db behavior for inserting a referral
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/4/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="referral">The Referral object used to create a referral</param>
        /// <returns>The auto-incrementing id of the created referral</returns>
        public int InsertReferral(Referral referral)
        {
            int id = 0;

            id = _referrals.Count;
            referral.ReferralID = id;
            _referrals.Add(referral);

            return id;
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/4/2026
        /// Summary:    Mocks the db behavior for updating a referral
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/4/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="referral">The Referral object that the chosen record will update to</param>
        /// <param name="id">The id of the record to update</param>
        /// <returns>The number of rows affected. Should typically be 1</returns>
        public int UpdateReferral(Referral referral, int id)
        {
            int rows = 0;

            for (int i = 0; i < _referrals.Count; i++)
            {
                if (_referrals[i].ReferralID == id)
                {
                    _referrals[i] = referral;
                    rows++;
                    break;
                }
            }

            return rows;
        }
    }
}
