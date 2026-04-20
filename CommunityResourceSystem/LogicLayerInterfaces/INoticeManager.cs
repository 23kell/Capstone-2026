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
    /// Created: 03/01/2026
    /// Summary: Defines business logic operations for creating and managing system notices.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/11/2026
    /// What Was Changed: Added GetNoticeById for notice detail and edit retrieval.
    /// </Summary>
    /// </summary>
    public interface INoticeManager
    {
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Creates a new Notice after business validation.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        int CreateNotice(Notice notice);

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Updates an existing Notice after business validation.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        int UpdateNotice(Notice notice);

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Deactivates a Notice by NoticeID.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        int DeactivateNotice(string noticeId);

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Retrieves a single Notice by NoticeID for details or editing.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/11/2026
        /// What Was Changed: Added support for viewing details of a notice.
        /// </Summary>
        /// </summary>
        Notice GetNoticeById(string noticeId);

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Retrieves active Notice records filtered by target type and target id.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        List<Notice> GetActiveNotices(string targetType, string targetId);


        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Retrieves whether notifications are enabled or disabled for the specified user.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        bool GetNotificationStatus(string userId);

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Updates the notification preference (enabled or disabled) for the specified user.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        int UpdateNotificationStatus(string userId, bool enabled);
    }
}