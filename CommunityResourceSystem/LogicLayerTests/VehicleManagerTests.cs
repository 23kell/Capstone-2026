namespace LogicLayerTests;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System.Reflection;

/// <summary>
/// Creator: Blake Blong
/// Created: 01/29/2026
/// Summary: Provides test methods for the VehicleManager class
///          
/// Last Updated By: N/A
/// Last Updated: 
/// Changes: 
/// </summary>

[TestClass]
public class VehicleManagerTests
{
    IVehicleManager _vehicleManager;

    [TestInitialize]
    public void TestSetup()
    {
        _vehicleManager = new VehicleManager(new VehicleAccessorFake());
    }

    [TestMethod]
    public void TestGetActiveVehiclesByUserIdSuccedsWithCorrectIdSingleVehicle()
    {
        // arrange
        const string id = "a2";
        const int expectedVehicleId = 102;
        int actualVehicleId = 0;

        // act
        actualVehicleId = _vehicleManager.GetActiveVehiclesByUserId(id)[0].VehicleID;

        // assert
        Assert.AreEqual(expectedVehicleId, actualVehicleId);
    }

    [TestMethod]
    public void TestGetActiveVehiclesByUserIdSuccedsWithCorrectIdMultipleVehicles()
    {
        // arrange
        const string id = "a1";
        int[] expectedVehicleIds = { 100, 101, 103 };

        // act
        int[] actualVehicleIds = _vehicleManager
            .GetActiveVehiclesByUserId(id)
            .Select(v => v.VehicleID)
            .ToArray();

        // assert
        CollectionAssert.AreEqual(expectedVehicleIds, actualVehicleIds);
    }

    [TestMethod]
    public void TestGetActiveVehiclesByUserIdFailsGracefullyWithIncorrectId()
    {
        // arrange
        const string id = "a3";
        const string expectedMessage = "No active vehicles found!";

        // act
        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            _vehicleManager.GetActiveVehiclesByUserId(id);
        });

        // assert
        Assert.AreEqual(expectedMessage, ex.Message);
    }

    [TestMethod]
    public void TestGetActiveVehiclesByUserIdFailsGracefullyWithEmptyString()
    {
        // arrange
        const string id = "";
        const string expectedMessage = "No active vehicles found!";

        // act
        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            _vehicleManager.GetActiveVehiclesByUserId(id);
        });

        // assert
        Assert.AreEqual(expectedMessage, ex.Message);
    }

    [TestMethod]
    public void TestGetInactiveVehiclesByUserIdSucceds()
    {
        // arrange
        const string id = "a1";
        const int expectedVehicleId = 104;
        int actualVehicleId = 0;

        // act
        actualVehicleId = _vehicleManager.GetInactiveVehiclesByUserId(id)[0].VehicleID;

        // assert
        Assert.AreEqual(expectedVehicleId, actualVehicleId);
    }

    [TestMethod]
    public void TestAddVehicleSucceedsWithValidInput()
    {
        int currentVehciles = _vehicleManager.GetActiveVehiclesByUserId("a1").Count();

        Vehicle vehicle = new Vehicle()
        {
            UserID = "a1",
            Make = "Honda",
            Model = "Accord",
            ModelYear = 1998,
            MaxCapacity = 4,
            Active = true
        };
            
        // act
        _vehicleManager.AddVehicle(vehicle);

        // assert
        Assert.AreEqual(currentVehciles + 1, _vehicleManager.GetActiveVehiclesByUserId("a1").Count());
    }

    [TestMethod]
    public void TestAddVehicleFailsWithInvalidInput()
    {
        // arrange
        const string expectedMessage = "Vehicle not added!";

        Vehicle vehicle = new Vehicle()
        {
            Make = "Honda",
            Model = "Accord",
            MaxCapacity = 4
        };

        // act
        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            _vehicleManager.AddVehicle(vehicle);
        });

        // assert
        Assert.AreEqual(expectedMessage, ex.Message);
    }

    [TestMethod]
    public void TestDeactivateVehicleSucceedsWithValidVehicle()
    {
        // arrange
        int currentVehciles = _vehicleManager.GetActiveVehiclesByUserId("a1").Count();

        Vehicle vehicle = new Vehicle()
        {
            UserID = "a1",
            VehicleID = 100
        };

        // act
        _vehicleManager.RemoveVehicle(vehicle);

        // assert
        Assert.AreEqual(currentVehciles - 1, _vehicleManager.GetActiveVehiclesByUserId("a1").Count());
    }

    [TestMethod]
    public void TestActivateVehicleSucceedsWithValidVehicle()
    {
        // arrange
        int currentVehciles = _vehicleManager.GetActiveVehiclesByUserId("a1").Count();

        Vehicle vehicle = new Vehicle()
        {
            UserID = "a1",
            VehicleID = 104
        };

        // act
        _vehicleManager.ActivateVehicle(vehicle);

        // assert
        Assert.AreEqual(currentVehciles + 1, _vehicleManager.GetActiveVehiclesByUserId("a1").Count());
    }
}

