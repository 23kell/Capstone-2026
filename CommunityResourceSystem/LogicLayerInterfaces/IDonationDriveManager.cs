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
    /// Created: 03/06/2026
    /// Summary: Interface for the Donation Drive manager to handle business logic
    ///          for viewing and updating donation drive totals.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/06/2026
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public interface IDonationDriveManager
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/06/2026
        /// Summary: Retrieves a list of all donation drives.
        
    /// </summary>
        List<DonationDrive> GetAllDonationDrives();

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/06/2026
        /// Summary: Updates the total donation amount for a drive. 
        ///          Includes validation for non-negative totals.
        
    /// </summary>
        bool UpdateDriveTotal(int driveID, decimal oldTotal, decimal newTotal);
    }
}
