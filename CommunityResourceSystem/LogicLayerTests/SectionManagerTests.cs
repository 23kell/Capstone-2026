using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerTests
{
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
                    CourseId = "",
                    SectionSummary = "summary",
                    SectionDetails = "details"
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
            /// Last Updated: 02/06/2026
            /// What Was Changed: fixed the course id to match the expected format in the validation logic.
            /// </Summary>
            /// </summary>
            [TestMethod]
            public void Validate_AllFieldsPresent_ReturnsNoErrors()
            {
                FakeSectionAccessor accessor = new FakeSectionAccessor();
                SectionManager manager = new SectionManager(accessor);

                SectionRequest request = new SectionRequest
                {
                    CourseId = "Nvar-Course1",
                    SectionSummary = "short summary",
                    SectionDetails = "long details"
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
                    CourseId = "",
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
                    CourseId = "Nvar-Course1",
                    SectionSummary = "summary",
                    SectionDetails = "details"
                };

                string[] errors = manager.CreateSection(request);

                Assert.AreEqual(0, errors.Length);
            }
        }
    }
}
