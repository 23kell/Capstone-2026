using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessFakes
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 03/01/2026
    /// Summary: Fake Notice accessor for unit testing without a database by storing Notice records in memory.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/11/2026
    /// What Was Changed: Added SelectNoticeById for notice detail and edit retrieval.
    /// </Summary>
    /// </summary>
    public class NoticeAccessorFake : INoticeAccessor
    {
        private readonly List<Notice> _notices = new List<Notice>();
        private bool _messagesStatus = true;

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Initializes the fake accessor with a single sample Notice so unit tests have starter data.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public NoticeAccessorFake()
        {
            _notices.Add(new Notice
            {
                NoticeID = "Nvar-Notice1",
                Title = "Welcome!",
                Body = "This is a sample notice in the separate notices database.",
                TargetType = "System",
                TargetID = null,
                StartsAt = DateTime.Now.AddMinutes(-10),
                EndsAt = null,
                CreatedByUserID = "Nvar-User1",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Active = true
            });
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Inserts a Notice into the in-memory list to simulate a database insert.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public int InsertNotice(Notice notice)
        {
            _notices.Add(notice);
            return 1;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Updates an existing Notice in the in-memory list by matching NoticeID.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public int UpdateNoticeById(Notice notice)
        {
            Notice existing = _notices.FirstOrDefault(n => Object.Equals(n.NoticeID, notice.NoticeID));

            if (Object.Equals(existing, null))
            {
                return 0;
            }

            existing.Title = notice.Title;
            existing.Body = notice.Body;
            existing.TargetType = notice.TargetType;
            existing.TargetID = notice.TargetID;
            existing.StartsAt = notice.StartsAt;
            existing.EndsAt = notice.EndsAt;
            existing.Active = notice.Active;
            existing.UpdatedAt = DateTime.Now;

            return 1;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Soft-deactivates a Notice in the in-memory list by matching NoticeID.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public int DeactivateNoticeById(string noticeId)
        {
            Notice existing = _notices.FirstOrDefault(n => Object.Equals(n.NoticeID, noticeId));

            if (Object.Equals(existing, null))
            {
                return 0;
            }

            existing.Active = false;
            existing.UpdatedAt = DateTime.Now;

            return 1;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Returns a single Notice from the in-memory list by matching NoticeID.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/11/2026
        /// What Was Changed: Added support for notice detail retrieval in unit tests.
        /// </Summary>
        /// </summary>
        public Notice SelectNoticeById(string noticeId)
        {
            return _notices.FirstOrDefault(n => Object.Equals(n.NoticeID, noticeId));
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Returns active Notices filtered by targetType/targetId and effective time window.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public List<Notice> SelectActiveNotices(string targetType, string targetId)
        {
            DateTime now = DateTime.Now;

            IEnumerable<Notice> query = _notices.Where(n => n.Active);

            query = query.Where(n =>
                (Object.Equals(n.StartsAt, null) || n.StartsAt <= now) &&
                (Object.Equals(n.EndsAt, null) || n.EndsAt >= now));

            if (string.IsNullOrWhiteSpace(targetType) == false)
            {
                query = query.Where(n => Object.Equals(n.TargetType, targetType));
            }

            if (string.IsNullOrWhiteSpace(targetId) == false)
            {
                query = query.Where(n => Object.Equals(n.TargetID, targetId));
            }

            return query.OrderByDescending(n => n.CreatedAt).ToList();
        }
        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Retrieves the current notification (messages) status for a user from the in-memory fake data store.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        public bool SelectNotificationStatusByUserId(string userId)
        {
            return _messagesStatus;
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Updates the notification (messages) status for a user in the in-memory fake data store and returns success.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        public int UpdateNotificationStatusByUserId(string userId, bool enabled)
        {
            _messagesStatus = enabled;
            return 1;
        }
    }
}
