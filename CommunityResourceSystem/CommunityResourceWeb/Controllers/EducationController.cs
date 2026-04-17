using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Collections.Specialized.BitVector32;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Cameron Bredberg
    /// Created: 03/14/2026
    /// Summary: Controller for the Education view.
    ///         Service Recipients can search, sort, and filter active courses
    /// Last Updated By: Emilia Keller
    /// Last Updated: 04/17/2026
    /// What Was Changed: Minor textbox fix
    /// </summary>
    public class EducationController : Controller
    {
        private ICourseManager _courseManager;
        private ISectionManager _sectionManager;
        private List<CourseVM> _allCourses;
        private List<SectionRequest> _sections;

        public EducationController()
        {
            _courseManager = new CourseManager();
            _sectionManager = new SectionManager();
            _allCourses = new List<CourseVM>();
            _sections = new List<SectionRequest>();
        }


        // GET: EducationControllder
        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 03/14/2026
        /// Summary: Loads all active CourseVM records and allows for search/sort
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 03/24/2026
        /// What Was Changed: Changed to ViewBag isntead of ViewModel
        /// </summary>
        public ActionResult Index(string searchText, string courseCategory,
                                   string organization, string sortBy = "CourseName")
        {
            try
            {
                _allCourses = _courseManager.GetAllActiveCoursesVM();
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Course list not available. Please try again later.";
                return RedirectToAction("Error", "Home");
            }

            // Populate Downdowns
            PopulateDropDowns();


            // Use a ViewBag to save current view filters
            ViewBag.SearchText = searchText;
            ViewBag.CourseCategory = courseCategory;
            ViewBag.Organization = organization;
            ViewBag.SortBy = sortBy;

            // Apply search
            var filtered = _allCourses.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string search = searchText.Trim().ToLower();
                filtered = filtered.Where(c =>
                    (c.CourseName != null && c.CourseName.ToLower().Contains(search)) ||
                    (c.CourseDescription != null && c.CourseDescription.ToLower().Contains(search)));
            }

            // Apply filters then sort
            if (!string.IsNullOrWhiteSpace(courseCategory))
            {
                filtered = filtered.Where(c => c.CourseCategory == courseCategory);
            }
            if (!string.IsNullOrWhiteSpace(organization))
            {
                filtered = filtered.Where(c => c.Organization == organization);
            }
            // use a switch statment with lambas 
            filtered = sortBy switch
            {
                "Organization" => filtered.OrderBy(c => c.Organization),
                "Course Category" => filtered.OrderBy(c => c.CourseCategory),
                "Course Credits" => filtered.OrderByDescending(c => c.CourseCredits),
                _ => filtered.OrderBy(c => c.CourseName)  // default to Course Name
            };

            return View("~/Views/Education/Index.cshtml", filtered.ToList());
        }

        // GET: /Education/Details/5
        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 03/14/2026
        /// Summary: Shows the detail page for a single course by ID.
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 03/26/2026
        /// What Was Changed: Added Sections to the details view
        /// </summary>
        public ActionResult Details(int id)
        {
            CourseVM courseVM = new CourseVM();
            try
            {
                courseVM = _courseManager.GetCourseVMByID(id);
                if (courseVM != null)
                {
                    LoadSectionList(id);
                    return View("~/Views/Education/Details.cshtml", courseVM);
                }
                else
                {
                    ViewBag.FriendlyMessage = "Unable to display course details.";
                    return RedirectToAction("Error", "Home");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Course details not available. Please try again later.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-28
        /// Summary: Populates the Organizations and course categories Drop Downs with appropriate data objects
        /// Last Updated By: Emilia Keller
        /// Last Updated: 2026-04-17
        /// What Was Changed: Added missing summary comment.
        /// </summary>
        private void PopulateDropDowns()
        {
            ViewBag.CourseCategories = _allCourses
                .Where(c => !string.IsNullOrWhiteSpace(c.CourseCategory))
                .Select(c => c.CourseCategory)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            ViewBag.Organizations = _allCourses
                .Where(c => !string.IsNullOrWhiteSpace(c.Organization))
                .Select(c => c.Organization)
                .Distinct()
                .OrderBy(o => o)
                .ToList();

            ViewBag.SortOptions = new List<string>
            {
                "Course Name",
                "Organization",
                "Course Category",
                "Course Credits"
            };
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 03/24/2026
        /// Summary: A method to load the sectiosn for a given course ID or return no courses found
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 03/24/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void LoadSectionList(int id)
        {
            try
            {
                List<SectionRequest> sections = _sectionManager.GetSectionsForCourseID(id);
                foreach (SectionRequest s in sections)
                {

                    if (s.Active)
                    {
                        _sections.Add(s);
                    }
                }
                if (_sections.Count > 0)
                {
                    ViewBag.Sections = _sections;
                }

            }
            catch (Exception ex)
            {
                ViewBag.Section = null;
            }
        }
    }
}
