using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/25/2026
    /// Summary: Defines business logic operations for uploading and retrieving user profile images.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 02/25/2026
    /// What Was Changed: Initial Creation
    /// </Summary>
    /// </summary>
    public interface IUserProfileImageManager
    {
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Uploads and stores a user profile image after business validation.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        int UploadUserProfileImage(UserProfileImage userProfileImage);

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Retrieves the active profile image metadata for a user.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        UserProfileImage GetActiveUserProfileImageMetadata(string userId);

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Retrieves the full profile image record including binary image data by image id.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        UserProfileImage GetUserProfileImageData(string userProfileImageId);

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/18/2026
        /// Summary: Removes the active user profile image for the provided user id.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/18/2026
        /// What Was Changed: Added support for saving the Use No Image option.
        /// </Summary>
        /// </summary>
        int RemoveActiveUserProfileImage(string userId);
    }
}