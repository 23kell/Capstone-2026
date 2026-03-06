using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DataAccessFakes;
using DataDomain;
using LogicLayer;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/27/2026
    /// Summary: This class contains unit tests for the ShipmentManager class.
    /// Last updated by: Mohmed Ahmed
    /// Last updated: 02/27/2026
    /// Changes: ShipmentManagerTests Initial Creation.
    /// </summary>
    [TestClass]
    public class ShipmentManagerTests
    {
        private ShipmentManager _shipmentManager = null;

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method initializes test dependencies before any test is
        ///          executed and configures the ShipmentManager with a fake shipment accessor.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: TestSetup Initial Creation.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _shipmentManager = new ShipmentManager(new ShipmentAccessorFake());
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method verifies that AddShipment returns a valid ShipmentID
        ///          when a valid shipment object is provided.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: TestAddShipmentReturnsValidShipmentID Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestAddShipmentReturnsValidShipmentID()
        {
            // arrange
            Shipment newShipment = new Shipment()
            {
                UserID = "77777777-7777-7777-7777-777777777777",
                DonationRequestID = 10000,
                ShipperID = 1,
                Instructions = "Fragile items - handle with care",
                IsActive = true,
                SendOutTime = DateTime.Now.AddDays(5).AddHours(8),       // in 5 days at 8:00 AM
                ReceivedTime = DateTime.Now.AddDays(5).AddHours(12).AddMinutes(30), // in 5 days at 12:30 PM
                LastRecordedTemp = 20.5m
            };

            int shipmentID = 0;

            // act
            shipmentID = _shipmentManager.AddShipment(newShipment);

            // assert
            Assert.IsTrue(shipmentID > 1000000);
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method verifies that AddShipment throws an ApplicationException
        ///          when invalid shipment data is provided.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: TestAddShipmentThrowsApplicationException Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestAddShipmentThrowsApplicationException()
        {
            // arrange
            Shipment newShipment = new Shipment()
            {
                UserID = "77777777-7777-7777-7777-777777777777",
                DonationRequestID = 10000,
                SendOutTime = DateTime.Now.AddDays(-2) // past date - invalid
            };

            // act
            _shipmentManager.AddShipment(newShipment);

            // assert
            // exception expected
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: Verifies that AddShipment throws an ArgumentNullException
        ///          when a null shipment object is provided.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: TestAddShipmentThrowsArgumentNullException Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestAddShipmentThrowsArgumentNullException()
        {
            // arrange
            Shipment newShipment = null;

            // act
            _shipmentManager.AddShipment(newShipment);

            // assert
            // exception expected, no assertion needed
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method verifies that EditShipment returns true
        ///          when the shipment update is successful.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: TestEditShipmentReturnsTrue Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestEditShipmentReturnsTrue()
        {
            // Arrange
            List<ShipmentVM> allShipments = _shipmentManager.GetAllShipments();
            ShipmentVM existingShipmentVM = allShipments.First(s => s.ShipmentID == 1000000);

            // Create oldShipment (used for lookup only) – keep original values
            Shipment oldShipment = new Shipment()
            {
                ShipmentID = existingShipmentVM.ShipmentID,
                UserID = existingShipmentVM.UserID,
                DonationRequestID = existingShipmentVM.DonationRequestID,
                ShipperID = existingShipmentVM.ShipperID,
                Instructions = existingShipmentVM.Instructions,
                IsActive = existingShipmentVM.IsActive,
                SendOutTime = existingShipmentVM.SendOutTime,
                ReceivedTime = existingShipmentVM.ReceivedTime,
                LastRecordedTemp = existingShipmentVM.LastRecordedTemp
            };

            // Create newShipment 
            DateTime now = DateTime.Now;
            Shipment newShipment = new Shipment()
            {
                ShipmentID = existingShipmentVM.ShipmentID,
                UserID = existingShipmentVM.UserID,
                DonationRequestID = existingShipmentVM.DonationRequestID,
                ShipperID = 2,                              // changed
                Instructions = "Updated instructions",      // changed
                IsActive = existingShipmentVM.IsActive,
                SendOutTime = now.AddDays(-2),              // past
                ReceivedTime = now.AddDays(-1),              // past, after SendOutTime
                LastRecordedTemp = 21.5m                     // changed
            };

            // Act
            bool result = _shipmentManager.EditShipment(newShipment, oldShipment);

            // Assert
            Assert.IsTrue(result);
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method verifies that EditShipment throws an ApplicationException
        ///          when either the new or old shipment is null.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: TestEditShipmentThrowsApplicationExceptionForNullEvents Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestEditShipmentThrowsApplicationExceptionForNullEvents()
        {
            // arrange
            Shipment oldShipment = null;
            Shipment newShipment = null;

            // act
            _shipmentManager.EditShipment(newShipment, oldShipment);

            // assert
            // exception expected
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method verifies that EditShipment throws an ApplicationException
        ///          when either the new or old shipment has invalid data.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: TestEditShipmentThrowsApplicationExceptionForInvalidData Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestEditShipmentThrowsApplicationExceptionForInvalidData()
        {
            // arrange
            Shipment oldShipment = new Shipment()
            {
                ShipmentID = 999999
            };

            Shipment newShipment = new Shipment()
            {
                UserID = "" // invalid
            };

            // act
            _shipmentManager.EditShipment(newShipment, oldShipment);

            // assert
            // nothing, exception is expected
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method verifies that GetAllShipments returns
        ///          a list of shipments from the fake data store.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: TestGetAllShipmentsReturnsList Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllShipmentsReturnsList()
        {
            // arrange
            List<ShipmentVM> shipments = null;

            // act
            shipments = _shipmentManager.GetAllShipments();

            // assert
            Assert.IsNotNull(shipments);
            Assert.AreEqual(5, shipments.Count); // fake data has 5 shipments
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method verifies that GetActiveShipments returns
        ///          only active shipments.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: TestGetActiveShipmentsReturnsOnlyActive Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetActiveShipmentsReturnsOnlyActive()
        {
            // arrange
            List<ShipmentVM> activeShipments = null;

            // act
            activeShipments = _shipmentManager.GetActiveShipments();

            // assert
            Assert.AreEqual(5, activeShipments.Count); // all shipments are active in fake
            foreach (var s in activeShipments)
            {
                Assert.IsTrue(s.IsActive);
            }
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method verifies that GetActiveShipments returns an empty
        ///          list if no shipments are active.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: TestGetActiveShipmentsReturnsEmptyIfNoneActive Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetActiveShipmentsReturnsEmptyIfNoneActive()
        {
            // arrange
            // Deactivate all shipments in fake data
            var allShipments = _shipmentManager.GetAllShipments();
            foreach (var s in allShipments)
            {
                _shipmentManager.DeactivateShipment(s.ShipmentID);
            }

            List<ShipmentVM> activeShipments = null;

            // act
            activeShipments = _shipmentManager.GetActiveShipments();

            // assert
            Assert.IsNotNull(activeShipments);
            Assert.AreEqual(0, activeShipments.Count);
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method verifies that DeactivateShipment returns true
        ///          when the shipment is successfully deactivated.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: TestDeactivateShipmentReturnsTrue Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestDeactivateShipmentReturnsTrue()
        {
            // arrange
            bool result = false;

            // act
            result = _shipmentManager.DeactivateShipment(1000000);

            // assert
            Assert.IsTrue(result);
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method verifies that DeactivateShipment throws an ApplicationException
        ///          when the shipment is already inactive.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: TestDeactivateShipmentAlreadyInactiveThrowsException Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestDeactivateShipmentAlreadyInactiveThrowsException()
        {
            // arrange
            _shipmentManager.DeactivateShipment(1000000); // deactivate first
            bool result = true;

            // act
            result = _shipmentManager.DeactivateShipment(1000000); // try to deactivate again

            // assert
            // nothing, exception is expected
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method verifies that ReactivateShipment returns true
        ///          when the shipment is successfully reactivated.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: TestReactivateShipmentReturnsTrue Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestReactivateShipmentReturnsTrue()
        {
            // arrange
            _shipmentManager.DeactivateShipment(1000000);
            bool result = false;

            // act
            result = _shipmentManager.ReactivateShipment(1000000);

            // assert
            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/27/2026
        /// Summary: This method verifies that ReactivateShipment throws an ApplicationException
        ///          when the shipment is already active.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 02/27/2026
        /// Changes: TestReactivateShipmentAlreadyActiveThrowsException Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestReactivateShipmentAlreadyActiveThrowsException()
        {
            // arrange
            bool result = true;

            // act
            result = _shipmentManager.ReactivateShipment(1000000); // already active

            // assert
            // nothing, exception is expected
        }
    }
}