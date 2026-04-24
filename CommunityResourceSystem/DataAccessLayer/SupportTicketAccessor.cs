using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            ADO.NET data access for the SupportTicket table.
    ///                     CRS-SYS-40  — Create Support Ticket
    ///                     CRS-SYS-111 — View All Support Tickets
    ///                     CRS-SYS-112 — Update Support Ticket Status
    ///                     CRS-SYS-113 — Close a Resolved Support Ticket
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Added SelectTicketsByUser implementation for the
    ///                     CRS-SYS-40 self-service My Tickets list. All existing
    ///                     methods preserved verbatim.
    /// </summary>
    public class SupportTicketAccessor : ISupportTicketAccessor
    {
        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Maps a SqlDataReader row to a SupportTicket domain object.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private SupportTicket MapReaderToTicket(SqlDataReader reader)
        {
            return new SupportTicket
            {
                TicketID = reader.GetInt32(reader.GetOrdinal("TicketID")),
                UserID = reader.GetString(reader.GetOrdinal("UserID")),
                TicketSubject = reader.GetString(reader.GetOrdinal("TicketSubject")),
                TicketDescription = reader.GetString(reader.GetOrdinal("TicketDescription")),
                TicketStatus = reader.GetString(reader.GetOrdinal("TicketStatus")),
                ReviewerAssigned = reader.IsDBNull(reader.GetOrdinal("ReviewerAssigned"))
                                    ? null
                                    : reader.GetString(reader.GetOrdinal("ReviewerAssigned")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt"))
                                    ? (DateTime?)null
                                    : reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Inserts a new SupportTicket with Status = Open.
        ///                     Used by both self-service (CRS-SYS-40) and admin
        ///                     create-on-behalf-of flows.
        ///                     Calls: sp_insert_support_ticket
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public int InsertSupportTicket(string userID, string subject, string description)
        {
            int newTicketID = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_support_ticket", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@TicketSubject", subject);
            cmd.Parameters.AddWithValue("@TicketDescription", description);

            var returnParam = new SqlParameter("@ReturnValue", SqlDbType.Int)
            {
                Direction = ParameterDirection.ReturnValue
            };
            cmd.Parameters.Add(returnParam);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                newTicketID = (int)returnParam.Value;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return newTicketID;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Retrieves all tickets optionally filtered by status.
        ///                     Calls: sp_select_support_tickets_by_status
        ///                     CRS-SYS-111 — View All Support Tickets.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public List<SupportTicket> SelectTicketsByStatus(string status = null)
        {
            var tickets = new List<SupportTicket>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_support_tickets_by_status", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TicketStatus", (object)status ?? DBNull.Value);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        tickets.Add(MapReaderToTicket(reader));
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return tickets;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Retrieves all tickets owned by the given user, newest
        ///                     first. Backs the user-facing My Tickets list.
        ///                     Calls: sp_select_support_tickets_by_user
        ///                     CRS-SYS-40 — Create Support Ticket (self-service loop).
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public List<SupportTicket> SelectTicketsByUser(string userID)
        {
            var tickets = new List<SupportTicket>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_support_tickets_by_user", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        tickets.Add(MapReaderToTicket(reader));
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return tickets;
        }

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
        public SupportTicket SelectTicketByID(int ticketID)
        {
            SupportTicket ticket = null;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_support_ticket_by_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TicketID", ticketID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows && reader.Read())
                {
                    ticket = MapReaderToTicket(reader);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return ticket;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Updates ticket status and reviewer.
        ///                     Calls: sp_update_support_ticket_status
        ///                     CRS-SYS-112 — Update Support Ticket Status.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public int UpdateTicketStatus(int ticketID, string newStatus, string reviewerUserID)
        {
            int rowsAffected = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_support_ticket_status", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TicketID", ticketID);
            cmd.Parameters.AddWithValue("@NewStatus", newStatus);
            cmd.Parameters.AddWithValue("@ReviewerUserID",
                (object)reviewerUserID ?? DBNull.Value);

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return rowsAffected;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Closes a ticket (sets status = Closed).
        ///                     Calls: sp_close_support_ticket
        ///                     CRS-SYS-113 — Close a Resolved Support Ticket.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public int CloseTicket(int ticketID)
        {
            int rowsAffected = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_close_support_ticket", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TicketID", ticketID);

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return rowsAffected;
        }
    }
}
