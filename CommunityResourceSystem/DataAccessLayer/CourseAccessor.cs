using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Cameron Bredberg
    /// Created: 2026-01-26
    /// Summary: Data access implementation that interacts with the database
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 2026-02-12
    /// What Was Changed: Added comments
    /// </summary>
    public class CourseAccessor : ICourseAccessor
    {
        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: A method to retrieve a list of courses fromteh database
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Course> GetAllCourses()
        {
            List<Course> courses = new List<Course>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_courses", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Course crs = new Course();

                    crs.CourseID = reader.GetInt32(0);
                    crs.ServiceProviderID = reader.GetString(1);
                    crs.CourseName = reader.GetString(2);
                    crs.CourseCategory = reader.GetString(3);
                    crs.CourseDescription = reader.GetString(4);
                    crs.CourseSyllabus = reader.GetString(5);
                    crs.CourseCredits = reader.GetInt32(6);
                    crs.CreatedAt = reader.GetDateTime(7);
                    crs.UpdatedAt = reader.GetDateTime(8);
                    crs.Active = reader.GetBoolean(9);

                    courses.Add(crs);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return courses;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: A method to add a new course to the database
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-01-26
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertCourse(Course course)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_course", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@ServiceProviderID", SqlDbType.NVarChar, 50);
            cmd.Parameters["@ServiceProviderID"].Value = course.ServiceProviderID;

            cmd.Parameters.Add("@CourseName", SqlDbType.NVarChar, 100);
            cmd.Parameters["@CourseName"].Value = course.CourseName;

            cmd.Parameters.Add("@CourseCategory", SqlDbType.NVarChar, 100);
            cmd.Parameters["@CourseCategory"].Value = course.CourseCategory;

            cmd.Parameters.Add("@CourseCredits", SqlDbType.Int);
            cmd.Parameters["@CourseCredits"].Value = course.CourseCredits;

            cmd.Parameters.Add("@CourseDescription", SqlDbType.NVarChar, 100);
            cmd.Parameters["@CourseDescription"].Value = course.CourseDescription;

            cmd.Parameters.Add("@CourseSyllabus", SqlDbType.Text);
            cmd.Parameters["@CourseSyllabus"].Value = course.CourseSyllabus;

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            // returns identity of the course
            return result;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: A method to search the database for a 
        ///         course id and return that course if found
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-2-12
        /// What Was Changed: Added comments
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Course GetCourseByID(int id)
        {
            Course course = null;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_course_by_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows && reader.Read())
                {
                    course.CourseID = reader.GetInt32(0);
                    course.ServiceProviderID = reader.GetString(1);
                    course.CourseName = reader.GetString(2);
                    course.CourseCategory = reader.GetString(3);
                    course.CourseDescription = reader.GetString(4);
                    course.CourseSyllabus = reader.GetString(5);
                    course.CourseCredits = reader.GetInt32(6);
                    course.CreatedAt = reader.GetDateTime(7);
                    course.UpdatedAt = reader.GetDateTime(8);
                    course.Active = reader.GetBoolean(9);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return course;
        }
    }
}
