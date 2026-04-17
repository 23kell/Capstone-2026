using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogicLayerTests
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 03/01/2026
    /// Summary: Unit tests for NoticeManager using NoticeAccessorFake.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/01/2026
    /// What Was Changed: Initial Creation
    /// </Summary>
    /// </summary>
    [TestClass]
    public class NoticeManagerTests
    {
        private INoticeManager _noticeManager;

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Initializes NoticeManager with a fake accessor before each test.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            _noticeManager = new NoticeManager(new NoticeAccessorFake());
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Verifies CreateNotice returns 1 when a valid Notice is provided.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [TestMethod]
        public void CreateNotice_ShouldReturnOne_WhenValidNoticeProvided()
        {
            Notice notice = new Notice
            {
                Title = "System Down",
                Body = "The application will be down during launch.",
                TargetType = "System",
                TargetID = null,
                StartsAt = DateTime.Now.AddMinutes(-5),
                EndsAt = DateTime.Now.AddHours(1),
                CreatedByUserID = "Nvar-User1",
                Active = true
            };

            int result = _noticeManager.CreateNotice(notice);

            Assert.AreEqual(1, result);
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Verifies CreateNotice throws an ApplicationException when Title is missing.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ApplicationException))]
        public void CreateNotice_ShouldThrowApplicationException_WhenTitleMissing()
        {
            Notice notice = new Notice
            {
                Title = "",
                Body = "Body exists",
                TargetType = "System",
                Active = true
            };

            _noticeManager.CreateNotice(notice);
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Verifies GetActiveNotices returns a non-null list that contains at least one seeded notice.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        [TestMethod]
        public void GetActiveNotices_ShouldReturnList()
        {
            System.Collections.Generic.List<Notice> result = _noticeManager.GetActiveNotices("System", null);

            Assert.IsNotNull(result);
            Assert.IsTrue(result.Count >= 1);
        }
    }
}
