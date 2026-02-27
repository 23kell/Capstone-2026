using DataAccessFakes;
using DataAccessInterfaces;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Asle Hagen 
    /// Created: 02/12/2026
    /// Summary: Tests get all batches succeeds
    /// Last Updated By: Asle Hagen
    /// Last Updated: 02/12/2026
    /// What was Changed: Initial Creation
    /// </summary>

    [TestClass]
    public class BatchManagerTests
    {
        private IBatchManager _batchManager;
        private IBatchAccessor _batchAccessor;
        [TestInitialize]
        public void TestSetup()
        {
            _batchManager = new BatchManager(new BatchAccessorFakes());
        }


        /// <summary>
        /// Creator: Asle Hagen 
        /// Created: 02/10/2026
        /// Summary: Tests get all batches succeeds
        /// Last Updated By: Asle Hagen
        /// Last Updated: 02/12/2026
        /// What was Changed: Moved from ItemManagerTests to BatchManagerTests, changed manager used
        /// </summary>
        [TestMethod]
        public void TestGetAllBatchesSucceeds()
        {
            // Arrange
            int expectedCount = 5;
            // Act
            List<PerishableBatch> batches = _batchManager.GetAllPerishableBatches();
            // Assert
            Assert.AreEqual(expectedCount, batches.Count);
        }

        /// <summary>
        /// Creator: Asle Hagen 
        /// Created: 02/12/2026
        /// Summary: Tests get all batches by type succeeds
        /// Last Updated By: Asle Hagen
        /// Last Updated: 02/12/2026
        /// What was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void TestGetAllBatchesByTypeSucceeds()
        {
            // Arrange
            int expectedCount = 3;
            // Act
            List<PerishableBatch> batches = _batchManager.GetPerishableBatchesByType("Fruits");
            // Assert
            Assert.AreEqual(expectedCount, batches.Count);
        }
    }
}
