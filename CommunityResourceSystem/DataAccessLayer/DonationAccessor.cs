using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 02/02/2026
    /// Summary: This class provides database access functionality for donation-related operations,
    ///          including creating, updating, deleting, and retrieving donations and donation lines.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Added comprehensive documentation and fixed formatting
    /// </summary>
    public class DonationAccessor : IDonationAccessor
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method deactivates a donation from the database by executing the
        ///          sp_soft_delete_donation stored procedure instead of hard deletion.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed to use ExecuteScalar instead of ExecuteNonQuery because 
        ///                   the SP returns SELECT @@ROWCOUNT (ExecuteNonQuery returns -1 with SELECT)
        /// </summary>
        /// <param name="donationID">The ID of the donation to soft delete</param>
        /// <returns>Number of rows affected</returns>
        public int DeleteDonation(string donationID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_soft_delete_donation";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    rows = Convert.ToInt32(result);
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
            return rows;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method deactivates a donation line from the database by executing the
        ///          sp_soft_delete_donation_line stored procedure instead of hard deletion.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed to use ExecuteScalar instead of ExecuteNonQuery because 
        ///                   the SP returns SELECT @@ROWCOUNT
        /// </summary>
        /// <param name="donationLineID">The ID of the donation line to soft delete</param>
        /// <returns>Number of rows affected</returns>
        public int DeleteDonationLine(int donationLineID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_soft_delete_donation_line";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@DonationLineID", System.Data.SqlDbType.Int);
            cmd.Parameters["@DonationLineID"].Value = donationLineID;

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    rows = Convert.ToInt32(result);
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
            return rows;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method inserts a new donation record into the database using the
        ///          sp_insert_donation stored procedure from Donation.sql.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Updated to match the correct sp_insert_donation stored procedure signature
        /// </summary>
        /// <param name="userId">The ID of the user creating the donation</param>
        /// <param name="Email">The email address associated with the donation</param>
        /// <param name="description">Description of the donation</param>
        /// <param name="donationDate">Date of the donation</param>
        /// <param name="providerID">ID of the service provider (if any)</param>
        /// <param name="handoffType">Type of handoff (Pick-up or Drop-off)</param>
        /// <returns>The newly created donation ID</returns>
        public string InsertDonationByUserID(string userId, string Email, string description, DateTime donationDate, string providerID, string handoffType)
        {
            string newID = "";
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_donation";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            
            // Generate a new DonationID
            newID = "DON-" + DateTime.Now.Ticks;
            
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@DonationDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.Add("@DonationDate", System.Data.SqlDbType.Date);
            cmd.Parameters.Add("@ProviderID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@Status", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@HandoffType", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@Notes", System.Data.SqlDbType.Text);

            cmd.Parameters["@DonationID"].Value = newID;
            cmd.Parameters["@UserID"].Value = userId;
            cmd.Parameters["@Email"].Value = Email;
            cmd.Parameters["@DonationDescription"].Value = (object?)description ?? DBNull.Value;
            cmd.Parameters["@DonationDate"].Value = donationDate;
            cmd.Parameters["@ProviderID"].Value = (object?)providerID ?? DBNull.Value;
            cmd.Parameters["@Status"].Value = "Pending";
            cmd.Parameters["@HandoffType"].Value = handoffType;
            cmd.Parameters["@Notes"].Value = DBNull.Value;

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null)
                {
                    newID = result.ToString();
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error inserting donation.", ex);
            }
            finally
            {
                conn.Close();
            }
            return newID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method inserts a new donation line record into the database using the
        ///          sp_insert_donationline stored procedure from Donation.sql.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Updated to match the correct sp_insert_donationline stored procedure signature
        /// </summary>
        /// <param name="donationLine">The donation line object to insert</param>
        /// <returns>The newly created donation line ID</returns>
        public int InsertDonationByUserIDLine(DonationLine donationLine)
        {
            int donationLineID = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_donationline";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationLine.DonationID;
            cmd.Parameters.Add("@ItemQuantity", System.Data.SqlDbType.Int);
            cmd.Parameters["@ItemQuantity"].Value = donationLine.ItemQuantity;
            cmd.Parameters.Add("@LineDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters["@LineDescription"].Value = (object?)donationLine.LineDescription ?? DBNull.Value;
            cmd.Parameters.Add("@Perishable", System.Data.SqlDbType.Bit);
            cmd.Parameters["@Perishable"].Value = donationLine.Perishable;
            cmd.Parameters.Add("@Notes", System.Data.SqlDbType.Text);
            cmd.Parameters["@Notes"].Value = (object?)donationLine.Notes ?? DBNull.Value;

            try
            {
                conn.Open();
                donationLineID = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error inserting donation line.", ex);
            }
            finally
            {
                conn.Close();
            }
            return donationLineID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method retrieves a single donation record from the database using the
        ///          sp_select_donation_by_id stored procedure from Donation.sql.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Updated to use existing sp_select_donation_by_id stored procedure
        /// </summary>
        /// <param name="donationID">The ID of the donation to retrieve</param>
        /// <returns>The donation object if found, null otherwise</returns>
        public Donation? SelectDonationByDonationID(string donationID)
        {
            Donation? donation = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_donation_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    donation = new Donation
                    {
                        DonationID = reader["DonationID"].ToString(),
                        UserID = reader["UserID"].ToString(),
                        Email = reader["Email"].ToString(),
                        DonationDate = Convert.ToDateTime(reader["DonationDate"]),
                        Status = reader["Status"].ToString(),
                        HandoffType = reader["HandoffType"].ToString(),
                        DonationDescription = reader["DonationDescription"].ToString(),
                        Active = reader["Active"] != DBNull.Value && Convert.ToBoolean(reader["Active"]),
                        ProviderID = reader["ProviderID"] as string,
                        Notes = reader["Notes"] as string
                    };
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving donation.", ex);
            }
            finally
            {
                conn.Close();
            }
            return donation;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method retrieves donation line records from the database using the
        ///          sp_select_donation_lines_by_donation_id stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed stored procedure name to match SQL (sp_select_donation_lines_by_donation_id)
        /// </summary>
        /// <param name="donationID">The ID of the donation to retrieve lines for</param>
        /// <returns>List of donation lines for the specified donation</returns>
        public List<DonationLine> SelectDonationLinesByDonationID(string donationID)
        {
            List<DonationLine> donationLines = new List<DonationLine>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_donation_lines_by_donation_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;

            try
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        donationLines.Add(ReadDonationLineFromReader(reader));
                    }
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
            return donationLines;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method retrieves donation records for a specific user from the database using the
        ///          sp_select_donations_by_user_id stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed stored procedure name to match SQL (sp_select_donations_by_user_id)
        /// </summary>
        /// <param name="userID">The ID of the user to retrieve donations for</param>
        /// <returns>List of donations for the specified user</returns>
        public List<Donation> SelectDonationsByUserID(string userID)
        {
            List<Donation> donations = new List<Donation>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_donations_by_user_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;

            try
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        donations.Add(ReadDonationFromReader(reader));
                    }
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
            return donations;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method retrieves donation records for a specific user and email from the database using the
        ///          sp_select_donations_by_user_id_email stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed stored procedure name to match SQL (sp_select_donations_by_user_id_email)
        /// </summary>
        /// <param name="userID">The ID of the user to retrieve donations for</param>
        /// <param name="Email">The email address associated with the donations</param>
        /// <returns>List of donations matching the specified user ID and email</returns>
        public List<Donation> SelectDonationsByUserID(string userID, string Email)
        {
            List<Donation> donations = new List<Donation>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_donations_by_user_id_email";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar, 250);
            cmd.Parameters["@Email"].Value = Email;

            try
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        donations.Add(ReadDonationFromReader(reader));
                    }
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
            return donations;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method updates a donation record in the database using the
        ///          sp_update_donation_description stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed stored procedure name to sp_update_donation_description which matches
        ///                   the 5-parameter signature
        /// </summary>
        /// <param name="donationID">The ID of the donation to update</param>
        /// <param name="Email">The email address associated with the donation</param>
        /// <param name="userID">The ID of the user who owns the donation</param>
        /// <param name="oldDescription">The original description</param>
        /// <param name="newDescription">The new description</param>
        /// <returns>Number of rows affected</returns>
        public int UpdateDonation(string donationID, string Email, string userID, string oldDescription, string newDescription)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_donation_description";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;
            cmd.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar, 250);
            cmd.Parameters["@Email"].Value = Email;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters.Add("@OldDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters["@OldDescription"].Value = oldDescription;
            cmd.Parameters.Add("@NewDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters["@NewDescription"].Value = newDescription;

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    rows = Convert.ToInt32(result);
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
            return rows;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method updates a donation line record in the database using the
        ///          sp_update_donationline stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed stored procedure name to match SQL (sp_update_donationline), 
        ///                   added all 11 required parameters, and changed to ExecuteScalar
        /// </summary>
        /// <param name="oldLine">The original donation line</param>
        /// <param name="newLine">The updated donation line</param>
        /// <returns>Number of rows affected</returns>
        public int UpdateDonationLine(DonationLine oldLine, DonationLine newLine)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_donationline";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@DonationLineID", System.Data.SqlDbType.Int);
            cmd.Parameters["@DonationLineID"].Value = oldLine.DonationLineID;

            cmd.Parameters.Add("@ItemQuantity", System.Data.SqlDbType.Int);
            cmd.Parameters["@ItemQuantity"].Value = oldLine.ItemQuantity;

            cmd.Parameters.Add("@LineDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters["@LineDescription"].Value = (object?)oldLine.LineDescription ?? DBNull.Value;

            cmd.Parameters.Add("@Perishable", System.Data.SqlDbType.Bit);
            cmd.Parameters["@Perishable"].Value = oldLine.Perishable;

            cmd.Parameters.Add("@Active", System.Data.SqlDbType.Bit);
            cmd.Parameters["@Active"].Value = oldLine.Active;

            cmd.Parameters.Add("@Notes", System.Data.SqlDbType.Text);
            cmd.Parameters["@Notes"].Value = (object?)oldLine.Notes ?? DBNull.Value;

            cmd.Parameters.Add("@NewItemQuantity", System.Data.SqlDbType.Int);
            cmd.Parameters["@NewItemQuantity"].Value = newLine.ItemQuantity;

            cmd.Parameters.Add("@NewLineDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters["@NewLineDescription"].Value = (object?)newLine.LineDescription ?? DBNull.Value;

            cmd.Parameters.Add("@NewPerishable", System.Data.SqlDbType.Bit);
            cmd.Parameters["@NewPerishable"].Value = newLine.Perishable;

            cmd.Parameters.Add("@NewActive", System.Data.SqlDbType.Bit);
            cmd.Parameters["@NewActive"].Value = newLine.Active;

            cmd.Parameters.Add("@NewNotes", System.Data.SqlDbType.Text);
            cmd.Parameters["@NewNotes"].Value = (object?)newLine.Notes ?? DBNull.Value;

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    rows = Convert.ToInt32(result);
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
            return rows;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/05/2026
        /// Summary: Updates the status of a donation in the database using the
        ///          sp_update_donation_status stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Changed to use ExecuteScalar because the SP uses SET NOCOUNT ON 
        ///                   and returns the result via SELECT @@ROWCOUNT
        /// </summary>
        /// <param name="donationID">The ID of the donation to update</param>
        /// <param name="status">The new status</param>
        /// <returns>Number of rows affected</returns>
        public int UpdateDonationStatus(string donationID, string status)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_donation_status";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;
            cmd.Parameters.Add("@Status", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@Status"].Value = status;

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    rows = Convert.ToInt32(result);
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
            return rows;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/13/2026
        /// Summary: Approves a donation and creates an approval notification.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Added donation approval functionality
        /// </summary>
        /// <param name="donationID">The ID of the donation to approve</param>
        /// <returns>Result object with success status and message</returns>
        public DonationOperationResult ApproveDonation(string donationID)
        {
            var conn = DBConnection.GetConnection();
            
            try
            {
                conn.Open();
                
                // First, update the donation status to "Approved"
                var updateCmd = new SqlCommand("sp_update_donation_status", conn);
                updateCmd.CommandType = System.Data.CommandType.StoredProcedure;
                updateCmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50).Value = donationID;
                updateCmd.Parameters.Add("@Status", System.Data.SqlDbType.NVarChar, 50).Value = "Approved";
                
                var updateResult = updateCmd.ExecuteScalar();
                int rowsAffected = 0;
                
                if (updateResult != null && updateResult != DBNull.Value)
                {
                    rowsAffected = Convert.ToInt32(updateResult);
                }
                
                if (rowsAffected > 0)
                {
                    // Create approval notification
                    var notificationCmd = new SqlCommand("sp_insert_donation_approval_notification", conn);
                    notificationCmd.CommandType = System.Data.CommandType.StoredProcedure;
                    notificationCmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50).Value = donationID;
                    
                    notificationCmd.ExecuteNonQuery();
                    
                    return DonationOperationResult.Successful("Donation approved successfully", rowsAffected);
                }
                else
                {
                    return DonationOperationResult.Failed("Donation not found or could not be updated");
                }
            }
            catch (Exception ex)
            {
                return DonationOperationResult.Failed($"Database error during approval: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method retrieves aggregated donation statistics for a specific user from the database using the
        ///          sp_select_aggregated_donation_value_by_user_id stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed stored procedure name to match SQL (sp_select_aggregated_donation_value_by_user_id)
        /// </summary>
        /// <param name="userID">The ID of the user to retrieve statistics for</param>
        /// <returns>User donation statistics object</returns>
        public UserDonationStats SelectAggregatedDonationValueByUserID(string userID)
        {
            UserDonationStats stats = new UserDonationStats();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_aggregated_donation_value_by_user_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;

            try
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        stats.TotalDonations = reader.GetInt32(0);
                        stats.TotalItems = reader.GetInt32(1);
                        stats.TotalQuantity = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
                    }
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
            return stats;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/24/2026
        /// Summary: Retrieves all donation records from the database using the
        ///          sp_select_all_donations_fixed stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed stored procedure name to match SQL (sp_select_all_donations_fixed)
        /// </summary>
        /// <returns>List of all donations in the system</returns>
        public List<Donation> SelectAllDonations()
        {
            List<Donation> donations = new List<Donation>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_donations_fixed";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        donations.Add(ReadDonationFromReader(reader));
                    }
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
            return donations;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/24/2026
        /// Summary: Retrieves donation records by status from the database using the
        ///          sp_select_donations_by_status stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed stored procedure name to match SQL (sp_select_donations_by_status)
        /// </summary>
        /// <param name="status">The status to filter by</param>
        /// <returns>List of donations with the specified status</returns>
        public List<Donation> SelectDonationsByStatus(string status)
        {
            List<Donation> donations = new List<Donation>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_donations_by_status";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@Status", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@Status"].Value = status;

            try
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        donations.Add(ReadDonationFromReader(reader));
                    }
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
            return donations;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method deletes donation lines from the database using the
        ///          sp_delete_donationlines_by_id stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed stored procedure name to sp_delete_donationlines_by_id and changed to ExecuteScalar
        /// </summary>
        /// <param name="donationID">The ID of the donation whose lines should be deleted</param>
        /// <returns>Number of rows affected</returns>
        public int DeleteDonationLines(string donationID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_delete_donationlines_by_id";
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
                    rows = Convert.ToInt32(result);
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
            return rows;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: This method retrieves donation lines for a specific donation from the database using the
        ///          sp_select_donation_lines_by_donation_id stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed stored procedure name to match SQL (sp_select_donation_lines_by_donation_id)
        /// </summary>
        /// <param name="donationID">The ID of the donation to retrieve lines for</param>
        /// <returns>List of donation lines for the specified donation</returns>
        public List<DonationLine> GetDonationLines(string donationID)
        {
            List<DonationLine> donationLines = new List<DonationLine>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_donation_lines_by_donation_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;

            try
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        donationLines.Add(ReadDonationLineFromReader(reader));
                    }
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
            return donationLines;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: This method adds a new donation line record to the database using the
        ///          sp_insert_donation_line_by_donation_id stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed stored procedure name to match SQL (sp_insert_donation_line_by_donation_id)
        /// </summary>
        /// <param name="donationLine">The donation line to add</param>
        /// <returns>The newly created donation line ID</returns>
        public int AddDonationLine(DonationLine donationLine)
        {
            int donationLineID = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_donation_line_by_donation_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationLine.DonationID;
            cmd.Parameters.Add("@LineDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters["@LineDescription"].Value = donationLine.LineDescription;
            cmd.Parameters.Add("@ItemQuantity", System.Data.SqlDbType.Int);
            cmd.Parameters["@ItemQuantity"].Value = donationLine.ItemQuantity;
            cmd.Parameters.Add("@Perishable", System.Data.SqlDbType.Bit);
            cmd.Parameters["@Perishable"].Value = donationLine.Perishable;

            try
            {
                conn.Open();
                donationLineID = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return donationLineID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: This method updates a donation line record in the database using the
        ///          sp_update_donation_line stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed stored procedure name to match SQL (sp_update_donation_line)
        /// </summary>
        /// <param name="oldLine">The original donation line</param>
        /// <param name="newLine">The updated donation line</param>
        /// <returns>Number of rows affected</returns>
        public int EditDonationLine(DonationLine oldLine, DonationLine newLine)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_donation_line";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationLineID", System.Data.SqlDbType.Int);
            cmd.Parameters["@DonationLineID"].Value = oldLine.DonationLineID;
            cmd.Parameters.Add("@OldLineDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters["@OldLineDescription"].Value = oldLine.LineDescription;
            cmd.Parameters.Add("@OldItemQuantity", System.Data.SqlDbType.Int);
            cmd.Parameters["@OldItemQuantity"].Value = oldLine.ItemQuantity;
            cmd.Parameters.Add("@OldPerishable", System.Data.SqlDbType.Bit);
            cmd.Parameters["@OldPerishable"].Value = oldLine.Perishable;
            cmd.Parameters.Add("@NewLineDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters["@NewLineDescription"].Value = newLine.LineDescription;
            cmd.Parameters.Add("@NewItemQuantity", System.Data.SqlDbType.Int);
            cmd.Parameters["@NewItemQuantity"].Value = newLine.ItemQuantity;
            cmd.Parameters.Add("@NewPerishable", System.Data.SqlDbType.Bit);
            cmd.Parameters["@NewPerishable"].Value = newLine.Perishable;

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
        /// Created: 02/15/2026
        /// Summary: This method deactivates a donation line from the database using the
        ///          sp_soft_delete_donation_line stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed stored procedure name to match SQL (sp_soft_delete_donation_line)
        /// </summary>
        /// <param name="donationLineID">The ID of the donation line to remove</param>
        /// <returns>Number of rows affected</returns>
        public int RemoveDonationLine(int donationLineID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_soft_delete_donation_line";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationLineID", System.Data.SqlDbType.Int);
            cmd.Parameters["@DonationLineID"].Value = donationLineID;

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
        /// Created: 02/15/2026
        /// Summary: This method retrieves aggregated donation statistics for a specific user from the database using the
        ///          sp_select_aggregated_donation_value_by_user_id stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed stored procedure name to match SQL (sp_select_aggregated_donation_value_by_user_id)
        /// </summary>
        /// <param name="userID">The ID of the user to retrieve statistics for</param>
        /// <param name="email">The email address associated with the user</param>
        /// <returns>User donation statistics object</returns>
        public UserDonationStats GetUserDonationStats(string userID, string email)
        {
            UserDonationStats stats = new UserDonationStats();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_aggregated_donation_value_by_user_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;

            try
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        stats.TotalDonations = reader.GetInt32(0);
                        stats.TotalItems = reader.GetInt32(1);
                        stats.TotalQuantity = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
                    }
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
            return stats;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/15/2026
        /// Summary: This method deactivates a donation from the database using the
        ///          sp_soft_delete_donation stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed stored procedure name to match SQL (sp_soft_delete_donation)
        /// </summary>
        /// <param name="donationID">The ID of the donation to remove</param>
        /// <returns>Number of rows affected</returns>
        public int RemoveDonation(string donationID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_soft_delete_donation";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;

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
        /// Created: 03/02/2026
        /// Summary: Reschedules a donation to a new date.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        /// </summary>
        /// <param name="donationID">The ID of the donation to reschedule</param>
        /// <param name="userID">The ID of the user requesting the reschedule</param>
        /// <param name="newDonationDate">The new donation date</param>
        /// <param name="reason">Optional reason for rescheduling</param>
        /// <returns>Result object with success status and message</returns>
        public DonationOperationResult RescheduleDonation(string donationID, string userID, DateTime newDonationDate, string? reason = null)
        {
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_reschedule_donation";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50).Value = donationID;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50).Value = userID;
            cmd.Parameters.Add("@NewDonationDate", System.Data.SqlDbType.DateTime).Value = newDonationDate;
            cmd.Parameters.Add("@Reason", System.Data.SqlDbType.NVarChar, 500).Value = (object?)reason ?? DBNull.Value;

            try
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int rows = reader.GetInt32(reader.GetOrdinal("RowsAffected"));
                        bool success = rows > 0;
                        string message = reader.GetString(reader.GetOrdinal(success ? "SuccessMessage" : "ErrorMessage"));

                        return success ?
                            DonationOperationResult.Successful(message, rows) :
                            DonationOperationResult.Failed(message, rows);
                    }
                }
            }
            catch (Exception ex)
            {
                return DonationOperationResult.Failed($"Database error: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }

            return DonationOperationResult.Failed("Unexpected error occurred");
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Pauses a donation by changing status to 'Paused'.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        /// </summary>
        /// <param name="donationID">The ID of the donation to pause</param>
        /// <param name="userID">The ID of the user requesting the pause</param>
        /// <param name="reason">Optional reason for pausing</param>
        /// <returns>Result object with success status and message</returns>
        public DonationOperationResult PauseDonation(string donationID, string userID, string? reason = null)
        {
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_pause_donation";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50).Value = donationID;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50).Value = userID;
            cmd.Parameters.Add("@Reason", System.Data.SqlDbType.NVarChar, 500).Value = (object?)reason ?? DBNull.Value;

            try
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int rows = reader.GetInt32(reader.GetOrdinal("RowsAffected"));
                        bool success = rows > 0;
                        string message = reader.GetString(reader.GetOrdinal(success ? "SuccessMessage" : "ErrorMessage"));

                        return success ?
                            DonationOperationResult.Successful(message, rows) :
                            DonationOperationResult.Failed(message, rows);
                    }
                }
            }
            catch (Exception ex)
            {
                return DonationOperationResult.Failed($"Database error: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }

            return DonationOperationResult.Failed("Unexpected error occurred");
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Resumes a paused donation by changing status back to 'Pending'.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        /// </summary>
        /// <param name="donationID">The ID of the donation to resume</param>
        /// <param name="userID">The ID of the user requesting the resume</param>
        /// <param name="reason">Optional reason for resuming</param>
        /// <returns>Result object with success status and message</returns>
        public DonationOperationResult ResumeDonation(string donationID, string userID, string? reason = null)
        {
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_resume_donation";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50).Value = donationID;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50).Value = userID;
            cmd.Parameters.Add("@Reason", System.Data.SqlDbType.NVarChar, 500).Value = (object?)reason ?? DBNull.Value;

            try
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int rows = reader.GetInt32(reader.GetOrdinal("RowsAffected"));
                        bool success = rows > 0;
                        string message = reader.GetString(reader.GetOrdinal(success ? "SuccessMessage" : "ErrorMessage"));

                        return success ?
                            DonationOperationResult.Successful(message, rows) :
                            DonationOperationResult.Failed(message, rows);
                    }
                }
            }
            catch (Exception ex)
            {
                return DonationOperationResult.Failed($"Database error: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }

            return DonationOperationResult.Failed("Unexpected error occurred");
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Gets donations that can be rescheduled (Pending/Approved status and future dates).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        /// </summary>
        /// <param name="userID">The ID of the user to get donations for</param>
        /// <returns>A list of reschedulable donations for the specified user</returns>
        public List<Donation> SelectReschedulableDonationsByUser(string userID)
        {
            List<Donation> donations = new List<Donation>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_reschedulable_donations_by_user";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50).Value = userID;

            try
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        donations.Add(ReadDonationFromReader(reader));
                    }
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

            return donations;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/02/2026
        /// Summary: Gets paused donations for a user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation - Pause/Reschedule Feature
        /// </summary>
        /// <param name="userID">The ID of the user to get paused donations for</param>
        /// <returns>A list of paused donations for the specified user</returns>
        public List<Donation> SelectPausedDonationsByUser(string userID)
        {
            List<Donation> donations = new List<Donation>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_paused_donations_by_user";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50).Value = userID;

            try
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        donations.Add(ReadDonationFromReader(reader));
                    }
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

            return donations;
        }

        // Receipt-related methods for UC-DON-19

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Creates a donation receipt record for UC-DON-19.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Updated to use correct sp_insert_donation_receipt stored procedure
        /// </summary>
        /// <param name="donationID">The ID of the completed donation</param>
        /// <param name="receiptType">Type of receipt ('Digital', 'Print')</param>
        /// <param name="deliveryMethod">Preferred delivery method ('Email', 'SMS', 'Portal', 'Print')</param>
        /// <param name="receiptContent">Generated receipt content</param>
        /// <param name="thankYouMessage">Thank you message content</param>
        /// <returns>Result object with success status and receipt ID</returns>
        public ReceiptOperationResult CreateDonationReceipt(string donationID, ReceiptType receiptType, DeliveryMethod deliveryMethod, string receiptContent, string? thankYouMessage = null)
        {
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_donation_receipt";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@DonationID", System.Data.SqlDbType.NVarChar, 50).Value = donationID;
            cmd.Parameters.Add("@ReceiptType", System.Data.SqlDbType.NVarChar, 20).Value = receiptType.ToString();
            cmd.Parameters.Add("@DeliveryMethod", System.Data.SqlDbType.NVarChar, 20).Value = deliveryMethod.ToString();
            cmd.Parameters.Add("@ReceiptContent", System.Data.SqlDbType.Text).Value = receiptContent;

            if (thankYouMessage != null)
            {
                cmd.Parameters.Add("@ThankYouMessage", System.Data.SqlDbType.Text).Value = thankYouMessage;
            }

            cmd.Parameters.Add("@Notes", System.Data.SqlDbType.Text).Value = DBNull.Value;

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                
                if (result != null && result != DBNull.Value)
                {
                    string receiptID = result.ToString();
                    return ReceiptOperationResult.Successful("Receipt created successfully", receiptID, 1);
                }
                else
                {
                    return ReceiptOperationResult.Failed("Failed to create receipt - no ID returned");
                }
            }
            catch (Exception ex)
            {
                return ReceiptOperationResult.Failed($"Database error: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Retrieves detailed information about a donation receipt including donation details.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Updated to use correct sp_select_receipt_by_id stored procedure
        /// </summary>
        /// <param name="receiptID">The ID of the receipt to retrieve</param>
        /// <returns>Receipt details with donation information, or null if not found</returns>
        public DonationReceipt? GetReceiptDetails(string receiptID)
        {
            DonationReceipt? receipt = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_receipt_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@ReceiptID", System.Data.SqlDbType.Int).Value = Convert.ToInt32(receiptID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    if (reader.Read())
                    {
                        receipt = ReadReceiptFromReader(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving receipt details.", ex);
            }
            finally
            {
                conn.Close();
            }

            return receipt;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Retrieves all donation receipts for a specific user.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Updated to use correct sp_select_receipts_by_user stored procedure
        /// </summary>
        /// <param name="userID">The ID of the user to retrieve receipts for</param>
        /// <returns>List of receipts for the user</returns>
        public List<DonationReceipt> GetUserReceipts(string userID)
        {
            List<DonationReceipt> receipts = new List<DonationReceipt>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_receipts_by_user";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50).Value = userID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    receipts.Add(ReadReceiptFromReader(reader));
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error retrieving user receipts.", ex);
            }
            finally
            {
                conn.Close();
            }

            return receipts;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Retrieves all pending receipts that need to be delivered (for automated processing).
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        /// </summary>
        /// <returns>List of pending receipts that haven't exceeded max retry attempts</returns>
        public List<DonationReceipt> GetPendingReceipts()
        {
            List<DonationReceipt> receipts = new List<DonationReceipt>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_get_pending_receipts";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        receipts.Add(ReadReceiptFromReader(reader));
                    }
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

            return receipts;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Helper method to read donation data from SqlDataReader.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed mapping to match SQL stored procedure output
        /// </summary>
        /// <param name="reader">SqlDataReader containing donation data</param>
        /// <returns>Donation object populated with data</returns>
        private Donation ReadDonationFromReader(SqlDataReader reader)
        {
            return new Donation
            {
                DonationID = reader["DonationID"].ToString(),
                UserID = reader["UserID"].ToString(),
                ProviderID = reader["ProviderID"] as string,
                Email = reader["Email"].ToString(),
                GivenName = reader["GivenName"] as string,
                FamilyName = reader["FamilyName"] as string,
                DonationDescription = reader["DonationDescription"].ToString(),
                DonationDate = Convert.ToDateTime(reader["DonationDate"]),
                Active = reader["Active"] != DBNull.Value && Convert.ToBoolean(reader["Active"]),
                Status = reader["Status"].ToString(),
                HandoffType = reader["HandoffType"].ToString(),
                Notes = reader["Notes"] as string
            };
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Updates the delivery status of a donation receipt.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/13/2026
        /// What Was Changed: Updated to use correct sp_update_receipt_status stored procedure
        /// </summary>
        /// <param name="receiptID">The ID of the receipt to update</param>
        /// <param name="deliveryStatus">New delivery status ('Pending', 'Sent', 'Failed', 'Retrying')</param>
        /// <param name="errorMessage">Error message if delivery failed</param>
        /// <returns>Result object with success status and message</returns>
        public ReceiptOperationResult UpdateReceiptDeliveryStatus(string receiptID, DeliveryStatus deliveryStatus, string? errorMessage = null)
        {
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_receipt_status";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@ReceiptID", System.Data.SqlDbType.Int).Value = Convert.ToInt32(receiptID);
            cmd.Parameters.Add("@DeliveryStatus", System.Data.SqlDbType.NVarChar, 20).Value = deliveryStatus.ToString();

            if (errorMessage != null)
            {
                cmd.Parameters.Add("@Notes", System.Data.SqlDbType.Text).Value = errorMessage;
            }

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                
                if (result != null && result != DBNull.Value)
                {
                    int rowsAffected = Convert.ToInt32(result);
                    if (rowsAffected > 0)
                    {
                        return ReceiptOperationResult.Successful("Delivery status updated successfully", receiptID, rowsAffected);
                    }
                    else
                    {
                        return ReceiptOperationResult.Failed("Receipt not found");
                    }
                }
                else
                {
                    return ReceiptOperationResult.Failed("Failed to update receipt status");
                }
            }
            catch (Exception ex)
            {
                return ReceiptOperationResult.Failed($"Database error: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: Helper method to read donation line data from SqlDataReader.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Fixed mapping to match SQL stored procedure output
        /// </summary>
        /// <param name="reader">SqlDataReader containing donation line data</param>
        /// <returns>DonationLine object populated with data</returns>
        private DonationLine ReadDonationLineFromReader(SqlDataReader reader)
        {
            return new DonationLine
            {
                DonationLineID = reader.GetInt32(reader.GetOrdinal("DonationLineID")),
                DonationID = reader.GetString(reader.GetOrdinal("DonationID")),
                LineDescription = reader.GetString(reader.GetOrdinal("LineDescription")),
                ItemQuantity = reader.GetInt32(reader.GetOrdinal("ItemQuantity")),
                Perishable = reader.GetBoolean(reader.GetOrdinal("Perishable")),
                Active = reader.GetBoolean(reader.GetOrdinal("Active"))
            };
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/04/2026
        /// Summary: Helper method to read receipt data from SqlDataReader.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation - Donation Receipt Feature
        /// </summary>
        /// <param name="reader">SqlDataReader containing receipt data</param>
        /// <returns>DonationReceipt object populated with data</returns>
        private DonationReceipt ReadReceiptFromReader(SqlDataReader reader)
        {
            return new DonationReceipt
            {
                ReceiptID = reader["ReceiptID"].ToString() ?? string.Empty,
                DonationID = reader["DonationID"].ToString() ?? string.Empty,
                UserID = reader["UserID"].ToString() ?? string.Empty,
                ReceiptType = Enum.TryParse<ReceiptType>(reader["ReceiptType"].ToString(), out var receiptType) ? receiptType : ReceiptType.Digital,
                DeliveryMethod = Enum.TryParse<DeliveryMethod>(reader["DeliveryMethod"].ToString(), out var deliveryMethod) ? deliveryMethod : DeliveryMethod.Email,
                RecipientEmail = reader["RecipientEmail"] as string,
                RecipientPhone = reader["RecipientPhone"] as string,
                ReceiptContent = reader["ReceiptContent"].ToString() ?? string.Empty,
                ThankYouMessage = reader["ThankYouMessage"] as string,
                DeliveryStatus = Enum.TryParse<DeliveryStatus>(reader["DeliveryStatus"].ToString(), out var deliveryStatus) ? deliveryStatus : DeliveryStatus.Pending,
                SentAt = reader["SentAt"] as DateTime?,
                DeliveryAttempts = Convert.ToInt32(reader["DeliveryAttempts"]),
                MaxRetries = Convert.ToInt32(reader["MaxRetries"]),
                LastDeliveryAttempt = reader["LastDeliveryAttempt"] as DateTime?,
                ErrorMessage = reader["ErrorMessage"] as string,
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                UpdatedAt = reader["UpdatedAt"] as DateTime?,
                Notes = reader["Notes"] as string
            };
        }
    }
}