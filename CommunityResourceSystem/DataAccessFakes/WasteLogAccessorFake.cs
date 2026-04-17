using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;
using DataAccessInterfaces;

namespace DataAccessFakes
{
    ///<summary>
    /// Creator: Camren Munn
    /// Created: 02/13/2026
    /// Summary: This class creates fake data used for testing waste log-related 
    ///          functionality without connecting to the database.
    /// Last updated by: Camren Munn
    /// Last updated: 02/13/2026
    /// Changes: Initial Creation
    /// </summary>
    public class WasteLogAccessorFake : IWasteLogAccessor
    {
        List<WasteLog> _wasteLogs = new List<WasteLog>();
        List<Item> _items = new List<Item>();
        DateTime dateString = DateTime.Now;

        public WasteLogAccessorFake()
        {
            // Initialize fake items
            _items.Add(new Item()
            {
                ItemID = "Fake Sneakers",
                ItemLocationID = 10002,
                Weight = 3,
                IsFragile = false,
                ItemTypeID = "Shoes",
                AvgValue = 25,
                QtyOnHand = 13,
                QtyReserved = 2
            });

            _items.Add(new Item()
            {
                ItemID = "Fake Winter Coat",
                ItemLocationID = 10001,
                Weight = 3,
                IsFragile = false,
                ItemTypeID = "Outerwear",
                AvgValue = 35,
                QtyOnHand = 24,
                QtyReserved = 6
            });

            _items.Add(new Item()
            {
                ItemID = "Fake Jeans",
                ItemLocationID = 10002,
                Weight = 5,
                IsFragile = false,
                ItemTypeID = "Pants",
                AvgValue = 30,
                QtyOnHand = 56,
                QtyReserved = 21
            });

            // Initialize fake waste logs
            _wasteLogs.Add(new WasteLog()
            {
                WasteLogID = 1000000,
                ItemID = "Fake Sneakers",
                ItemCount = 5,
                WasteReason = "Torn",
                Active = true,
                DateRemoved = dateString
            });

            _wasteLogs.Add(new WasteLog()
            {
                WasteLogID = 1000001,
                ItemID = "Fake Winter Coat",
                ItemCount = 3,
                WasteReason = "Damaged",
                Active = true,
                DateRemoved = dateString
            });

            _wasteLogs.Add(new WasteLog()
            {
                WasteLogID = 1000003,
                ItemID = "Fake Jeans",
                ItemCount = 2,
                WasteReason = "Soiled",
                Active = false,
                DateRemoved = dateString
            });
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 02/13/2026
        /// Summary: This method removes a waste log from the fake data collection.
        /// Last updated by: Camren Munn
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation
        /// </summary>
        public int DeleteWasteLog(WasteLog selectedWasteLog)
        {
            int result = 0;

            foreach (var wasteLog in _wasteLogs)
            {
                if (wasteLog.ItemID == selectedWasteLog.ItemID &&
                    wasteLog.ItemCount == selectedWasteLog.ItemCount &&
                    wasteLog.WasteReason == selectedWasteLog.WasteReason)
                {
                    wasteLog.Active = false;
                    result++;
                    break;
                }
            }

            if (result == 0)
            {
                throw new ApplicationException("Waste log not found");
            }

            return result;
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/05/2026
        /// Summary: This method edits a waste log from the fake data collection.
        /// Last updated by: Camren Munn
        /// Last updated: 03/05/2026
        /// Changes: Initial Creation
        /// </summary>
        public int EditWasteLog(WasteLog selectedWasteLog, WasteLog newWasteLog)
        {
            int result = 0;

            foreach (var wasteLog in _wasteLogs)
            {
                if (wasteLog.ItemCount == selectedWasteLog.ItemCount &&
                    wasteLog.WasteReason == selectedWasteLog.WasteReason)
                {
                    wasteLog.ItemCount = newWasteLog.ItemCount;
                    wasteLog.WasteReason = newWasteLog.WasteReason;
                    result++;
                    break;
                }
            }

            if (result == 0)
            {
                throw new ApplicationException("Waste log not found");
            }

            return result;
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 02/13/2026
        /// Summary: This method retrieves all items from the fake data collection.
        /// Last updated by: Camren Munn
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation
        /// </summary>
        public List<Item> GetAllItems()
        {
            List<Item> items = new List<Item>();

            foreach (Item item in _items)
            {
                items.Add(item);
            }

            if (items.Count == 0)
            {
                throw new ApplicationException("Items not found");
            }

            return items;
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 02/13/2026
        /// Summary: This method adds a new waste log to the fake data collection.
        /// Last updated by: Camren Munn
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation
        /// </summary>
        public int InsertWasteLog(string itemID, int itemCount, string wasteReason)
        {
            int result = 0;

            // Verify the item exists
            bool itemExists = false;
            foreach (var item in _items)
            {
                if (item.ItemID == itemID)
                {
                    itemExists = true;
                    break;
                }
            }

            if (!itemExists)
            {
                throw new ApplicationException("Item not found");
            }

            // Add the new waste log
            _wasteLogs.Add(new WasteLog()
            {
                ItemID = itemID,
                ItemCount = itemCount,
                WasteReason = wasteReason,
                Active = true,
                DateRemoved = DateTime.Now
            });

            result = 1;

            return result;
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 02/13/2026
        /// Summary: This method retrieves all active waste logs from the fake data.
        /// Last updated by: Camren Munn
        /// Last updated: 02/13/2026
        /// Changes: Initial Creation
        /// </summary>
        public List<WasteLog> SelectAllActiveWasteLogs()
        {
            List<WasteLog> activeWasteLogs = new List<WasteLog>();

            foreach (WasteLog wasteLog in _wasteLogs)
            {
                if (wasteLog.Active)
                {
                    activeWasteLogs.Add(wasteLog);
                }
            }

            if (activeWasteLogs.Count == 0)
            {
                throw new ApplicationException("Active waste logs not found");
            }

            return activeWasteLogs;
        }

        ///<summary>
        /// Creator: Camren Munn
        /// Created: 03/13/2026
        /// Summary: This method retrieves a specific waste log from the fake data collection 
        ///          using its integer ID.
        /// Last updated by: Camren Munn
        /// Last updated: 04/15/2026
        /// Changes: Changed parameter from WasteLog object to int.
        /// </summary>
        public WasteLog SelectWasteLogByID(int wasteLogID)
        {
            WasteLog wastelog = null;

            foreach (var log in _wasteLogs)
            {
                if (log.WasteLogID == wasteLogID)
                {
                    wastelog = log;
                    break;
                }
            }

            if (wastelog == null)
            {
                throw new ApplicationException("Waste log not found");
            }

            return wastelog;
        }
    }
    }