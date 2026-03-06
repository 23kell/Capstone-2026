using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayer;
using LogicLayerInterfaces;
using DataAccessFakes;
using DataDomain;
using DataAccessInterfaces;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Asle Hagen 
    /// Created: 1/29/2026
    /// Summary: Test class for Item Manager
    /// Last Updated By: Asle Hagen
    /// Last Updated: 02/10/2026
    /// What was Changed: removed _itemAccessor since it was not being used 
    /// </summary>

    [TestClass]
    public class ItemManagerTests
    {
        private IItemManager _itemManager;
        [TestInitialize]
        public void TestSetup()
        {
            _itemManager = new ItemManager(new ItemAccessorFake());
        }

        /// <summary>
        /// Creator: Asle Hagen 
        /// Created: 1/29/2026
        /// Summary: Tests get all items succeeds
        /// Last Updated By: Asle Hagen
        /// Last Updated: 02/12/2026
        /// What was Changed: Removed batch tests, moved to batch manager tests
        /// </summary>
        [TestMethod]
        public void TestGetAllItemsSucceeds()
        {
            // Arrange
            int expectedCount = 3;
            // Act
            List<Item> items = _itemManager.GetAllItems();
            // Assert
            Assert.AreEqual(expectedCount, items.Count);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Tests that GetAcceptedDonations returns the correct Item list
        ///          from the accessor
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/20/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestGetAcceptedDonationsReturnsCorrectList()
        {
            int expected = new ItemAccessorFake()._itemList.Count;
            int actual = _itemManager.GetAllItems().Count;
            Assert.AreEqual(expected, actual);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Tests that GetAcceptedDonations returns the correct Item list
        ///          from the accessor
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/20/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestGetItemTypeIdsReturnsCorrectList()
        {
            int expected = new ItemAccessorFake()._itemTypes.Count;
            int actual = _itemManager.GetItemTypeIDs().Count;
            Assert.AreEqual(expected, actual);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Tests that SearchAcceptedDonationsByName returns the correct Item list
        ///          with items exactly matching the query
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/20/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestSearchAcceptedDonationsByNameReturnsItemsWithExactMatch()
        {
            string search = "Test1";
            List<Item> items = new List<Item>()
            {
                new Item()
                {
                    ItemID = "Test1"
                },
                new Item()
                {
                    ItemID = "Test2"
                },
                new Item()
                {
                    ItemID = "Test3"
                }
            };
            List<Item> expected = new List<Item>()
            {
                new Item()
                {
                    ItemID = "Test1"
                }
            };
            List<Item> actual = _itemManager.SearchAcceptedDonationsByName(search, items);

            Assert.AreEqual(expected.Count, actual.Count);
            Assert.AreEqual(expected[0].ItemID, actual[0].ItemID);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Tests that SearchAcceptedDonationsByName returns empty list
        ///          when no items match query
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/20/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestSearchAcceptedDonationsReturnsEmptyListWithNonMatchingQuery()
        {
            string search = "No Match";
            List<Item> items = new List<Item>()
            {
                new Item()
                {
                    ItemID = "Test1"
                },
                new Item()
                {
                    ItemID = "Test2"
                },
                new Item()
                {
                    ItemID = "Test3"
                }
            };
            List<Item> expected = new List<Item>();
            List<Item> actual = _itemManager.SearchAcceptedDonationsByName(search, items);

            Assert.AreEqual(expected.Count, actual.Count);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Tests that SearchAcceptedDonationsByName returns the correct Item list
        ///          with items partially matching the query
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/20/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestSearchAcceptedDonationsByNameReturnsItemsWithPartialMatch()
        {
            string search = "Test";
            List<Item> items = new List<Item>()
            {
                new Item()
                {
                    ItemID = "Test1"
                },
                new Item()
                {
                    ItemID = "Test2"
                },
                new Item()
                {
                    ItemID = "Item1"
                },
                new Item()
                {
                    ItemID = "Test3"
                }
            };
            List<Item> expected = new List<Item>()
            {
                new Item()
                {
                    ItemID = "Test1"
                },
                new Item()
                {
                    ItemID = "Test2"
                },
                new Item()
                {
                    ItemID = "Test3"
                }
            };
            List<Item> actual = _itemManager.SearchAcceptedDonationsByName(search, items);

            Assert.AreEqual(expected.Count, actual.Count);
            Assert.AreEqual(expected[0].ItemID, actual[0].ItemID);
            Assert.AreEqual(expected[1].ItemID, actual[1].ItemID);
            Assert.AreEqual(expected[2].ItemID, actual[2].ItemID);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Tests that SearchAcceptedDonationsByName returns the correct Item list
        ///          with items sorted alphabetically by ItemID
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/20/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestSortAcceptedDonationsByNameCorrectlySortsListInAscendingOrder()
        {
            List<Item> items = new List<Item>()
            {
                new Item()
                {
                    ItemID = "a"
                },
                new Item()
                {
                    ItemID = "g"
                },
                new Item()
                {
                    ItemID = "b"
                },
                new Item()
                {
                    ItemID = "1"
                }
            };
            List<Item> expected = new List<Item>()
            {
                new Item()
                {
                    ItemID = "1"
                },
                new Item()
                {
                    ItemID = "a"
                },
                new Item()
                {
                    ItemID = "b"
                },
                new Item()
                {
                    ItemID = "g"
                }
            };
            var actual = _itemManager.SortAcceptedDonationsByName(items);

            Assert.AreEqual(expected.Count, actual.Count);
            Assert.AreEqual(expected[0].ItemID, actual[0].ItemID);
            Assert.AreEqual(expected[1].ItemID, actual[1].ItemID);
            Assert.AreEqual(expected[2].ItemID, actual[2].ItemID);
            Assert.AreEqual(expected[3].ItemID, actual[3].ItemID);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Tests that SearchAcceptedDonationsByName returns the correct Item list
        ///          with items sorted alphabetically descending by ItemID
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/20/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestSortAcceptedDonationsByNameCorrectlySortsListInDescendingOrder()
        {
            List<Item> items = new List<Item>()
            {
                new Item()
                {
                    ItemID = "a"
                },
                new Item()
                {
                    ItemID = "g"
                },
                new Item()
                {
                    ItemID = "b"
                },
                new Item()
                {
                    ItemID = "1"
                }
            };
            List<Item> expected = new List<Item>()
            {
                new Item()
                {
                    ItemID = "g"
                },
                new Item()
                {
                    ItemID = "b"
                },
                new Item()
                {
                    ItemID = "a"
                },
                new Item()
                {
                    ItemID = "1"
                }
            };
            var actual = _itemManager.SortAcceptedDonationsByName(items, false);

            Assert.AreEqual(expected.Count, actual.Count);
            Assert.AreEqual(expected[0].ItemID, actual[0].ItemID);
            Assert.AreEqual(expected[1].ItemID, actual[1].ItemID);
            Assert.AreEqual(expected[2].ItemID, actual[2].ItemID);
            Assert.AreEqual(expected[3].ItemID, actual[3].ItemID);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Tests to make sure an empty list doesn't crash the 
        ///          SearchAcceptedDonationsByName method
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/20/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void EnsureSearchDoesntThrowErrorWithEmptyList()
        {
            List<Item> items = new List<Item>();
            var searchString = "Test";
            var expected = 0;
            var actual = _itemManager.SearchAcceptedDonationsByName(searchString, items);
            Assert.AreEqual(expected, actual.Count);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Tests to make sure an empty list doesn't crash the 
        ///          SortAcceptedDonationsByName method
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/20/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void EnsureSortDoesntThrowErrorWithEmptyList()
        {
            List<Item> items = new List<Item>();
            var expected = 0;
            var actual = _itemManager.SortAcceptedDonationsByName(items);
            Assert.AreEqual(expected, actual.Count);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Tests to make sure an empty list doesn't crash the 
        ///          FilterAcceptedDonationsByItemType method
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/20/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void EnsureFilterDoesntThrowErrorWithEmptyList()
        {
            List<Item> items = new List<Item>();
            var filterString = "Test";
            var expected = 0;
            var actual = _itemManager.FilterAcceptedDonationsByItemType(filterString, items);
            Assert.AreEqual(expected, actual.Count);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Tests that FilterAcceptedDonationsByItemType returns the correct Item list
        ///          with items matching ItemType filter
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/20/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestFilterAcceptedDonationsByItemTypeReturnsItemsMatchingFilter()
        {
            var filter = "Food";
            List<Item> items = new List<Item>()
            {
                new Item()
                {
                    ItemID = "Scooby Snacks",
                    ItemTypeID = "Food"
                },
                new Item()
                {
                    ItemTypeID = "Tech"
                },
                new Item()
                {
                    ItemID = "Sludge",
                    ItemTypeID = "Food"
                },
                new Item()
                {
                    ItemTypeID = "Bomb"
                }
            };
            List<Item> expected = new List<Item>()
            {
                new Item()
                {
                    ItemID = "Scooby Snacks",
                    ItemTypeID = "Food"
                },
                new Item()
                {
                    ItemID = "Sludge",
                    ItemTypeID = "Food"
                }
            };
            var actual = _itemManager.FilterAcceptedDonationsByItemType(filter, items);

            Assert.AreEqual(expected.Count, actual.Count);
            Assert.AreEqual(expected[0].ItemID, actual[0].ItemID);
            Assert.AreEqual(expected[1].ItemID, actual[1].ItemID);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Tests that FilterAcceptedDonationsByItemType returns empty list
        ///          when no items match filter
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/20/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestFilterAcceptedDonationsByItemTypeReturnsEmptyListWhenNoItemsMatchFilter()
        {
            var filter = "No Match";
            List<Item> items = new List<Item>()
            {
                new Item()
                {
                    ItemID = "Scooby Snacks",
                    ItemTypeID = "Food"
                },
                new Item()
                {
                    ItemTypeID = "Tech"
                },
                new Item()
                {
                    ItemID = "Sludge",
                    ItemTypeID = "Food"
                },
                new Item()
                {
                    ItemTypeID = "Bomb"
                }
            };
            List<Item> expected = new List<Item>();
            var actual = _itemManager.FilterAcceptedDonationsByItemType(filter, items);

            Assert.AreEqual(expected.Count, actual.Count);
        }

        ///<summary>
        /// Creator: Celeste Brammer
        /// Created: 02/20/2026
        /// Summary: Tests that SearchAcceptedDonationsByName returns the original list
        ///          when given an empty string for a search term
        /// Last updated by: Celeste Brammer
        /// Last updated: 02/20/2026
        /// Changes: Initial creation
        /// </summary>
        [TestMethod]
        public void TestSearchAcceptedDonationsByNameReturnsAllItemsWhenGivenEmptySearch()
        {
            string search = "";
            List<Item> items = new List<Item>()
            {
                new Item()
                {
                    ItemID = "Test1"
                },
                new Item()
                {
                    ItemID = "Test2"
                },
                new Item()
                {
                    ItemID = "Item1"
                },
                new Item()
                {
                    ItemID = "Test3"
                }
            };
            List<Item> expected = new List<Item>()
            {
                new Item()
                {
                    ItemID = "Test1"
                },
                new Item()
                {
                    ItemID = "Test2"
                },
                new Item()
                {
                    ItemID = "Item1"
                },
                new Item()
                {
                    ItemID = "Test3"
                }
            };
            List<Item> actual = _itemManager.SearchAcceptedDonationsByName(search, items);

            Assert.AreEqual(expected.Count, actual.Count);
            Assert.AreEqual(expected[0].ItemID, actual[0].ItemID);
            Assert.AreEqual(expected[1].ItemID, actual[1].ItemID);
            Assert.AreEqual(expected[2].ItemID, actual[2].ItemID);
            Assert.AreEqual(expected[3].ItemID, actual[3].ItemID);
        }

        /// <summary>
        /// Creator: Asle Hagen, Caspian Wilson
        /// Created: 2/27/2026
        /// Summary: Tests get all items alt succeeds
        /// Last Updated By: Asle Hagen
        /// Last Updated: 02/27/2026
        /// What was Changed: Removed batch tests, moved to batch manager tests
        /// </summary>
        [TestMethod]
        public void TestGetAllItemIDsSucceeds()
        {
            // Arrange
            int expectedCount = 7;
            // Act
            List<string> items = _itemManager.GetAllItemIDs();
            // Assert
            Assert.AreEqual(expectedCount, items.Count);
        }
    }
}
