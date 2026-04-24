using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Abraham Kidane
    /// Created: 02/03/2026
    /// Summary: Unit tests for SectionManager validation and create-section behavior using FakeSectionAccessor to avoid database dependencies.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/25/2026
    /// What Was Changed: Added UserCapacity validation tests.
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 04/10/2026
    /// What Was Changed: Added tests for GetSection, DeactivateSection, and FilterAndSortSections. Also added TestSetup
    /// </summary>
    [TestClass]
    public class SectionManagerTests
    {
        ISectionManager _sectionManager;
        List<Course> _courses;

        [TestInitialize]
        public void TestSetup()
        {
            _sectionManager = new SectionManager(new SectionAccessorFake());
            _courses = new CourseManager(new CourseAccessorFake()).GetAllCourses();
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
            SectionAccessorFake accessor = new SectionAccessorFake();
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
            SectionAccessorFake accessor = new SectionAccessorFake();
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
            SectionAccessorFake accessor = new SectionAccessorFake();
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
            SectionAccessorFake accessor = new SectionAccessorFake();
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
            SectionAccessorFake accessor = new SectionAccessorFake();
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
            SectionAccessorFake accessor = new SectionAccessorFake();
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
            SectionAccessorFake accessor = new SectionAccessorFake();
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

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Tests that GetSection returns the correct section with the provided id
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestGetSectionReturnsCorrectSectionWithValidID()
        {
            string expectedId = "Nvar-Sec1";
            string actualId = _sectionManager.GetSection(expectedId).SectionId;
            Assert.AreEqual(expectedId, actualId);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Tests that GetSection throws ArgumentException when no sections match the id
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestGetSectionThrowsArgumentExceptionWithInvalidID()
        {
            string id = "Invalid Id Value";
            SectionRequest actualValue = _sectionManager.GetSection(id);
            // throw error
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Tests that DeactivateSection returns true when given a valid id
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestDeactivateSectionReturnsTrueWithValidId()
        {
            string id = "Nvar-Sec1";
            bool expected = true;
            bool actual = _sectionManager.DeactivateSection(id);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Tests that DeactivateSection returns false when given an invalid id
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestDeactivateSectionReturnsFalseWithInvalidId()
        {
            string id = "Invalid Id Value";
            bool expected = false;
            bool actual = _sectionManager.DeactivateSection(id);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Tests that the course filter works correctly
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestCourseFilterReturnsCorrectFilteredList()
        {
            Course filteredCourse = _courses[0];
            List<SectionRequest> sectionRequests = new List<SectionRequest>()
            {
                new SectionRequest()
                {
                    CourseId = filteredCourse.CourseID
                },
                new SectionRequest()
                {
                    CourseId = filteredCourse.CourseID
                },
                new SectionRequest()
                {
                    CourseId = 999999
                },
                new SectionRequest()
                {
                    CourseId = filteredCourse.CourseID
                },
            };
            int expected = 3;
            int actual = _sectionManager.FilterAndSortSections(sectionRequests, courseFilter: filteredCourse).Count();
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Tests that the search filter returns exact matches in sectionId
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestSearchReturnsListOfExactMatchesInSectionId()
        {
            List<SectionRequest> sectionRequests = new List<SectionRequest>()
            {
                new SectionRequest()
                {
                    SectionId = "Wahoo"
                },
                new SectionRequest()
                {
                    SectionId = "Wa-no"
                },
                new SectionRequest()
                {
                    SectionId = "Not even close"
                },
                new SectionRequest()
                {
                    SectionId = "Waho"
                },
            };
            string searchText = "Wahoo";
            int expected = 1;
            int actual = _sectionManager.FilterAndSortSections(sectionRequests, searchText: searchText).Count();
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Tests that the search filter returns partial matches in sectionId
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestSearchReturnsListOfPartialMatchesInSectionId()
        {
            List<SectionRequest> sectionRequests = new List<SectionRequest>()
            {
                new SectionRequest()
                {
                    SectionId = "Wahoo"
                },
                new SectionRequest()
                {
                    SectionId = "Wa-no"
                },
                new SectionRequest()
                {
                    SectionId = "Not even close"
                },
                new SectionRequest()
                {
                    SectionId = "Waho"
                },
            };
            string searchText = "Wa";
            int expected = 3;
            int actual = _sectionManager.FilterAndSortSections(sectionRequests, searchText: searchText).Count();
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Tests that FilterAndSortSections can return an empty collection when nothing matches filters
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestFilterAndSortSectionsReturnsEmptyListWhenNothingMatches()
        {
            List<SectionRequest> sectionRequests = new List<SectionRequest>()
            {
                new SectionRequest()
                {
                    SectionId = "Wahoo"
                },
                new SectionRequest()
                {
                    SectionId = "Wa-no"
                },
                new SectionRequest()
                {
                    SectionId = "Not even close"
                },
                new SectionRequest()
                {
                    SectionId = "Waho"
                },
            };
            string searchText = "huiyjdgjuilkyutfgkhiktyj";
            int expected = 0;
            int actual = _sectionManager.FilterAndSortSections(sectionRequests, searchText: searchText).Count();
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Tests that FilterAndSortSections searches through details as well as ID at the same time
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestFilterAndSortSectionsMatchesIDAndDetailsCorrectly()
        {
            List<SectionRequest> sectionRequests = new List<SectionRequest>()
            {
                new SectionRequest()
                {
                    SectionId = "Wahoo",
                    SectionDetails = "Details"
                },
                new SectionRequest()
                {
                    SectionId = "Wa-no",
                    SectionDetails = "No"
                },
                new SectionRequest()
                {
                    SectionId = "Not even close",
                    SectionDetails = "Details"
                },
                new SectionRequest()
                {
                    SectionId = "Tails",
                    SectionDetails = "No"
                },
            };
            string searchText = "Tails";
            int expected = 3;
            int actual = _sectionManager.FilterAndSortSections(sectionRequests, searchText: searchText).Count();
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Tests that FilterAndSortSections applies the sorting and searching at the same time
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestFilterAndSortSectionsAppliesSearchingAndSorting()
        {
            List<SectionRequest> sectionRequests = new List<SectionRequest>()
            {
                new SectionRequest()
                {
                    SectionId = "Ba"
                },
                new SectionRequest()
                {
                    SectionId = "Aa"
                },
                new SectionRequest()
                {
                    SectionId = "Not even close"
                },
                new SectionRequest()
                {
                    SectionId = "Ca"
                },
            };
            string searchText = "a";
            int expectedCount = 3;
            string expectedId1 = "Aa";
            string expectedId2 = "Ba";
            string expectedId3 = "Ca";
            List<SectionRequest> actual = _sectionManager.FilterAndSortSections(sectionRequests, searchText: searchText, sortAscending: true);
            Assert.AreEqual(expectedCount, actual.Count());
            Assert.AreEqual(expectedId1, actual[0].SectionId);
            Assert.AreEqual(expectedId2, actual[1].SectionId);
            Assert.AreEqual(expectedId3, actual[2].SectionId);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Tests that FilterAndSortSections applies the sorting and searching at the same time in details
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestFilterAndSortSectionsAppliesSearchingAndSortingInSectionDetails ()
        {
            List<SectionRequest> sectionRequests = new List<SectionRequest>()
            {
                new SectionRequest()
                {
                    SectionId = "2",
                    SectionDetails = "Ba"
                },
                new SectionRequest()
                {
                    SectionId = "1",
                    SectionDetails = "Aa"
                },
                new SectionRequest()
                {
                    SectionId = "3",
                    SectionDetails = "Not even close"
                },
                new SectionRequest()
                {
                    SectionId = "4",
                    SectionDetails = "Ca"
                },
            };
            string searchText = "a";
            int expectedCount = 3;
            string expectedId1 = "Aa";
            string expectedId2 = "Ba";
            string expectedId3 = "Ca";
            List<SectionRequest> actual = _sectionManager.FilterAndSortSections(sectionRequests, searchText: searchText, sortAscending: true);
            Assert.AreEqual(expectedCount, actual.Count());
            Assert.AreEqual(expectedId1, actual[0].SectionDetails);
            Assert.AreEqual(expectedId2, actual[1].SectionDetails);
            Assert.AreEqual(expectedId3, actual[2].SectionDetails);
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Tests that FilterAndSortSections applies the sorting, searching, and filtering at the same time
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestFilterAndSortSectionsAppliesSearchAndFilterAndSorting()
        {
            Course filteredCourse = _courses[0];
            List<SectionRequest> sectionRequests = new List<SectionRequest>()
            {
                new SectionRequest()
                {
                    SectionId = "Ba",
                    CourseId = _courses[0].CourseID
                },
                new SectionRequest()
                {
                    SectionId = "Aa",
                    CourseId = _courses[0].CourseID
                },
                new SectionRequest()
                {
                    SectionId = "Not even close",
                    CourseId = _courses[0].CourseID
                },
                new SectionRequest()
                {
                    SectionId = "Ca",
                    CourseId = 999
                },
            };
            string searchText = "a";
            int expectedCount = 2;
            string expectedId1 = "Aa";
            string expectedId2 = "Ba";
            List<SectionRequest> actual = _sectionManager.FilterAndSortSections(sectionRequests, searchText: searchText, courseFilter: filteredCourse, sortAscending: true);
            Assert.AreEqual(expectedId1, actual[0].SectionId);
            Assert.AreEqual(expectedId2, actual[1].SectionId);
            Assert.AreEqual(expectedCount, actual.Count());
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Tests that FilterAndSortSections can sort in descending order
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        [TestMethod]
        public void TestFilterAndSortSectionsCanSortDescending()
        {
            List<SectionRequest> sectionRequests = new List<SectionRequest>()
            {
                new SectionRequest()
                {
                    SectionId = "Ba"
                },
                new SectionRequest()
                {
                    SectionId = "Aa"
                },
                new SectionRequest()
                {
                    SectionId = "Not even close"
                },
                new SectionRequest()
                {
                    SectionId = "Ca"
                },
            };
            string searchText = "a";
            int expectedCount = 3;
            string expectedId1 = "Ca";
            string expectedId2 = "Ba";
            string expectedId3 = "Aa";
            List<SectionRequest> actual = _sectionManager.FilterAndSortSections(sectionRequests, searchText: searchText, sortAscending: false);
            Assert.AreEqual(expectedCount, actual.Count());
            Assert.AreEqual(expectedId1, actual[0].SectionId);
            Assert.AreEqual(expectedId2, actual[1].SectionId);
            Assert.AreEqual(expectedId3, actual[2].SectionId);
        }
    }
}