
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
    /// Last Updated: 02/24/2026
    /// What Was Changed: Fixed all methods to match SQL stored procedure signatures and IDonationAccessor interface.
    /// </summary>
    public class DonationAccessor : IDonationAccessor
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method deactivates a donation from the database by executing the
        ///          sp_soft_delete_donation stored procedure instead of hard deletion.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/24/2026
        /// What Was Changed: Fixed stored procedure name to match SQL (sp_soft_delete_donation).
        /// </summary>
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
        /// Created: 02/02/2026
        /// Summary: This method deactivates all donation lines associated with a donation ID by executing the
        ///          sp_delete_donationlines_by_id stored procedure instead of hard deletion.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Updated documentation and renamed from sp_deactivate_donationlines_by_id to sp_delete_donationlines_by_id.
        /// </summary>
        public int DeleteDonationLines(string donationID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_delete_donationlines_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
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
        /// Created: 02/02/2026
        /// Summary: This method deactivates a single donation line from the database by executing the
        ///          sp_delete_donationline_by_id stored procedure instead of hard deletion.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="donationLineID">The ID of the donation line to delete</param>
        /// <returns>The number of rows affected by the deletion</returns>
        public int DeleteDonationLine(int donationLineID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_delete_donationline_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@DonationLineID", System.Data.SqlDbType.Int);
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
        /// Created: 02/02/2026
        /// Summary: This method inserts a new donation into the database by executing the
        ///          sp_insert_donation stored procedure. Updated to match the SQL SP signature
        ///          with Status, HandoffType, and Notes parameters.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/24/2026
        /// What Was Changed: Added Status, HandoffType, and Notes parameters to match SQL SP.
        /// </summary>
        public string InsertDonation(Donation donation)
        {
            string donationID = donation.DonationID;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_donation";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@Email", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@DonationDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.
                Add("@DonationDate", System.Data.SqlDbType.Date);
            cmd.Parameters.
                Add("@ProviderID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@Status", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@HandoffType", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@Notes", System.Data.SqlDbType.Text);
            cmd.Parameters["@DonationID"].Value = donation.DonationID;
            cmd.Parameters["@UserID"].Value = donation.UserID;
            cmd.Parameters["@Email"].Value = donation.Email;
            cmd.Parameters["@DonationDescription"].Value = (object)donation.DonationDescription ?? DBNull.Value;
            cmd.Parameters["@DonationDate"].Value = donation.DonationDate;
            cmd.Parameters["@ProviderID"].Value = (object)donation.ProviderID ?? DBNull.Value;
            cmd.Parameters["@Status"].Value = donation.Status ?? "Pending";
            cmd.Parameters["@HandoffType"].Value = donation.HandoffType ?? "Drop-off";
            cmd.Parameters["@Notes"].Value = (object)donation.Notes ?? DBNull.Value;

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return donationID;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method inserts a new donation with explicit parameters by executing the
        ///          sp_insert_donation stored procedure and returns the generated donation ID.
        ///          Updated to include the handoffType parameter to match the interface.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/24/2026
        /// What Was Changed: Added handoffType parameter and fixed to use sp_insert_donation with all required params.
        /// </summary>
        public string InsertDonationByUserID(string userId, string Email, string description, DateTime donationDate, string providerID, string handoffType)
        {
            string newID = "DON-" + Guid.NewGuid().ToString();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_donation";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@Email", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@DonationDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.
                Add("@DonationDate", System.Data.SqlDbType.Date);
            cmd.Parameters.
                Add("@ProviderID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@Status", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@HandoffType", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@Notes", System.Data.SqlDbType.Text);
            cmd.Parameters["@DonationID"].Value = newID;
            cmd.Parameters["@UserID"].Value = userId;
            cmd.Parameters["@Email"].Value = Email;
            cmd.Parameters["@DonationDescription"].Value = (object)description ?? DBNull.Value;
            cmd.Parameters["@DonationDate"].Value = donationDate;
            cmd.Parameters["@ProviderID"].Value = (object)providerID ?? DBNull.Value;
            cmd.Parameters["@Status"].Value = "Pending";
            cmd.Parameters["@HandoffType"].Value = handoffType ?? "Drop-off";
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
                throw ex;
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
        /// Summary: This method inserts a new donation line into the database by executing the
        ///          sp_insert_donationline stored procedure. Updated to include Notes parameter.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/24/2026
        /// What Was Changed: Added Notes parameter to match SQL SP signature.
        /// </summary>
        public int InsertDonationByUserIDLine(DonationLine donationLine)
        {
            int donationLineID = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_donationline";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@ItemQuantity", System.Data.SqlDbType.Int);
            cmd.Parameters.
                Add("@LineDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.
                Add("@Perishable", System.Data.SqlDbType.Bit);
            cmd.Parameters.
                Add("@Notes", System.Data.SqlDbType.Text);
            cmd.Parameters["@DonationID"].Value = donationLine.DonationID;
            cmd.Parameters["@ItemQuantity"].Value = donationLine.ItemQuantity;
            cmd.Parameters["@LineDescription"].Value = (object)donationLine.LineDescription ?? DBNull.Value;
            cmd.Parameters["@Perishable"].Value = donationLine.Perishable;
            cmd.Parameters["@Notes"].Value = (object)donationLine.Notes ?? DBNull.Value;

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
        /// Created: 02/02/2026
        /// Summary: This method retrieves aggregated donation statistics for a user by executing the
        ///          sp_select_aggregated_donation_value_by_userID stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Updated documentation and fixed nullability warnings.
        /// </summary>
        public UserDonationStats SelectAggregatedDonationValueByUserID(string userID)
        {
            UserDonationStats stats = new UserDonationStats();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_aggregated_donation_value_by_userid";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    stats.TotalDonations = reader.GetInt32(0);
                    stats.TotalItems = reader.GetInt32(1);
                    stats.TotalQuantity = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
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
        /// Created: 02/02/2026
        /// Summary: This method retrieves a donation by its ID from the database by executing the
        ///          sp_select_donation_by_id stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/24/2026
        /// What Was Changed: Fixed SP name and added Status/HandoffType column reading at indices 9 and 10.
        /// </summary>
        public Donation? SelectDonationByDonationID(string donationID)
        {
            Donation donation = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_donation_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    donation = ReadDonationFromReader(reader);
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
            return donation;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method retrieves all donations from the database by executing the
        ///          sp_select_all_donations stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/24/2026
        /// What Was Changed: Added Status/HandoffType column reading at indices 9 and 10.
        /// </summary>
        public List<Donation> SelectAllDonations()
        {
            List<Donation> donations = new List<Donation>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_donations";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    donations.Add(ReadDonationFromReader(reader));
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
        /// Summary: This method retrieves all donations for a specific user by executing the
        ///          sp_select_donations_by_user stored procedure.
        /// Last updated by: Yahya Halim
        /// Last updated: 02/24/2026
        /// Changes: Added Status/HandoffType column reading at indices 9 and 10.
        /// </summary>
        public List<Donation> SelectDonationsByUserID(string userID)
        {
            List<Donation> donations = new List<Donation>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_donations_by_user";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    donations.Add(ReadDonationFromReader(reader));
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
        /// Summary: This method retrieves all donations for a specific user with a specific email by executing the
        ///          sp_select_donations_by_user_email stored procedure.
        /// Last updated by: Yahya Halim
        /// Last updated: 02/24/2026
        /// Changes: Added Status/HandoffType column reading at indices 9 and 10.
        /// </summary>
        /// <param name="userID">The ID of the user to get donations for</param>
        /// <param name="Email">The email of the user to get donations for</param>
        /// <returns>A list of donations made by the specified user with the specified email</returns>
        public List<Donation> SelectDonationsByUserID(string userID, string Email)
        {
            List<Donation> donations = new List<Donation>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_donations_by_user_email";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@Email", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters["@Email"].Value = Email;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    donations.Add(ReadDonationFromReader(reader));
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
        /// Summary: This method retrieves all donation lines for a specific donation by executing the
        ///          sp_select_donationlines_by_donationid stored procedure.
        /// Last updated by: Yahya Halim
        /// Last updated: 02/24/2026
        /// Changes: Updated to read all 9 columns returned by the SP (including CreatedAt, UpdatedAt, Notes).
        /// </summary>
        public List<DonationLine> SelectDonationLinesByDonationID(string donationID)
        {
            List<DonationLine> donationLines = new List<DonationLine>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_donationlines_by_donationid";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    donationLines.Add(new DonationLine()
                    {
                        DonationLineID = reader.GetInt32(0),    // DonationLineID
                        DonationID = reader.GetString(1),       // DonationID
                        ItemQuantity = reader.GetInt32(2),      // ItemQuantity
                        LineDescription = reader.IsDBNull(3) ? null : reader.GetString(3), // LineDescription
                        Perishable = reader.GetBoolean(4),      // Perishable
                        Active = GetSafeBoolean(reader, 5),     // Active
                        // Index 6 = CreatedAt (not mapped to domain)
                        // Index 7 = UpdatedAt (not mapped to domain)
                        Notes = reader.IsDBNull(8) ? null : reader.GetValue(8).ToString() // Notes (text type)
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
            return donationLines;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method updates an existing donation in the database by executing the
        ///          sp_update_donation_description stored procedure.
        /// Last updated by: 
        /// Last updated: 
        /// Changes: Initial Creation
        /// </summary>
        /// <param name="donationID">The ID of the donation to update</param>
        /// <param name="Email">The email associated with the donation</param>
        /// <param name="userID">The user ID associated with the donation</param>
        /// <param name="oldDescription">The old description of the donation</param>
        /// <param name="newDescription">The new description for the donation</param>
        /// <returns>The number of rows affected by the update</returns>
        public int UpdateDonation(string donationID, string Email, string userID, string oldDescription, string newDescription)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_donation_description";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@Email", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@OldDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.
                Add("@NewDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters["@DonationID"].Value = donationID;
            cmd.Parameters["@Email"].Value = Email;
            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters["@OldDescription"].Value = (object)oldDescription ?? DBNull.Value;
            cmd.Parameters["@NewDescription"].Value = newDescription;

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
        /// Created: 02/02/2026
        /// Summary: This method updates an existing donation line in the database by executing the
        ///          sp_update_donationline stored procedure.
        /// Last updated by: Yahya Halim
        /// Last updated: 02/24/2026
        /// Changes: Fixed parameters to match SQL SP signature with optimistic concurrency (old + new values).
        /// </summary>
        /// <param name="oldLine">The original donation line</param>
        /// <param name="newLine">The updated donation line</param>
        /// <returns>The number of rows affected by the update</returns>
        public int UpdateDonationLine(DonationLine oldLine, DonationLine newLine)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_donationline";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            // Record Search Key
            cmd.Parameters.
                Add("@DonationLineID", System.Data.SqlDbType.Int);

            // Existing (old) Values for optimistic concurrency
            cmd.Parameters.
                Add("@ItemQuantity", System.Data.SqlDbType.Int);
            cmd.Parameters.
                Add("@LineDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.
                Add("@Perishable", System.Data.SqlDbType.Bit);
            cmd.Parameters.
                Add("@Active", System.Data.SqlDbType.Bit);
            cmd.Parameters.
                Add("@Notes", System.Data.SqlDbType.Text);

            // New Values
            cmd.Parameters.
                Add("@NewItemQuantity", System.Data.SqlDbType.Int);
            cmd.Parameters.
                Add("@NewLineDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.
                Add("@NewPerishable", System.Data.SqlDbType.Bit);
            cmd.Parameters.
                Add("@NewActive", System.Data.SqlDbType.Bit);
            cmd.Parameters.
                Add("@NewNotes", System.Data.SqlDbType.Text);

            // Set old values
            cmd.Parameters["@DonationLineID"].Value = oldLine.DonationLineID;
            cmd.Parameters["@ItemQuantity"].Value = oldLine.ItemQuantity;
            cmd.Parameters["@LineDescription"].Value = (object)oldLine.LineDescription ?? DBNull.Value;
            cmd.Parameters["@Perishable"].Value = oldLine.Perishable;
            cmd.Parameters["@Active"].Value = oldLine.Active;
            cmd.Parameters["@Notes"].Value = (object)oldLine.Notes ?? DBNull.Value;

            // Set new values
            cmd.Parameters["@NewItemQuantity"].Value = newLine.ItemQuantity;
            cmd.Parameters["@NewLineDescription"].Value = (object)newLine.LineDescription ?? DBNull.Value;
            cmd.Parameters["@NewPerishable"].Value = newLine.Perishable;
            cmd.Parameters["@NewActive"].Value = newLine.Active;
            cmd.Parameters["@NewNotes"].Value = (object)newLine.Notes ?? DBNull.Value;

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
        /// Created: 02/02/2026
        /// Summary: This method updates an existing donation in the database by executing the
        ///          sp_update_donation stored procedure.
        /// Last updated by: Yahya Halim
        /// Last updated: 02/24/2026
        /// Changes: Fixed parameters to match SQL SP signature with optimistic concurrency (old + new values).
        /// </summary>
        public int UpdateDonation(Donation oldDonation, Donation newDonation)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_donation";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            // Record Search Key
            cmd.Parameters.
                Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);

            // Existing (old) values for optimistic concurrency
            cmd.Parameters.
                Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@Email", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@DonationDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.
                Add("@DonationDate", System.Data.SqlDbType.Date);
            cmd.Parameters.
                Add("@ProviderID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@Status", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@HandoffType", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@Active", System.Data.SqlDbType.Bit);
            cmd.Parameters.
                Add("@Notes", System.Data.SqlDbType.Text);

            // New values
            cmd.Parameters.
                Add("@NewUserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@NewEmail", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@NewDonationDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.
                Add("@NewDonationDate", System.Data.SqlDbType.Date);
            cmd.Parameters.
                Add("@NewProviderID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@NewStatus", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@NewHandoffType", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@NewActive", System.Data.SqlDbType.Bit);
            cmd.Parameters.
                Add("@NewNotes", System.Data.SqlDbType.Text);

            // Set old values
            cmd.Parameters["@DonationID"].Value = oldDonation.DonationID;
            cmd.Parameters["@UserID"].Value = oldDonation.UserID;
            cmd.Parameters["@Email"].Value = (object)oldDonation.Email ?? DBNull.Value;
            cmd.Parameters["@DonationDescription"].Value = (object)oldDonation.DonationDescription ?? DBNull.Value;
            cmd.Parameters["@DonationDate"].Value = oldDonation.DonationDate;
            cmd.Parameters["@ProviderID"].Value = (object)oldDonation.ProviderID ?? DBNull.Value;
            cmd.Parameters["@Status"].Value = oldDonation.Status ?? "Pending";
            cmd.Parameters["@HandoffType"].Value = oldDonation.HandoffType ?? "Drop-off";
            cmd.Parameters["@Active"].Value = oldDonation.Active;
            cmd.Parameters["@Notes"].Value = (object)oldDonation.Notes ?? DBNull.Value;

            // Set new values
            cmd.Parameters["@NewUserID"].Value = newDonation.UserID;
            cmd.Parameters["@NewEmail"].Value = (object)newDonation.Email ?? DBNull.Value;
            cmd.Parameters["@NewDonationDescription"].Value = (object)newDonation.DonationDescription ?? DBNull.Value;
            cmd.Parameters["@NewDonationDate"].Value = newDonation.DonationDate;
            cmd.Parameters["@NewProviderID"].Value = (object)newDonation.ProviderID ?? DBNull.Value;
            cmd.Parameters["@NewStatus"].Value = newDonation.Status ?? "Pending";
            cmd.Parameters["@NewHandoffType"].Value = newDonation.HandoffType ?? "Drop-off";
            cmd.Parameters["@NewActive"].Value = newDonation.Active;
            cmd.Parameters["@NewNotes"].Value = (object)newDonation.Notes ?? DBNull.Value;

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
        /// Summary: Updates the status of a donation by executing the
        ///          sp_update_donation_status stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/24/2026
        /// What Was Changed: Initial Creation - implemented missing interface method.
        /// </summary>
        /// <param name="donationID">The ID of the donation to update</param>
        /// <param name="status">The new status for the donation (Pending, Approved, Declined, Completed)</param>
        /// <returns>The number of rows affected by the update</returns>
        public int UpdateDonationStatus(string donationID, string status)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_donation_status";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@Status", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@DonationID"].Value = donationID;
            cmd.Parameters["@Status"].Value = status;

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
        /// Created: 02/23/2026
        /// Summary: Selects donations by status by executing the
        ///          sp_select_donations_by_status stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/24/2026
        /// What Was Changed: Initial Creation - implemented missing interface method.
        /// </summary>
        /// <param name="status">The status to filter donations by</param>
        /// <returns>A list of donations with the specified status</returns>
        public List<Donation> SelectDonationsByStatus(string status)
        {
            List<Donation> donations = new List<Donation>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_donations_by_status";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@Status", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@Status"].Value = status;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    donations.Add(ReadDonationFromReader(reader));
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
        /// Summary: Helper method to read a Donation object from a SqlDataReader.
        ///          All SELECT stored procedures return columns in this order:
        ///          0=DonationID, 1=UserID, 2=Email, 3=GivenName, 4=FamilyName,
        ///          5=DonationDescription, 6=DonationDate, 7=Active, 8=ProviderID,
        ///          9=Status, 10=HandoffType
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/24/2026
        /// What Was Changed: Initial Creation - refactored repeated code into helper.
        /// </summary>
        /// <param name="reader">The SqlDataReader positioned at the current row</param>
        /// <returns>A Donation object populated from the reader</returns>
        private Donation ReadDonationFromReader(SqlDataReader reader)
        {
            return new Donation()
            {
                DonationID = reader.GetString(0),
                UserID = reader.GetString(1),
                Email = reader.GetString(2),
                GivenName = reader.IsDBNull(3) ? null : reader.GetString(3),
                FamilyName = reader.IsDBNull(4) ? null : reader.GetString(4),
                DonationDescription = reader.IsDBNull(5) ? null : reader.GetString(5),
                DonationDate = GetSafeDateTime(reader, 6),
                Active = GetSafeBoolean(reader, 7),
                ProviderID = reader.IsDBNull(8) ? null : reader.GetString(8),
                Status = reader.IsDBNull(9) ? "Pending" : reader.GetString(9),
                HandoffType = reader.IsDBNull(10) ? "Drop-off" : reader.GetString(10)
            };
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Safely gets a DateTime value from a SqlDataReader, handling potential type mismatches.
        /// Last updated by: 
        /// Last updated: 
        /// Changes: Initial Creation
        /// </summary>
        /// <param name="reader">The SqlDataReader to read from</param>
        /// <param name="ordinal">The column ordinal to read</param>
        /// <returns>The DateTime value or DateTime.MinValue if unable to parse</returns>
        private DateTime GetSafeDateTime(SqlDataReader reader, int ordinal)
        {
            try
            {
                if (reader.IsDBNull(ordinal))
                {
                    return DateTime.MinValue;
                }

                object value = reader.GetValue(ordinal);

                if (value is DateTime dateTime)
                {
                    return dateTime;
                }
                else if (value is string dateString)
                {
                    if (DateTime.TryParse(dateString, out DateTime parsedDate))
                    {
                        return parsedDate;
                    }
                }
                else if (value is DateTimeOffset dto)
                {
                    return dto.DateTime;
                }

                // If we can't parse it, try converting from whatever type it is
                return Convert.ToDateTime(value);
            }
            catch
            {
                // If all parsing attempts fail, return DateTime.MinValue
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/03/2026
        /// Summary: Safely gets a Boolean value from a SqlDataReader, handling potential type mismatches.
        /// Last updated by: 
        /// Last updated: 
        /// Changes: Initial Creation
        /// </summary>
        /// <param name="reader">The SqlDataReader to read from</param>
        /// <param name="ordinal">The column ordinal to read</param>
        /// <returns>The Boolean value or false if unable to parse</returns>
        private bool GetSafeBoolean(SqlDataReader reader, int ordinal)
        {
            try
            {
                if (reader.IsDBNull(ordinal))
                {
                    return false;
                }

                object value = reader.GetValue(ordinal);

                if (value is bool boolValue)
                {
                    return boolValue;
                }
                else if (value is int intValue)
                {
                    return intValue != 0;
                }
                else if (value is byte byteValue)
                {
                    return byteValue != 0;
                }
                else if (value is string stringValue)
                {
                    if (bool.TryParse(stringValue, out bool parsedBool))
                    {
                        return parsedBool;
                    }
                    else if (int.TryParse(stringValue, out int parsedInt))
                    {
                        return parsedInt != 0;
                    }
                }

                // If we can't parse it, try converting from whatever type it is
                return Convert.ToBoolean(value);
            }
            catch
            {
                // If all parsing attempts fail, return false
                return false;
            }
        }
    }
}