using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/25/2026
    /// Summary: Defines data access operations for inserting and retrieving user profile images.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 02/25/2026
    /// What Was Changed: Initial Creation
    /// </Summary>
    /// </summary>
    public interface IUserProfileImageAccessor
    {
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Inserts a user profile image record.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        int InsertUserProfileImage(UserProfileImage userProfileImage);

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Selects the currently active user profile image for the provided user id.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        UserProfileImage SelectActiveUserProfileImageByUserId(string userId);

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Selects profile image data for the provided profile image id.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        UserProfileImage SelectUserProfileImageDataById(string userProfileImageId);

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/18/2026
        /// Summary: Deactivates the active user profile image for the provided user id.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/18/2026
        /// What Was Changed: Added support for saving the Use No Image option.
        /// </Summary>
        /// </summary>
        int DeactivateActiveUserProfileImageByUserId(string userId);
    }
}