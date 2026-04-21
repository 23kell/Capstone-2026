using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DataAccessLayer
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 03/01/2026
    /// Summary: Implements INoticeAccessor by executing Notice stored procedures against the communityDb database.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/11/2026
    /// What Was Changed: Added SelectNoticeById support for notice detail and edit retrieval.
    /// </Summary>
    /// </summary>
    public class NoticeAccessor : INoticeAccessor
    {
        private const string _insertNoticeProcedureName = "sp_insert_notice";
        private const string _selectActiveNoticesProcedureName = "sp_select_active_notices";
        private const string _selectNoticeByIdProcedureName = "sp_select_notice_by_id";
        private const string _updateNoticeByIdProcedureName = "sp_update_notice_by_id";
        private const string _deactivateNoticeByIdProcedureName = "sp_deactivate_notice_by_id";

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Inserts a Notice record by calling the sp_insert_notice stored procedure.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public int InsertNotice(Notice notice)
        {
            int rowsAffected = 0;

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(_insertNoticeProcedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@NoticeID", notice.NoticeID);
                    command.Parameters.AddWithValue("@Title", notice.Title);
                    command.Parameters.AddWithValue("@Body", notice.Body);

                    AddParameterStringOrDbNull(command, "@TargetType", notice.TargetType);
                    AddParameterStringOrDbNull(command, "@TargetID", notice.TargetID);
                    AddParameterNullableDateTimeOrDbNull(command, "@StartsAt", notice.StartsAt);
                    AddParameterNullableDateTimeOrDbNull(command, "@EndsAt", notice.EndsAt);
                    AddParameterStringOrDbNull(command, "@CreatedByUserID", notice.CreatedByUserID);

                    command.Parameters.AddWithValue("@Active", notice.Active);

                    SqlParameter returnValue = new SqlParameter
                    {
                        Direction = ParameterDirection.ReturnValue
                    };
                    command.Parameters.Add(returnValue);

                    connection.Open();
                    command.ExecuteNonQuery();

                    rowsAffected = Convert.ToInt32(returnValue.Value);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while inserting the notice.", ex);
            }

            return rowsAffected;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/11/2026
        /// Summary: Retrieves a single Notice record by NoticeID using the sp_select_notice_by_id stored procedure.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/11/2026
        /// What Was Changed: Added support for viewing notice details and editing an existing notice.
        /// </Summary>
        /// </summary>
        public Notice SelectNoticeById(string noticeId)
        {
            Notice notice = null;

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(_selectNoticeByIdProcedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@NoticeID", noticeId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            notice = new Notice
                            {
                                NoticeID = reader["NoticeID"].ToString(),
                                Title = reader["Title"].ToString(),
                                Body = reader["Body"].ToString(),
                                TargetType = Object.Equals(reader["TargetType"], DBNull.Value) ? null : reader["TargetType"].ToString(),
                                TargetID = Object.Equals(reader["TargetID"], DBNull.Value) ? null : reader["TargetID"].ToString(),
                                StartsAt = Object.Equals(reader["StartsAt"], DBNull.Value) ? (DateTime?)null : Convert.ToDateTime(reader["StartsAt"]),
                                EndsAt = Object.Equals(reader["EndsAt"], DBNull.Value) ? (DateTime?)null : Convert.ToDateTime(reader["EndsAt"]),
                                CreatedByUserID = Object.Equals(reader["CreatedByUserID"], DBNull.Value) ? null : reader["CreatedByUserID"].ToString(),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                                UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"]),
                                Active = Convert.ToBoolean(reader["Active"])
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while selecting the notice by id.", ex);
            }

            return notice;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Retrieves active Notice records filtered by targetType and targetId using sp_select_active_notices.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public List<Notice> SelectActiveNotices(string targetType, string targetId)
        {
            List<Notice> notices = new List<Notice>();

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(_selectActiveNoticesProcedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    AddParameterStringOrDbNull(command, "@TargetType", targetType);
                    AddParameterStringOrDbNull(command, "@TargetID", targetId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Notice notice = new Notice
                            {
                                NoticeID = reader["NoticeID"].ToString(),
                                Title = reader["Title"].ToString(),
                                Body = reader["Body"].ToString(),
                                TargetType = Object.Equals(reader["TargetType"], DBNull.Value) ? null : reader["TargetType"].ToString(),
                                TargetID = Object.Equals(reader["TargetID"], DBNull.Value) ? null : reader["TargetID"].ToString(),
                                StartsAt = Object.Equals(reader["StartsAt"], DBNull.Value) ? (DateTime?)null : Convert.ToDateTime(reader["StartsAt"]),
                                EndsAt = Object.Equals(reader["EndsAt"], DBNull.Value) ? (DateTime?)null : Convert.ToDateTime(reader["EndsAt"]),
                                CreatedByUserID = Object.Equals(reader["CreatedByUserID"], DBNull.Value) ? null : reader["CreatedByUserID"].ToString(),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                                UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"]),
                                Active = Convert.ToBoolean(reader["Active"])
                            };

                            notices.Add(notice);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while selecting active notices.", ex);
            }

            return notices;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Updates a Notice record by NoticeID using the sp_update_notice_by_id stored procedure.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public int UpdateNoticeById(Notice notice)
        {
            int rowsAffected = 0;

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(_updateNoticeByIdProcedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@NoticeID", notice.NoticeID);
                    command.Parameters.AddWithValue("@Title", notice.Title);
                    command.Parameters.AddWithValue("@Body", notice.Body);

                    AddParameterStringOrDbNull(command, "@TargetType", notice.TargetType);
                    AddParameterStringOrDbNull(command, "@TargetID", notice.TargetID);
                    AddParameterNullableDateTimeOrDbNull(command, "@StartsAt", notice.StartsAt);
                    AddParameterNullableDateTimeOrDbNull(command, "@EndsAt", notice.EndsAt);

                    command.Parameters.AddWithValue("@Active", notice.Active);

                    SqlParameter returnValue = new SqlParameter
                    {
                        Direction = ParameterDirection.ReturnValue
                    };
                    command.Parameters.Add(returnValue);

                    connection.Open();
                    command.ExecuteNonQuery();

                    rowsAffected = Convert.ToInt32(returnValue.Value);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while updating the notice.", ex);
            }

            return rowsAffected;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Deactivates a Notice record by NoticeID using the sp_deactivate_notice_by_id stored procedure.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public int DeactivateNoticeById(string noticeId)
        {
            int rowsAffected = 0;

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(_deactivateNoticeByIdProcedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@NoticeID", noticeId);

                    SqlParameter returnValue = new SqlParameter
                    {
                        Direction = ParameterDirection.ReturnValue
                    };
                    command.Parameters.Add(returnValue);

                    connection.Open();
                    command.ExecuteNonQuery();

                    rowsAffected = Convert.ToInt32(returnValue.Value);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while deactivating the notice.", ex);
            }

            return rowsAffected;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Adds a string parameter to a SqlCommand using DBNull.Value when the value is null or whitespace.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void AddParameterStringOrDbNull(SqlCommand command, string parameterName, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                command.Parameters.AddWithValue(parameterName, DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue(parameterName, value);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/01/2026
        /// Summary: Adds a nullable DateTime parameter to a SqlCommand using DBNull.Value when the value is null.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void AddParameterNullableDateTimeOrDbNull(SqlCommand command, string parameterName, DateTime? value)
        {
            if (value.HasValue)
            {
                command.Parameters.AddWithValue(parameterName, value.Value);
            }
            else
            {
                command.Parameters.AddWithValue(parameterName, DBNull.Value);
            }
        }
        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Retrieves the notification (messages) status for a specific user from the database.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        public bool SelectNotificationStatusByUserId(string userId)
        {
            bool messagesStatus = false;

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    @"SELECT [MessagesStatus]
              FROM [dbo].[User]
              WHERE [UserID] = @UserID", connection))
                {
                    command.Parameters.AddWithValue("@UserID", userId);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (!Object.Equals(result, null) && !Object.Equals(result, DBNull.Value))
                    {
                        messagesStatus = Convert.ToBoolean(result);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while selecting notification status.", ex);
            }

            return messagesStatus;
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Updates the notification (messages) status for a specific user in the database.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        public int UpdateNotificationStatusByUserId(string userId, bool enabled)
        {
            int rowsAffected = 0;

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    @"UPDATE [dbo].[User]
              SET [MessagesStatus] = @MessagesStatus
              WHERE [UserID] = @UserID", connection))
                {
                    command.Parameters.AddWithValue("@MessagesStatus", enabled);
                    command.Parameters.AddWithValue("@UserID", userId);

                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while updating notification status.", ex);
            }

            return rowsAffected;
        }
    }
}