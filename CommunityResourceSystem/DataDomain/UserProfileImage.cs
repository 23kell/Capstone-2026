using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/25/2026
    /// Summary:
    ///     Represents a user profile image including metadata and binary image data
    ///     stored in the communityImagesDb database.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 02/25/2026
    /// What Was Changed:
    ///     Initial Creation
    /// </Summary>
    /// </summary>
    public class UserProfileImage
    {
        public string UserProfileImageId { get; set; }

        public string UserId { get; set; }


        public string FileName { get; set; }


        public string ContentType { get; set; }

        public int FileSizeBytes { get; set; }


        public byte[] ImageData { get; set; }


        public string Sha256Hex { get; set; }


        public bool Active { get; set; }
    }
}