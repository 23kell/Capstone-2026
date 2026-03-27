using CommunityResourceWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CommunityResourceWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/26/2026
        /// Summary: GET — Renders the About page for the CRS project. Accessible to
        ///          any authenticated user so the footer "About" link in _Layout.cshtml
        ///          (asp-controller="Home" asp-action="About") works site-wide.
        ///          Shares the same Razor view as Admin/About so there is a single
        ///          source of truth for About page content.
        ///          Route: /Home/About
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/26/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        [Authorize]
        public IActionResult About()
        {
            ViewData["Title"] = "About CRS System";
            ViewData["ActivePage"] = "About";
            return View("~/Views/Pages/Admin/About.cshtml");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
