using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests;

/// <summary>
/// Creator: Hunter Jordan
/// Created: 2026-01-26
/// Summary: Test methods for the PerishableLocationManager class
/// Last Updated By: Hunter Jordan
/// Last Updated: 2026-04-01
/// What Was Changed: Added tests for ReactivatePerishableLocation and
///                   GetPerishableLocationVMbyID
/// </summary>
[TestClass]
public class PerishableLocationManagerTests
{
    IPerishableLocationManager _perishableLocationManager = null;

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Initializes the manager class using the fake data
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestInitialize]
    public void TestSetup()
    {
        _perishableLocationManager = new PerishableLocationManager(new PerishableLocationDataAccessFake());
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Tests if AddPerishableLocation returns true
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestAddPerishableLocationReturnsTrueWithValidInput()
    {
        // arrange
        PerishableLocation perishableLocation = new PerishableLocation()
        {
            PerishableLocationID = 4,
            PerishableLocationTypeID = "Perishable Type 3",
            IsFull = false,
            MaxWeight = 10,
            StorageSize = 10,
            Active = true
        };
        const int expected = 4;
        int actual = 0;

        // act
        actual = _perishableLocationManager.AddPerishableLocation(perishableLocation);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Tests if AddPerishableLocation throws 
    /// an error with a null PerishableLocation
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestAddPerishableLocationThrowsArgumentNullExceptionWithNullInput()
    {
        // arrange
        PerishableLocation perishableLocation = null;
        int actual = 0;

        // act
        actual = _perishableLocationManager.AddPerishableLocation(perishableLocation);

        // assert
        // do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Tests if AddPerishableLocation throws 
    /// an error with an invalid PerishableLocationTypeID
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestAddPerishableLocationThrowsApplicationExceptionWithInvalidLocationTypeID()
    {
        // arrange
        PerishableLocation perishableLocation = new PerishableLocation()
        {
            PerishableLocationID = 4,
            PerishableLocationTypeID = "Perishable Type 4",
            IsFull = false,
            MaxWeight = 10,
            StorageSize = 10,
            Active = true
        };
        int actual = 0;

        // act
        actual = _perishableLocationManager.AddPerishableLocation(perishableLocation);

        // assert
        //do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Tests if AddPerishableLocation throws 
    /// an error with an invalid MaxWeight
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestAddPerishableLocationThrowsApplicationExceptionWithInvalidMaxWeight()
    {
        // arrange
        PerishableLocation perishableLocation = new PerishableLocation()
        {
            PerishableLocationID = 4,
            PerishableLocationTypeID = "Perishable Type 3",
            IsFull = false,
            MaxWeight = 10000000m,
            StorageSize = 10,
            Active = true
        };
        int actual = 0;

        // act
        actual = _perishableLocationManager.AddPerishableLocation(perishableLocation);

        // assert
        //do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Tests if AddPerishableLocation throws 
    /// an error with an invalid StorageSize
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestAddPerishableLocationThrowsApplicationExceptionWithInvalidStorageSize()
    {
        // arrange
        PerishableLocation perishableLocation = new PerishableLocation()
        {
            PerishableLocationID = 4,
            PerishableLocationTypeID = "Perishable Type 3",
            IsFull = false,
            MaxWeight = 10,
            StorageSize = 10000000m,
            Active = true
        };
        int actual = 0;

        // act
        actual = _perishableLocationManager.AddPerishableLocation(perishableLocation);

        // assert
        //do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-02
    /// Summary: Tests if EditPerishableLocation returns true
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-02
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestEditPerishableLocationReturnsTrueWithValidInput()
    {
        // arrange
        PerishableLocation perishableLocation = new PerishableLocation()
        {
            PerishableLocationID = 1,
            PerishableLocationTypeID = "Perishable Type 3",
            IsFull = false,
            MaxWeight = 10,
            StorageSize = 10,
            Active = true
        };
        const bool expected = true;
        bool actual = false;

        // act
        actual = _perishableLocationManager.EditPerishableLocation(perishableLocation);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-02
    /// Summary: Tests if EditPerishableLocation returns
    /// false with an invalid id
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-02
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestEditPerishableLocationReturnsFalseWithInvalidInput()
    {
        // arrange
        PerishableLocation perishableLocation = new PerishableLocation()
        {
            PerishableLocationID = 999,
            PerishableLocationTypeID = "Perishable Type 3",
            IsFull = false,
            MaxWeight = 10,
            StorageSize = 10,
            Active = true
        };
        const bool expected = false;
        bool actual = true;

        // act
        actual = _perishableLocationManager.EditPerishableLocation(perishableLocation);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-02
    /// Summary: Tests if EditPerishableLocation returns
    /// false with an unset id
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-02
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestEditPerishableLocationReturnsFalseWithNullID()
    {
        // arrange
        PerishableLocation perishableLocation = new PerishableLocation()
        {
            PerishableLocationTypeID = "Perishable Type 3",
            IsFull = false,
            MaxWeight = 10,
            StorageSize = 10,
            Active = true
        };
        const bool expected = false;
        bool actual = true;

        // act
        actual = _perishableLocationManager.EditPerishableLocation(perishableLocation);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-02
    /// Summary: Tests if EditPerishableLocation throws 
    /// an error with a null PerishableLocation
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-02
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestEditPerishableLocationThrowsArgumentNullExceptionWithNullInput()
    {
        // arrange
        PerishableLocation perishableLocation = null;
        bool actual = false;

        // act
        actual = _perishableLocationManager.EditPerishableLocation(perishableLocation);

        // assert
        // do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-02
    /// Summary: Tests if EditPerishableLocation throws 
    /// an error with an invalid PerishableLocationTypeID
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-02
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestEditPerishableLocationThrowsApplicationExceptionWithInvalidLocationTypeID()
    {
        // arrange
        PerishableLocation perishableLocation = new PerishableLocation()
        {
            PerishableLocationID = 4,
            PerishableLocationTypeID = "Perishable Type 4",
            IsFull = false,
            MaxWeight = 10,
            StorageSize = 10,
            Active = true
        };
        bool actual = false;

        // act
        actual = _perishableLocationManager.EditPerishableLocation(perishableLocation);

        // assert
        //do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-02
    /// Summary: Tests if EditPerishableLocation throws 
    /// an error with an invalid MaxWeight
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-02
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestEditPerishableLocationThrowsApplicationExceptionWithInvalidMaxWeight()
    {
        // arrange
        PerishableLocation perishableLocation = new PerishableLocation()
        {
            PerishableLocationID = 4,
            PerishableLocationTypeID = "Perishable Type 3",
            IsFull = false,
            MaxWeight = 10000000m,
            StorageSize = 10,
            Active = true
        };
        bool actual = false;

        // act
        actual = _perishableLocationManager.EditPerishableLocation(perishableLocation);

        // assert
        //do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-02
    /// Summary: Tests if EditPerishableLocation throws 
    /// an error with an invalid StorageSize
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-02
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestEditPerishableLocationThrowsApplicationExceptionWithInvalidStorageSize()
    {
        // arrange
        PerishableLocation perishableLocation = new PerishableLocation()
        {
            PerishableLocationID = 4,
            PerishableLocationTypeID = "Perishable Type 3",
            IsFull = false,
            MaxWeight = 10,
            StorageSize = 10000000m,
            Active = true
        };
        bool actual = false;

        // act
        actual = _perishableLocationManager.EditPerishableLocation(perishableLocation);

        // assert
        //do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-03
    /// Summary: Tests if DeactivatePerishableLocation returns
    /// true with a valid PerishableLocationID
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-03
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestDeactivatePerishableLocationReturnsTrueWithValidID()
    {
        // arrange
        const int perishableLocationID = 1;
        const bool expected = true;
        bool actual = false;

        // act
        actual = _perishableLocationManager.DeactivatePerishableLocation(perishableLocationID);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-03
    /// Summary: Tests if DeactivatePerishableLocation returns
    /// false with a invalid PerishableLocationID
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-03
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestDeactivatePerishableLocationReturnsFalseWithInvalidID()
    {
        // arrange
        const int perishableLocationID = 999;
        const bool expected = false;
        bool actual = true;

        // act
        actual = _perishableLocationManager.DeactivatePerishableLocation(perishableLocationID);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-09
    /// Summary: Tests if GetPerishableLocations returns the correct length
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-09
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestGetPerishableLocationsReturnsList()
    {
        // arrange
        const int count = 3;
        List<PerishableLocation> actual = new List<PerishableLocation>();

        // act
        actual = _perishableLocationManager.GetPerishableLocations();

        // assert
        Assert.AreEqual(count, actual.Count);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-09
    /// Summary: Tests if GetPerishableLocationVMs returns the correct length
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-09
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestGetPerishableLocationVMsReturnsList()
    {
        // arrange
        const int count = 3;
        List<PerishableLocationVM> actual = new List<PerishableLocationVM>();

        // act
        actual = _perishableLocationManager.GetPerishableLocationVMs();

        // assert
        Assert.AreEqual(count, actual.Count);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-04-01
    /// Summary: Tests if ReactivatePerishableLocation returns
    /// true with a valid perishableLocationID
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-03
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestReactivatePerishableLocationReturnsTrueWithValidID()
    {
        // arrange
        const int perishableLocationID = 3;
        const bool expected = true;
        bool actual = false;

        // act
        actual = _perishableLocationManager.ReactivatePerishableLocation(perishableLocationID);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-04-01
    /// Summary: Tests if ReactivatePerishableLocation returns
    /// false with a invalid perishableLocationID
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-01
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestReactivatePerishableLocationReturnsFalseWithInvalidID()
    {
        // arrange
        const int perishableLocationID = 999;
        const bool expected = false;
        bool actual = true;

        // act
        actual = _perishableLocationManager.ReactivatePerishableLocation(perishableLocationID);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-04-01
    /// Summary: Tests if GetPerishableLocationVMbyID returns
    /// an PerishableLocationVM with a valid id
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-01
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestGetPerishableLocationVMbyIDReturnsLocationWithValidID()
    {
        // arrange
        const int perishableLocationID = 1;
        const string expectedType = "Perishable Type 1";
        const decimal expectedWeight = 100;
        const decimal expectedStorage = 100;
        PerishableLocationVM actual = null;

        // act
        actual = _perishableLocationManager.GetPerishableLocationVMbyID(perishableLocationID);

        // assert
        Assert.AreEqual(expectedType, actual.PerishableLocationTypeID);
        Assert.AreEqual(expectedWeight, actual.MaxWeight);
        Assert.AreEqual(expectedStorage, actual.StorageSize);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-04-01
    /// Summary: Tests if GetPerishableLocationVMbyID throws
    /// an ApplicationException with an invalid id
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-01
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestGetPerishableLocationVMbyIDThrowsApplicationExceptionWithInvalidID()
    {
        // arrange
        const int perishableLocationID = 999;
        PerishableLocationVM actual = null;

        // act
        actual = _perishableLocationManager.GetPerishableLocationVMbyID(perishableLocationID);

        // assert
        // do nothing
    }
    /// <summary>
    /// Creator: Camren Munn
    /// Created: 04/24/2026
    /// Summary: Tests that a valid temperature log returns true
    /// Last Updated By: Camren Munn
    /// Last Updated 04/24/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void AddTemperatureLog_ValidInput_ReturnsTrue()
    {
        bool result = _perishableLocationManager.AddTemperatureLog(10000, "testUser", 36.5);
        Assert.IsTrue(result);
    }

    /// <summary>
    /// Creator: Camren Munn
    /// Created: 04/24/2026
    /// Summary: Tests that a zero PerishableLocationID returns false
    /// Last Updated By: Camren Munn
    /// Last Updated 04/24/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void AddTemperatureLog_InvalidLocationID_ReturnsFalse()
    {
        bool result = _perishableLocationManager.AddTemperatureLog(0, "testUser", 36.5);
        Assert.IsFalse(result);
    }

    /// <summary>
    /// Creator: Camren Munn
    /// Created: 04/24/2026
    /// Summary: Tests that a null or empty userID returns false
    /// Last Updated By: Camren Munn
    /// Last Updated 04/24/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void AddTemperatureLog_InvalidUserID_ReturnsFalse()
    {
        bool result = _perishableLocationManager.AddTemperatureLog(10000, "", 36.5);
        Assert.IsFalse(result);
    }
}

