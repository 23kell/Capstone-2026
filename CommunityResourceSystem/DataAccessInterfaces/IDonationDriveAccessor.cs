using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/06/2026
    /// Summary: Interface for Donation Drive data access methods.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/06/2026
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public interface IDonationDriveAccessor
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/06/2026
        /// Summary: Selects all Donation Drives from the database.
        
    /// </summary>
        List<DonationDrive> SelectAllDonationDrives();

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/06/2026
        /// Summary: Updates the total donation amount for a specific drive.
        
    /// </summary>
        int UpdateDonationDriveTotal(int driveID, decimal oldTotal, decimal newTotal);
    }
}
