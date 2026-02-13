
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
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 2026-02-12
    /// What Was Changed: Added comments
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
            _courseManager = new CourseManager(new CourseAccessFake());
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
            Assert.IsNotNull( courses );
        }

    }

}
