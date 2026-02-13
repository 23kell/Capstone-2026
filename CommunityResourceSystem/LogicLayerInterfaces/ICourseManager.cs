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
        /// Created: 2026-01-26
        /// Summary: A method that returns a single course's details by its ID
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added Comments
        /// </summary>
        /// <param name="courseID"></param>
        /// <returns></returns>
        public Course GetCourseByID(int courseID);
    }
}
