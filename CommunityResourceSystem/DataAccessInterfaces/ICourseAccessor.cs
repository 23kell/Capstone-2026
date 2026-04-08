using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Cameron Bredberg
    /// Created: 2026-01-26
    /// Summary: Interfaces to access the database for course related needs
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 2026-02-12
    /// What Was Changed: Added Comments
    /// </summary>
    public interface ICourseAccessor
    {
        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: Inserts a new course into the database
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added Comments
        /// </summary>
        /// <param name="course"></param>
        /// <returns></returns>
        int InsertCourse(Course course);

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: gets and returns all of the courses from the database
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added Comments
        /// </summary>
        /// <returns></returns>
        List<Course> GetAllCourses();

        /// <summary>
        /// Created: 2026-02-22
        /// Summary: get list of active courses
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
        /// What Was Changed: Initial Creation
        /// </summary>
        List<Course> GetAllActiveCourses();

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-21
        /// Summary: filter's course list by a specifies input
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-21
        /// What Was Changed: Initial Creation
        /// </summary>
        List<Course> FilterCourses(string serviceProviderID = null,
                                   string courseName = null,
                                   string courseCategory = null,
                                   string searchText = null);


        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: Uses the unique course ID to search 
        ///     the database and return that course's details
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added Comments
        /// </summary>
        Course GetCourseByID(int id);

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-12
        /// Summary: Uses the unique course ID to search 
        ///     the database and return that course's view model details
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-12
        /// What Was Changed: Added Comments
        /// </summary>
        CourseVM GetCourseVMByID(int id);

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-17
        /// Summary: Uses the unique course ID to update a course's details
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-17
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="oldCOurse"></param>
        /// <param name="newCourse"></param>
        /// <returns></returns>
        int UpdateCourseByID(Course oldCourse, Course newCourse);

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-19
        /// Summary: gets and returns all of the courses for a user's id
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-19
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        List<Course> GetCourseListByUserID(int userId);

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-20
        /// Summary: deactivates a course by the course's id
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-20
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        int DeactivateCourseByID(int id);

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-21
        /// Summary: reactivates a course by the course's id
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-21
        /// What Was Changed: Initial Creation
        /// </summary>
        int ReactivateCourseByID(int id);

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-10
        /// Summary: returns a view model list of all courses active and inactive
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-04-03
        /// What Was Changed: Updated stored procedure name
        /// </summary>
        public List<CourseVM> GetAllCoursesVM();

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-22
        /// Summary: returns a view model list of courses which includes organization name
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
        /// </summary>
        public List<CourseVM> GetAllActiveCoursesViewModel();
    }
}