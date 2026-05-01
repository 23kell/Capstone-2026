using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerTests;

///<summary>
/// Creator: Camren Munn
/// Created: 02/13/2026
/// Summary: This class contains unit tests for the WasteLogManager class.
/// Last updated by: Camren Munn
/// Last updated: 02/13/2026
/// Changes: Initial Creation
/// Last updated by: Edward McKeown
/// Last updated: 04/30/2026
/// Changes: Updated the three Edit tests so the selectedWasteLog has its
///          ItemID populated. Camren added a new validation block to
///          WasteLogManager.EditWasteLog on 04/30 that calls GetAllItems()
///          and looks for the item by ItemID whenever the new ItemCount is
///          greater than the old. The previous tests left ItemID null, so
///          the lookup never matched and every "valid data" Edit test
///          threw "The item associated with this waste log no longer
///          exists." Setting ItemID to a value that exists in the fake
///          accessor's _items collection lets the validation succeed.
///</summary>
[TestClass]
public sealed class WasteLogManagerTests
{
    private WasteLogManager _wasteLogManager = null;

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 02/13/2026
    /// Summary: This method initializes test dependencies before any test is 
    ///          executed and configures the WasteLogManager with a fake accessor.
    /// Last updated by: Camren Munn
    /// Last updated: 02/13/2026
    /// Changes: TestSetup Initial Creation.
    /// </summary>
    [TestInitialize]
    public void TestSetup()
    {
        _wasteLogManager = new WasteLogManager(new WasteLogAccessorFake());
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 02/13/2026
    /// Summary: This method verifies that RetrieveAllItems returns the correct
    ///          list of items from the fake data.
    /// Last updated by: Camren Munn
    /// Last updated: 02/13/2026
    /// Changes: TestRetrieveAllItemsReturnsCorrectList Initial Creation.
    /// </summary>
    [TestMethod]
    public void TestRetrieveAllItemsReturnsCorrectList()
    {
        // arrange
        const int expectedItemCount = 3;
        List<Item> actualItems = null;

        // act
        actualItems = _wasteLogManager.RetrieveAllItems();

        // assert
        Assert.IsNotNull(actualItems);
        Assert.AreEqual(expectedItemCount, actualItems.Count);
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 02/13/2026
    /// Summary: This method verifies that RetrieveAllItems returns items with
    ///          correct properties.
    /// Last updated by: Camren Munn
    /// Last updated: 02/13/2026
    /// Changes: TestRetrieveAllItemsReturnsCorrectItemData Initial Creation.
    /// </summary>
    [TestMethod]
    public void TestRetrieveAllItemsReturnsCorrectItemData()
    {
        // arrange
        const string expectedFirstItemID = "Fake Sneakers";
        const string expectedItemTypeID = "Shoes";
        List<Item> actualItems = null;

        // act
        actualItems = _wasteLogManager.RetrieveAllItems();

        // assert
        Assert.AreEqual(expectedFirstItemID, actualItems[0].ItemID);
        Assert.AreEqual(expectedItemTypeID, actualItems[0].ItemTypeID);
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 02/13/2026
    /// Summary: This method verifies that RetrieveAllActiveWasteLogs returns
    ///          the correct number of active waste logs.
    /// Last updated by: Camren Munn
    /// Last updated: 02/13/2026
    /// Changes: TestRetrieveAllActiveWasteLogsReturnsCorrectCount Initial Creation.
    /// </summary>
    [TestMethod]
    public void TestRetrieveAllActiveWasteLogsReturnsCorrectCount()
    {
        // arrange
        const int expectedActiveCount = 2;
        List<WasteLog> actualWasteLogs = null;

        // act
        actualWasteLogs = _wasteLogManager.RetrieveAllActiveWasteLogs();

        // assert
        Assert.IsNotNull(actualWasteLogs);
        Assert.AreEqual(expectedActiveCount, actualWasteLogs.Count);
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 02/13/2026
    /// Summary: This method verifies that RetrieveAllActiveWasteLogs only
    ///          returns waste logs where Active is true.
    /// Last updated by: Camren Munn
    /// Last updated: 02/13/2026
    /// Changes: TestRetrieveAllActiveWasteLogsReturnsOnlyActiveRecords Initial Creation.
    /// </summary>
    [TestMethod]
    public void TestRetrieveAllActiveWasteLogsReturnsOnlyActiveRecords()
    {
        // arrange
        List<WasteLog> actualWasteLogs = null;

        // act
        actualWasteLogs = _wasteLogManager.RetrieveAllActiveWasteLogs();

        // assert
        foreach (var wasteLog in actualWasteLogs)
        {
            Assert.IsTrue(wasteLog.Active);
        }
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 02/13/2026
    /// Summary: This method verifies that CreateWasteLog successfully adds
    ///          a new waste log with valid data.
    /// Last updated by: Camren Munn
    /// Last updated: 02/13/2026
    /// Changes: TestCreateWasteLogSucceedsWithValidData Initial Creation.
    /// </summary>
    [TestMethod]
    public void TestCreateWasteLogSucceedsWithValidData()
    {
        // arrange
        const string itemID = "Fake Sneakers";
        const int itemCount = 10;
        const string wasteReason = "Water Damage";
        const int expectedResult = 1;
        int actualResult = 0;

        // act
        actualResult = _wasteLogManager.CreateWasteLog(itemID, itemCount, wasteReason);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 02/13/2026
    /// Summary: This method verifies that CreateWasteLog throws an
    ///          ApplicationException when given an invalid item ID.
    /// Last updated by: Camren Munn
    /// Last updated: 02/13/2026
    /// Changes: TestCreateWasteLogFailsWithInvalidItemID Initial Creation.
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestCreateWasteLogFailsWithInvalidItemID()
    {
        // arrange
        const string itemID = "NonExistentItem";
        const int itemCount = 5;
        const string wasteReason = "Damaged";

        // act
        _wasteLogManager.CreateWasteLog(itemID, itemCount, wasteReason);

        // assert
        // Exception expected
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 02/13/2026
    /// Summary: This method verifies that DeleteWasteLog successfully
    ///          deactivates an existing waste log.
    /// Last updated by: Camren Munn
    /// Last updated: 02/13/2026
    /// Changes: TestDeleteWasteLogSucceedsWithValidWasteLog Initial Creation.
    /// </summary>
    [TestMethod]
    public void TestDeleteWasteLogSucceedsWithValidWasteLog()
    {
        // arrange
        WasteLog wasteLogToDelete = new WasteLog()
        {
            ItemID = "Fake Sneakers",
            ItemCount = 5,
            WasteReason = "Torn"
        };
        const int expectedResult = 1;
        int actualResult = 0;

        // act
        actualResult = _wasteLogManager.DeleteWasteLog(wasteLogToDelete);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 02/13/2026
    /// Summary: This method verifies that DeleteWasteLog throws an
    ///          ApplicationException when the waste log is not found.
    /// Last updated by: Camren Munn
    /// Last updated: 02/13/2026
    /// Changes: TestDeleteWasteLogFailsWithNonExistentWasteLog Initial Creation.
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestDeleteWasteLogFailsWithNonExistentWasteLog()
    {
        // arrange
        WasteLog wasteLogToDelete = new WasteLog()
        {
            ItemID = "NonExistentItem",
            ItemCount = 999,
            WasteReason = "Does Not Exist"
        };

        // act
        _wasteLogManager.DeleteWasteLog(wasteLogToDelete);

        // assert
        // Exception expected
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 02/13/2026
    /// Summary: This method verifies that after deletion, the waste log
    ///          is marked as inactive and not returned in active results.
    /// Last updated by: Camren Munn
    /// Last updated: 02/13/2026
    /// Changes: TestDeleteWasteLogRemovesFromActiveList Initial Creation.
    /// </summary>
    [TestMethod]
    public void TestDeleteWasteLogRemovesFromActiveList()
    {
        // arrange
        WasteLog wasteLogToDelete = new WasteLog()
        {
            ItemID = "Fake Winter Coat",
            ItemCount = 3,
            WasteReason = "Damaged"
        };
        const int expectedActiveCountBefore = 2;
        const int expectedActiveCountAfter = 1;

        // act
        List<WasteLog> wasteLogsBeforeDelete = _wasteLogManager.RetrieveAllActiveWasteLogs();
        int activeCountBefore = wasteLogsBeforeDelete.Count;

        _wasteLogManager.DeleteWasteLog(wasteLogToDelete);

        List<WasteLog> wasteLogsAfterDelete = _wasteLogManager.RetrieveAllActiveWasteLogs();
        int activeCountAfter = wasteLogsAfterDelete.Count;

        // assert
        Assert.AreEqual(expectedActiveCountBefore, activeCountBefore);
        Assert.AreEqual(expectedActiveCountAfter, activeCountAfter);
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/05/2026
    /// Summary: This method verifies that EditWasteLog successfully updates
    ///          an existing waste log with valid data.
    /// Last updated by: Camren Munn
    /// Last updated: 03/05/2026
    /// Changes: Initial Creation.
    /// Last updated by: Edward McKeown
    /// Last updated: 04/30/2026
    /// Changes: Set ItemID on selectedWasteLog so the manager's new
    ///          GetAllItems lookup (added when difference > 0) matches a
    ///          real fake item. Without ItemID the manager threw "item no
    ///          longer exists" and the test failed.
    /// </summary>
    [TestMethod]
    public void TestEditWasteLogSucceedsWithValidData()
    {
        // arrange
        WasteLog selectedWasteLog = new WasteLog()
        {
            ItemID = "Fake Sneakers",
            ItemCount = 5,
            WasteReason = "Torn"
        };
        WasteLog newWasteLog = new WasteLog()
        {
            ItemCount = 10,
            WasteReason = "Water Damage"
        };
        const int expectedResult = 1;
        int actualResult = 0;

        // act
        actualResult = _wasteLogManager.EditWasteLog(selectedWasteLog, newWasteLog);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/05/2026
    /// Summary: This method verifies that EditWasteLog throws an
    ///          ApplicationException when the waste log is not found.
    /// Last updated by: Camren Munn
    /// Last updated: 03/05/2026
    /// Changes: Initial Creation.
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestEditWasteLogFailsWithNonExistentWasteLog()
    {
        // arrange
        WasteLog selectedWasteLog = new WasteLog()
        {
            ItemID = "NonExistentItem",
            ItemCount = 999,
            WasteReason = "Does Not Exist"
        };
        WasteLog newWasteLog = new WasteLog()
        {
            ItemCount = 10,
            WasteReason = "Water Damage"
        };

        // act
        _wasteLogManager.EditWasteLog(selectedWasteLog, newWasteLog);

        // assert
        // Exception expected
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/05/2026
    /// Summary: This method verifies that after editing, the waste log
    ///          reflects the updated values.
    /// Last updated by: Camren Munn
    /// Last updated: 03/05/2026
    /// Changes: Initial Creation.
    /// Last updated by: Edward McKeown
    /// Last updated: 04/30/2026
    /// Changes: Set ItemID on selectedWasteLog so the manager's new
    ///          GetAllItems lookup (added when difference > 0) matches a
    ///          real fake item. Without ItemID the manager threw "item no
    ///          longer exists" and the test failed.
    /// </summary>
    [TestMethod]
    public void TestEditWasteLogUpdatesCorrectValues()
    {
        // arrange
        WasteLog selectedWasteLog = new WasteLog()
        {
            ItemID = "Fake Sneakers",
            ItemCount = 5,
            WasteReason = "Torn"
        };
        WasteLog newWasteLog = new WasteLog()
        {
            ItemCount = 10,
            WasteReason = "Water Damage"
        };
        const int expectedItemCount = 10;
        const string expectedWasteReason = "Water Damage";

        // act
        _wasteLogManager.EditWasteLog(selectedWasteLog, newWasteLog);
        List<WasteLog> activeLogs = _wasteLogManager.RetrieveAllActiveWasteLogs();
        WasteLog updatedLog = activeLogs.FirstOrDefault(w => w.WasteReason == "Water Damage");

        // assert
        Assert.IsNotNull(updatedLog);
        Assert.AreEqual(expectedItemCount, updatedLog.ItemCount);
        Assert.AreEqual(expectedWasteReason, updatedLog.WasteReason);
    }

    /// <summary>
    /// Creator: Camren Munn
    /// Created: 04/15/2026
    /// Summary: Tests that RetrieveWasteLogByID returns the correct log when 
    ///          provided with a valid integer ID.
    /// </summary>
    [TestMethod]
    public void TestRetrieveWasteLogByIDValidIDReturnsCorrectLog()
    {
        // Arrange
        const int validID = 1000000;
        WasteLog resultLog = null;

        // Act
        resultLog = _wasteLogManager.RetrieveWasteLogByID(validID);

        // Assert
        Assert.IsNotNull(resultLog);
        Assert.AreEqual(validID, resultLog.WasteLogID);
        Assert.AreEqual("Fake Sneakers", resultLog.ItemID);
    }

    /// <summary>
    /// Creator: Camren Munn
    /// Created: 04/15/2026
    /// Summary: Tests that RetrieveWasteLogByID throws an ApplicationException 
    ///          when an ID that does not exist is provided.
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestRetrieveWasteLogByIDInvalidIDThrowsApplicationException()
    {
        // Arrange
        int invalidID = 9999999;

        // Act
        _wasteLogManager.RetrieveWasteLogByID(invalidID);

        // Assert - Handled by ExpectedException
    }
}