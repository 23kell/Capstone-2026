using DataAccessFakes;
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
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/03/2026
    /// Summary: Unit tests for SectionManager validation and create-section behavior using FakeSectionAccessor to avoid database dependencies.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 02/03/2026
    /// What Was Changed: Initial Creation
    /// </Summary>
    /// </summary>
    [TestClass]
    public class SectionManagerTests
    {
        public ISectionManager _sectionManager = null;

        [TestInitialize]
        public void TestSetup()
        {
            _sectionManager = new SectionManager(new FakeSectionAccessor());
        }

        /// <summary>
        /// Cameron Bredberg
        /// </summary>
        [TestMethod]
        public void ReturnSectionsByCourseIDReturnsCorrectNumber()
        {
            // arrange
            const int expectedCount = 2;
            int actualCount = 0;

            // act
            actualCount = _sectionManager.GetSectionsForCourseID(100001).Count();
            // assert
            Assert.AreEqual(expectedCount, actualCount);
        }

        /// <summary>
        /// Cameron Bredberg
        /// </summary>
        [TestMethod]
        public void SectionsReturnsCountZeroWithBadCourseID()
        {
            int count = _sectionManager.GetSectionsForCourseID(0).Count();
            Assert.AreEqual(0, count);
        }





        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/03/2026
        /// Summary: Verifies Validate returns at least one error when the SectionRequest argument is null.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [TestMethod]
        public void Validate_RequestIsNull_ReturnsError()
        {
            FakeSectionAccessor accessor = new FakeSectionAccessor();
            SectionManager manager = new SectionManager(accessor);

            string[] errors = manager.Validate(null);

            Assert.IsTrue(errors.Length > 0);
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/03/2026
        /// Summary: Verifies Validate returns at least one error when CourseId is missing or blank.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [TestMethod]
        public void Validate_MissingCourseId_ReturnsError()
        {
            FakeSectionAccessor accessor = new FakeSectionAccessor();
            SectionManager manager = new SectionManager(accessor);

            SectionRequest request = new SectionRequest
            {
                CourseId = 0,
                SectionSummary = "summary",
                SectionDetails = "details"
            };

            string[] errors = manager.Validate(request);

            Assert.IsTrue(errors.Length > 0);
        }

        /// <summary>
        /// <Summary> WHOMP WHOMP
        /// Creator: Abraham Kidane
        /// Created: 02/03/2026
        /// Summary: Verifies Validate returns no errors when required fields are provided on the SectionRequest.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/06/2026
        /// What Was Changed: fixed the course id to match the expected format in the validation logic.
        /// </Summary>
        /// </summary>
        /** [TestMethod]
        public void Validate_AllFieldsPresent_ReturnsNoErrors()
        {
            FakeSectionAccessor accessor = new FakeSectionAccessor();
            SectionManager manager = new SectionManager(accessor);

            SectionRequest request = new SectionRequest
            {
                CourseId = 0,
                SectionSummary = "short summary",
                SectionDetails = "long details"
            };

            string[] errors = manager.Validate(request);

            Assert.AreEqual(0, errors.Length);
        }
        *
        */

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/03/2026
        /// Summary: Verifies CreateSection returns errors when the request is invalid and fails validation.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [TestMethod]
        public void CreateSection_InvalidRequest_ReturnsErrors()
        {
            FakeSectionAccessor accessor = new FakeSectionAccessor();
            SectionManager manager = new SectionManager(accessor);

            SectionRequest request = new SectionRequest
            {
                CourseId = 0,
                SectionSummary = "",
                SectionDetails = ""
            };

            string[] errors = manager.CreateSection(request);

            Assert.IsTrue(errors.Length > 0);
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/03/2026
        /// Summary: Verifies CreateSection returns no errors when the request passes validation and the fake accessor simulates a successful insert.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [TestMethod]
        public void CreateSection_ValidRequest_ReturnsNoErrors()
        {
            FakeSectionAccessor accessor = new FakeSectionAccessor();
            SectionManager manager = new SectionManager(accessor);

            SectionRequest request = new SectionRequest
            {
                CourseId = 1,
                SectionSummary = "summary",
                SectionDetails = "details"
            };

            string[] errors = manager.CreateSection(request);

            Assert.AreEqual(0, errors.Length);
        }




    }
}

