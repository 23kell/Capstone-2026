using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessFakes;
using DataDomain;
using LogicLayer;

namespace LogicLayerTests
{
    ///<summary>
    /// Creator: Ryan VandenBerg
    /// Created: 02/08/2026
    /// Summary: This class contains unit tests for the SponsorManager class.
    /// Last updated by: Ryan VandenBerg
    /// Last updated: 02/08/2026
    /// Changes: SponsorManagerTests Initial Creation.
    /// </summary>
    [TestClass]
    public sealed class SponsorManagerTests
    {
        private SponsorManager _sponsors = null;
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/08/2026
        /// Summary: This method initializes test dependencies before any test is 
        ///          executed and Configures the SponsorManager with a fake sponsor accessor.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/08/2026
        /// Changes: TestSetup Initial Creation.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _sponsors = new SponsorManager(new SponsorAccessorFake());
        }
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/08/2026
        /// Summary: This method tests that all sponsors get returned.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/08/2026
        /// Changes: TestGetAllSponsors Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetAllSponsors()
        {
            const int expectedResult = 2;
            int actualResult = _sponsors.GetAllSponsors().Count;
            Assert.AreEqual(expectedResult, actualResult);
            
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/13/2026
        /// Summary: This method tests that a specified sponsor get returned.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/13/2026
        /// Changes: TestGetSponsorByID Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestGetSponsorByID()
        {
            const string sponsorid = "10101010-1010-1010-1010-101010101010";
            const string expectedResult = "10101010-1010-1010-1010-101010101010";
            string actualResult = _sponsors.GetSponsorByID(sponsorid).SponsorID;
            Assert.AreEqual(expectedResult, actualResult);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/13/2026
        /// Summary: This method tests that the system throws an error if the SponsorID is null.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/13/2026
        /// Changes: TestThrowExeptionIfSponsorIDIsNull Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestThrowExeptionIfSponsorIDIsNull()
        {
            const string sponsorid = null;
            const string expectedResult = "10101010-1010-1010-1010-101010101010";
            string actualResult = _sponsors.GetSponsorByID(sponsorid).SponsorID;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/13/2026
        /// Summary: This method tests that the system throws an error if the SponsorID doesn't exist.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/13/2026
        /// Changes: TestThrowExeptionIfSponsorIDIsIncorrect Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestThrowExeptionIfSponsorIDIsIncorrect()
        {
            const string sponsorid = "20292029-2920-2029-2920-202920292029";
            const string expectedResult = "10101010-1010-1010-1010-101010101010";
            string actualResult = _sponsors.GetSponsorByID(sponsorid).SponsorID;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/05/2026
        /// Summary: This method tests that a sponsor can be successfully activated.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/05/2026
        /// Changes: TestActivateSponsor Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestActivateSponsor()
        {
            // Arrange
            const string sponsorID = "98989898-9898-9898-9898-989898989898"; // Inactive sponsor

            // Act
            _sponsors.ActivateSponsor(sponsorID);
            Sponsor activatedSponsor = _sponsors.GetSponsorByID(sponsorID);

            // Assert
            Assert.IsTrue(activatedSponsor.Active);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/05/2026
        /// Summary: This method tests that activating an already active sponsor throws an exception.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/05/2026
        /// Changes: TestActivateSponsorAlreadyActive Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestActivateSponsorAlreadyActive()
        {
            // Arrange
            const string sponsorID = "10101010-1010-1010-1010-101010101010"; // Already active

            // Act
            _sponsors.ActivateSponsor(sponsorID);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/05/2026
        /// Summary: This method tests that a sponsor can be successfully deactivated.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/05/2026
        /// Changes: TestDeactivateSponsor Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestDeactivateSponsor()
        {
            // Arrange
            const string sponsorID = "10101010-1010-1010-1010-101010101010"; // Active sponsor

            // Act
            _sponsors.DeactivateSponsor(sponsorID);
            Sponsor deactivatedSponsor = _sponsors.GetSponsorByID(sponsorID);

            // Assert
            Assert.IsFalse(deactivatedSponsor.Active);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/05/2026
        /// Summary: This method tests that deactivating an already inactive sponsor throws an exception.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/05/2026
        /// Changes: TestDeactivateSponsorAlreadyInactive Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void TestDeactivateSponsorAlreadyInactive()
        {
            // Arrange
            const string sponsorID = "98989898-9898-9898-9898-989898989898"; // Already inactive

            // Act
            _sponsors.DeactivateSponsor(sponsorID);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/05/2026
        /// Summary: This method tests that a new sponsor can be successfully created.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/05/2026
        /// Changes: TestCreateSponsor Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestCreateSponsor()
        {
            // Arrange
            Sponsor newSponsor = new Sponsor()
            {
                UserID = "33333333-3333-3333-3333-333333333333",
                Name = "Test Foundation",
                ContactPerson = "Test Person",
                ContactEmail = "test@test.com",
                ContactPhone = "5555555555",
                Description = "Test Description",
                Notes = "Test Notes"
            };

            // Act
            Sponsor createdSponsor = _sponsors.CreateSponsor(newSponsor);

            // Assert
            Assert.IsNotNull(createdSponsor);
            Assert.IsNotNull(createdSponsor.SponsorID);
            Assert.AreEqual("Test Foundation", createdSponsor.Name);
            Assert.IsTrue(createdSponsor.Active);
            Assert.AreEqual(3, _sponsors.GetAllSponsors().Count);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/05/2026
        /// Summary: This method tests that creating a null sponsor throws an exception.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/05/2026
        /// Changes: TestCreateSponsorWithNull Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestCreateSponsorWithNull()
        {
            // Act
            _sponsors.CreateSponsor(null);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/05/2026
        /// Summary: This method tests that a sponsor can be successfully updated.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/05/2026
        /// Changes: TestUpdateSponsor Initial Creation.
        /// </summary>
        [TestMethod]
        public void TestUpdateSponsor()
        {
            // Arrange
            Sponsor oldSponsor = _sponsors.GetSponsorByID("10101010-1010-1010-1010-101010101010");
            Sponsor newSponsor = new Sponsor()
            {
                SponsorID = oldSponsor.SponsorID,
                UserID = oldSponsor.UserID,
                Name = "Updated Foundation",
                Active = oldSponsor.Active,
                ContactPerson = "Updated Person",
                ContactEmail = "updated@test.com",
                ContactPhone = "9999999999",
                Description = "Updated Description",
                Notes = "Updated Notes"
            };

            // Act
            Sponsor updatedSponsor = _sponsors.UpdateSponsor(oldSponsor, newSponsor);

            // Assert
            Assert.IsNotNull(updatedSponsor);
            Assert.AreEqual("Updated Foundation", updatedSponsor.Name);
            Assert.AreEqual("Updated Person", updatedSponsor.ContactPerson);
            Assert.AreEqual("updated@test.com", updatedSponsor.ContactEmail);
            Assert.AreEqual("9999999999", updatedSponsor.ContactPhone);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/05/2026
        /// Summary: This method tests that updating with null old sponsor throws an exception.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/05/2026
        /// Changes: TestUpdateSponsorWithNullOldSponsor Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestUpdateSponsorWithNullOldSponsor()
        {
            // Arrange
            Sponsor newSponsor = new Sponsor()
            {
                SponsorID = "10101010-1010-1010-1010-101010101010",
                Name = "Updated Foundation"
            };

            // Act
            _sponsors.UpdateSponsor(null, newSponsor);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/05/2026
        /// Summary: This method tests that updating with null new sponsor throws an exception.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/05/2026
        /// Changes: TestUpdateSponsorWithNullNewSponsor Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestUpdateSponsorWithNullNewSponsor()
        {
            // Arrange
            Sponsor oldSponsor = _sponsors.GetSponsorByID("10101010-1010-1010-1010-101010101010");

            // Act
            _sponsors.UpdateSponsor(oldSponsor, null);
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/05/2026
        /// Summary: This method tests that updating with mismatched sponsor data throws an exception (concurrency check).
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/05/2026
        /// Changes: TestUpdateSponsorWithMismatchedData Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void TestUpdateSponsorWithMismatchedData()
        {
            Sponsor oldSponsor = new Sponsor()
            {
                SponsorID = "10101010-1010-1010-1010-101010101010",
                UserID = "11111111-1111-1111-1111-111111111111",
                Name = "Wrong Name",
                Active = true,
                ContactPerson = "John Smith",
                ContactEmail = "jsmith@fakemail.com",
                ContactPhone = "1111111110"
            };

            Sponsor newSponsor = new Sponsor()
            {
                SponsorID = "10101010-1010-1010-1010-101010101010",
                UserID = "11111111-1111-1111-1111-111111111111",
                Name = "Updated Foundation",
                Active = true,
                ContactPerson = "Updated Person",
                ContactEmail = "updated@test.com",
                ContactPhone = "9999999999"
            };

            _sponsors.UpdateSponsor(oldSponsor, newSponsor);
        }
    }
}
