using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Cameron Bredberg
    /// Created: 2026-01-26
    /// Summary: Fake implementation of all access methods using 
    ///     hard coded data to test the logic layer methods
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 2026-02-12
    /// What Was Changed: Added Comments
    /// </summary>
    public class CourseAccessFake : ICourseAccessor
    {
        private List<Course> _courses;

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: Creates a list of fake courses with test fields
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added Comments
        /// </summary>
        public CourseAccessFake()
        {
            _courses = new List<Course>();

            _courses.Add(new Course()
            {
                CourseID = 1,
                ServiceProviderID = "3",
                CourseName = "Algebra 101",
                CourseCategory = "Math",
                CourseCredits = 3,
                CourseDescription = "Algebra Description",
                CourseSyllabus = "Algebra Syllabus",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Active = true
            });

            _courses.Add(new Course()
            {
                CourseID = 2,
                ServiceProviderID = "4",
                CourseName = "Baking 101",
                CourseCategory = "Cooking",
                CourseCredits = 2,
                CourseDescription = "Baking Description",
                CourseSyllabus = "Baking Syllabus",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Active = true
            });

            _courses.Add(new Course()
            {
                CourseID = 5,
                ServiceProviderID = "6",
                CourseName = "Spelling 101",
                CourseCategory = "English",
                CourseCredits = 4,
                CourseDescription = "Spelling Description",
                CourseSyllabus = "Spelling Syllabus",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Active = true
            });

        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: Fakes the data access method that 
        ///         returns all the courses as a list
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added Comments
        /// </summary>
        /// <returns></returns>
        public List<Course> GetAllCourses()
        {
            List<Course> courses = new List<Course>();
            foreach(Course crs in _courses)
            {
                courses.Add(crs);
            }
            return courses;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: Fakes the method that uses a course ID to 
        ///         search the database and return that course
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added Comments
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Course</returns>
        public Course GetCourseByID(int id)
        {
            Course course = null;
            foreach (Course crs in _courses)
            {
                if (crs.CourseID == id)
                {
                    course = crs;
                }
            }
            return course;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: Fakes the method to insert a new course into the database
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added Comments
        /// </summary>
        /// <param name="course"></param>
        /// <returns>int</returns>
        public int InsertCourse(Course course)
        {
            int result = 0;
            try
            {
                _courses.Add(course);
                result = 1;
            }
            catch (Exception)
            {
                throw;
            }
            return result;
        }

    }
}
