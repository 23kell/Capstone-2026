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
    }
}
