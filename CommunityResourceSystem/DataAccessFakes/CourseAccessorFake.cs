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
    /// Last Updated: 04/23/3036
    /// What Was Changed: Renames class to match coding standards
    /// </summary>
    public class CourseAccessorFake : ICourseAccessor
    {
        private List<Course> _courses;
        private List<CourseVM> _coursesVM;
        private List<ServiceProvider> _serviceProviders;

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-26
        /// Summary: Creates a list of fake courses with test fields
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-12
        /// What Was Changed: Added Comments
        /// </summary>
        public CourseAccessorFake()
        {

            _coursesVM = new List<CourseVM>();
            _courses = new List<Course>();

            _coursesVM.Add(new CourseVM()
            {
                CourseID = 1,
                ServiceProviderID = "3",
                CourseName = "Algebra 101",
                CourseCategory = "Math",
                CourseCredits = 3,
                CourseDescription = "Algebra Description includes the search keyword operator",
                CourseSyllabus = "Algebra Syllabus",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Active = true,
                Organization = "Organization 1"
            });

            _coursesVM.Add(new CourseVM()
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
                Active = true,
                Organization = "Organization 2"
            });
            _coursesVM.Add(new CourseVM()
            {
                CourseID = 3,
                ServiceProviderID = "6",
                CourseName = "Spelling 101",
                CourseCategory = "English",
                CourseCredits = 4,
                CourseDescription = "Spelling Description",
                CourseSyllabus = "Spelling Syllabus",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Active = false,
                Organization = "Organization Not Active"
            });

            _courses.Add(new Course()
            {
                CourseID = 1,
                ServiceProviderID = "3",
                CourseName = "Algebra 101",
                CourseCategory = "Math",
                CourseCredits = 3,
                CourseDescription = "Algebra Description includes the search keyword operator",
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
                CourseID = 3,
                ServiceProviderID = "6",
                CourseName = "Spelling 101",
                CourseCategory = "English",
                CourseCredits = 4,
                CourseDescription = "Spelling Description",
                CourseSyllabus = "Spelling Syllabus",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Active = false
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
        public List<Course> GetAllCourses()
        {
            List<Course> courses = new List<Course>();
            foreach (Course crs in _courses)
            {
                courses.Add(crs);
            }
            return courses;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-10
        /// Summary: Fakes the data access method that 
        ///         returns all the coursesVM as a list
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-10
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<CourseVM> GetAllActiveCoursesVM()
        {
            List<CourseVM> coursesVM = new List<CourseVM>();
            foreach (CourseVM crs in coursesVM)
            {
                if (crs.Active)
                {
                    coursesVM.Add(crs);
                }
            }
            return coursesVM;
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
        /// Created: 2026-02-19
        /// Summary: gets and returns all of the courses for a user's id
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-19
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public List<Course> GetCourseListByUserID(int userId)
        {
            throw new NotImplementedException();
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

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-17
        /// Summary: Fakes the method to update an existing course by its id into the database
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-17
        /// What Was Changed: Added Comments
        /// </summary>
        public int UpdateCourseByID(Course oldCourse, Course newCourse)
        {
            int result = 0;
            if (oldCourse == null)
            {
                throw new ArgumentException(nameof(oldCourse));
            }
            if (newCourse == null)
            {
                throw new ArgumentNullException(nameof(newCourse));
            }

            if (oldCourse.CourseID == newCourse.CourseID)
            {
                // find existing course in the list that matched oldCCourse
                var existingCourse = _courses.FirstOrDefault(c =>
                c.CourseName == oldCourse.CourseName &&
                c.ServiceProviderID == oldCourse.ServiceProviderID &&
                c.CourseCategory == oldCourse.CourseCategory &&
                c.CourseDescription == oldCourse.CourseDescription &&
                c.CourseSyllabus == oldCourse.CourseSyllabus &&
                c.CourseCredits == oldCourse.CourseCredits);

                if (existingCourse != null)
                {
                    existingCourse.ServiceProviderID = newCourse.ServiceProviderID;
                    existingCourse.CourseName = newCourse.CourseName;
                    existingCourse.CourseCategory = newCourse.CourseCategory;
                    existingCourse.CourseDescription = newCourse.CourseDescription;
                    existingCourse.CourseSyllabus = newCourse.CourseSyllabus;
                    existingCourse.CourseCredits = newCourse.CourseCredits;
                    existingCourse.UpdatedAt = DateTime.Now;

                    result = 1;
                }
            }
            return result;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-20
        /// Summary: Fakes the deactivations of a course by its ID
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-20
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateCourseByID(int id)
        {
            int rows = 0;
            if (id <= 0)
            {
                throw new ArgumentException("Course ID cannot be null or empty", nameof(id));
            }

            var course = _courses.FirstOrDefault(c => c.CourseID == id);
            if (course != null && course.Active == true)
            {
                course.Active = false;
                course.UpdatedAt = DateTime.Now;
                return 1;
            }

            return rows;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-21
        /// Summary: Fakes the reactivation of a course by its ID
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-21
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivateCourseByID(int id)
        {
            int rows = 0;
            if (id <= 0)
            {
                throw new ArgumentException("Course ID cannot be null or empty", nameof(id));
            }

            var course = _courses.FirstOrDefault(c => c.CourseID == id);
            if (course != null && course.Active == false)
            {
                course.Active = true;
                course.UpdatedAt = DateTime.Now;
                return 1;
            }

            return rows;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-21
        /// Summary: returns a course list filtered by a designated category
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-21
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Course> FilterCourses(string serviceProviderID = null,
                string courseName = null,
                string courseCategory = null,
                string searchText = null)
        {
            var coursesFiltered = _courses.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText.ToLower();
                coursesFiltered = _courses.Where(c =>
                                    c.CourseName.ToLower().Contains(searchText) ||
                                    c.CourseCategory.ToLower().Contains(searchText) ||
                                    c.CourseDescription.ToLower().Contains(searchText) ||
                                    c.CourseSyllabus.ToLower().Contains(searchText)
                                    ).ToList();
            }

            if (!string.IsNullOrWhiteSpace(serviceProviderID))
            {
                coursesFiltered = coursesFiltered.Where(c => c.ServiceProviderID.Equals(serviceProviderID, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrWhiteSpace(courseName))
            {
                coursesFiltered = coursesFiltered.Where(c => c.CourseName.Equals(courseName, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrWhiteSpace(courseCategory))
            {
                coursesFiltered = coursesFiltered.Where(c => c.CourseCategory.Equals(courseCategory, StringComparison.OrdinalIgnoreCase));
            }
            return coursesFiltered.ToList();
        }

        public List<Course> SearchCourses(string searchText)
        {
            var coursesFiltered = _courses;

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                coursesFiltered = _courses.Where(c =>
                                    c.CourseName.ToLower().Contains(searchText) ||
                                    c.CourseCategory.ToLower().Contains(searchText) ||
                                    c.CourseDescription.ToLower().Contains(searchText) ||
                                    c.CourseSyllabus.ToLower().Contains(searchText)
                                    ).ToList();
            }

            return coursesFiltered;
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-02-21
        /// Summary: returns a list of active courses
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-21
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<Course> GetAllActiveCourses()
        {
            List<Course> courses = new List<Course>();
            foreach (Course crs in _courses)
            {
                if (crs.Active)
                {
                    courses.Add(crs);
                }
            }
            return courses;
        }


        /// Creator: Cameron Bredberg
        /// Created: 2026-02-21
        /// Summary: returns a view model list of courses
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-21
        /// What Was Changed: Initial Creation
        public List<CourseVM> GetAllActiveCoursesViewModel()
        {
            List<CourseVM> courses = new List<CourseVM>();
            foreach (CourseVM crs in _coursesVM)
            {
                if (crs.Active)
                {
                    courses.Add(crs);
                }
            }
            return courses;
        }


        /// Creator: Cameron Bredberg
        /// Created: 2026-02-21
        /// Summary: returns a list of courses with organization name
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-02-21
        /// What Was Changed: Initial Creation
        public List<CourseVM> GetAllCoursesVM()
        {
            List<CourseVM> courses = new List<CourseVM>();
            foreach (CourseVM crs in _coursesVM)
            {
                if (crs.Active)
                {
                    courses.Add(crs);
                }
            }
            return courses;
        }


        /// Creator: Cameron Bredberg
        /// Created: 2026-02-21
        /// Summary: returns a list of active courses
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-25
        /// What Was Changed:  implemented method
        public CourseVM GetCourseVMByID(int id)
        {
            CourseVM course = new CourseVM();
            
            course = _coursesVM.FirstOrDefault(c => c.CourseID == id);

            return course;
        }
    }
}