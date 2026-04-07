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
using System.Net.Http.Headers;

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
        /// Summary: A method to retrieve a list of activeCoursesVM fromteh database
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-17
        /// What Was Changed: Added conn.Close();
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
            finally
            {
                conn.Close();
            }
            return courses;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: A method to add a new course to the database
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 02-17
        /// What Was Changed: Added conn.Close();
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
            finally
            {
                conn.Close();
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
        /// Last Updated: 02-17
        /// What Was Changed: Added conn.Close();
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Course GetCourseByID(int id)
        {
            Course course = new Course();
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_course_by_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@CourseID", SqlDbType.Int);
            cmd.Parameters["@CourseID"].Value = id;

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
            finally
            {
                conn.Close();
            }
            return course;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-17
        /// Summary: Uses the unique course ID to update a course's details
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-17
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateCourseByID(Course oldCourse, Course newCourse)
        {
            int count = 0;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_course_by_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@CourseID", SqlDbType.Int);
            cmd.Parameters["@CourseID"].Value = oldCourse.CourseID;

            cmd.Parameters.Add("@OldServiceProviderID", SqlDbType.NVarChar, 50);
            cmd.Parameters["@OldServiceProviderID"].Value = oldCourse.ServiceProviderID;

            cmd.Parameters.Add("@OldCourseName", SqlDbType.NVarChar, 100);
            cmd.Parameters["@OldCourseName"].Value = oldCourse.CourseName;

            cmd.Parameters.Add("@OldCourseCategory", SqlDbType.NVarChar, 100);
            cmd.Parameters["@OldCourseCategory"].Value = oldCourse.CourseCategory;

            cmd.Parameters.Add("@OldCourseCredits", SqlDbType.Int);
            cmd.Parameters["@OldCourseCredits"].Value = oldCourse.CourseCredits;

            cmd.Parameters.Add("@OldCourseDescription", SqlDbType.NVarChar, 100);
            cmd.Parameters["@OldCourseDescription"].Value = oldCourse.CourseDescription;

            cmd.Parameters.Add("@OldCourseSyllabus", SqlDbType.Text);
            cmd.Parameters["@OldCourseSyllabus"].Value = oldCourse.CourseSyllabus;

            cmd.Parameters.Add("@NewServiceProviderID", SqlDbType.NVarChar, 50);
            cmd.Parameters["@NewServiceProviderID"].Value = newCourse.ServiceProviderID;

            cmd.Parameters.Add("@NewCourseName", SqlDbType.NVarChar, 100);
            cmd.Parameters["@NewCourseName"].Value = newCourse.CourseName;

            cmd.Parameters.Add("@NewCourseCategory", SqlDbType.NVarChar, 100);
            cmd.Parameters["@NewCourseCategory"].Value = newCourse.CourseCategory;

            cmd.Parameters.Add("@NewCourseCredits", SqlDbType.Int);
            cmd.Parameters["@NewCourseCredits"].Value = newCourse.CourseCredits;

            cmd.Parameters.Add("@NewCourseDescription", SqlDbType.NVarChar, 100);
            cmd.Parameters["@NewCourseDescription"].Value = newCourse.CourseDescription;

            cmd.Parameters.Add("@NewCourseSyllabus", SqlDbType.Text);
            cmd.Parameters["@NewCourseSyllabus"].Value = newCourse.CourseSyllabus;

            try
            {
                conn.Open();
                count = cmd.ExecuteNonQuery();

            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return count;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-19
        /// Summary: gets and returns all of the activeCoursesVM for a user's id
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-19
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Course> GetCourseListByUserID(int userId)
        {
            List<Course> courses = new List<Course>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_courses_by_user_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", SqlDbType.Int);
            cmd.Parameters["@UserID"].Value = userId;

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
            finally
            {
                conn.Close();
            }
            return courses;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-20
        /// Summary: deactivate the course by course ID
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-20
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateCourseByID(int id)
        {
            int rows = 0;
            if (id <= 0)
            {
                throw new ArgumentException("Course ID cannot be <=0, null, or empty", nameof(id));
            }

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_deactivate_a_course_by_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@CourseID", SqlDbType.Int);
            cmd.Parameters["@CourseID"].Value = id;

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
            return rows;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-21
        /// Summary: reactivate a course by the course ID
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-21
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivateCourseByID(int id)
        {
            int rows = 0;
            if (id <= 0)
            {
                throw new ArgumentException("Course ID cannot be <=0, null, or empty", nameof(id));
            }

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_reactivate_a_course_by_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@CourseID", SqlDbType.Int);
            cmd.Parameters["@CourseID"].Value = id;

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
            return rows;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-21
        /// Summary: filter's course list by a specifies input
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-21
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Course> FilterCourses(string serviceProviderID = null,
                                    string courseName = null,
                                    string courseCategory = null,
                                    string searchText = null)
        {
            List<Course> courses = new List<Course>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_courses_filtered";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@ServiceProviderID", SqlDbType.NVarChar, 50);
            cmd.Parameters["@ServiceProviderID"].Value = serviceProviderID ?? (object)DBNull.Value;

            cmd.Parameters.Add("@CourseName", SqlDbType.NVarChar, 100);
            cmd.Parameters["@CourseName"].Value = courseName ?? (object)DBNull.Value;

            cmd.Parameters.Add("@CourseCategory", SqlDbType.NVarChar, 100);
            cmd.Parameters["@CourseCategory"].Value = courseCategory ?? (object)DBNull.Value;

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
            finally
            {
                conn.Close();
            }

            return courses;
        }
        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-22
        /// Summary: returns list of active activeCoursesVM
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Course> GetAllActiveCourses()
        {
            List<Course> courses = new List<Course>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_active_courses", conn);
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
            finally
            {
                conn.Close();
            }
            return courses;
        }

        /// <summary>
        /// Created: 2026-02-22
        /// Summary: get View Model List of activeCoursesVM with organization's name
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-22
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<CourseVM> GetAllCoursesVM()
        {
            List<CourseVM> courses = new List<CourseVM>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_courses_vm", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    CourseVM crs = new CourseVM();

                    crs.CourseID = reader.GetInt32(0);
                    crs.Organization = reader.GetString(1);
                    crs.CourseName = reader.GetString(2);
                    crs.CourseCategory = reader.GetString(3);
                    crs.CourseDescription = reader.GetString(4);
                    crs.CourseSyllabus = reader.GetString(5);
                    crs.CourseCredits = reader.GetInt32(6);
                    crs.Active = reader.GetBoolean(7);
                    crs.ServiceProviderID = reader.GetString(8);

                    courses.Add(crs);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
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
        public List<CourseVM> GetAllActiveCoursesViewModel()
        {
            List<CourseVM> courses = new List<CourseVM>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_active_courses_vm", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    CourseVM crs = new CourseVM();

                    crs.CourseID = reader.GetInt32(0);
                    crs.Organization = reader.GetString(1);
                    crs.CourseName = reader.GetString(2);
                    crs.CourseCategory = reader.GetString(3);
                    crs.CourseDescription = reader.GetString(4);
                    crs.CourseSyllabus = reader.GetString(5);
                    crs.CourseCredits = reader.GetInt32(6);

                    courses.Add(crs);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return courses;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-12
        /// Summary: returns view model details of a course given its ID
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-12
        /// What Was Changed: Initial Creation
        /// </summary>
        public CourseVM GetCourseVMByID(int id)
        {
            CourseVM courseVM = new CourseVM();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_course_vm_by_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@CourseID", SqlDbType.Int);
            cmd.Parameters["@CourseID"].Value = id;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows && reader.Read())
                {
                    courseVM.CourseID = reader.GetInt32(0);
                    courseVM.Organization = reader.GetString(1);
                    courseVM.CourseName = reader.GetString(2);
                    courseVM.CourseCategory = reader.GetString(3);
                    courseVM.CourseDescription = reader.GetString(4);
                    courseVM.CourseSyllabus = reader.GetString(5);
                    courseVM.CourseCredits = reader.GetInt32(6);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return courseVM;
        }
    }
}