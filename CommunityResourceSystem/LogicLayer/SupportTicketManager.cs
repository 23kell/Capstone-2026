using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;

namespace LogicLayer
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            Business logic for SupportTicket operations.
    ///                     CRS-SYS-40  — Create Support Ticket
    ///                     CRS-SYS-111 — View All Support Tickets
    ///                     CRS-SYS-112 — Update Support Ticket Status
    ///                     CRS-SYS-113 — Close a Resolved Support Ticket
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Added AddSupportTicket and GetTicketsByUser to support
    ///                     the CRS-SYS-40 self-service create flow and the
    ///                     "My Tickets" submission tracking list. All existing
    ///                     methods preserved verbatim.
    /// </summary>
    public class SupportTicketManager : ISupportTicketManager
    {
        private readonly ISupportTicketAccessor _accessor;

        private static readonly string[] ValidStatuses =
        {
            "Open", "In Progress", "Resolved", "Closed"
        };

        // Field length limits — MUST match the column constraints in
        // must_have_db.sql (TicketSubject = nvarchar(255)).
        private const int MaxSubjectLength = 255;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Default constructor — creates its own real accessor.
        ///                     Used by the presentation layer. Follows n-tier pattern.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public SupportTicketManager()
        {
            _accessor = new SupportTicketAccessor();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Overloaded constructor for unit testing with fakes.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public SupportTicketManager(ISupportTicketAccessor accessor)
        {
            _accessor = accessor
                ?? throw new ArgumentNullException(nameof(accessor));
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Validates input and creates a new support ticket.
        ///                     Status defaults to Open server-side. Used by both
        ///                     self-service submission and admin "create on behalf
        ///                     of" flows.
        ///                     CRS-SYS-40 — Create Support Ticket.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public int AddSupportTicket(string userID, string subject, string description)
        {
            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ArgumentException("User ID is required.", nameof(userID));
            }

            if (string.IsNullOrWhiteSpace(subject))
            {
                throw new ArgumentException("Subject is required.", nameof(subject));
            }

            if (subject.Length > MaxSubjectLength)
            {
                throw new ArgumentException(
                    $"Subject cannot exceed {MaxSubjectLength} characters.",
                    nameof(subject));
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Description is required.", nameof(description));
            }

            int newTicketID = 0;

            try
            {
                newTicketID = _accessor.InsertSupportTicket(
                    userID.Trim(),
                    subject.Trim(),
                    description.Trim());
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return newTicketID;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Returns all tickets submitted by the given user,
        ///                     newest first. Backs the user-facing My Tickets list.
        ///                     CRS-SYS-40 — Create Support Ticket (self-service loop).
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public List<SupportTicket> GetTicketsByUser(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
            {
                throw new ArgumentException("User ID is required.", nameof(userID));
            }

            List<SupportTicket> tickets = null;

            try
            {
                tickets = _accessor.SelectTicketsByUser(userID);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return tickets;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Returns tickets filtered by status. Null returns all.
        ///                     CRS-SYS-111 — View All Support Tickets.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public List<SupportTicket> GetTicketsByStatus(string status = null)
        {
            List<SupportTicket> tickets = null;

            try
            {
                tickets = _accessor.SelectTicketsByStatus(status);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return tickets;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Returns a single ticket by ID, or null if not found.
        ///                     CRS-SYS-111 — View All Support Tickets (detail).
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public SupportTicket GetTicketByID(int ticketID)
        {
            SupportTicket ticket = null;

            try
            {
                ticket = _accessor.SelectTicketByID(ticketID);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ticket;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Validates the new status value and calls the accessor
        ///                     to update the ticket.
        ///                     CRS-SYS-112 — Update Support Ticket Status.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public bool UpdateTicketStatus(int ticketID, string newStatus,
                                       string reviewerUserID = null)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                throw new ArgumentException("New status is required.");
            }

            bool valid = false;
            foreach (var s in ValidStatuses)
            {
                if (s.Equals(newStatus, StringComparison.OrdinalIgnoreCase))
                {
                    valid = true;
                    break;
                }
            }

            if (!valid)
            {
                throw new ArgumentException(
                    "Status must be: Open, In Progress, Resolved, or Closed.");
            }

            int rows = 0;

            try
            {
                rows = _accessor.UpdateTicketStatus(ticketID, newStatus, reviewerUserID);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            if (rows == 0)
            {
                throw new InvalidOperationException(
                    "Ticket could not be updated. It may not exist or may already be Closed.");
            }

            return true;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Closes a support ticket.
        ///                     CRS-SYS-113 — Close a Resolved Support Ticket.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public bool CloseTicket(int ticketID)
        {
            int rows = 0;

            try
            {
                rows = _accessor.CloseTicket(ticketID);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            if (rows == 0)
            {
                throw new InvalidOperationException(
                    "Ticket could not be closed. It may not exist or may already be Closed.");
            }

            return true;
        }
    }
}
