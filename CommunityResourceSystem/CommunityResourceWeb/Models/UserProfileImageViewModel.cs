using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 04/08/2026
    /// Summary: ViewModel used for uploading, displaying, and removing a user's profile image in the MVC web application.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 04/08/2026
    /// What Was Changed: Initial Creation
    /// </Summary>
    /// </summary>
    public class UserProfileImageViewModel
    {
        public string? UserId { get; set; }

        public string? UserProfileImageId { get; set; }

        public string? FileName { get; set; }

        public string? ContentType { get; set; }

        public int FileSizeBytes { get; set; }

        public byte[]? ImageData { get; set; }

        public string? Sha256Hex { get; set; }

        public bool Active { get; set; } = true;

        [Display(Name = "Profile Image")]
        public IFormFile? UploadedFile { get; set; }

        public bool RemoveImage { get; set; }
    }
}