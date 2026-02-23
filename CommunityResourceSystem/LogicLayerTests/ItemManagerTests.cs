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


    }
}
