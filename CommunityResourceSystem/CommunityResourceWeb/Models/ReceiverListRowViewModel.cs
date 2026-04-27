using System;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Caspian Wilson, Cursor
    /// Created: 04/17/2026
    /// Summary: Lightweight row model for the Receiving Record "Receiver List" table.
    /// Last Updated By: Caspian Wilson, Cursor
    /// Last Updated: 04/17/2026
    /// What Was Changed: Added attribution summary indicating this was written by Caspian Wilson and Cursor.
    /// </summary>
    public class ReceiverListRowViewModel
    {
        public string ReceivingUserID { get; set; } = string.Empty;
        public string? Email { get; set; }
        public int? LatestReceivingRecordID { get; set; }
    }
}

