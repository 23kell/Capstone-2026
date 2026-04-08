
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerTests;

///<summary>
/// Creator: Camren Munn
/// Created: 03/25/2026
/// Summary: This class contains unit tests for the ShipToManager class.
/// Last updated by: Camren Munn
/// Last updated: 03/25/2026
/// Changes: Initial Creation
/// </summary>
[TestClass]
public sealed class ShipToManagerTests
{
    private ShipToManager _manager = null;
    private UserVM _fakeUser = null;

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/25/2026
    /// Summary: This method initializes test dependencies before any test is
    ///          executed and configures the ShipToManager with a fake accessor.
    /// Last updated by: Camren Munn
    /// Last updated: 03/25/2026
    /// Changes: TestSetup Initial Creation.
    /// </summary>
    [TestInitialize]
    public void TestSetup()
    {
        _manager = new ShipToManager(new ShipToAccessorFake());
        _fakeUser = new UserVM() { UserID = "FakeUser01" };
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/25/2026
    /// Summary: This method verifies that GetAllActiveShipToLogs returns
    ///          the correct number of active ship to logs.
    /// Last updated by: Camren Munn
    /// Last updated: 03/25/2026
    /// Changes: Initial Creation.
    /// </summary>
    [TestMethod]
    public void TestGetAllActiveShipToLogsReturnsCorrectCount()
    {
        // arrange
        const int expectedActiveCount = 2;
        List<ShipTo> actualShipToLogs = null;

        // act
        actualShipToLogs = _manager.GetAllActiveShipToLogs(_fakeUser);

        // assert
        Assert.IsNotNull(actualShipToLogs);
        Assert.AreEqual(expectedActiveCount, actualShipToLogs.Count);
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/25/2026
    /// Summary: This method verifies that GetAllActiveShipToLogs only
    ///          returns ship to logs where Active is true.
    /// Last updated by: Camren Munn
    /// Last updated: 03/25/2026
    /// Changes: Initial Creation.
    /// </summary>
    [TestMethod]
    public void TestGetAllActiveShipToLogsReturnsOnlyActiveRecords()
    {
        // arrange
        List<ShipTo> actualShipToLogs = null;

        // act
        actualShipToLogs = _manager.GetAllActiveShipToLogs(_fakeUser);

        // assert
        foreach (var shipToLog in actualShipToLogs)
        {
            Assert.IsTrue(shipToLog.Active);
        }
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/25/2026
    /// Summary: This method verifies that CreateShipToLog successfully
    ///          adds a new ship to log with valid data.
    /// Last updated by: Camren Munn
    /// Last updated: 03/25/2026
    /// Changes: Initial Creation.
    /// </summary>
    [TestMethod]
    public void TestCreateShipToLogSucceedsWithValidData()
    {
        // arrange
        const string userID = "FakeUser01";
        const string streetAddress = "999 New Street";
        const string city = "Marion";
        const string state = "IA";
        const string zip = "52302";
        const string notes = "Test notes";
        const int expectedResult = 1;
        int actualResult = 0;

        // act
        actualResult = _manager.CreateShipToLog(userID, streetAddress, city, state, zip, notes);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/25/2026
    /// Summary: This method verifies that after creating a ship to log,
    ///          the active list count increases by one.
    /// Last updated by: Camren Munn
    /// Last updated: 03/25/2026
    /// Changes: Initial Creation.
    /// </summary>
    [TestMethod]
    public void TestCreateShipToLogIncreasesActiveCount()
    {
        // arrange
        const int expectedActiveCountBefore = 2;
        const int expectedActiveCountAfter = 3;

        // act
        int activeCountBefore = _manager.GetAllActiveShipToLogs(_fakeUser).Count;
        _manager.CreateShipToLog("FakeUser01", "999 New Street", "Marion", "IA", "52302", "");
        int activeCountAfter = _manager.GetAllActiveShipToLogs(_fakeUser).Count;

        // assert
        Assert.AreEqual(expectedActiveCountBefore, activeCountBefore);
        Assert.AreEqual(expectedActiveCountAfter, activeCountAfter);
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/25/2026
    /// Summary: This method verifies that DeactivateShipToLog successfully
    ///          deactivates an existing ship to log.
    /// Last updated by: Camren Munn
    /// Last updated: 03/25/2026
    /// Changes: Initial Creation.
    /// </summary>
    [TestMethod]
    public void TestDeactivateShipToLogSucceedsWithValidLog()
    {
        // arrange
        ShipTo shipToLogToDeactivate = new ShipTo()
        {
            ShipToID = 1000000
        };
        const int expectedResult = 1;
        int actualResult = 0;

        // act
        actualResult = _manager.DeactivateShipToLog(shipToLogToDeactivate);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/25/2026
    /// Summary: This method verifies that DeactivateShipToLog throws an
    ///          ApplicationException when the ship to log is not found.
    /// Last updated by: Camren Munn
    /// Last updated: 03/25/2026
    /// Changes: Initial Creation.
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestDeactivateShipToLogFailsWithNonExistentLog()
    {
        // arrange
        ShipTo shipToLogToDeactivate = new ShipTo()
        {
            ShipToID = 9999999
        };

        // act
        _manager.DeactivateShipToLog(shipToLogToDeactivate);

        // assert
        // Exception expected
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/25/2026
    /// Summary: This method verifies that after deactivation, the ship to log
    ///          is not returned in the active list.
    /// Last updated by: Camren Munn
    /// Last updated: 03/25/2026
    /// Changes: Initial Creation.
    /// </summary>
    [TestMethod]
    public void TestDeactivateShipToLogRemovesFromActiveList()
    {
        // arrange
        ShipTo shipToLogToDeactivate = new ShipTo()
        {
            ShipToID = 1000000
        };
        const int expectedActiveCountBefore = 2;
        const int expectedActiveCountAfter = 1;

        // act
        int activeCountBefore = _manager.GetAllActiveShipToLogs(_fakeUser).Count;
        _manager.DeactivateShipToLog(shipToLogToDeactivate);
        int activeCountAfter = _manager.GetAllActiveShipToLogs(_fakeUser).Count;

        // assert
        Assert.AreEqual(expectedActiveCountBefore, activeCountBefore);
        Assert.AreEqual(expectedActiveCountAfter, activeCountAfter);
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/25/2026
    /// Summary: This method verifies that UpdateShipToLog successfully
    ///          updates an existing ship to log with valid data.
    /// Last updated by: Camren Munn
    /// Last updated: 03/25/2026
    /// Changes: Initial Creation.
    /// </summary>
    [TestMethod]
    public void TestUpdateShipToLogSucceedsWithValidData()
    {
        // arrange
        ShipTo selectedShipToLog = new ShipTo()
        {
            StreetAddress = "123 Fake Street",
            City = "Cedar Rapids",
            State = "IA",
            Zip = "52401",
            Notes = "Leave at front door"
        };
        ShipTo newShipToLog = new ShipTo()
        {
            StreetAddress = "123 Fake Street",
            City = "Cedar Rapids",
            State = "IA",
            Zip = "52401",
            Notes = "Leave at back door"
        };
        const int expectedResult = 1;
        int actualResult = 0;

        // act
        actualResult = _manager.UpdateShipToLog(selectedShipToLog, newShipToLog);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/25/2026
    /// Summary: This method verifies that UpdateShipToLog throws an
    ///          ApplicationException when the ship to log is not found.
    /// Last updated by: Camren Munn
    /// Last updated: 03/25/2026
    /// Changes: Initial Creation.
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestUpdateShipToLogFailsWithNonExistentLog()
    {
        // arrange
        ShipTo selectedShipToLog = new ShipTo()
        {
            StreetAddress = "Does Not Exist",
            City = "Nowhere",
            State = "XX",
            Zip = "00000",
            Notes = ""
        };
        ShipTo newShipToLog = new ShipTo()
        {
            StreetAddress = "999 New Street",
            City = "Marion",
            State = "IA",
            Zip = "52302",
            Notes = ""
        };

        // act
        _manager.UpdateShipToLog(selectedShipToLog, newShipToLog);

        // assert
        // Exception expected
    }

    ///<summary>
    /// Creator: Camren Munn
    /// Created: 03/25/2026
    /// Summary: This method verifies that after updating, the ship to log
    ///          reflects the new values.
    /// Last updated by: Camren Munn
    /// Last updated: 03/25/2026
    /// Changes: Initial Creation.
    /// </summary>
    [TestMethod]
    public void TestUpdateShipToLogUpdatesCorrectValues()
    {
        // arrange
        ShipTo selectedShipToLog = new ShipTo()
        {
            StreetAddress = "123 Fake Street",
            City = "Cedar Rapids",
            State = "IA",
            Zip = "52401",
            Notes = "Leave at front door"
        };
        ShipTo newShipToLog = new ShipTo()
        {
            StreetAddress = "123 Fake Street",
            City = "Cedar Rapids",
            State = "IA",
            Zip = "52401",
            Notes = "Leave at back door"
        };
        const string expectedNotes = "Leave at back door";

        // act
        _manager.UpdateShipToLog(selectedShipToLog, newShipToLog);
        List<ShipTo> activeLogs = _manager.GetAllActiveShipToLogs(_fakeUser);
        ShipTo updatedLog = activeLogs.FirstOrDefault(s => s.Notes == "Leave at back door");

        // assert
        Assert.IsNotNull(updatedLog);
        Assert.AreEqual(expectedNotes, updatedLog.Notes);
    }
}
    

