using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LogicLayerTests
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/25/2026
    /// Summary: Unit tests for UserProfileImageManager using UserProfileImageAccessorFake.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 02/25/2026
    /// What Was Changed: Initial Creation
    /// </Summary>
    /// </summary>
    [TestClass]
    public class UserProfileImageManagerTests
    {
        private IUserProfileImageManager _userProfileImageManager;

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Initializes UserProfileImageManager with a fake accessor before each test.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            UserProfileImageAccessorFake fakeAccessor = new UserProfileImageAccessorFake();
            _userProfileImageManager = new UserProfileImageManager(fakeAccessor);
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Verifies UploadUserProfileImage returns 1 when valid image data is provided.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [TestMethod]
        public void UploadUserProfileImage_ShouldReturnOne_WhenValidImageProvided()
        {
            UserProfileImage image = new UserProfileImage
            {
                UserId = "Nvar-User1",
                FileName = "test.png",
                ContentType = "image/png",
                ImageData = new byte[] { 1, 2, 3, 4, 5 },
                FileSizeBytes = 5,
                Active = true
            };

            int result = _userProfileImageManager.UploadUserProfileImage(image);

            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Verifies metadata can be retrieved for a user after uploading a profile image.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [TestMethod]
        public void GetActiveUserProfileImageMetadata_ShouldReturnMetadata_AfterUpload()
        {
            UserProfileImage image = new UserProfileImage
            {
                UserId = "Nvar-User1",
                FileName = "test.png",
                ContentType = "image/png",
                ImageData = new byte[] { 10, 20, 30 },
                FileSizeBytes = 3,
                Active = true
            };

            _userProfileImageManager.UploadUserProfileImage(image);

            UserProfileImage metadata = _userProfileImageManager.GetActiveUserProfileImageMetadata("Nvar-User1");

            Assert.IsNotNull(metadata);
            Assert.AreEqual("Nvar-User1", metadata.UserId);
            Assert.AreEqual("test.png", metadata.FileName);
            Assert.AreEqual("image/png", metadata.ContentType);
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Verifies image bytes can be retrieved by image id after uploading a profile image.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [TestMethod]
        public void GetUserProfileImageData_ShouldReturnBytes_WhenImageExists()
        {
            UserProfileImage image = new UserProfileImage
            {
                UserId = "Nvar-User1",
                FileName = "test.jpg",
                ContentType = "image/jpeg",
                ImageData = new byte[] { 9, 8, 7, 6 },
                FileSizeBytes = 4,
                Active = true
            };

            _userProfileImageManager.UploadUserProfileImage(image);

            UserProfileImage metadata = _userProfileImageManager.GetActiveUserProfileImageMetadata("Nvar-User1");
            UserProfileImage full = _userProfileImageManager.GetUserProfileImageData(metadata.UserProfileImageId);

            Assert.IsNotNull(full);
            Assert.IsNotNull(full.ImageData);
            Assert.AreEqual(4, full.ImageData.Length);
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Verifies UploadUserProfileImage throws an ApplicationException when UserId is missing.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void UploadUserProfileImage_ShouldThrowApplicationException_WhenUserIdMissing()
        {
            UserProfileImage image = new UserProfileImage
            {
                UserId = "",
                FileName = "test.png",
                ContentType = "image/png",
                ImageData = new byte[] { 1, 2, 3 },
                FileSizeBytes = 3,
                Active = true
            };

            _userProfileImageManager.UploadUserProfileImage(image);
        }
    }
}