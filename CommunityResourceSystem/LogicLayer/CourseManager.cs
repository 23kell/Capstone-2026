using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Cameron Bredberg
    /// Created: 2026-01-26
    /// Summary: Logic layer to manage courses
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 2026-02-12
    /// What Was Changed: Added Comments
    /// </summary>
    public class CourseManager : ICourseManager
    {
        private ICourseAccessor _courseAccessor;

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: Default constructor
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added Comments
        /// </summary>
        public CourseManager()
        {
            _courseAccessor = new CourseAccessor();
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: COnstructor with dependency injection
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added Comments
        /// </summary>
        /// <param name="courseAccessor"></param>
        public CourseManager(ICourseAccessor courseAccessor)
        {
            _courseAccessor = courseAccessor;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: A method to add a new course
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-09
        /// What Was Changed: Added input validation
        /// </summary>
        public bool AddNewCourse(Course course)
        {
            bool result = false;

            try
            {
                // get service provider id
                // get course id?
                // 

                // validate inputs
                if(course.CourseName == null || course.CourseName == "")
                {
                    throw new ArgumentException("The course must have a name.");
                }
                if(course.CourseCategory == null || course.CourseCategory == "")
                {
                    throw new ArgumentException("The course must have a category.");
                }
                if(course.CourseDescription ==  null || course.CourseDescription == "")
                {
                    throw new ArgumentException("The course must have a description.");
                }
                if(course.CourseSyllabus == null || course.CourseSyllabus == "")
                {
                    throw new ArgumentException("The course must have a syllabus.");
                }
                if(course.CourseCredits < 0)
                {
                    throw new ArgumentException("The course must have 0 or more credits.");
                }
                // course credits can = 0
                // created at, updated at, active

                // try adding new course via _courseAccessor
                if(1 == _courseAccessor.InsertCourse(course))
                {
                    result = true;
                }
            }
            catch (Exception)
            {

                throw;
            }


            return result;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-30
        /// Summary: A method to get list of courses
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-01-30
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Course> GetAllCourses()
        {
            List<Course> courses = new List<Course>();

            try
            {
                courses = _courseAccessor.GetAllCourses();
                if(courses.Count == 0)
                {
                    throw new ApplicationException("Course list is empty");
                }
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Data not available", ex);
            }

            return courses;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-30
        /// Summary: A method to get the details of a course by its ID
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-09
        /// What Was Changed: Initial Creation
        /// </summary>
        public Course GetCourseByID(int courseID)
        {
            Course course = null;
            try
            {
                course = _courseAccessor.GetCourseByID(courseID);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Data not available\n\n" + ex.Message);
            }
            return course;
        }
    }
}
