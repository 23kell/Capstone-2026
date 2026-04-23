using DataDomain;
using System.Collections.Generic;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Logic layer interface for SupportTicket operations.
    ///                     CRS-SYS-40  — Create Support Ticket
    ///                     CRS-SYS-111 — View All Support Tickets
    ///                     CRS-SYS-112 — Update Support Ticket Status
    ///                     CRS-SYS-113 — Close a Resolved Support Ticket
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Added AddSupportTicket and GetTicketsByUser to support
    ///                     CRS-SYS-40 (user self-service create + My Tickets list
    ///                     so users can track their own submissions). All existing
    ///                     methods are unchanged.
    /// </summary>
    public interface ISupportTicketManager
    {
        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Creates a new support ticket on behalf of a user.
        ///                     Status defaults to Open. Used by both self-service
        ///                     submission and admin "create on behalf of" flows.
        ///                     CRS-SYS-40 — Create Support Ticket.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="userID">UserID the ticket belongs to (required).</param>
        /// <param name="subject">Short subject line, 1-255 chars (required).</param>
        /// <param name="description">Full description (required).</param>
        /// <returns>The new TicketID assigned by the database.</returns>
        /// <exception cref="System.ArgumentException">Field validation failed.</exception>
        int AddSupportTicket(string userID, string subject, string description);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Returns all tickets submitted by a specific user,
        ///                     newest first. Backs the user-facing "My Tickets" list
        ///                     so users can track their own submissions.
        ///                     CRS-SYS-40 — Create Support Ticket (self-service loop).
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <param name="userID">UserID to filter by (required).</param>
        /// <returns>List of tickets (empty list if none).</returns>
        /// <exception cref="System.ArgumentException">userID is null or empty.</exception>
        List<SupportTicket> GetTicketsByUser(string userID);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Returns all tickets optionally filtered by status.
        ///                     Null status returns all tickets.
        ///                     CRS-SYS-111 — View All Support Tickets.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        List<SupportTicket> GetTicketsByStatus(string status = null);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Returns a single ticket by ID, or null if not found.
        ///                     CRS-SYS-111 — View All Support Tickets (detail).
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        SupportTicket GetTicketByID(int ticketID);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Updates the status and optionally the assigned reviewer
        ///                     of a support ticket.
        ///                     CRS-SYS-112 — Update Support Ticket Status.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <exception cref="System.InvalidOperationException">
        ///     Ticket not found, already Closed, or invalid status value.
        /// </exception>
        bool UpdateTicketStatus(int ticketID, string newStatus,
                                string reviewerUserID = null);

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Closes a support ticket. Ticket must not already be Closed.
        ///                     CRS-SYS-113 — Close a Resolved Support Ticket.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        /// <exception cref="System.InvalidOperationException">
        ///     Ticket not found or already Closed.
        /// </exception>
        bool CloseTicket(int ticketID);
    }
}
