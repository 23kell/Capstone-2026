using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Data.SqlClient;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 01/26/2026
    /// Summary: The Data Accessor Class for Course Announcements
    /// Last Updated By: Former Team Member
    /// Last Updated: 01/26/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public class AnnouncementAccessor : IAnnouncementAccessor
    {
        /// <summary>
        /// Creator: Former Team Member
        /// Created: 01/26/2026
        /// Summary: The data access method for inserting a new Course Announcement
        /// Last Updated By: Former Team Member
        /// Last Updated: 01/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertAnnouncement(string announcementTitle, string announcementDetails, string announcementType, string importance, string location, DateTime? beginDisplayAt, DateTime? endDisplayAt, DateTime? importantDateTime, string groupsName)
        {
            int rows = 0;

            // ADO.NET needs a connection
            var conn = DBConnection.GetConnection();

            // next, we need command
            var cmdText = "sp_insert_announcement";

            // creat a command object from the connection and command text
            var cmd = new SqlCommand(cmdText, conn);

            // set the command type
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            // add parameters
            cmd.Parameters.Add("@AnnouncementTitle", System.Data.SqlDbType.NVarChar);
            cmd.Parameters.Add("@AnnouncementDetails", System.Data.SqlDbType.Text);
            cmd.Parameters.Add("@AnnouncementType", System.Data.SqlDbType.NVarChar);
            cmd.Parameters.Add("@Importance", System.Data.SqlDbType.NVarChar);
            cmd.Parameters.Add("@Location", System.Data.SqlDbType.NVarChar);
            cmd.Parameters.Add("@BeginDisplayAt", System.Data.SqlDbType.DateTime).IsNullable = true;
            cmd.Parameters.Add("@EndDisplayAt", System.Data.SqlDbType.DateTime).IsNullable = true;
            cmd.Parameters.Add("@ImportantDateTime", System.Data.SqlDbType.DateTime).IsNullable = true;
            cmd.Parameters.Add("@GroupsName", System.Data.SqlDbType.NVarChar);

            // parameter values
            cmd.Parameters["@AnnouncementTitle"].Value = announcementTitle;
            cmd.Parameters["@AnnouncementDetails"].Value = announcementDetails;
            cmd.Parameters["@AnnouncementType"].Value = announcementType;
            cmd.Parameters["@Importance"].Value = importance;
            cmd.Parameters["@Location"].Value = location;
            cmd.Parameters["@BeginDisplayAt"].Value = beginDisplayAt ?? (object)DBNull.Value; ;
            cmd.Parameters["@EndDisplayAt"].Value = endDisplayAt ?? (object)DBNull.Value; ;
            cmd.Parameters["@ImportantDateTime"].Value = importantDateTime ?? (object)DBNull.Value; ;
            cmd.Parameters["@GroupsName"].Value = groupsName;

            // we need to open a connection, execute the command
            // and capture the results in a try block

            try
            {
                // open connection
                conn.Open();

                // execute the command and capture the results
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            // Return the new Announcement from the Database
            return rows;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 01/26/2026
        /// Summary: The data access method for updating an existing Course Announcement by its ID
        /// Last Updated By: Former Team Member
        /// Last Updated: 01/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateAnnouncement
            (
                string announcementID,

                string announcementTitle,
                string announcementDetails,
                string announcementType,
                string importance,
                string location,
                DateTime? beginDisplayAt,
                DateTime? endDisplayAt,
                DateTime? importantDateTime,
                string groupsName,

                string newAnnouncementTitle,
                string newAnnouncementDetails,
                string newAnnouncementType,
                string newImportance,
                string newLocation,
                DateTime? newBeginDisplayAt,
                DateTime? newEndDisplayAt,
                DateTime? newImportantDateTime,
                string newGroupsName
            )
        {
            int rows = 0;

            // ADO.NET needs a connection
            var conn = DBConnection.GetConnection();

            // next, we need command
            var cmdText = "sp_update_announcement";

            // creat a command object from the connection and command text
            var cmd = new SqlCommand(cmdText, conn);

            // set the command type
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            // add parameters
            cmd.Parameters.Add("@AnnouncementID", System.Data.SqlDbType.NVarChar);

            cmd.Parameters.Add("@AnnouncementTitle", System.Data.SqlDbType.NVarChar);
            cmd.Parameters.Add("@AnnouncementDetails", System.Data.SqlDbType.Text);
            cmd.Parameters.Add("@AnnouncementType", System.Data.SqlDbType.NVarChar);
            cmd.Parameters.Add("@Importance", System.Data.SqlDbType.NVarChar);
            cmd.Parameters.Add("@Location", System.Data.SqlDbType.NVarChar);
            cmd.Parameters.Add("@BeginDisplayAt", System.Data.SqlDbType.DateTime).IsNullable = true;
            cmd.Parameters.Add("@EndDisplayAt", System.Data.SqlDbType.DateTime).IsNullable = true;
            cmd.Parameters.Add("@ImportantDateTime", System.Data.SqlDbType.DateTime).IsNullable = true;
            cmd.Parameters.Add("@GroupsName", System.Data.SqlDbType.NVarChar);

            cmd.Parameters.Add("@NewAnnouncementTitle", System.Data.SqlDbType.NVarChar);
            cmd.Parameters.Add("@NewAnnouncementDetails", System.Data.SqlDbType.Text);
            cmd.Parameters.Add("@NewAnnouncementType", System.Data.SqlDbType.NVarChar);
            cmd.Parameters.Add("@NewImportance", System.Data.SqlDbType.NVarChar);
            cmd.Parameters.Add("@NewLocation", System.Data.SqlDbType.NVarChar);
            cmd.Parameters.Add("@NewBeginDisplayAt", System.Data.SqlDbType.DateTime).IsNullable = true;
            cmd.Parameters.Add("@NewEndDisplayAt", System.Data.SqlDbType.DateTime).IsNullable = true;
            cmd.Parameters.Add("@NewImportantDateTime", System.Data.SqlDbType.DateTime).IsNullable = true;
            cmd.Parameters.Add("@NewGroupsName", System.Data.SqlDbType.NVarChar);

            // parameter values
            cmd.Parameters["@AnnouncementID"].Value = announcementID;

            // Existing Announcement values
            cmd.Parameters["@AnnouncementTitle"].Value = announcementTitle;
            cmd.Parameters["@AnnouncementDetails"].Value = announcementDetails;
            cmd.Parameters["@AnnouncementType"].Value = announcementType;
            cmd.Parameters["@Importance"].Value = importance;
            cmd.Parameters["@Location"].Value = location;
            cmd.Parameters["@BeginDisplayAt"].Value = beginDisplayAt ?? (object)DBNull.Value;
            cmd.Parameters["@EndDisplayAt"].Value = endDisplayAt ?? (object)DBNull.Value;
            cmd.Parameters["@ImportantDateTime"].Value = importantDateTime ?? (object)DBNull.Value;
            cmd.Parameters["@GroupsName"].Value = groupsName;

            // New Announcement values
            cmd.Parameters["@NewAnnouncementTitle"].Value = newAnnouncementTitle;
            cmd.Parameters["@NewAnnouncementDetails"].Value = newAnnouncementDetails;
            cmd.Parameters["@NewAnnouncementType"].Value = newAnnouncementType;
            cmd.Parameters["@NewImportance"].Value = newImportance;
            cmd.Parameters["@NewLocation"].Value = newLocation;
            cmd.Parameters["@NewBeginDisplayAt"].Value = newBeginDisplayAt ?? (object)DBNull.Value;
            cmd.Parameters["@NewEndDisplayAt"].Value = newEndDisplayAt ?? (object)DBNull.Value;
            cmd.Parameters["@NewImportantDateTime"].Value = newImportantDateTime ?? (object)DBNull.Value;
            cmd.Parameters["@NewGroupsName"].Value = newGroupsName;

            // we need to open a connection, execute the command
            // and capture the results in a try block

            try
            {
                // open connection
                conn.Open();

                // execute the command and capture the results
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            // Return the new Announcement from the Database
            return rows;
        }


        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/09/2026
        /// Summary: Selects an existing Course Announcement by its ID.
        /// Last Updated By: Former Team Member
        /// Last Updated: 02/09/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public Announcement SelectAnnouncementByID(string announcementID)
        {
            Announcement announcement = null;

            // ADO.NET needs a connection
            var conn = DBConnection.GetConnection();

            // next, we need command
            var cmdText = "sp_select_announcement_by_id";

            // creat a command object from the connection and command text
            var cmd = new SqlCommand(cmdText, conn);

            // set the command type
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            // add parameters
            cmd.Parameters.
                Add("@AnnouncementID", System.Data.SqlDbType.NVarChar);

            // parameter values
            cmd.Parameters["@AnnouncementID"].Value = announcementID;

            // we need to open a connection, execute the command
            // and capture the results in a try block

            try
            {
                // open connection
                conn.Open();

                // execute the command and capture the results
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();

                    announcement = new Announcement()
                    {
                        AnnouncementID = reader.GetString(0),
                        AnnouncementTitle = reader.GetString(1),
                        AnnouncementDetails = reader.GetString(2),
                        AnnouncementType = reader.GetString(3),
                        Importance = reader.GetString(4),
                        Location = reader.GetString(5),
                        BeginDisplayAt = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                        EndDisplayAt = reader.IsDBNull(7) ? (DateTime?)null : reader.GetDateTime(7),
                        ImportantDateTime = reader.IsDBNull(8) ? (DateTime?)null : reader.GetDateTime(8),
                        GroupsName = reader.IsDBNull(9) ? string.Empty : reader.GetString(9),
                    };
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

            return announcement;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Selects announcements ordered most recent first.
        ///                     When activeOnly is true, the stored procedure
        ///                     filters by BeginDisplayAt <= GETDATE() and
        ///                     EndDisplayAt >= GETDATE() (with NULL-safe handling).
        ///                     Calls: sp_select_announcements.
        ///                     Uses the same positional reader mapping as
        ///                     SelectAnnouncementByID for column consistency.
        ///                     CRS-SP-63 — View announcement list
        ///                     CRS-SP-64 — Sidebar recent announcements.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public List<Announcement> SelectAnnouncements(bool activeOnly)
        {
            var announcements = new List<Announcement>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_announcements";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@ActiveOnly", System.Data.SqlDbType.Bit);
            cmd.Parameters["@ActiveOnly"].Value = activeOnly ? 1 : 0;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    // Positional mapping matches sp_select_announcement_by_id
                    // and Former Team Member's existing SelectAnnouncementByID reader code.
                    // Column 9 is GroupsName (formerly Addressees).
                    var announcement = new Announcement
                    {
                        AnnouncementID = reader.GetString(0),
                        AnnouncementTitle = reader.GetString(1),
                        AnnouncementDetails = reader.GetString(2),
                        AnnouncementType = reader.GetString(3),
                        Importance = reader.GetString(4),
                        Location = reader.GetString(5),
                        BeginDisplayAt = reader.IsDBNull(6)
                                                ? (DateTime?)null
                                                : reader.GetDateTime(6),
                        EndDisplayAt = reader.IsDBNull(7)
                                                ? (DateTime?)null
                                                : reader.GetDateTime(7),
                        ImportantDateTime = reader.IsDBNull(8)
                                                ? (DateTime?)null
                                                : reader.GetDateTime(8),
                        GroupsName = reader.IsDBNull(9)
                                                ? string.Empty
                                                : reader.GetString(9)
                    };
                    announcements.Add(announcement);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return announcements;
        }


    }
}
