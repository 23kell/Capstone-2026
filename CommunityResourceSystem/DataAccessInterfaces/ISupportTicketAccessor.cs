using DataDomain;
using System.Collections.Generic;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Interface for SupportTicket data access operations.
    ///                     CRS-SYS-40  — Create Support Ticket
    ///                     CRS-SYS-111 — View All Support Tickets
    ///                     CRS-SYS-112 — Update Support Ticket Status
    ///                     CRS-SYS-113 — Close a Resolved Support Ticket
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Added SelectTicketsByUser to support the user-facing
    ///                     My Tickets list (CRS-SYS-40 self-service loop). All
    ///                     existing methods are unchanged.
    /// </summary>
    public interface ISupportTicketAccessor
    {
        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Inserts a new SupportTicket with Status = Open.
        ///                     Used by both self-service (CRS-SYS-40) and admin
        ///                     create-on-behalf-of flows.
        ///                     Calls: sp_insert_support_ticket
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Updated comment — now wired up by CRS-SYS-40.
        /// </summary>
        int InsertSupportTicket(string userID, string subject, string description);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Retrieves all tickets optionally filtered by status.
        ///                     NULL status returns all tickets.
        ///                     Calls: sp_select_support_tickets_by_status
        ///                     CRS-SYS-111 — View All Support Tickets.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        List<SupportTicket> SelectTicketsByStatus(string status = null);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Retrieves all tickets owned by the given user, newest
        ///                     first. Backs the user-facing "My Tickets" list.
        ///                     Calls: sp_select_support_tickets_by_user
        ///                     CRS-SYS-40 — Create Support Ticket (self-service loop).
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        List<SupportTicket> SelectTicketsByUser(string userID);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Retrieves a single ticket by TicketID.
        ///                     Calls: sp_select_support_ticket_by_id
        ///                     CRS-SYS-111 — View All Support Tickets (detail drill-down).
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        SupportTicket SelectTicketByID(int ticketID);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Updates the status and optionally the reviewer of a ticket.
        ///                     Will not update a Closed ticket.
        ///                     Calls: sp_update_support_ticket_status
        ///                     CRS-SYS-112 — Update Support Ticket Status.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        int UpdateTicketStatus(int ticketID, string newStatus, string reviewerUserID);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Closes a ticket (sets status = Closed).
        ///                     Will not close an already-Closed ticket.
        ///                     Calls: sp_close_support_ticket
        ///                     CRS-SYS-113 — Close a Resolved Support Ticket.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        int CloseTicket(int ticketID);
    }
}
