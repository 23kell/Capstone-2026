using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DataDomain;
using LogicLayerInterfaces;
using LogicLayer;

namespace WpfPresentation.Pages
{

    /// <summary>
    /// Interaction logic for ViewCourseDetails.xaml
    /// </summary>
    public partial class ViewCourseDetails : Page
    {
        public ViewCourseDetails()
        {
            InitializeComponent();
        }

        private Course? _course;
        private ICourseManager? _courseManager;
        public ViewCourseDetails(Course course)
        {
            InitializeComponent();
            _course = course;

            txtCourseID.Text = _course.CourseID.ToString();
            txtCourseName.Text = _course.CourseName;
            txtCourseCategory.Text = _course.CourseCategory;
            txtCourseDescription.Text = _course.CourseDescription;
            txtCourseSyllabus.Text = _course.CourseSyllabus;
            txtCourseCredits.Text = _course.CourseCredits.ToString();
            txtDateCreated.Text = _course.CreatedAt.ToString();
            txtDateUpdated.Text = _course.UpdatedAt.ToString();

            txtActive.Text = true ? "Active" : "Inactive";

        }


        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-01-30
        /// Summary: A display class for course items
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-01-30
        /// What Was Changed: Added required and display
        /// </summary>
        public class CourseDisplayItem()
        {
            public int CourseID { get; set; }
            public string ServiceProviderID { get; set; }
            public string CourseName { get; set; }
            public string CourseCategory { get; set; }
            public int CourseCredits { get; set; }
            public string CourseDescription { get; set; }
            public string CourseSyllabus { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime UpdatedAt { get; set; }
            public bool Active { get; set; }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
            {
                this.NavigationService.GoBack();
            }
        }
    }
}
