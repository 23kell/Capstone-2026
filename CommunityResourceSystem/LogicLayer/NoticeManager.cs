using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 03/01/2026
    /// Summary: Validates notice input and uses INoticeAccessor to create, update, deactivate, and retrieve Notice records.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/28/2026
    /// What Was Changed: Added a parameterless constructor so the presentation layer can use NoticeManager without directly referencing DataAccessLayer.
    /// </Summary>
    /// </summary>
    public class NoticeManager : INoticeManager
    {
        private readonly INoticeAccessor _noticeAccessor;

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/28/2026
        /// Summary: Initializes NoticeManager with the default NoticeAccessor implementation.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public NoticeManager()
        {
            try
            {
                _noticeAccessor = new NoticeAccessor();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while creating NoticeManager.", ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Initializes NoticeManager with an INoticeAccessor dependency for data access.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public NoticeManager(INoticeAccessor noticeAccessor)
        {
            try
            {
                if (Object.Equals(noticeAccessor, null))
                {
                    throw new ArgumentNullException(nameof(noticeAccessor));
                }

                _noticeAccessor = noticeAccessor;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while creating NoticeManager.", ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Validates and inserts a new Notice record, generating a NoticeID when one is not provided.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public int CreateNotice(Notice notice)
        {
            try
            {
                ValidateNotice(notice);

                if (string.IsNullOrWhiteSpace(notice.NoticeID))
                {
                    notice.NoticeID = Guid.NewGuid().ToString().ToLower();
                }

                notice.Active = true;

                return _noticeAccessor.InsertNotice(notice);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while creating the notice.", ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Validates and updates an existing Notice record by NoticeID.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public int UpdateNotice(Notice notice)
        {
            try
            {
                ValidateNotice(notice);

                if (string.IsNullOrWhiteSpace(notice.NoticeID))
                {
                    throw new ArgumentException("NoticeID is required for update.");
                }

                return _noticeAccessor.UpdateNoticeById(notice);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while updating the notice.", ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Deactivates a Notice record by NoticeID.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public int DeactivateNotice(string noticeId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(noticeId))
                {
                    throw new ArgumentException("noticeId is required.");
                }

                return _noticeAccessor.DeactivateNoticeById(noticeId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while deactivating the notice.", ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Retrieves a single Notice record by NoticeID.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/11/2026
        /// What Was Changed: Added support for viewing notice details and loading notices for editing.
        /// </Summary>
        /// </summary>
        public Notice GetNoticeById(string noticeId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(noticeId))
                {
                    throw new ArgumentException("noticeId is required.");
                }

                return _noticeAccessor.SelectNoticeById(noticeId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while retrieving the notice.", ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Retrieves active Notice records for the specified target filters.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public List<Notice> GetActiveNotices(string targetType, string targetId)
        {
            try
            {
                return _noticeAccessor.SelectActiveNotices(targetType, targetId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while retrieving active notices.", ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Validates Notice fields to ensure required values are present and time windows are valid.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void ValidateNotice(Notice notice)
        {
            if (Object.Equals(notice, null))
            {
                throw new ArgumentNullException(nameof(notice));
            }

            if (string.IsNullOrWhiteSpace(notice.Title))
            {
                throw new ArgumentException("Title is required.");
            }

            if (string.IsNullOrWhiteSpace(notice.Body))
            {
                throw new ArgumentException("Body is required.");
            }

            if (notice.Title.Length > 150)
            {
                throw new ArgumentException("Title must be 150 characters or less.");
            }

            if (notice.StartsAt.HasValue && notice.EndsAt.HasValue)
            {
                if (notice.EndsAt.Value < notice.StartsAt.Value)
                {
                    throw new ArgumentException("EndsAt must be after StartsAt.");
                }
            }
        }
    }
}