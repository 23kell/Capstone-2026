using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.Generic;
using System.Security.Claims;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Cameron Bredberg
    /// Created: 2026-03-10
    /// Summary: Controller for Course pages. Viewing lst or details 
    ///         does not require authentication. Create, Edit, Update, 
    ///         and Delete require authentication as a Service Provider or Admin  
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 04/23/2026
    /// What Was Changed: Added null reference exception catch to populate drop downs
    /// </summary>
    public class CoursesController : Controller
    {
        private readonly ICourseManager _courseManager;
        private readonly IServiceProviderManager _serviceProviderManager;

        // code by contract whereyou code to interface not implementation

        public CoursesController()
        {
            _courseManager = new CourseManager();
            _serviceProviderManager = new ServiceProviderManager();
        }
        // GET: CoursesController
        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-10
        /// Summary: Gets a view model list of active courses.
        /// Last Updated By: Emilia Keller
        /// Last Updated: 2026-04-01
        /// What Was Changed: Spacing to sortoptions
        /// </summary>
        public ActionResult Index(string searchText, string courseCategory,
                                    string organization, string sortBy = "Course Name")
        {
            List<CourseVM> allCourses = null;
            try
            {
                allCourses = _courseManager.GetAllActiveCoursesVM();
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Course list not available. Please try again later.";
                return RedirectToAction("Error", "Home");
            }

            // populate dropdowns from complete list
            ViewBag.CourseCategories = allCourses
                .Where(c => !string.IsNullOrWhiteSpace(c.CourseCategory))
                .Select(c => c.CourseCategory)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            ViewBag.Organizations = allCourses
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

            // sae current filter values
            ViewBag.SearchText = searchText;
            ViewBag.CourseCategory = courseCategory;
            ViewBag.Organization = organization;
            ViewBag.SortBy = sortBy;

            // Apply search filter and sort
            var filtered = allCourses.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string search = searchText.Trim().ToLower();
                filtered = filtered.Where(c =>
                    (c.CourseName != null && c.CourseName.ToLower().Contains(search)) ||
                    (c.CourseDescription != null && c.CourseDescription.ToLower().Contains(search)));
            }
            if (!string.IsNullOrWhiteSpace(courseCategory))
            {
                filtered = filtered.Where(c => c.CourseCategory == courseCategory);
            }
            if (!string.IsNullOrWhiteSpace(organization))
            {
                filtered = filtered.Where(c => c.Organization == organization);
            }
            filtered = sortBy switch
            {
                "Organization" => filtered.OrderBy(c => c.Organization),
                "Course Category" => filtered.OrderBy(c => c.CourseCategory),
                "Course Credits" => filtered.OrderByDescending(c => c.CourseCredits),
                _ => filtered.OrderBy(c => c.CourseName)  // default: CourseName A-Z
            };

            // return filtered view
            return View("~/Views/Courses/Index.cshtml", filtered.ToList());
        }

        // GET: CoursesController/Details/5
        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-10
        /// Summary: Gets the view model details of a selected course.
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-01-12
        /// What Was Changed: Added summary
        /// </summary>
        public ActionResult Details(int id)
        {
            CourseVM courseVM = null;
            try
            {
                courseVM = _courseManager.GetCourseVMByID(id);
                if (courseVM != null)
                {
                    return View(courseVM);
                }
                else
                {
                    ViewBag.FriendlyMessage = "course returned null.";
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

        // GET: CoursesController/Create
        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-13
        /// Summary: Loads a form to create a new class and populates a drop down of service proviers
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-13
        /// What Was Changed: Moved drop down population to new method
        /// </summary>
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        public ActionResult Create()
        {
            PopulateDropDowns();

            return View();
        }

        // POST: CoursesController/Create
        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-14
        /// Summary: takes in course input and if valid adds new course
        /// Last Updated By: Emilia Keller
        /// Last Updated: 2026-04-01
        /// What Was Changed: Syntax fix
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CourseVM courseVM)
        {

            bool success = false;
            PopulateDropDowns();

            try
            {
                if (ModelState.IsValid)
                {
                    // save the data
                    success = _courseManager.AddNewCourse(courseVM);
                    if (success)
                    {
                        // display message saying course.CourseName successfully created
                        TempData["SuccessMessage"] = "Course created successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Unable to create course.";
                    }
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return View(courseVM);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Unable to save course. Please try again later.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-14
        /// Summary: displays course to edit
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-14
        /// What Was Changed: initial creation
        /// </summary>
        // GET: CoursesController/Edit/5
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        public ActionResult Edit(int id)
        {
            PopulateDropDowns();
            try
            {
                var courseVM = _courseManager.GetCourseVMByID(id);
                return View(courseVM);
            }
            catch (Exception)
            {

                // _logger.LogError(ex, "Error loading volunteer requests");
                ViewBag.FriendlyMessage = "Unable to load edit page Please try again later.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-14
        /// Summary: validates edits and redirects depending on success
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-25
        /// What Was Changed: added flash message success/failiure
        /// </summary>
        // POST: CoursesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CourseVM courseVM)
        {
            PopulateDropDowns();
            bool success = false;

            if (ModelState.IsValid)
            {
                try
                {
                    Course oldCourse = _courseManager.GetCourseByID(id);
                    success = _courseManager.UpdateCourseByID(oldCourse, courseVM);
                    if (success)
                    {
                        // display message saying course.CourseName successfully edited
                        TempData["SuccessMessage"] = $"Course edited successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["ErrorMessage"] = $"Unable to update.";
                        return View(courseVM);
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Exception = ex;
                    ViewBag.FriendlyMessage = "Unable to save course. Please try again later.";
                    return RedirectToAction("Error", "Home");
                }
            }
            return View(courseVM);

        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 2026-03-14
        /// Summary: displays course to deactivate
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-14
        /// What Was Changed: Initial Creation
        /// </summary>
        // GET: CoursesController/Delete/5
        [Authorize(Roles = "Admin,Manager,ServiceProvider")]
        public ActionResult Delete(int id)
        {
            try
            {
                CourseVM courseVM = _courseManager.GetCourseVMByID(id);
                return View(courseVM);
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
        /// Created: 2026-03-14
        /// Summary: displays course to delete
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-25
        /// What Was Changed: added flash message success/failiure
        /// </summary>
        // POST: CoursesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, CourseVM courseVM)
        {
            try
            {
                bool success = false;
                success = _courseManager.DeactivateCourseByID(id);
                if (success)
                {
                    // display message saying course.CourseName successfully edited
                    TempData["SuccessMessage"] = $"Course deactivated successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Unable to deactivate course.";
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Unable to deactivate course. Please try again later.";
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 03/14/2026
        /// Summary: Populates the Organization Drop Down with appropriate 
        ///     organizations depending on User permissions
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 04/23/2026
        /// What Was Changed: added ?.Value ?? string.Empty to catch null reference exception
        /// </summary>
        private void PopulateDropDowns()
        {
            string userID = User.Claims.FirstOrDefault()?.Value ?? string.Empty;
            // get user info?
            List<string> Organization = new List<string>();

            List<DataDomain.ServiceProvider> serviceProviders = new List<DataDomain.ServiceProvider>();
            try
            {
                // returns ordered by organization name
                serviceProviders = _serviceProviderManager.GetAllServiceProviders();
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Service Providers not available. Please try again later.";
                return;
            }

            List<SelectListItem> organizationList;

            if (!User.IsInRole("Admin")) // not admin filters provider list
            {
                organizationList = serviceProviders
                    .Where(sp => sp.UserID == userID)
                    .Select(sp => new SelectListItem
                    {
                        Text = sp.OrganizationName,
                        Value = sp.ProviderID.ToString()
                    })
                    .ToList();
            }
            else // admins see all service providers
            {
                organizationList = serviceProviders
                    .Select(sp => new SelectListItem
                    {
                        Text = sp.OrganizationName,
                        Value = sp.ProviderID.ToString()
                    })
                    .ToList();
            }

            if (organizationList.Count > 0)
            { 
                ViewBag.Organization = organizationList;
            }
            else
            {
                ViewBag.FriendlyMessage = "Service Provider Organizations not available. Please try again later.";
                return;
            }

        }
    }

}