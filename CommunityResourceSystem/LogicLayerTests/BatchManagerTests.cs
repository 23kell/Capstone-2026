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
    /// Creator: Former Team Member 
    /// Created: 02/12/2026
    /// Summary: Tests get all batches succeeds
    /// Last Updated By: Former Team Member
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
        /// Creator: Former Team Member 
        /// Created: 02/10/2026
        /// Summary: Tests get all batches succeeds
        /// Last Updated By: Former Team Member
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
        /// Creator: Former Team Member 
        /// Created: 02/12/2026
        /// Summary: Tests get all batches by type succeeds
        /// Last Updated By: Former Team Member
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
        /// <summary>
        /// Creator: Former Team Member 
        /// Created: 02/12/2026
        /// Summary: Tests get all batches by type succeeds
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/12/2026
        /// What was Changed: Initial Creation
        /// </summary>

        [TestMethod]
        public void TestGetPerishableBatchByIDReturnsPerishableBatchWithValidID()
        {
            // arrange
            const int perishableBatchID = 1;
            const int perishableLocationID = 1;
            const string typeID = "Fruits";
            PerishableBatchVM actual = null;

            // act
            actual = _batchManager.GetPerishableBatchByID(perishableBatchID);

            // assert
            Assert.AreEqual(perishableLocationID, actual.PerishableBatchID);
            Assert.AreEqual(typeID, actual.PerishableItemTypeID);
        }
        /// <summary>
        /// Creator: Former Team Member 
        /// Created: 02/12/2026
        /// Summary: Tests get all batches by type succeeds
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/12/2026
        /// What was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestGetPerishableBatchByIDThrowsApplicationExceptionWithInvalidID()
        {
            // arrange
            const int perishableBatchID = 999;
            PerishableBatchVM actual = null;

            // act
            actual = _batchManager.GetPerishableBatchByID(perishableBatchID);

            // assert
            // do nothing
        }
        /// <summary>
        /// Creator: Former Team Member 
        /// Created: 02/12/2026
        /// Summary: Tests get all batches by type succeeds
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/12/2026
        /// What was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void TestAddPerishableBatchReturnsNewIDWithValidInput()
        {
            // arrange
            PerishableBatch newPerishabelBatch = new PerishableBatch()
            {
                PerishableBatchID = 4,
                PerishableItemTypeID = "Fruits",
                PerishableLocationID = 4,
                ItemCount = 10,
                Description = "Data fake 1",
                ExpirationDate = new DateTime(2026, 10, 3),
                DateObtained = new DateTime(2026, 2, 5),
                Weight = 15.6m,
                Fragile = false,
                Active = true,
            };
            const int expectedID = 6;
            int actual = 0;

            // act
            actual = _batchManager.AddPerishableBatch(newPerishabelBatch);

            // assert
            Assert.AreEqual(expectedID, actual);
        }
        /// <summary>
        /// Creator: Former Team Member 
        /// Created: 02/12/2026
        /// Summary: Tests get all batches by type succeeds
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/12/2026
        /// What was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestAddPerishableBatchThrowsApplicationExceptionWithInvalidTypeID()
        {
            // arrange
            PerishableBatch newPerishabelBatch = new PerishableBatch()
            {
                PerishableBatchID = 4,
                PerishableItemTypeID = "failed",
                PerishableLocationID = 4,
                ItemCount = 10,
                Description = "Data fake 1",
                ExpirationDate = new DateTime(2026, 10, 3),
                DateObtained = new DateTime(2026, 2, 5),
                Weight = 15.6m,
                Fragile = false,
                Active = true,
            }; ;
            int actual = 0;

            // act
            actual = _batchManager.AddPerishableBatch(newPerishabelBatch);

            // assert
            // do nothing
        }
        /// <summary>
        /// Creator: Former Team Member 
        /// Created: 02/12/2026
        /// Summary: Tests get all batches by type succeeds
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/12/2026
        /// What was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestAddPerishableBatchThrowsApplicationExceptionWithInvalidLocationID()
        {
            // arrange
            PerishableBatch newPerishabelBatch = new PerishableBatch()
            {
                PerishableBatchID = 4,
                PerishableItemTypeID = "Fruits",
                PerishableLocationID = 999,
                ItemCount = 10,
                Description = "Data fake 1",
                ExpirationDate = new DateTime(2026, 10, 3),
                DateObtained = new DateTime(2026, 2, 5),
                Weight = 15.6m,
                Fragile = false,
                Active = true,
            }; ;
            int actual = 0;

            // act
            actual = _batchManager.AddPerishableBatch(newPerishabelBatch);

            // assert
            // do nothing
        }
        /// <summary>
        /// Creator: Former Team Member 
        /// Created: 02/12/2026
        /// Summary: Tests get all batches by type succeeds
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/12/2026
        /// What was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void TestEditPerishableBatchReturnsTrueWithValidInput()
        {
            // arrange
            PerishableBatch newPerishabelBatch = new PerishableBatch()
            {
                PerishableBatchID = 3,
                PerishableItemTypeID = "Dairy",
                PerishableLocationID = 4,
                ItemCount = 35,
                Description = "Updated Data",
                ExpirationDate = new DateTime(2026, 10, 3),
                DateObtained = new DateTime(2026, 2, 5),
                Weight = 1m,
                Fragile = false,
                Active = true,
            };
            const bool expected = true;
            bool actual = false;

            // act
            actual = _batchManager.EditPerishableBatch(newPerishabelBatch);

            // assert
            Assert.AreEqual(expected, actual);
        }
        /// <summary>
        /// Creator: Former Team Member 
        /// Created: 02/12/2026
        /// Summary: Tests get all batches by type succeeds
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/12/2026
        /// What was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestEditPerishableBatchThrowsApplicationExceptionWithInvalidTypeID()
        {
            // arrange
            PerishableBatch newPerishabelBatch = new PerishableBatch()
            {
                PerishableBatchID = 3,
                PerishableItemTypeID = "fails",
                PerishableLocationID = 4,
                ItemCount = 35,
                Description = "Updated Data",
                ExpirationDate = new DateTime(2026, 10, 3),
                DateObtained = new DateTime(2026, 2, 5),
                Weight = 1m,
                Fragile = false,
                Active = true,
            };
            bool actual = false;

            // act
            actual = _batchManager.EditPerishableBatch(newPerishabelBatch);

            // assert
            //do nothing
        }
        /// <summary>
        /// Creator: Former Team Member 
        /// Created: 02/12/2026
        /// Summary: Tests get all batches by type succeeds
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/12/2026
        /// What was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestEditPerishableBatchThrowsApplicationExceptionWithInvalidLocationID()
        {
            // arrange
            PerishableBatch newPerishabelBatch = new PerishableBatch()
            {
                PerishableBatchID = 3,
                PerishableItemTypeID = "Fruits",
                PerishableLocationID = 999,
                ItemCount = 35,
                Description = "Updated Data",
                ExpirationDate = new DateTime(2026, 10, 3),
                DateObtained = new DateTime(2026, 2, 5),
                Weight = 1m,
                Fragile = false,
                Active = true,
            };
            bool actual = false;

            // act
            actual = _batchManager.EditPerishableBatch(newPerishabelBatch);

            // assert
            //do nothing
        }
        /// <summary>
        /// Creator: Former Team Member 
        /// Created: 02/12/2026
        /// Summary: Tests get all batches by type succeeds
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/12/2026
        /// What was Changed: Initial Creation
        /// </summary>
        [TestMethod]
        public void TestGetPerishableItemTypesReturnList()
        {
            // arrange
            const string expectedType1 = "Fruits";
            const string expectedType2 = "Veggies";
            List<string> actual = null;

            // act
            actual = _batchManager.GetPerishableItemTypeIDs();

            // assert
            Assert.AreEqual(expectedType1, actual[0]);
            Assert.AreEqual(expectedType2, actual[1]);
        }

        [TestMethod]
        public void TestDeactivatePerishableBatchReturnsTrueWithValidID()
        {
            // arrange
            const int perishableBatchID = 1;
            const bool expected = true;
            bool actual = false;

            // act
            actual = _batchManager.DeactivatePerishableBatch(perishableBatchID);

            // assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestDeactivatePerishableBatchThrowsApplicationExceptionWithInvalidID()
        {
            const int perishableBatchID = 999;
            bool actual = false;

            actual = _batchManager.DeactivatePerishableBatch(perishableBatchID);

        }

        [TestMethod]
        public void TestReactivatePerishableBatchReturnsTrueWithValidID()
        {
            // arrange
            const int perishableBatchID = 1;
            const bool expected = true;
            bool actual = false;

            // act
            // We first deactivate so it is in a valid state to be reactivated
            _batchManager.DeactivatePerishableBatch(perishableBatchID);
            actual = _batchManager.ReactivatePerishableBatch(perishableBatchID);

            // assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestReactivatePerishableBatchThrowsApplicationExceptionWithInvalidID()
        {
            const int perishableBatchID = 999;
            bool actual = false;

            actual = _batchManager.ReactivatePerishableBatch(perishableBatchID);
        }
    }
}