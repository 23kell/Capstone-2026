using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/16/2026
    /// Summary: Interface for donation request expiration notification service
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/16/2026
    /// What Was Changed: Initial Creation - UC-EPK-02
    /// </summary>
    public interface IDonationRequestExpirationService
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Processes expired donation requests and sends email notifications
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/16/2026
        /// What Was Changed: Initial Creation - UC-EPK-02
        /// </summary>
        /// <param name="daysThreshold">Number of days after which a request is considered expired</param>
        /// <returns>Number of requests processed</returns>
        int ProcessExpiredDonationRequests(int daysThreshold = 30);

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 04/16/2026
        /// Summary: Sends an email notification for a single expired donation request
        /// Last Updated By: Yahya Halim
        /// Last Updated: 04/16/2026
        /// What Was Changed: Initial Creation - UC-EPK-02
        /// </summary>
        /// <param name="expiredRequest">The expired donation request details</param>
        /// <returns>True if email was sent successfully, false otherwise</returns>
        bool SendExpirationEmail(ExpiredDonationRequestVM expiredRequest);
    }
}