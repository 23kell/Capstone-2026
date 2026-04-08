using LogicLayer;
using LogicLayerInterfaces;
using DataAccessFakes;
using DataDomain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests;

/// <summary>
/// Creator: Hunter Jordan
/// Created: 2026-01-26
/// Summary: Test methods for the ItemLocationManager class
/// Last Updated By: Hunter Jordan
/// Last Updated: 2026-04-01
/// What Was Changed: Added test for ReactivateItemLocation and
///                   GetItemLocationVMByID
/// </summary>
[TestClass]
public class ItemLocationManagerTests
{
    IItemLocationManager _itemLocationManager = null;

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
        _itemLocationManager = new ItemLocationManager(new ItemLocationDataAccessFake());
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Tests if AddItemLocation returns true
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestAddItemLocationReturnsIDWithValidInput()
    {
        // arrange
        ItemLocation itemLocation = new ItemLocation()
        {
            ItemLocationID = 4,
            ItemLocationTypeID = "Test Type 2",
            IsFull = false,
            MaxWeight = 10,
            StorageSize = 10,
            Active = true,
        };
        const int expected = 4;
        int actual = 0;

        // act
        actual = _itemLocationManager.AddItemLocation(itemLocation);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Tests if AddItemLocation throws 
    /// an error with a null ItemLocation
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestAddItemLocationThrowsArgumentNullExceptionWithNullInput()
    {
        // arrange
        ItemLocation itemLocation = null;
        int actual = 0;

        // act
        actual = _itemLocationManager.AddItemLocation(itemLocation);

        // assert
        // do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Tests if AddItemLocation throws 
    /// an error with an invalid ItemLocationTypeID
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestAddItemLocationThrowsApplicationExceptionWithInvalidItemLocationType()
    {
        // arrange
        ItemLocation itemLocation = new ItemLocation()
        {
            ItemLocationID = 4,
            ItemLocationTypeID = "Test Type 3",
            IsFull = false,
            MaxWeight = 10,
            StorageSize = 10,
            Active = true,
        };
        int actual = 0;

        // act
        actual = _itemLocationManager.AddItemLocation(itemLocation);

        // assert
        // do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Tests if AddItemLocation throws 
    /// an error with to large of a MaxWeight
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestAddItemLocationThrowsApplicationExceptionWithInvalidMaxWeight()
    {
        // arrange
        ItemLocation itemLocation = new ItemLocation()
        {
            ItemLocationID = 4,
            ItemLocationTypeID = "Test Type 2",
            IsFull = false,
            MaxWeight = 10000000m,
            StorageSize = 10,
            Active = true,
        };
        int actual = 0;

        // act
        actual = _itemLocationManager.AddItemLocation(itemLocation);

        // assert
        // do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Tests if AddItemLocation throws 
    /// an error with to large of a StorageSize
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestAdddItemLocationThrowsApplicationExceptionWithInvalidStorageSize()
    {
        // arrange
        ItemLocation itemLocation = new ItemLocation()
        {
            ItemLocationID = 4,
            ItemLocationTypeID = "Test Type 2",
            IsFull = false,
            MaxWeight = 10,
            StorageSize = 10000000m,
            Active = true,
        };
        int actual = 0;

        // act
        actual = _itemLocationManager.AddItemLocation(itemLocation);

        // assert
        // do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-02
    /// Summary: Tests if EditItemLocation returns true
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-02
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestEditItemLocationReturnsTrueWithValidID()
    {
        // arrange
        ItemLocation itemLocation = new ItemLocation()
        {
            ItemLocationID = 1,
            ItemLocationTypeID = "Test Type 2",
            IsFull = true,
            StorageSize = 1000,
            MaxWeight = 1000,
            Active = true,
        };
        const bool expected = true;
        bool actual = false;

        // act
        actual = _itemLocationManager.EditItemLocation(itemLocation);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-02
    /// Summary: Tests if EditItemLocation returns
    /// false with an invalid id
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-02
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestEditItemLocationReturnsFalseWithInvalidID()
    {
        // arrange
        ItemLocation itemLocation = new ItemLocation()
        {
            ItemLocationID = 999,
            ItemLocationTypeID = "Test Type 2",
            IsFull = true,
            StorageSize = 1000,
            MaxWeight = 1000,
            Active = true,
        };
        const bool expected = false;
        bool actual = true;

        // act
        actual = _itemLocationManager.EditItemLocation(itemLocation);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-02
    /// Summary: Tests if EditItemLocation returns
    /// false with an unset id
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-02
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestEditItemLocationReturnsFalseWithNullID()
    {
        // arrange
        ItemLocation itemLocation = new ItemLocation()
        {
            ItemLocationTypeID = "Test Type 2",
            IsFull = true,
            StorageSize = 1000,
            MaxWeight = 1000,
            Active = true,
        };
        const bool expected = false;
        bool actual = true;

        // act
        actual = _itemLocationManager.EditItemLocation(itemLocation);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-02
    /// Summary: Tests if EditItemLocation throws
    /// ArgumentNullException with a null ItemLocation input
    /// Last Updated: 2026-02-02
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestEditItemLocationThrowsArgumentNullExceptionWithNullInput()
    {
        // arrange
        ItemLocation itemLocation = null;

        bool actual = true;

        // act
        actual = _itemLocationManager.EditItemLocation(itemLocation);

        // assert
        // do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-02
    /// Summary: Tests if EditItemLocation throws 
    /// an error with an invalid ItemLocationTypeID
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-02
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestEditItemLocationThrowsApplicationExceptionWithInvalidItemLocationType()
    {
        // arrange
        ItemLocation itemLocation = new ItemLocation()
        {
            ItemLocationID = 4,
            ItemLocationTypeID = "Test Type 3",
            IsFull = false,
            MaxWeight = 10,
            StorageSize = 10,
            Active = true,
        };
        bool actual = false;

        // act
        actual = _itemLocationManager.EditItemLocation(itemLocation);

        // assert
        // do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-02
    /// Summary: Tests if EditItemLocation throws 
    /// an error with to large of a MaxWeight
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-02
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestEditItemLocationThrowsApplicationExceptionWithInvalidMaxWeight()
    {
        // arrange
        ItemLocation itemLocation = new ItemLocation()
        {
            ItemLocationID = 4,
            ItemLocationTypeID = "Test Type 2",
            IsFull = false,
            MaxWeight = 10000000m,
            StorageSize = 10,
            Active = true,
        };
        bool actual = false;

        // act
        actual = _itemLocationManager.EditItemLocation(itemLocation);

        // assert
        // do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-02
    /// Summary: Tests if EditItemLocation throws 
    /// an error with to large of a StorageSize
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-02
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestEditItemLocationThrowsApplicationExceptionWithInvalidStorageSize()
    {
        // arrange
        ItemLocation itemLocation = new ItemLocation()
        {
            ItemLocationID = 4,
            ItemLocationTypeID = "Test Type 2",
            IsFull = false,
            MaxWeight = 10,
            StorageSize = 10000000m,
            Active = true,
        };
        bool actual = false;

        // act
        actual = _itemLocationManager.EditItemLocation(itemLocation);

        // assert
        // do nothing
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-03
    /// Summary: Tests if DeactivateItemLocation returns
    /// true with a valid ItemLocationID
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-03
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestDeactivateItemLocationReturnsTrueWithValidID()
    {
        // arrange
        const int itemLocationID = 1;
        const bool expected = true;
        bool actual = false;

        // act
        actual = _itemLocationManager.DeactivateItemLocation(itemLocationID);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-03
    /// Summary: Tests if DeactivateItemLocation returns
    /// false with a invalid ItemLocationID
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-03
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestDeactivateItemLocationReturnsFalseWithInvalidID()
    {
        // arrange
        const int itemLocationID = 999;
        const bool expected = false;
        bool actual = true;

        // act
        actual = _itemLocationManager.DeactivateItemLocation(itemLocationID);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-09
    /// Summary: Tests if GetItemLocations returns the correct length
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-09
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestGetItemLocationsReturnsList() 
    {
        // arrange
        const int count = 3;
        List<ItemLocation> actual = new List<ItemLocation>();

        // act
        actual = _itemLocationManager.GetItemLocations();

        // assert
        Assert.AreEqual(count, actual.Count);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-09
    /// Summary: Tests if GetItemLocationVMs returns the correct length
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-09
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestGetItemLocationVMsReturnsList() 
    {
        // arrange
        const int count = 3;
        List<ItemLocationVM> actual = new List<ItemLocationVM>();

        // act
        actual = _itemLocationManager.GetItemLocationVMs();

        // assert
        Assert.AreEqual(count, actual.Count);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-04-01
    /// Summary: Tests if ReactivateItemLocation returns
    /// true with a valid ItemLocationID
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-03
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestReactivateItemLocationReturnsTrueWithValidID()
    {
        // arrange
        const int itemLocationID = 3;
        const bool expected = true;
        bool actual = false;

        // act
        actual = _itemLocationManager.ReactivateItemLocation(itemLocationID);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-04-01
    /// Summary: Tests if ReactivateItemLocation returns
    /// false with a invalid ItemLocationID
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-01
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestReactivateItemLocationReturnsFalseWithInvalidID()
    {
        // arrange
        const int itemLocationID = 999;
        const bool expected = false;
        bool actual = true;

        // act
        actual = _itemLocationManager.ReactivateItemLocation(itemLocationID);

        // assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-04-01
    /// Summary: Tests if GetItemLocationVMByID returns
    /// an ItemLocationVM with a valid id
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-01
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestGetItemLocationVMByIDReturnsLocationWithValidID()
    {
        // arrange
        const int itemLocationID = 1;
        const string expectedType = "Test Type 1";
        const decimal expectedWeight = 100;
        const decimal expectedStorage = 100;
        ItemLocationVM actual = null;

        // act
        actual = _itemLocationManager.GetItemLocationVMByID(itemLocationID);

        // assert
        Assert.AreEqual(expectedType,actual.ItemLocationTypeID);
        Assert.AreEqual(expectedWeight, actual.MaxWeight);
        Assert.AreEqual(expectedStorage, actual.StorageSize);
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-04-01
    /// Summary: Tests if GetItemLocationVMByID throws
    /// an ApplicationException with an invalid id
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-04-01
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestGetItemLocationVMByIDThrowsApplicationExceptionWithInvalidID()
    {
        // arrange
        const int itemLocationID = 999;
        ItemLocationVM actual = null;

        // act
        actual = _itemLocationManager.GetItemLocationVMByID(itemLocationID);

        // assert
        // do nothing
    }
}
