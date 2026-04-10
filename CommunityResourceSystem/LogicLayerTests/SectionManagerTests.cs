using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;

namespace LogicLayerTests
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/03/2026
    /// Summary: Unit tests for SectionManager validation and create-section behavior using FakeSectionAccessor to avoid database dependencies.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/25/2026
    /// What Was Changed: Added UserCapacity validation tests.
    /// </Summary>
    /// </summary>
    [TestClass]
    public class SectionManagerTests
    {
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
        /// Created: 03/09/2026
        /// Summary: Verifies Validate returns at least one error when SectionSummary is missing.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/09/2026
        /// What Was Changed: Replaced the old missing CourseId test because Section no longer depends on Course.
        /// </Summary>
        /// </summary>
        [TestMethod]
        public void Validate_MissingSectionSummary_ReturnsError()
        {
            FakeSectionAccessor accessor = new FakeSectionAccessor();
            SectionManager manager = new SectionManager(accessor);

            SectionRequest request = new SectionRequest
            {
                SectionSummary = "",
                SectionDetails = "details"
            };

            string[] errors = manager.Validate(request);

            Assert.IsTrue(errors.Length > 0);
        }


        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/25/2026
        /// Summary: Verifies Validate returns at least one error when UserCapacity is zero or less.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Added UserCapacity validation test.
        /// </Summary>
        /// </summary>
        [TestMethod]
        public void Validate_InvalidUserCapacity_ReturnsError()
        {
            FakeSectionAccessor accessor = new FakeSectionAccessor();
            SectionManager manager = new SectionManager(accessor);

            SectionRequest request = new SectionRequest
            {
                SectionSummary = "summary",
                SectionDetails = "details",
                UserCapacity = 0
            };

            string[] errors = manager.Validate(request);

            Assert.IsTrue(errors.Length > 0);
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/03/2026
        /// Summary: Verifies Validate returns no errors when required fields are provided on the SectionRequest.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/09/2026
        /// What Was Changed: Removed CourseId test input because Section no longer depends on Course.
        /// </Summary>
        /// </summary>
        [TestMethod]
        public void Validate_AllFieldsPresent_ReturnsNoErrors()
        {
            FakeSectionAccessor accessor = new FakeSectionAccessor();
            SectionManager manager = new SectionManager(accessor);

            SectionRequest request = new SectionRequest
            {
                SectionSummary = "short summary",
                SectionDetails = "long details",
                UserCapacity = 30
            };

            string[] errors = manager.Validate(request);

            Assert.AreEqual(0, errors.Length);
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/25/2026
        /// Summary: Verifies Validate returns no errors when UserCapacity is a valid positive number.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Added valid UserCapacity validation test.
        /// </Summary>
        /// </summary>
        [TestMethod]
        public void Validate_ValidUserCapacity_ReturnsNoErrors()
        {
            FakeSectionAccessor accessor = new FakeSectionAccessor();
            SectionManager manager = new SectionManager(accessor);

            SectionRequest request = new SectionRequest
            {
                SectionSummary = "summary",
                SectionDetails = "details",
                UserCapacity = 30
            };

            string[] errors = manager.Validate(request);

            Assert.AreEqual(0, errors.Length);
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/03/2026
        /// Summary: Verifies CreateSection returns errors when the request is invalid and fails validation.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/09/2026
        /// What Was Changed: Removed CourseId test input because Section no longer depends on Course.
        /// </Summary>
        /// </summary>
        [TestMethod]
        public void CreateSection_InvalidRequest_ReturnsErrors()
        {
            FakeSectionAccessor accessor = new FakeSectionAccessor();
            SectionManager manager = new SectionManager(accessor);

            SectionRequest request = new SectionRequest
            {
                SectionSummary = "",
                SectionDetails = "",
                UserCapacity = 0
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
        /// Last Updated: 03/09/2026
        /// What Was Changed: Removed CourseId test input because Section no longer depends on Course.
        /// </Summary>
        /// </summary>
        [TestMethod]
        public void CreateSection_ValidRequest_ReturnsNoErrors()
        {
            FakeSectionAccessor accessor = new FakeSectionAccessor();
            SectionManager manager = new SectionManager(accessor);

            SectionRequest request = new SectionRequest
            {
                SectionSummary = "summary",
                SectionDetails = "details",
                UserCapacity = 30
            };

            string[] errors = manager.CreateSection(request);

            Assert.AreEqual(0, errors.Length);
        }
    }
}