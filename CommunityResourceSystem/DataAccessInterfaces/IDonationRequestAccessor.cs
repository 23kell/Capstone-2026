using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 03/05/2026
    /// Summary: Interface for getting donation request data
    ///          from an external source
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 03/05/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public interface IDonationRequestAccessor
    {
        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Selects all of a users active donation requests
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<DonationRequest> SelectUserDonationRequests(string userID);
        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Selects a donation request by its id
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public DonationRequest SelectDonationRequestByID(int donationRequestID);
        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 03/05/2026
        /// Summary: Deactivates a donation request
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 03/05/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateDonationRequestByID(int donationRequestID);
    }
}
