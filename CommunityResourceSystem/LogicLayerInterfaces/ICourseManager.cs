using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Cameron Bredberg
    /// Created: 2026-01-26
    /// Summary: Interfaces for all course related managing needs
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 2026-02-12
    /// What Was Changed: Added Comments
    /// </summary>
    public interface ICourseManager
    {
        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: A method to add a new course to the list of courses
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added Comments
        /// </summary>
        /// <param name="course"></param>
        /// <returns></returns>
        public bool AddNewCourse(Course course);

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: A method to get all the courses in the database
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added Comments
        /// </summary>
        /// <returns></returns>
        public List<Course> GetAllCourses();

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-22
        /// Summary: returns list of active courses
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Course> GetAllActiveCourses();

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-10
        /// Summary: returns a view model list of active courses
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-10
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<CourseVM> GetAllActiveCoursesVM();


        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-04-03
        /// Summary: returns a view model list of all courses active and inactive
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-04-02
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<CourseVM> GetAllCoursesVM();

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-21
        /// Summary: returns filtered list of courses
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-21
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Course> FilterCourses(string serviceProviderID = null,
                                        string courseName = null,
                                        string courseCategory = null,
                                        string searchText = null);

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: A method that returns a single course's details by its ID
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added Comments
        /// </summary>
        public Course GetCourseByID(int courseID);

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-12
        /// Summary: A method that returns a single course's view model
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-12
        /// What Was Changed: Initial Creation
        /// </summary>
        public CourseVM GetCourseVMByID(int courseID);

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-17
        /// Summary: A method that update's a course by it's ID and returns the course's ID
        ///         Returns 0 if unable to update
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-17
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool UpdateCourseByID(Course oldCourse, Course newCourse);

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-20
        /// Summary: A method that deactivates an active course by id
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-20
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool DeactivateCourseByID(int courseID);

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-21
        /// Summary: A method that reactivates an active course by id
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-21
        /// What Was Changed: Initial Creation
        /// </summary>
        public bool ReactivateCourseByID(int courseID);
    }
}