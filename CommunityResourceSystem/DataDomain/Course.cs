using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Cameron Bredberg
    /// Created: 2026-01-30
    /// Summary: A class for a course that can be taught to a service recipient
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 2026-01-30
    /// What Was Changed: Added required and display
    /// </summary>
    public class Course
    {
        // can't be changed so display as a label
        [Display(Name = "Course ID")]
        public int CourseID { get; set; }

        [Required(ErrorMessage = "Please enter a Service Provider ID")]
        [Display(Name = "Service Provider ID")]
        public string ServiceProviderID { get; set; }

        [Required(ErrorMessage = "Please enter a Course Name")]
        [Display(Name = "Course Name")]
        public string CourseName { get; set; }

        [Required(ErrorMessage = "Please enter a Course Category")]
        [Display(Name = "Course Category")]
        public string CourseCategory { get; set; }

        [Required(ErrorMessage = "Please enter a Course Credits")]
        [Display(Name = "Course Credits")]
        public int CourseCredits { get; set; }

        [Required(ErrorMessage = "Please enter a Course Description")]
        [Display(Name = "Course Description")]
        public string CourseDescription { get; set; }

        [Required(ErrorMessage = "Please enter a Course Syllabus")]
        [Display(Name = "Course Syllabus")]
        public string CourseSyllabus { get; set; }

        [Required(ErrorMessage = "Please enter Date Created")]
        [Display(Name = "Date Created")]
        public DateTime CreatedAt { get; set; }
        [Required(ErrorMessage = "Please enter Date Updated")]
        [Display(Name = "Date Updated")]
        public DateTime UpdatedAt { get; set; }

        [Required(ErrorMessage = "Please enter True or False")]
        [Display(Name = "Active")]
        public bool Active { get; set; }


    }

    /// <summary>
    /// Creator: Cameron Bredberg
    /// Created: 2026-01-26
    /// Summary: A View Model for a course that includes the Provider's Name
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 2026-03-24
    /// What Was Changed: Removed additional fields
    /// </summary>
    public class CourseVM : Course
    {
        // not required because cannot be edited
        [Display(Name = "Organization")]
        public string Organization { get; set; } = String.Empty;

    }

}