using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests;

/// <summary>
/// Creator: Hunter Jordan
/// Created: 2026-01-26
/// Summary: Test methods for the ItemLocationTypeManager class
/// Last Updated By: Hunter Jordan
/// Last Updated: 2026-01-26
/// What Was Changed: Initial Creation
/// </summary>
[TestClass]
public class ItemLocationTypeManagerTests
{
    IItemLocationTypeManager _itemLocationTypeManager;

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
        _itemLocationTypeManager = new ItemLocationTypeManager(new ItemLocationTypeDataAccessFake());
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Tests if the GetItemLocationTypes returns the correct list
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestGetItemLocationTypes() 
    {
        // arrange
        const int count = 2;
        const string type1 = "Test Type 1";
        const string description2 = "Description 2";
        List<ItemLocationType> results = null;

        // act
        results = _itemLocationTypeManager.GetItemLocationTypes();

        // assert
        Assert.AreEqual(count, results.Count);
        Assert.AreEqual(type1, results[0].ItemLocationTypeID);
        Assert.AreEqual(description2, results[1].Description);
    }
}
