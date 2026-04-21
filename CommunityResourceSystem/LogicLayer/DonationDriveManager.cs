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
    /// Creator: Yahya Halim
    /// Created: 03/06/2026
    /// Summary: Implementation of the IDonationDriveManager for handling business logic
    ///          related to donation drives.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/06/2026
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public class DonationDriveManager : IDonationDriveManager
    {
        private IDonationDriveAccessor _donationDriveAccessor;

        public DonationDriveManager()
        {
            _donationDriveAccessor = new DonationDriveAccessor();
        }

        public DonationDriveManager(IDonationDriveAccessor donationDriveAccessor)
        {
            _donationDriveAccessor = donationDriveAccessor;
        }

        public List<DonationDrive> GetAllDonationDrives()
        {
            try
            {
                return _donationDriveAccessor.SelectAllDonationDrives();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Could not retrieve donation drives.", ex);
            }
        }

        public bool UpdateDriveTotal(int driveID, decimal oldTotal, decimal newTotal)
        {
            if (newTotal < 0)
            {
                throw new ArgumentException("Total donation amount cannot be negative.");
            }

            try
            {
                return _donationDriveAccessor.UpdateDonationDriveTotal(driveID, oldTotal, newTotal) == 1;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Update failed.", ex);
            }
        }
    }
}
