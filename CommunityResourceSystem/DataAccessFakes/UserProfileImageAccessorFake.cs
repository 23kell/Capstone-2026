using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessFakes
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/25/2026
    /// Summary: Fake in-memory implementation of IUserProfileImageAccessor for unit testing without database access.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 02/25/2026
    /// What Was Changed: Initial Creation
    /// </Summary>
    /// </summary>
    public class UserProfileImageAccessorFake : IUserProfileImageAccessor
    {
        private readonly List<UserProfileImage> _userProfileImages;

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Initializes the fake accessor with an empty in-memory profile image list.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public UserProfileImageAccessorFake()
        {
            _userProfileImages = new List<UserProfileImage>();
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Inserts a new profile image into the in-memory list and deactivates other active images for the same user.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public int InsertUserProfileImage(UserProfileImage userProfileImage)
        {
            try
            {
                if (Object.Equals(userProfileImage, null))
                {
                    throw new ArgumentNullException(nameof(userProfileImage));
                }

                if (string.IsNullOrWhiteSpace(userProfileImage.UserProfileImageId))
                {
                    userProfileImage.UserProfileImageId = Guid.NewGuid().ToString().ToLower();
                }

                if (Object.Equals(userProfileImage.ImageData, null))
                {
                    userProfileImage.ImageData = Array.Empty<byte>();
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

                if (userProfileImage.Active)
                {
                    DeactivateAllForUser(userProfileImage.UserId);
                }

                _userProfileImages.Add(CloneUserProfileImage(userProfileImage));

                return 1;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "An error occurred while inserting the user profile image in the fake accessor.",
                    ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Retrieves the active profile image for a user from the in-memory list.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/06/26
        /// What Was Changed: Fixed a bug where the method did not filter for active images
        /// </Summary>
        /// </summary>
        public UserProfileImage SelectActiveUserProfileImageByUserId(string userId)
        {
            try
            {
                UserProfileImage found = _userProfileImages
                    .Where(x => Object.Equals(x, null) == false)
                    .Where(x => Object.Equals(x.UserId, null) == false && Object.Equals(x.UserId, userId))
                    .Where(x => x.Active)
                    .OrderByDescending(x => x.UserProfileImageId)
                    .FirstOrDefault();

                if (Object.Equals(found, null))
                {
                    return null;
                }

                return CloneUserProfileImage(found);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "An error occurred while selecting the active user profile image by user id in the fake accessor.",
                    ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Retrieves active profile image data by image id from the in-memory list.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public UserProfileImage SelectUserProfileImageDataById(string userProfileImageId)
        {
            try
            {
                UserProfileImage found = _userProfileImages
                    .Where(x => Object.Equals(x, null) == false)
                    .Where(x => Object.Equals(x.UserProfileImageId, null) == false && Object.Equals(x.UserProfileImageId, userProfileImageId))
                    .Where(x => x.Active)
                    .FirstOrDefault();

                if (Object.Equals(found, null))
                {
                    return null;
                }

                return CloneUserProfileImage(found);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "An error occurred while selecting the user profile image data by id in the fake accessor.",
                    ex);
            }
        }
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/18/2026
        /// Summary: Deactivates the active profile image records for the provided user id in the in-memory list.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/18/2026
        /// What Was Changed: Added support for saving the Use No Image option.
        /// </Summary>
        /// </summary>
        public int DeactivateActiveUserProfileImageByUserId(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                {
                    throw new ArgumentException(nameof(userId));
                }

                int rowsAffected = _userProfileImages
                    .Where(x => Object.Equals(x, null) == false)
                    .Where(x => Object.Equals(x.UserId, null) == false && Object.Equals(x.UserId, userId))
                    .Where(x => x.Active)
                    .Count();

                DeactivateAllForUser(userId);

                return rowsAffected;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "An error occurred while deactivating the active user profile image by user id in the fake accessor.",
                    ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Deactivates all profile images for the provided user id in the in-memory list.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void DeactivateAllForUser(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return;
            }

            foreach (UserProfileImage image in _userProfileImages)
            {
                if (Object.Equals(image, null))
                {
                    continue;
                }

                if (Object.Equals(image.UserId, null) == false && Object.Equals(image.UserId, userId))
                {
                    image.Active = false;
                }
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Creates a defensive copy of a UserProfileImage to prevent tests from mutating internal fake state.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private UserProfileImage CloneUserProfileImage(UserProfileImage source)
        {
            if (Object.Equals(source, null))
            {
                return null;
            }

            return new UserProfileImage
            {
                UserProfileImageId = source.UserProfileImageId,
                UserId = source.UserId,
                FileName = source.FileName,
                ContentType = source.ContentType,
                FileSizeBytes = source.FileSizeBytes,
                ImageData = Object.Equals(source.ImageData, null) ? null : source.ImageData.ToArray(),
                Sha256Hex = source.Sha256Hex,
                Active = source.Active
            };
        }
    }
}