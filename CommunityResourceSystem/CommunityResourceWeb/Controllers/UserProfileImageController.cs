using CommunityResourceWeb.Models;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace CommunityResourceWeb.Controllers
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 04/08/2026
    /// Summary: MVC controller for managing user profile images, including viewing the current image, uploading a new image, and removing the active image.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 04/08/2026
    /// What Was Changed: Initial Creation
    /// </Summary>
    /// </summary>
    [Authorize]
    public class UserProfileImageController : Controller
    {
        private readonly IUserProfileImageManager _userProfileImageManager = new UserProfileImageManager();

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 04/08/2026
        /// Summary: Writes exception details to console output for development troubleshooting.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void LogError(Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 04/08/2026
        /// Summary: Loads the current user's active profile image and returns the profile image page.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            UserProfileImageViewModel vm = new UserProfileImageViewModel();

            try
            {
                string userId =
                    User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                    ?? User.Identity?.Name
                    ?? "";

                if (string.IsNullOrWhiteSpace(userId))
                {
                    TempData["ErrorMessage"] = "User ID was not found for the logged-in user.";
                    return View("~/Views/Pages/UserProfileImage/Index.cshtml", vm);
                }

                vm.UserId = userId;

                UserProfileImage metadata = _userProfileImageManager.GetActiveUserProfileImageMetadata(userId);

                if (metadata != null)
                {
                    UserProfileImage fullImage = _userProfileImageManager.GetUserProfileImageData(metadata.UserProfileImageId);

                    vm.UserProfileImageId = metadata.UserProfileImageId;
                    vm.FileName = metadata.FileName;
                    vm.ContentType = metadata.ContentType;
                    vm.FileSizeBytes = metadata.FileSizeBytes;
                    vm.Sha256Hex = metadata.Sha256Hex;
                    vm.Active = metadata.Active;
                    vm.ImageData = fullImage?.ImageData;
                }
            }
            catch (Exception ex)
            {
                LogError(ex);
                TempData["ErrorMessage"] = $"Could not load profile image: {ex.Message}";
            }

            return View("~/Views/Pages/UserProfileImage/Index.cshtml", vm);
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 04/08/2026
        /// Summary: Uploads a new profile image for the current user and redirects back to the profile image page on success.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upload(UserProfileImageViewModel vm)
        {
            try
            {
                string userId =
                    User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                    ?? User.Identity?.Name
                    ?? "";

                if (string.IsNullOrWhiteSpace(userId))
                {
                    TempData["ErrorMessage"] = "User ID was not found for the logged-in user.";
                    return RedirectToAction(nameof(Index));
                }

                if (vm.UploadedFile == null || vm.UploadedFile.Length == 0)
                {
                    TempData["ErrorMessage"] = "Please choose an image before saving.";
                    return RedirectToAction(nameof(Index));
                }

                byte[] imageBytes;
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    vm.UploadedFile.CopyTo(memoryStream);
                    imageBytes = memoryStream.ToArray();
                }

                UserProfileImage image = new UserProfileImage
                {
                    UserId = userId,
                    FileName = Path.GetFileName(vm.UploadedFile.FileName),
                    ContentType = vm.UploadedFile.ContentType,
                    FileSizeBytes = (int)vm.UploadedFile.Length,
                    ImageData = imageBytes,
                    Sha256Hex = null,
                    Active = true
                };

                _userProfileImageManager.UploadUserProfileImage(image);

                TempData["SuccessMessage"] = "Profile image saved successfully.";
            }
            catch (Exception ex)
            {
                LogError(ex);
                TempData["ErrorMessage"] = $"Could not save profile image: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 04/08/2026
        /// Summary: Removes the active profile image for the current user and redirects back to the profile image page.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove()
        {
            try
            {
                string userId =
                    User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                    ?? User.Identity?.Name
                    ?? "";

                if (string.IsNullOrWhiteSpace(userId))
                {
                    TempData["ErrorMessage"] = "User ID was not found for the logged-in user.";
                    return RedirectToAction(nameof(Index));
                }

                _userProfileImageManager.RemoveActiveUserProfileImage(userId);

                TempData["SuccessMessage"] = "Profile image removed successfully.";
            }
            catch (Exception ex)
            {
                LogError(ex);
                TempData["ErrorMessage"] = $"Could not remove profile image: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}