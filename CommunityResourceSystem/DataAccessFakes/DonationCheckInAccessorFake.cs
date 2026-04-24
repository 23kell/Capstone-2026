using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/10/2026
    /// Summary: Fake accessor for DonationCheckIn operations (for testing)
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/10/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class DonationCheckInAccessorFake : IDonationCheckInAccessor
    {
        private List<DonationCheckIn> _checkIns;

        public DonationCheckInAccessorFake()
        {
            _checkIns = new List<DonationCheckIn>
            {
                new DonationCheckIn
                {
                    DonationCheckInID = "DCI-001",
                    DonationID = "1001",
                    ReceivingUserID = "55555555-5555-5555-5555-555555555555",
                    ItemID = "Ball Peen Hammer",
                    ItemQuantity = 5,
                    Classification = "Tools",
                    Temperature = 72.0m,
                    StorageStatus = "In Storage",
                    StorageLocation = "Warehouse A",
                    CheckInDate = DateTime.Now.AddDays(-5),
                    Notes = "Checked in by Receiving Clerk",
                    Active = true,
                    CreatedAt = DateTime.Now.AddDays(-5),
                    UpdatedAt = DateTime.Now.AddDays(-5)
                },
                new DonationCheckIn
                {
                    DonationCheckInID = "DCI-002",
                    DonationID = "1002",
                    ReceivingUserID = "55555555-5555-5555-5555-555555555555",
                    ItemID = "Canned Food",
                    ItemQuantity = 50,
                    Classification = "Food",
                    Temperature = 38.5m,
                    StorageStatus = "In Storage",
                    StorageLocation = "Cold Storage B",
                    CheckInDate = DateTime.Now.AddDays(-3),
                    Notes = "Perishable items - temperature logged",
                    Active = true,
                    CreatedAt = DateTime.Now.AddDays(-3),
                    UpdatedAt = DateTime.Now.AddDays(-3)
                }
            };
        }

        public int InsertDonationCheckIn(string donationCheckInID, string donationID, string receivingUserID,
            string itemID, int itemQuantity, string classification, decimal? temperature,
            string storageStatus, string storageLocation, string notes)
        {
            try
            {
                var checkIn = new DonationCheckIn
                {
                    DonationCheckInID = donationCheckInID,
                    DonationID = donationID,
                    ReceivingUserID = receivingUserID,
                    ItemID = itemID,
                    ItemQuantity = itemQuantity,
                    Classification = classification,
                    Temperature = temperature,
                    StorageStatus = storageStatus,
                    StorageLocation = storageLocation,
                    CheckInDate = DateTime.Now,
                    Notes = notes,
                    Active = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _checkIns.Add(checkIn);
                return 1;
            }
            catch
            {
                return 0;
            }
        }

        public DonationCheckIn SelectDonationCheckInByID(string donationCheckInID)
        {
            foreach (var checkIn in _checkIns)
            {
                if (checkIn.DonationCheckInID == donationCheckInID && checkIn.Active)
                {
                    return checkIn;
                }
            }
            return null;
        }

        public List<DonationCheckIn> SelectAllDonationCheckIns()
        {
            List<DonationCheckIn> activeCheckIns = new List<DonationCheckIn>();
            foreach (var checkIn in _checkIns)
            {
                if (checkIn.Active)
                {
                    activeCheckIns.Add(checkIn);
                }
            }
            return activeCheckIns;
        }

        public List<DonationCheckIn> SelectDonationCheckInsByDonationID(string donationID)
        {
            List<DonationCheckIn> results = new List<DonationCheckIn>();
            foreach (var checkIn in _checkIns)
            {
                if (checkIn.DonationID == donationID && checkIn.Active)
                {
                    results.Add(checkIn);
                }
            }
            return results;
        }

        public int UpdateDonationCheckIn(string donationCheckInID, string oldItemID, int oldItemQuantity,
            string oldClassification, decimal? oldTemperature, string oldStorageStatus,
            string oldStorageLocation, string oldNotes, string newItemID, int newItemQuantity,
            string newClassification, decimal? newTemperature, string newStorageStatus,
            string newStorageLocation, string newNotes)
        {
            int count = 0;
            for (int i = 0; i < _checkIns.Count; i++)
            {
                if (_checkIns[i].DonationCheckInID == donationCheckInID &&
                    _checkIns[i].ItemID == oldItemID &&
                    _checkIns[i].ItemQuantity == oldItemQuantity &&
                    _checkIns[i].Active)
                {
                    _checkIns[i].ItemID = newItemID;
                    _checkIns[i].ItemQuantity = newItemQuantity;
                    _checkIns[i].Classification = newClassification;
                    _checkIns[i].Temperature = newTemperature;
                    _checkIns[i].StorageStatus = newStorageStatus;
                    _checkIns[i].StorageLocation = newStorageLocation;
                    _checkIns[i].Notes = newNotes;
                    _checkIns[i].UpdatedAt = DateTime.Now;
                    count++;
                    break;
                }
            }
            return count;
        }

        public int SoftDeleteDonationCheckIn(string donationCheckInID)
        {
            int count = 0;
            for (int i = 0; i < _checkIns.Count; i++)
            {
                if (_checkIns[i].DonationCheckInID == donationCheckInID && _checkIns[i].Active)
                {
                    _checkIns[i].Active = false;
                    _checkIns[i].UpdatedAt = DateTime.Now;
                    count++;
                    break;
                }
            }
            return count;
        }

        public int UpdateDonationCheckInStatus(string donationCheckInID, string storageStatus)
        {
            int count = 0;
            for (int i = 0; i < _checkIns.Count; i++)
            {
                if (_checkIns[i].DonationCheckInID == donationCheckInID && _checkIns[i].Active)
                {
                    _checkIns[i].StorageStatus = storageStatus;
                    _checkIns[i].UpdatedAt = DateTime.Now;
                    count++;
                    break;
                }
            }
            return count;
        }

        public int LogCheckInTemperature(string donationCheckInID, string userID, decimal temperature, decimal correctTemperature)
        {
            return 1;
        }

        public int AddCheckInToInventory(string donationCheckInID, string itemID, int itemQuantity, int? itemLocationID, string classification)
        {
            return 1;
        }

        public bool CompleteDonationCheckIn(string donationCheckInID, string userID, decimal temperature,
            decimal correctTemperature, string storageStatus, int? itemLocationID)
        {
            int result = UpdateDonationCheckInStatus(donationCheckInID, storageStatus);
            return result > 0;
        }
    }
}