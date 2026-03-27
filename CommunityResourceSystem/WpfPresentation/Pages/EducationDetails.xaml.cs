using DataDomain;
using LogicLayer;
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

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Cameron Bredberg
    /// Created: 2026-03-19
    /// Summary: A page to display details of selected class and its sections 
    ///     and its sections
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 2026-03-24
    /// What Was Changed: added comments
    /// </summary>
    public partial class EducationDetails : Page
    {
        private CourseVM _course;
        private List<SectionRequest> _sections;
        private SectionManager _sectionManager;
        

        public EducationDetails(CourseVM course)
        {
            _course = course;
            _sectionManager = new SectionManager();

            InitializeComponent();
            LoadCourseData();

        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: A method to load the data for the course details
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-24
        /// What Was Changed: added comments
        /// </summary>
        private void LoadCourseData()
        {
            if (_course != null)
            {
                txtCourseID.Text = _course.CourseID.ToString();
                lblCourseName.Content = _course.CourseName;
                txtOrganization.Text = _course.Organization;
                txtCategory.Text = _course.CourseCategory;
                txtDescription.Text = _course.CourseDescription;
                txtSyllabus.Text = _course.CourseSyllabus;
                txtCredits.Text = _course.CourseCredits.ToString();
            }
            else 
            {
                // go back
                if (this.NavigationService.CanGoBack)
                {
                    this.NavigationService.GoBack();
                }
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: A method to load the data for the class's sections
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-24
        /// What Was Changed: styles the grid and hid unless click to view sections
        /// </summary>
        private void LoadSectionData()
        {
            if (_course != null)
            {
                _sections = new List<SectionRequest>();
                try
                {
                    List<SectionRequest> sections = _sectionManager.GetSectionsForCourseID(_course.CourseID);
                    
                    foreach(SectionRequest s in sections)
                    {
                        
                        if(s.Active)
                        {
                            _sections.Add(s);
                        }
                    }

                    if(_sections.Count > 0)
                    {

                        grdSectionData.ItemsSource = _sections;
                        if(grdSectionData.IsLoaded)
                        {
                            grdSectionData.Columns.RemoveAt(9);
                            grdSectionData.Columns.RemoveAt(1);
                            grdSectionData.Columns.RemoveAt(1);
                            grdSectionData.Columns.RemoveAt(1);

                            grdSectionData.Columns[0].Header = "Section ID";
                            grdSectionData.Columns[1].Header = "Online Only";
                            grdSectionData.Columns[2].Header = "Start Date";
                            grdSectionData.Columns[3].Header = "End Date";
                            grdSectionData.Columns[4].Header = "Drop By";
                        }
                    }
                    else
                    {
                        // display message no sections available
                        grdSectionData.Visibility = Visibility.Hidden;
                        txtNoData.Text = "There are no sections available for this course";
                        txtNoData.Visibility = Visibility.Visible;


                    }
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
            else
            {
                // display error message in Section area
            }
        }


        /*
         * 
         * =================================================
         * EVENT HANDLERS
         * =================================================* 
         * 
         * 
         */

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: A mathod to go back to the previous page
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-24
        /// What Was Changed: added comments
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
            {
                this.NavigationService.GoBack();
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-19
        /// Summary: A button handler to  go to the sections page? Or remove
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-24
        /// What Was Changed: added method to load section data
        /// </summary>
        private void btnViewSections_Click(object sender, RoutedEventArgs e)
        {
            LoadSectionData();
        }
    }
}
