using System;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;

namespace LogicLayer
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/25/2026
    /// Summary: Validates profile image uploads and calls IUserProfileImageAccessor to store and retrieve user profile images.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/28/2026
    /// What Was Changed: Added a parameterless constructor so the presentation layer can use UserProfileImageManager without directly referencing DataAccessLayer.
    /// </Summary>
    /// </summary>
    public class UserProfileImageManager : IUserProfileImageManager
    {
        private readonly IUserProfileImageAccessor _userProfileImageAccessor;

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/28/2026
        /// Summary: Initializes UserProfileImageManager with the default UserProfileImageAccessor implementation.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public UserProfileImageManager()
        {
            try
            {
                _userProfileImageAccessor = new UserProfileImageAccessor();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while creating UserProfileImageManager.", ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Initializes UserProfileImageManager using the provided IUserProfileImageAccessor dependency.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public UserProfileImageManager(IUserProfileImageAccessor userProfileImageAccessor)
        {
            try
            {
                if (Object.Equals(userProfileImageAccessor, null))
                {
                    throw new ArgumentNullException(nameof(userProfileImageAccessor));
                }

                _userProfileImageAccessor = userProfileImageAccessor;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while creating UserProfileImageManager.", ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Validates profile image input, applies default values, and inserts a profile image record.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public int UploadUserProfileImage(UserProfileImage userProfileImage)
        {
            try
            {
                if (Object.Equals(userProfileImage, null))
                {
                    throw new ArgumentNullException(nameof(userProfileImage));
                }

                if (string.IsNullOrWhiteSpace(userProfileImage.UserId))
                {
                    throw new ArgumentException("UserId is required.");
                }

                if (Object.Equals(userProfileImage.ImageData, null) || userProfileImage.ImageData.Length == 0)
                {
                    throw new ArgumentException("ImageData is required.");
                }

                if (string.IsNullOrWhiteSpace(userProfileImage.UserProfileImageId))
                {
                    userProfileImage.UserProfileImageId = Guid.NewGuid().ToString().ToLower();
                }

                if (userProfileImage.FileSizeBytes <= 0)
                {
                    userProfileImage.FileSizeBytes = userProfileImage.ImageData.Length;
                }

                if (string.IsNullOrWhiteSpace(userProfileImage.FileName))
                {
                    userProfileImage.FileName = "profile-image";
                }

                if (string.IsNullOrWhiteSpace(userProfileImage.ContentType))
                {
                    userProfileImage.ContentType = "application/octet-stream";
                }

                userProfileImage.Active = true;

                return _userProfileImageAccessor.InsertUserProfileImage(userProfileImage);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while uploading the user profile image.", ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Retrieves the active user profile image metadata for the provided user id.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public UserProfileImage GetActiveUserProfileImageMetadata(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                {
                    throw new ArgumentException("userId is required.");
                }

                return _userProfileImageAccessor.SelectActiveUserProfileImageByUserId(userId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while retrieving the active user profile image metadata.", ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Retrieves the user profile image record including binary bytes for the provided profile image id.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public UserProfileImage GetUserProfileImageData(string userProfileImageId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userProfileImageId))
                {
                    throw new ArgumentException("userProfileImageId is required.");
                }

                return _userProfileImageAccessor.SelectUserProfileImageDataById(userProfileImageId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while retrieving the user profile image data.", ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/18/2026
        /// Summary: Removes (deactivates) the active user profile image for the provided user id.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/18/2026
        /// What Was Changed: Added support for saving the Use No Image option.
        /// </Summary>
        /// </summary>
        public int RemoveActiveUserProfileImage(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                {
                    throw new ArgumentException("userId is required.");
                }

                return _userProfileImageAccessor.DeactivateActiveUserProfileImageByUserId(userId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while removing the active user profile image.", ex);
            }
        }
    }
}