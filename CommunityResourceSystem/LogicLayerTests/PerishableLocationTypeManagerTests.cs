using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests;

/// <summary>
/// Creator: Hunter Jordan
/// Created: 2026-01-26
/// Summary: Test methods for the PerishableLocationTypeManager class
/// Last Updated By: Hunter Jordan
/// Last Updated: 2026-01-26
/// What Was Changed: Initial Creation
/// </summary>
[TestClass]
public class PerishableLocationTypeManagerTests
{
    IPerishableLocationTypeManager _perishableLocationTypeManager = null;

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
        _perishableLocationTypeManager = new PerishableLocationTypeManager(new PerishableLocationTypeDataAccessFake());
    }

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-01-26
    /// Summary: Tests if the GetPerishableLocationTypes returns the correct list
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-01-26
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestMethod]
    public void TestGetPerishableLocationTypes()
    {
        // arrange
        const int count = 2;
        const string type1 = "Perishable Type 1";
        const string description2 = "Description 2";
        List<PerishableLocationType> results = null;

        // act
        results = _perishableLocationTypeManager.GetPerishableLocationTypes();

        // assert
        Assert.AreEqual(count, results.Count);
        Assert.AreEqual(type1, results[0].PerishableLocationTypeID);
        Assert.AreEqual(description2, results[1].Description);
    }
}
