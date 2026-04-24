using System.Globalization;
using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 04/10/2026
    /// Summary: Controller for handling requests for meetings
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 04/10/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class MeetingController : Controller
    {
        private readonly IMeetingManager _meetingManager;

        public MeetingController(IMeetingManager meetingManager)
        {
            _meetingManager = meetingManager;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/10/2026
        /// Summary: The request that displays a list of meetings.
        ///          It also handles filtering meetings
        /// Last Updated: 04/24/2026
        /// What Was Changed: Added default "All" for filtering meetings
        /// </summary>
        public ActionResult Index(string meetingType, string sortingOption)
        {
            List<Meeting> meetings = null;
            List<string> meetingTypes = null;
            try
            {
                meetings = _meetingManager.GetMeetingsByActive();
                meetingTypes = new List<string>();
                meetingTypes.Add("All");
                meetingTypes.AddRange(_meetingManager.GetAllMeetingTypes());
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Meetings not available. Please try again later.";
                return RedirectToAction("Error", "Home");
            }

            ViewBag.MeetingTypes = meetingTypes;

            ViewBag.SortingOptions = new List<string>
            {
                "Date(Soonest to Furthest)",
                "Date(Furthest to Soonest)",
            };

            // see current filter values
            ViewBag.MeetingType = meetingType;
            ViewBag.SortingOption = sortingOption;

            if (!string.IsNullOrWhiteSpace(meetingType))
            {
                if (!meetingType.Equals("All"))
                {
                    meetings = meetings.Where(m => m.MeetingType == meetingType).ToList<Meeting>();
                }
            }
            if (!string.IsNullOrWhiteSpace(sortingOption))
            {
                if(sortingOption.Equals("Date(Soonest to Furthest)"))
                {
                    meetings = _meetingManager.SortMeetingsByDateAscending(meetings);
                } else if (sortingOption.Equals("Date(Furthest to Soonest)"))
                {
                    meetings = _meetingManager.SortMeetingsByDateDescending(meetings);

                }
            }

            // return filtered view
            return View("~/Views/Meeting/Index.cshtml", meetings.ToList());
        }


        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/10/2026
        /// Summary: Get request for displaying the detailed view of a meeting
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpGet]
        public ActionResult Details(int meetingID)
        {
            Meeting meeting = new Meeting();
            try
            {
                meeting = _meetingManager.GetAMeetingByID(meetingID);
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Meetings not available. Please try again later.";
                return RedirectToAction("Error", "Home");
            }
            return View(meeting);
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/14/2026
        /// Summary: The controller for the GET method of the create function.
        /// Last Updated By: Lawson Bradenburg
        /// Last Updated: 04/14/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,User,Guest")]
        public ActionResult Create()
        {
            MeetingViewModel meeting = new MeetingViewModel();
            try
            {
                meeting.MeetingTypes = _meetingManager.GetAllMeetingTypes();
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.Controller = "Meeting";
                ViewBag.Action = "Create";
                ViewBag.LinkText = "Return to Index";
                return RedirectToAction("Error", "Home");
            }

            return View(meeting);
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/14/2026
        /// Summary: The controller for the POST method of the create function.
        /// Last Updated By: Lawson Bradenburg
        /// Last Updated: 04/14/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,User,Guest")]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MeetingViewModel meeting)
        {
            Meeting newMeeting;
            if (!ModelState.IsValid)
            {
                try
                {
                    meeting.MeetingTypes = _meetingManager.GetAllMeetingTypes();
                }
                catch (Exception ex)
                {
                    ViewBag.Exception = ex;
                    ViewBag.Controller = "Meeting";
                    ViewBag.Action = "Create";
                    ViewBag.LinkText = "Return to Index";
                    return RedirectToAction("Error", "Home");
                }
                return View(meeting);
            }
            try
            {
                newMeeting = new Meeting
                {
                    MeetingAddress = meeting.MeetingAddress,
                    MeetingType = meeting.MeetingType,
                    Limitations = meeting.Limitations,
                    MaxCapacity = meeting.MaxCapacity,
                    MeetingDay = meeting.MeetingDay,
                    MeetingDescription = meeting.MeetingDescription,
                    MeetingFrequency = meeting.MeetingFrequency,
                    MeetingName = meeting.MeetingName,
                    StartTime = meeting.StartTime,
                    Notes = meeting.Notes,
                };
                if (newMeeting.MaxCapacity == 0)
                {
                    newMeeting.MaxCapacity = 10;
                }
                if (newMeeting.Notes.IsNullOrEmpty())
                {
                    newMeeting.Notes = "None";
                }
                newMeeting.SponsorID = 100000;
                _meetingManager.AddMeeting(newMeeting);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.Controller = "Meeting";
                ViewBag.Action = "Create";
                ViewBag.LinkText = "Return to Index";
                return RedirectToAction("Error", "Home");
            }
        }


        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/10/2026
        /// Summary: Get request for displaying edit a meeting page.
        ///          Parses MeetingDay so that it displays correctly in the form.
        ///          Redirect a user to the list view if the meeting cannot be found.
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin, Manager")]
        public ActionResult Edit(int meetingID)
        {
            Meeting meeting = new Meeting();
            try
            {
                List<string> meetingTypes = _meetingManager.GetAllMeetingTypes().ToList();
                ViewBag.MeetingTypes = meetingTypes;

                meeting = _meetingManager.GetAMeetingByID(meetingID);
                if(meeting is null)
                {
                    TempData["ErrorMessage"] = "Failed to retrieve meeting data";
                    return RedirectToAction("Index", "Meeting");
                }
                if (DateTime.TryParse(meeting.MeetingDay, out DateTime dt))
                {
                    meeting.MeetingDay = dt.ToString("yyyy-MM-dd");
                }

                ViewBag.MeetingType = meeting.MeetingType;
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.FriendlyMessage = "Failed to edit the meeting. Please try again later.";
                return RedirectToAction("Error", "Home");
            }
            return View("~/Views/Meeting/Edit.cshtml", meeting);
        }


        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/10/2026
        /// Summary: Post request for actually attempting to save the edits
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, Manager")]
        public ActionResult Edit(int meetingID, Meeting meeting)
        {
            if(ModelState.IsValid)
            {
                try
                {
                    Meeting oldMeeting = _meetingManager.GetAMeetingByID(meetingID);
                    meeting.UpdatedAt = DateTime.Now;
                    bool result = _meetingManager.EditMeeting(oldMeeting, meeting);
                    if (result)
                    {
                        TempData["SuccessMessage"] = $"Meeting edited successfully!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["SuccessMessage"] = $"Unable to update.";
                        ViewBag.MeetingTypes = _meetingManager.GetAllMeetingTypes().ToList();
                        return View("~/Views/Meeting/Edit.cshtml", meeting);
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Exception = ex;
                    ViewBag.FriendlyMessage = "Failed to edit the meeting. Please try again later.";
                    return RedirectToAction("Error", "Home");
                }
            }
            ViewBag.MeetingTypes = _meetingManager.GetAllMeetingTypes().ToList();
            return View("~/Views/Meeting/Edit.cshtml", meeting);
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/14/2026
        /// Summary: The controller for dealing with deactivating a meeting.
        /// Last Updated By: Lawson Bradenburg
        /// Last Updated: 04/14/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {

            try
            {
                _meetingManager.DeactivateMeetingByID(id);
                TempData["SuccessMessage"] = "The meeting has been successfully deactivated.";
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex;
                ViewBag.Controller = "Meeting";
                ViewBag.Action = "Delete";
                ViewBag.LinkText = "Return to Index";
                return RedirectToAction("Error", "Home");
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
