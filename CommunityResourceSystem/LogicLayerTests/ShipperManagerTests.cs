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
    /// Created: 03/04/2026
    /// Summary: This class contains unit tests for the ShipperManager class.
    /// Last updated by: Mohmed Ahmed
    /// Last updated: 03/04/2026
    /// Changes: ShipperManagerTests Initial Creation.
    /// </summary>
    [TestClass]
    public class ShipperManagerTests
    {
        private ShipperManager _shipperManager = null;

        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: This method initializes test dependencies before any test is
        ///          executed and configures the ShipperManager with a fake shipper accessor.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 03/04/2026
        /// Changes: TestSetup Initial Creation.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _shipperManager = new ShipperManager(new ShipperAccessorFake());
        }
        /// <summary>
        /// Creator: Mohmed Ahmed
        /// Created: 03/04/2026
        /// Summary: This method verifies that GetAllShippers returns
        ///          a list of shippers from the fake data store.
        /// Last updated by: Mohmed Ahmed
        /// Last updated: 03/04/2026
        /// Changes: TestGetAllShippersReturnsList Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllShippersReturnsList()
        {
            // arrange
            List<Shipper> shippers = null;

            // act
            shippers = _shipperManager.GetAllShippers();

            // assert
            Assert.IsNotNull(shippers);
            Assert.AreEqual(5, shippers.Count); // fake data has 5 shippers
        }
    }
}