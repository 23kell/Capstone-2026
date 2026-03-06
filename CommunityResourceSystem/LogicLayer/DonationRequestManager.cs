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
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 03/05/2026
    /// Summary: A class that gets donation request data
    ///          through the accessor that interacts with an external data source
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 03/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationRequestManager : IDonationRequestManager
    {
        private IDonationRequestAccessor _donationRequestAccessor;

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: The default constructor
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationRequestManager()
        {
            _donationRequestAccessor = new DonationRequestAccessor();
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: The constructor that takes in an already instantiated accessor
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationRequestManager(IDonationRequestAccessor donationRequestAccessor)
        {
            _donationRequestAccessor = donationRequestAccessor;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Deactivates a donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool CancelDonationRequestByID(int donationRequestID)
        {
            bool deactivated = false;

            try
            {
                deactivated = 
                    _donationRequestAccessor
                        .DeactivateDonationRequestByID(donationRequestID)
                        == 1 ? true : false;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve donation requests", ex);
            }

            return deactivated;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Gets a donation request by it's id
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationRequest GetDonationRequestByID(int donationRequestId)
        {
            DonationRequest donationRequest = null;

            try
            {
                donationRequest = _donationRequestAccessor.SelectDonationRequestByID(donationRequestId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve donation request", ex);
            }

            return donationRequest;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Gets all of a users active donation requests
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationRequest> GetUserDonationRequests(string userId)
        {
            List<DonationRequest> donationRequests = new List<DonationRequest>();

            try
            {
                donationRequests = _donationRequestAccessor.SelectUserDonationRequests(userId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve donation requests", ex);
            }

            return donationRequests;
        }
    }
}
