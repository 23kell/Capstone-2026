using System;

namespace DataDomain
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Domain model for a Support Ticket.
    ///                     Maps to the SupportTicket table in the database.
    ///                     Status values: Open | In Progress | Resolved | Closed.
    ///                     CRS-SYS-111 — View All Support Tickets
    ///                     CRS-SYS-112 — Update Support Ticket Status
    ///                     CRS-SYS-113 — Close a Resolved Support Ticket
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class SupportTicket
    {
        public int TicketID { get; set; }
        public string UserID { get; set; }
        public string TicketSubject { get; set; }
        public string TicketDescription { get; set; }
        public string TicketStatus { get; set; }
        public string ReviewerAssigned { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Default constructor. Sets status to Open.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public SupportTicket()
        {
            TicketStatus = "Open";
            CreatedAt = DateTime.Now;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Returns true when the ticket can still be acted on.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public bool IsOpen => !TicketStatus.Equals("Closed", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Debug string.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public override string ToString()
        {
            return $"[Ticket #{TicketID}] {TicketSubject} ({TicketStatus})";
        }
    }
}