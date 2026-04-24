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
    /// Last Updated: 03/17/2026
    /// What Was Changed: Enhanced for CRS-VT-48 - Added notification preferences, business announcements, and real-time alerts
    /// </summary>
    public class NotificationAccessor : INotificationAccessor
    {
        #region Existing Methods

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
        /// Creator: 
        /// Created: 03/31/2026
        /// Summary: Inserts a donation confirmation notification for the donor.
        /// Last Updated By: 
        /// Last Updated: 03/31/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the donation</param>
        /// <returns>The notification ID if successful, null otherwise</returns>
        public string? InsertDonationConfirmationNotification(string donationID)
        {
            string? notificationID = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_donation_confirmation_notification";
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
                        Type = ParseNotificationType(reader.GetValue(4)),
                        DonationID = reader.IsDBNull(5) ? null : reader.GetString(5),
                        IsRead = reader.GetBoolean(6),
                        CreatedAt = reader.GetDateTime(7),
                        UpdatedAt = reader.IsDBNull(8) ? null : reader.GetDateTime(8),
                        Notes = reader.IsDBNull(9) ? null : reader.GetString(9)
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

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/14/2026
        /// Summary: Inserts a receipt notification for a donation.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/14/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="receiptID">The ID of the generated receipt</param>
        /// <returns>The notification ID if successful, null otherwise</returns>
        public string? InsertReceiptNotification(string receiptID)
        {
            string? notificationID = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_notification";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            // Get receipt details to determine user and donation information
            var donationAccessor = new DonationAccessor();
            var receipt = donationAccessor.GetReceiptDetails(receiptID);
            
            if (receipt == null)
            {
                return null;
            }

            cmd.Parameters.Add("@NotificationID", System.Data.SqlDbType.NVarChar, 50).Value = Guid.NewGuid().ToString();
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50).Value = receipt.UserID;
            cmd.Parameters.Add("@Title", System.Data.SqlDbType.NVarChar, 200).Value = "Donation Receipt Generated";
            cmd.Parameters.Add("@Message", System.Data.SqlDbType.Text).Value = $"Your donation receipt has been generated. Receipt ID: {receiptID}. Thank you for your generosity!";
            cmd.Parameters.Add("@Type", System.Data.SqlDbType.NVarChar, 50).Value = "Receipt";
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50).Value = receipt.DonationID ?? (object)DBNull.Value;
            cmd.Parameters.Add("@CreatedAt", System.Data.SqlDbType.DateTime).Value = DateTime.Now;
            cmd.Parameters.Add("@IsRead", System.Data.SqlDbType.Bit).Value = false;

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

        #endregion

        #region Enhanced CRS-VT-48 Methods

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Inserts a notification using the enhanced stored procedure with new fields.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="notification">The notification to insert</param>
        /// <returns>The notification ID if successful, null otherwise</returns>
        public string? InsertNotification(Notification notification)
        {
            string? notificationID = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_notification_enhanced";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@NotificationID", System.Data.SqlDbType.NVarChar, 50).Value = notification.NotificationID;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50).Value = notification.UserID;
            cmd.Parameters.Add("@Title", System.Data.SqlDbType.NVarChar, 200).Value = notification.Title;
            cmd.Parameters.Add("@Message", System.Data.SqlDbType.Text).Value = notification.Message;
            cmd.Parameters.Add("@Type", System.Data.SqlDbType.Int).Value = (int)notification.Type;
            cmd.Parameters.Add("@Priority", System.Data.SqlDbType.Int).Value = (int)notification.Priority;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50).Value = notification.DonationID ?? (object)DBNull.Value;
            cmd.Parameters.Add("@BusinessID", System.Data.SqlDbType.NVarChar, 50).Value = notification.BusinessID ?? (object)DBNull.Value;
            cmd.Parameters.Add("@ActionURL", System.Data.SqlDbType.NVarChar, 500).Value = notification.ActionURL ?? (object)DBNull.Value;
            cmd.Parameters.Add("@Notes", System.Data.SqlDbType.Text).Value = (object)DBNull.Value;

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
        /// Created: 03/17/2026
        /// Summary: Gets user notification preferences.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="userID">The user ID</param>
        /// <returns>User notification preferences or null if not found</returns>
        public NotificationPreferences? GetUserNotificationPreferences(string userID)
        {
            NotificationPreferences? preferences = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_get_user_notification_preferences";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50).Value = userID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    preferences = new NotificationPreferences()
                    {
                        UserID = reader.GetString(0),
                        EnableRealTimeAlerts = reader.GetBoolean(1),
                        EnableTransactionNotifications = reader.GetBoolean(2),
                        EnableBusinessAnnouncements = reader.GetBoolean(3),
                        EnableSystemAlerts = reader.GetBoolean(4),
                        EnableEmailNotifications = reader.GetBoolean(5),
                        EnableSMSNotifications = reader.GetBoolean(6),
                        MinimumAlertPriority = (NotificationPriority)reader.GetInt32(7),
                        CreatedAt = reader.GetDateTime(8),
                        UpdatedAt = reader.GetDateTime(9),
                        UpdatedBy = reader.IsDBNull(10) ? null : reader.GetString(10)
                    };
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
            return preferences;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Inserts user notification preferences.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="preferences">The notification preferences to insert</param>
        /// <returns>Number of rows affected</returns>
        public int InsertUserNotificationPreferences(NotificationPreferences preferences)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_user_notification_preferences";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50).Value = preferences.UserID;
            cmd.Parameters.Add("@EnableRealTimeAlerts", System.Data.SqlDbType.Bit).Value = preferences.EnableRealTimeAlerts;
            cmd.Parameters.Add("@EnableTransactionNotifications", System.Data.SqlDbType.Bit).Value = preferences.EnableTransactionNotifications;
            cmd.Parameters.Add("@EnableBusinessAnnouncements", System.Data.SqlDbType.Bit).Value = preferences.EnableBusinessAnnouncements;
            cmd.Parameters.Add("@EnableSystemAlerts", System.Data.SqlDbType.Bit).Value = preferences.EnableSystemAlerts;
            cmd.Parameters.Add("@EnableEmailNotifications", System.Data.SqlDbType.Bit).Value = preferences.EnableEmailNotifications;
            cmd.Parameters.Add("@EnableSMSNotifications", System.Data.SqlDbType.Bit).Value = preferences.EnableSMSNotifications;
            cmd.Parameters.Add("@MinimumAlertPriority", System.Data.SqlDbType.Int).Value = (int)preferences.MinimumAlertPriority;
            cmd.Parameters.Add("@UpdatedBy", System.Data.SqlDbType.NVarChar, 50).Value = preferences.UpdatedBy ?? (object)DBNull.Value;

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
        /// Created: 03/17/2026
        /// Summary: Updates user notification preferences.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="preferences">The notification preferences to update</param>
        /// <returns>Number of rows affected</returns>
        public int UpdateUserNotificationPreferences(NotificationPreferences preferences)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_user_notification_preferences";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50).Value = preferences.UserID;
            cmd.Parameters.Add("@EnableRealTimeAlerts", System.Data.SqlDbType.Bit).Value = preferences.EnableRealTimeAlerts;
            cmd.Parameters.Add("@EnableTransactionNotifications", System.Data.SqlDbType.Bit).Value = preferences.EnableTransactionNotifications;
            cmd.Parameters.Add("@EnableBusinessAnnouncements", System.Data.SqlDbType.Bit).Value = preferences.EnableBusinessAnnouncements;
            cmd.Parameters.Add("@EnableSystemAlerts", System.Data.SqlDbType.Bit).Value = preferences.EnableSystemAlerts;
            cmd.Parameters.Add("@EnableEmailNotifications", System.Data.SqlDbType.Bit).Value = preferences.EnableEmailNotifications;
            cmd.Parameters.Add("@EnableSMSNotifications", System.Data.SqlDbType.Bit).Value = preferences.EnableSMSNotifications;
            cmd.Parameters.Add("@MinimumAlertPriority", System.Data.SqlDbType.Int).Value = (int)preferences.MinimumAlertPriority;
            cmd.Parameters.Add("@UpdatedBy", System.Data.SqlDbType.NVarChar, 50).Value = preferences.UpdatedBy ?? (object)DBNull.Value;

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
        /// Created: 03/17/2026
        /// Summary: Updates real-time alert status for a notification.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="notificationID">The notification ID</param>
        /// <param name="realTimeAlertSent">Whether real-time alert was sent</param>
        /// <param name="realTimeAlertSentAt">When the real-time alert was sent</param>
        /// <returns>Number of rows affected</returns>
        public int UpdateRealTimeAlertStatus(string notificationID, bool realTimeAlertSent, DateTime realTimeAlertSentAt)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_real_time_alert_status";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@NotificationID", System.Data.SqlDbType.NVarChar, 50).Value = notificationID;
            cmd.Parameters.Add("@RealTimeAlertSent", System.Data.SqlDbType.Bit).Value = realTimeAlertSent;
            cmd.Parameters.Add("@RealTimeAlertSentAt", System.Data.SqlDbType.DateTime).Value = realTimeAlertSentAt;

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
        /// Created: 03/17/2026
        /// Summary: Gets unread notifications for a user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="userID">The user ID</param>
        /// <returns>List of unread notifications</returns>
        public List<Notification> SelectUnreadNotificationsByUser(string userID)
        {
            List<Notification> notifications = new List<Notification>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_unread_notifications_by_user";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50).Value = userID;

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
                        Type = ParseNotificationType(reader.GetValue(4)),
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
        /// Created: 03/17/2026
        /// Summary: Gets notification statistics by user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="userID">The user ID</param>
        /// <returns>Dictionary with notification counts by type</returns>
        public Dictionary<NotificationType, int> GetNotificationStatisticsByUser(string userID)
        {
            var statistics = new Dictionary<NotificationType, int>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_get_notification_statistics_by_user";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50).Value = userID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var type = (NotificationType)reader.GetInt32(0);
                    var count = reader.GetInt32(1);
                    statistics[type] = count;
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
            return statistics;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Gets donor IDs by business for business announcements.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="businessID">The business ID</param>
        /// <returns>List of donor IDs</returns>
        public List<string> GetDonorIDsByBusiness(string businessID)
        {
            var donorIDs = new List<string>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_get_donor_ids_by_business";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@BusinessID", System.Data.SqlDbType.NVarChar, 50).Value = businessID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    donorIDs.Add(reader.GetString(0));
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
            return donorIDs;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/17/2026
        /// Summary: Creates donation fulfillment notification.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/17/2026
        /// What Was Changed: Initial Creation - CRS-VT-48
        /// </summary>
        /// <param name="donationID">The donation ID</param>
        /// <returns>Notification ID if successful, null otherwise</returns>
        public string? CreateDonationFulfillmentNotification(string donationID)
        {
            string? notificationID = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_create_donation_fulfillment_notification";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50).Value = donationID;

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

        #endregion

        private NotificationType ParseNotificationType(object typeValue)
        {
            if (typeValue == null || typeValue == DBNull.Value)
                return NotificationType.TransactionUpdate;

            if (typeValue is int intValue)
            {
                if (Enum.IsDefined(typeof(NotificationType), intValue))
                    return (NotificationType)intValue;
                return NotificationType.TransactionUpdate;
            }

            string strValue = typeValue.ToString() ?? "";
            
            if (int.TryParse(strValue, out int parsedInt))
            {
                if (Enum.IsDefined(typeof(NotificationType), parsedInt))
                    return (NotificationType)parsedInt;
                return NotificationType.TransactionUpdate;
            }

            if (Enum.TryParse<NotificationType>(strValue, true, out var parsedEnum))
                return parsedEnum;

            if (strValue.Contains("Completion")) return NotificationType.Completion;
            if (strValue.Contains("Cancellation")) return NotificationType.Cancellation;
            if (strValue.Contains("Transaction")) return NotificationType.TransactionUpdate;
            if (strValue.Contains("Donation")) return NotificationType.DonationStatus;
            if (strValue.Contains("Receipt")) return NotificationType.ReceiptGenerated;
            if (strValue.Contains("Delivery")) return NotificationType.DeliveryReminder;
            if (strValue.Contains("PickUp") || strValue.Contains("Pick-up") || strValue.Contains("Pick")) return NotificationType.PickUpConfirmation;

            return NotificationType.TransactionUpdate;
        }
		
		/// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Inserts an application decision notification for
        ///                     the specified UserID.
        ///                     Calls: sp_insert_application_decision_notification
        ///                     CRS-SYS-110   Notify Applicant of Application Decision.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public int InsertApplicationDecisionNotification(string userID, string title,
                                                         string message, string type)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand(
                "sp_insert_application_decision_notification", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@Title", title);
            cmd.Parameters.AddWithValue("@Message", message);
            cmd.Parameters.AddWithValue("@Type", type);

            try
            {
                conn.Open();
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

            return rows;
        }

    }
}