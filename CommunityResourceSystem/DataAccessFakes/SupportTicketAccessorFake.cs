using DataAccessInterfaces;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            In-memory fake for ISupportTicketAccessor.
    ///                     Pre-seeded with three tickets covering Open,
    ///                     In Progress, and Resolved statuses.
    ///                     CRS-SYS-40  — Create Support Ticket
    ///                     CRS-SYS-111 — View All Support Tickets
    ///                     CRS-SYS-112 — Update Support Ticket Status
    ///                     CRS-SYS-113 — Close a Resolved Support Ticket
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Added SelectTicketsByUser implementation. All existing
    ///                     seed data and other methods preserved verbatim.
    /// </summary>
    public class SupportTicketAccessorFake : ISupportTicketAccessor
    {
        private List<SupportTicket> _tickets;
        private int _nextID = 4;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Seeds three tickets: ID 1 Open, ID 2 In Progress, ID 3 Resolved.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public SupportTicketAccessorFake()
        {
            _tickets = new List<SupportTicket>
            {
                new SupportTicket
                {
                    TicketID          = 1,
                    UserID            = "11111111-1111-1111-1111-111111111111",
                    TicketSubject     = "Cannot log in to my account",
                    TicketDescription = "Invalid credentials error even after password reset.",
                    TicketStatus      = "Open",
                    CreatedAt         = DateTime.Now.AddDays(-2)
                },
                new SupportTicket
                {
                    TicketID          = 2,
                    UserID            = "22222222-2222-2222-2222-222222222222",
                    TicketSubject     = "Walk-in service list not loading",
                    TicketDescription = "Page spins and never loads in Chrome or Edge.",
                    TicketStatus      = "In Progress",
                    ReviewerAssigned  = "admin-001",
                    CreatedAt         = DateTime.Now.AddDays(-5),
                    UpdatedAt         = DateTime.Now.AddDays(-3)
                },
                new SupportTicket
                {
                    TicketID          = 3,
                    UserID            = "33333333-3333-3333-3333-333333333333",
                    TicketSubject     = "Profile photo not saving",
                    TicketDescription = "Old photo still shows after uploading and saving.",
                    TicketStatus      = "Resolved",
                    ReviewerAssigned  = "admin-001",
                    CreatedAt         = DateTime.Now.AddDays(-10),
                    UpdatedAt         = DateTime.Now.AddDays(-7)
                }
            };
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Adds a ticket and returns the new ID.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public int InsertSupportTicket(string userID, string subject, string description)
        {
            var ticket = new SupportTicket
            {
                TicketID = _nextID++,
                UserID = userID,
                TicketSubject = subject,
                TicketDescription = description,
                TicketStatus = "Open",
                CreatedAt = DateTime.Now
            };
            _tickets.Add(ticket);
            return ticket.TicketID;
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
        public List<SupportTicket> SelectTicketsByStatus(string status = null)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return _tickets.OrderBy(t => t.CreatedAt).ToList();
            }

            return _tickets
                .Where(t => t.TicketStatus.Equals(status, StringComparison.OrdinalIgnoreCase))
                .OrderBy(t => t.CreatedAt)
                .ToList();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Returns tickets owned by the given user, newest first.
        ///                     CRS-SYS-40 — Create Support Ticket (self-service loop).
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public List<SupportTicket> SelectTicketsByUser(string userID)
        {
            if (string.IsNullOrWhiteSpace(userID))
            {
                return new List<SupportTicket>();
            }

            return _tickets
                .Where(t => string.Equals(t.UserID, userID, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(t => t.CreatedAt)
                .ToList();
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Returns a single ticket by ID or null.
        ///                     CRS-SYS-111 — View All Support Tickets (detail).
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public SupportTicket SelectTicketByID(int ticketID)
        {
            return _tickets.FirstOrDefault(t => t.TicketID == ticketID);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Updates status and reviewer. Returns 0 if Closed.
        ///                     CRS-SYS-112 — Update Support Ticket Status.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public int UpdateTicketStatus(int ticketID, string newStatus, string reviewerUserID)
        {
            var ticket = _tickets.FirstOrDefault(t => t.TicketID == ticketID);
            if (ticket == null) return 0;
            if (ticket.TicketStatus.Equals("Closed", StringComparison.OrdinalIgnoreCase)) return 0;

            ticket.TicketStatus = newStatus;
            if (!string.IsNullOrWhiteSpace(reviewerUserID))
            {
                ticket.ReviewerAssigned = reviewerUserID;
            }
            ticket.UpdatedAt = DateTime.Now;
            return 1;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Closes a ticket. Returns 0 if already Closed or not found.
        ///                     CRS-SYS-113 — Close a Resolved Support Ticket.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public int CloseTicket(int ticketID)
        {
            var ticket = _tickets.FirstOrDefault(t => t.TicketID == ticketID);
            if (ticket == null) return 0;
            if (ticket.TicketStatus.Equals("Closed", StringComparison.OrdinalIgnoreCase)) return 0;

            ticket.TicketStatus = "Closed";
            ticket.UpdatedAt = DateTime.Now;
            return 1;
        }
    }
}
