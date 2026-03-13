using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/15/2026
    /// Summary: Data access for notification center functionality (UC-EPK-00, UC-EPK-01).
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Added comprehensive documentation and fixed formatting
    /// </summary>
    public class NotificationAccessor : INotificationAccessor
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Inserts a completion notification for a donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="donationID">The ID of the completed donation</param>
        /// <returns>The notification ID if successful, null otherwise</returns>
        public string? InsertCompletionNotification(string donationID)
        {
            string? notificationID = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_completion_notification";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    notificationID = result.ToString();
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
            return notificationID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Inserts a cancellation notification for a donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="donationID">The ID of the cancelled donation</param>
        /// <returns>The notification ID if successful, null otherwise</returns>
        public string? InsertCancellationNotification(string donationID)
        {
            string? notificationID = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_cancellation_notification";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    notificationID = result.ToString();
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
            return notificationID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Inserts a notification for a new donation request.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added @ManagerUserID parameter required by SP logic
        /// </summary>
        /// <param name="donationID">The ID of the donation request</param>
        /// <returns>The notification ID if successful, null otherwise</returns>
        public string? InsertDonationRequestNotification(string donationID)
        {
            string? notificationID = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_donation_request_notification";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;

            // Hardcode a default manager user ID for testing purposes since it is not provided
            cmd.Parameters.Add("@ManagerUserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@ManagerUserID"].Value = "22222222-2222-2222-2222-222222222222";

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    notificationID = result.ToString();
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
            return notificationID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Inserts an approval notification for a donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="donationID">The ID of the approved donation</param>
        /// <returns>The notification ID if successful, null otherwise</returns>
        public string? InsertDonationApprovalNotification(string donationID)
        {
            string? notificationID = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_donation_approval_notification";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    notificationID = result.ToString();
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
            return notificationID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Inserts a decline notification for a donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="donationID">The ID of the declined donation</param>
        /// <returns>The notification ID if successful, null otherwise</returns>
        public string? InsertDonationDeclineNotification(string donationID)
        {
            string? notificationID = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_donation_decline_notification";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    notificationID = result.ToString();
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
            return notificationID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Retrieves notifications for a specific user from the database.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="userID">The ID of the user to retrieve notifications for</param>
        /// <returns>List of notifications for the specified user</returns>
        public List<Notification> SelectNotificationsByUser(string userID)
        {
            List<Notification> notifications = new List<Notification>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_notifications_by_user";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    notifications.Add(new Notification()
                    {
                        NotificationID = reader.GetString(0),
                        UserID = reader.GetString(1),
                        Title = reader.GetString(2),
                        Message = reader.GetString(3),
                        Type = reader.GetString(4),
                        DonationID = reader.IsDBNull(5) ? null : reader.GetString(5),
                        IsRead = reader.GetBoolean(6),
                        CreatedAt = reader.GetDateTime(7)
                    });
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
            return notifications;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Updates the read status of a notification record in the database.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="notificationID">The ID of the notification to update</param>
        /// <param name="isRead">The new read status (true for read, false for unread)</param>
        /// <returns>Number of rows affected</returns>
        public int UpdateNotificationReadStatus(string notificationID, bool isRead)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_notification_read_status";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@NotificationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@IsRead", System.Data.SqlDbType.Bit);
            cmd.Parameters["@NotificationID"].Value = notificationID;
            cmd.Parameters["@IsRead"].Value = isRead;

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return rows;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Inserts a delivery reminder notification for a donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="donationID">The ID of the donation for delivery reminder</param>
        /// <returns>The notification ID if successful, null otherwise</returns>
        public string? InsertDeliveryReminderNotification(string donationID)
        {
            string? notificationID = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_delivery_reminder_notification";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    notificationID = result.ToString();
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
            return notificationID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/12/2026
        /// Summary: Inserts a pick-up confirmation notification for a donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Added documentation
        /// </summary>
        /// <param name="donationID">The ID of the donation for pick-up confirmation</param>
        /// <returns>The notification ID if successful, null otherwise</returns>
        public string? InsertPickUpConfirmationNotification(string donationID)
        {
            string? notificationID = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_pickup_confirmation_notification";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    notificationID = result.ToString();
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
            return notificationID;
        }
    }
}