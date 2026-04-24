
using DataAccessFakes;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayer;
using DataDomain;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Cameron Bredberg
    /// Created: 2026-01-26
    /// Summary: This class contains the test for the course logic layer
    /// Last Updated By: Emilia Keller
    /// Last Updated: 2026-04-01
    /// What Was Changed: Added more tests for filters.
    /// </summary>
    [TestClass()]
    public class CourseManagerTests
    {
        public ICourseManager _courseManager = null;

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: The test set up for the logic layer tests using the course data accessor fakes
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added comments
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _courseManager = new CourseManager(new CourseAccessorFake());
        }

        [TestMethod()]
        public void AddNewCourseReturnsTrueForGoodCourse()
        {
            // arrange: set up conditions and say what expect to happen
            const bool expectedResult = true;
            bool actualResult = false;

            const int courseID = 100;
            const string serviceProviderID = "6";
            const string courseName = "Spelling 101";
            const string courseCategory = "English";
            const int courseCredits = 4;
            const string courseDescription = "Spelling Description";
            const string courseSyllabus = "Spelling Syllabus";
            DateTime createdAt = DateTime.Now;
            DateTime updatedAt = DateTime.Now;
            const bool active = true;

            Course course = new Course();
            course.CourseID = courseID;
            course.ServiceProviderID = serviceProviderID;
            course.CourseName = courseName;
            course.CourseCategory = courseCategory;
            course.CourseCredits = courseCredits;
            course.CourseDescription = courseDescription;
            course.CourseSyllabus = courseSyllabus;
            course.CreatedAt = createdAt;
            course.UpdatedAt = updatedAt;
            course.Active = active;

            //act
            actualResult = _courseManager.AddNewCourse(course);

            //assert red, green, refactor. 
            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestMethod()]
        [ExpectedException(typeof(ArgumentException))]
        
        public void AddNewCourseThrowsExceptionForNegativeCredits()
        {
            // arrange: set up conditions and say what expect to happen
            const bool expectedResult = false;
            bool actualResult = false;

            const int courseID = 100;
            const string serviceProviderID = "6";
            const string courseName = "Spelling 101";
            const string courseCategory = "English";
            const int courseCredits = -1;
            const string courseDescription = "Spelling Description";
            const string courseSyllabus = "Spelling Syllabus";
            DateTime createdAt = DateTime.Now;
            DateTime updatedAt = DateTime.Now;
            const bool active = true;

            Course course = new Course();
            course.CourseID = courseID;
            course.ServiceProviderID = serviceProviderID;
            course.CourseName = courseName;
            course.CourseCategory = courseCategory;
            course.CourseCredits = courseCredits;
            course.CourseDescription = courseDescription;
            course.CourseSyllabus = courseSyllabus;
            course.CreatedAt = createdAt;
            course.UpdatedAt = updatedAt;
            course.Active = active;

            //act
            actualResult = _courseManager.AddNewCourse(course);

            // exeption
        }

        [TestMethod()]
        [ExpectedException(typeof(ArgumentException))]
        public void AddNewCourseEmptyFields()
        {
            // arrange: set up conditions and say what expect to happen
            Course course = new Course();

            // act
            _courseManager.AddNewCourse(course);
            //assert throws an exception

        }

        [TestMethod()]
        public void GetCourseByCourseIDReturnsOneCourse()
        {
            const int expectedCourseID = 1;

            Course course = _courseManager.GetCourseByID(1);

            Assert.AreEqual(expectedCourseID, course.CourseID);
        }

        [TestMethod()]
        public void GetAllCoursesReturnsListNotEmpty()
        {
            List<Course> courses = null;
            courses = _courseManager.GetAllCourses();
            Assert.IsNotNull(courses);
        }

        [TestMethod()]
        public void UpdateCourseByIDSucceeds()
        {
            const bool expectedResult = true;
            bool actualResult = false;
            Course oldCourse = _courseManager.GetCourseByID(1);
            Course newCourse = new Course
            {
                CourseID = 1,
                ServiceProviderID = "33",
                CourseName = "Jobbing 101",
                CourseCategory = "Employment",
                CourseCredits = 1,
                CourseDescription = "Employment Description",
                CourseSyllabus = "Employment Syllabus",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Active = true
            };
            actualResult = _courseManager.UpdateCourseByID(oldCourse, newCourse);

            Assert.AreEqual(expectedResult, actualResult);
        }

        [TestMethod()]
        [ExpectedException(typeof(ApplicationException))]
        public void UpdateCourseByIDFailsIfIDsNotMatch()
        {
            Course oldCourse = _courseManager.GetCourseByID(1);
            Course newCourse = new Course
            {
                CourseID = 200,
                ServiceProviderID = "33",
                CourseName = "Jobbing 101",
                CourseCategory = "Employment",
                CourseCredits = 1,
                CourseDescription = "Employment Description",
                CourseSyllabus = "Employment Syllabus",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Active = true
            };
            _courseManager.UpdateCourseByID(oldCourse, newCourse);
        }

        [TestMethod()]
        public void DeactivateAnActiveCourseReturnsTrue()
        {
            // arrange
            const bool expectedValue = true;
            bool actualValue = false;
            Course activeCourse = _courseManager.GetCourseByID(1); // active course

            // act
            actualValue = _courseManager.DeactivateCourseByID(activeCourse.CourseID);

            // assert
            Assert.AreEqual(expectedValue, actualValue);
        }

        [TestMethod()]
        public void DeactivateAnActiveCourseReturnsFalseonDeactivatedCourse()
        {
            Course activeCourse = _courseManager.GetCourseByID(3); // deactive course

            Assert.IsFalse(_courseManager.DeactivateCourseByID(activeCourse.CourseID));
        }

        [TestMethod()]
        public void DeactivateAnActiveCourseReturnsFalseWithNoCourseID()
        {
            Course course = new Course();

            Assert.IsFalse(_courseManager.DeactivateCourseByID(course.CourseID));
        }


        [TestMethod()]
        public void ReactivateAnActiveCourseReturnsTrue()
        {
            // arrange
            const bool expectedValue = true;
            bool actualValue = false;
            Course activeCourse = _courseManager.GetCourseByID(3); // deactive course

            // act
            actualValue = _courseManager.ReactivateCourseByID(activeCourse.CourseID);

            // assert
            Assert.AreEqual(expectedValue, actualValue);
        }

        [TestMethod()]
        public void ReactivateAnActiveCourseReturnsFalseonActivatedCourse()
        {
            Course deactiveCourse = _courseManager.GetCourseByID(1); // active course

            Assert.IsFalse(_courseManager.ReactivateCourseByID(deactiveCourse.CourseID));
        }

        [TestMethod()]
        public void ReactivateAnActiveCourseReturnsFalseWithNoCourseID()
        {
            Course course = new Course();

            Assert.IsFalse(_courseManager.ReactivateCourseByID(course.CourseID));
        }

        [TestMethod()]
        public void FilterCoursesByServiceProviderIDReturnsTrue()
        {
            const int expectedCount = 1;
            int actualCount = 0;

            actualCount = _courseManager.FilterCourses("4").Count();

            Assert.AreEqual(expectedCount, actualCount);
        }

        [TestMethod()]
        public void FilterCoursesByServiceProviderIDReturnsFalse()
        {
            const int expectedCount = 0;
            int actualCount = 0;

            actualCount = _courseManager.FilterCourses("9999").Count();

            Assert.AreEqual(expectedCount, actualCount);
        }

        [TestMethod()]
        public void FilterCoursesByCourseNameReturnsTrue()
        {

            const int expectedCount = 1;
            int actualCount = 0;

            actualCount = _courseManager.FilterCourses(courseName: "Baking 101").Count();

            Assert.AreEqual(expectedCount, actualCount);
        }

        [TestMethod()]
        public void FilterCoursesByCourseNameReturnsFalse()
        {

            const int expectedCount = 0;
            int actualCount = 0;

            actualCount = _courseManager.FilterCourses(courseName: "Inventing rocket bomb defusal surgery").Count();

            Assert.AreEqual(expectedCount, actualCount);
        }

        [TestMethod()]
        public void FilterCoursesByCategoryReturnsTrue()
        {

            const int expectedCount = 1;
            int actualCount = 0;

            actualCount = _courseManager.FilterCourses(courseCategory: "Cooking").Count();

            Assert.AreEqual(expectedCount, actualCount);
        }

        [TestMethod()]
        public void FilterCoursesByCategoryReturnsFalse()
        {

            const int expectedCount = 0;
            int actualCount = 0;

            actualCount = _courseManager.FilterCourses(courseCategory: "Underwater Basketweaving").Count();

            Assert.AreEqual(expectedCount, actualCount);
        }

        [TestMethod()]
        public void SearchCoursesForKeyWordReturnsAccurateCount()
        {
            const int expectedCount = 1;
            int actualCount = 0;

            actualCount = _courseManager.FilterCourses(searchText: "operator").Count;

            Assert.AreEqual(expectedCount, actualCount);
        }

        [TestMethod()]
        public void SearchCoursesForNonsenseKeyWordReturnsAccurateCount()
        {
            const int expectedCount = 0;
            int actualCount = 0;

            actualCount = _courseManager.FilterCourses(searchText: "ahjdklsfhklasjdhfklhasdlkjfhalksdjhf").Count;

            Assert.AreEqual(expectedCount, actualCount);
        }

        [TestMethod()]
        public void SearchCoursesWithNoKeywordReturnsAllCourses()
        {
            const int expectedCount = 3;
            int actualCount = 0;

            actualCount = _courseManager.FilterCourses().Count;

            Assert.AreEqual(expectedCount, actualCount);
        }

        [TestMethod()]
        public void GetActiveCoursesReturnsAccurateCount()
        {
            const int expectedCount = 2;
            int actualCount = 0;

            actualCount = _courseManager.GetAllActiveCourses().Count();
            Assert.AreEqual(expectedCount, actualCount);
        }

        // get all course VM
        [TestMethod()]
        public void GetCourseVMListReturnsAccurateCount()
        {
            const int expectedCount = 2;
            int actualCount = 0;
            actualCount = _courseManager.GetAllActiveCoursesVM().Count();
            Assert.AreEqual(expectedCount, actualCount);
        }

        // get course VM by id
        [TestMethod()]
        public void GetCourseVMByIDReturnsAccurateCourse()
        {
            const int expectedID = 1;
            int actualID = 0;
            actualID = _courseManager.GetCourseVMByID(expectedID).CourseID;
            Assert.AreEqual(expectedID, actualID);
        }

        [TestMethod()]
        public void GetCoureVMByIDReturnsNullWithBadID()
        {
            Assert.IsNull(_courseManager.GetCourseVMByID(0));
        }



    }


}
