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
                if (course.CourseName == null || course.CourseName == "")
                {
                    throw new ArgumentException("The course must have a name.");
                }
                if (course.CourseCategory == null || course.CourseCategory == "")
                {
                    throw new ArgumentException("The course must have a category.");
                }
                if (course.CourseDescription == null || course.CourseDescription == "")
                {
                    throw new ArgumentException("The course must have a description.");
                }
                if (course.CourseSyllabus == null || course.CourseSyllabus == "")
                {
                    throw new ArgumentException("The course must have a syllabus.");
                }
                if (course.CourseCredits < 0)
                {
                    throw new ArgumentException("The course must have 0 or more credits.");
                }
                // course credits can = 0
                // created at, updated at, active

                // try adding new course via _courseAccessor
                if (1 == _courseAccessor.InsertCourse(course))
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
                if (courses.Count == 0)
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
        /// Created: 2026-02-21
        /// Summary: A method to get list of courses filtered by designated category
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-21
        /// What Was Changed: Initial Creation
        public List<Course> FilterCourses(string serviceProviderID = null,
                                        string courseName = null,
                                        string courseCategory = null,
                                        string searchText = null)
        {
            List<Course> filteredCourses = new List<Course>();
            try
            {
                filteredCourses = _courseAccessor.FilterCourses(serviceProviderID, courseName, courseCategory, searchText);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Data not available\n\n" + ex.Message);
            }

            return filteredCourses;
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


        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-17
        /// Summary: A method that update's a course by it's ID and returns that course
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-17
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool UpdateCourseByID(Course oldCourse, Course newCourse)
        {
            bool result = false;
            try
            {
                result = (1 == _courseAccessor.UpdateCourseByID(oldCourse, newCourse));
                if (!result)
                {
                    throw new ApplicationException("Unable to update course " + oldCourse.CourseID
                                    + ": " + oldCourse.CourseName);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Data not available", ex);
            }
            return result;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-19
        /// Summary: A method to deactivate a course by ID
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-20
        /// What Was Changed: check for nonzero course ID
        /// </summary>
        public bool DeactivateCourseByID(int courseID)
        {
            bool result = false;

            if (courseID != 0)
            {
                try
                {
                    result = (1 == _courseAccessor.DeactivateCourseByID(courseID));
                }
                catch (Exception)
                {

                    throw new ApplicationException("Unable to deactivate course");
                }
            }

            return result;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-22
        /// Summary: reactivates a deactive course
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-20
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool ReactivateCourseByID(int courseID)
        {
            bool result = false;

            if (courseID != 0)
            {
                try
                {
                    result = (1 == _courseAccessor.ReactivateCourseByID(courseID));
                }
                catch (Exception)
                {

                    throw new ApplicationException("Unable to reactivate course");
                }
            }

            return result;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-21
        /// Summary: returns list of active courses
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-21
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Course> GetAllActiveCourses()
        {
            List<Course> courses = new List<Course>();

            try
            {
                courses = _courseAccessor.GetAllActiveCourses();
                if (courses.Count == 0)
                {
                    throw new ApplicationException("There are no active courses");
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
        /// Created: 2026-03-10
        /// Summary: returns a view model list of active courses
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-10
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<CourseVM> GetAllActiveCoursesVM()
        {
            List<CourseVM> courses = new List<CourseVM>();

            try
            {
                courses = _courseAccessor.GetAllActiveCoursesViewModel();
                if (courses.Count == 0)
                {
                    throw new ApplicationException("There are no active courses");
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
        /// Created: 2026-03-12
        /// Summary: A method that returns a single course's view model
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-12
        /// What Was Changed: Initial Creation
        /// </summary>
        public CourseVM GetCourseVMByID(int courseID)
        {
            CourseVM course = null;
            try
            {
                course = _courseAccessor.GetCourseVMByID(courseID);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Data not available\n\n" + ex.Message);
            }
            return course;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-04-03
        /// Summary: returns a view model list of all courses active and inactive
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-04-02
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<CourseVM> GetAllCoursesVM()
        {
            List<CourseVM> courses = new List<CourseVM>();

            try
            {
                courses = _courseAccessor.GetAllCoursesVM();
                if (courses.Count == 0)
                {
                    throw new ApplicationException("There are no courses");
                }
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Data not available", ex);
            }

            return courses;
        }

    }
}