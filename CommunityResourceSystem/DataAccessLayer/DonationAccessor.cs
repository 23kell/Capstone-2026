using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    /// Last Updated: 02/03/2026
    /// What Was Changed: Added documentation summary.
    /// </summary>
    public class DonationAccessor : IDonationAccessor
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method deactivates a donation from the database by executing the
        ///          sp_delete_donation_by_id stored procedure instead of hard deletion.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Updated documentation and renamed from sp_deactivate_donation_by_id to sp_delete_donation_by_id.
        /// </summary>
        public int DeleteDonation(string donationID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_delete_donation_by_id";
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
        ///          sp_insert_donation stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Updated documentation and fixed nullability warnings.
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
            cmd.Parameters["@DonationID"].Value = donation.DonationID;
            cmd.Parameters["@UserID"].Value = donation.UserID;
            cmd.Parameters["@Email"].Value = donation.Email;
            cmd.Parameters["@DonationDescription"].Value = donation.DonationDescription;
            cmd.Parameters["@DonationDate"].Value = donation.DonationDate;
            cmd.Parameters["@ProviderID"].Value = (object)donation.ProviderID ?? DBNull.Value;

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
        ///          sp_insert_donation_v2 stored procedure and returns the generated donation ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Updated documentation and fixed nullability warnings.
        /// </summary>
        public string InsertDonationByUserID(string userId, string Email, string description, DateTime donationDate, string providerID)
        {
            string newID = "DON-" + Guid.NewGuid().ToString();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_donation_v2";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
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
            cmd.Parameters["@UserID"].Value = userId;
            cmd.Parameters["@Email"].Value = Email;
            cmd.Parameters["@DonationDescription"].Value = description;
            cmd.Parameters["@DonationDate"].Value = donationDate;
            cmd.Parameters["@ProviderID"].Value = providerID;

            try
            {
                conn.Open();
                newID = cmd.ExecuteScalar().ToString();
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
        ///          sp_insert_donationline stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Updated documentation and fixed nullability warnings.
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
            cmd.Parameters["@DonationID"].Value = donationLine.DonationID;
            cmd.Parameters["@ItemQuantity"].Value = donationLine.ItemQuantity;
            cmd.Parameters["@LineDescription"].Value = donationLine.LineDescription;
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
            var cmdText = "sp_select_aggregated_donation_value_by_userID";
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
        ///          sp_select_donation_by_donationid stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Updated documentation and fixed nullability warnings.
        /// </summary>
        public Donation? SelectDonationByDonationID(string donationID)
        {
            Donation donation = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_donation_by_donationid";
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
                    donation = new Donation()
                    {
                        DonationID = reader.GetString(0),
                        UserID = reader.GetString(1),
                        Email = reader.GetString(2),
                        GivenName = reader.IsDBNull(3) ? null : reader.GetString(3),
                        FamilyName = reader.IsDBNull(4) ? null : reader.GetString(4),
                        DonationDescription = reader.IsDBNull(5) ? null : reader.GetString(5),
                        DonationDate = GetSafeDateTime(reader, 6),
                        Active = GetSafeBoolean(reader, 7),
                        ProviderID = reader.IsDBNull(8) ? null : reader.GetString(8)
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
            return donation;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method retrieves all donations from the database by executing the
        ///          sp_select_all_donations stored procedure.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 02/03/2026
        /// What Was Changed: Updated documentation and fixed nullability warnings.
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
                    donations.Add(new Donation()
                    {
                        DonationID = reader.GetString(0),
                        UserID = reader.GetString(1),
                        Email = reader.GetString(2),
                        GivenName = reader.IsDBNull(3) ? null : reader.GetString(3),
                        FamilyName = reader.IsDBNull(4) ? null : reader.GetString(4),
                        DonationDescription = reader.IsDBNull(5) ? null : reader.GetString(5),
                        DonationDate = GetSafeDateTime(reader, 6),
                        Active = GetSafeBoolean(reader, 7),
                        ProviderID = reader.IsDBNull(8) ? null : reader.GetString(8)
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
            return donations;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method retrieves all donations for a specific user by executing the
        ///          sp_select_donations_by_user stored procedure.
        /// Last updated by: Yahya Halim
        /// Last updated: 02/03/2026
        /// Changes: Updated documentation and fixed nullability warnings.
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
                    donations.Add(new Donation()
                    {
                        DonationID = reader.GetString(0),
                        UserID = reader.GetString(1),
                        Email = reader.GetString(2),
                        GivenName = reader.IsDBNull(3) ? null : reader.GetString(3),
                        FamilyName = reader.IsDBNull(4) ? null : reader.GetString(4),
                        DonationDescription = reader.IsDBNull(5) ? null : reader.GetString(5),
                        DonationDate = GetSafeDateTime(reader, 6),
                        Active = GetSafeBoolean(reader, 7),
                        ProviderID = reader.IsDBNull(8) ? null : reader.GetString(8)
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
            return donations;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method retrieves all donations for a specific user with a specific email by executing the
        ///          sp_select_donations_by_user_email stored procedure.
        /// Last updated by: 
        /// Last updated: 
        /// Changes: Initial Creation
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
                    donations.Add(new Donation()
                    {
                        DonationID = reader.GetString(0),
                        UserID = reader.GetString(1),
                        Email = reader.GetString(2),
                        GivenName = reader.IsDBNull(3) ? null : reader.GetString(3),
                        FamilyName = reader.IsDBNull(4) ? null : reader.GetString(4),
                        DonationDescription = reader.IsDBNull(5) ? null : reader.GetString(5),
                        DonationDate = GetSafeDateTime(reader, 6),
                        Active = GetSafeBoolean(reader, 7),
                        ProviderID = reader.IsDBNull(8) ? null : reader.GetString(8)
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
            return donations;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 02/02/2026
        /// Summary: This method retrieves all donation lines for a specific donation by executing the
        ///          sp_select_donationlines_by_donationid stored procedure.
        /// Last updated by: Yahya Halim
        /// Last updated: 02/03/2026
        /// Changes: Updated documentation and fixed nullability warnings.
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
                        DonationLineID = reader.GetInt32(0),
                        DonationID = reader.GetString(1),
                        ItemQuantity = reader.GetInt32(2),
                        LineDescription = reader.IsDBNull(3) ? null : reader.GetString(3),
                        Perishable = reader.GetBoolean(4),
                        Active = GetSafeBoolean(reader, 5)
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
            cmd.Parameters["@OldDescription"].Value = oldDescription;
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
        /// Last updated by: 
        /// Last updated: 
        /// Changes: Initial Creation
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
            cmd.Parameters.
                Add("@DonationLineID", System.Data.SqlDbType.Int);
            cmd.Parameters.
                Add("@DonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@ItemQuantity", System.Data.SqlDbType.Int);
            cmd.Parameters.
                Add("@LineDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.
                Add("@Perishable", System.Data.SqlDbType.Bit);
            cmd.Parameters["@DonationLineID"].Value = newLine.DonationLineID;
            cmd.Parameters["@DonationID"].Value = newLine.DonationID;
            cmd.Parameters["@ItemQuantity"].Value = newLine.ItemQuantity;
            cmd.Parameters["@LineDescription"].Value = newLine.LineDescription;
            cmd.Parameters["@Perishable"].Value = newLine.Perishable;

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
        /// Last updated: 02/03/2026
        /// Changes: Updated documentation and fixed nullability warnings.
        /// </summary>
        public int UpdateDonation(Donation oldDonation, Donation newDonation)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_donation";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.
                Add("@OldDonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@NewDonationID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@NewUserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@NewEmail", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@NewGivenName", System.Data.SqlDbType.NVarChar, 100);
            cmd.Parameters.
                Add("@NewFamilyName", System.Data.SqlDbType.NVarChar, 100);
            cmd.Parameters.
                Add("@NewDonationDescription", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.
                Add("@NewDonationDate", System.Data.SqlDbType.Date);
            cmd.Parameters.
                Add("@NewProviderID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters["@OldDonationID"].Value = oldDonation.DonationID;
            cmd.Parameters["@NewDonationID"].Value = newDonation.DonationID;
            cmd.Parameters["@NewUserID"].Value = newDonation.UserID;
            cmd.Parameters["@NewEmail"].Value = newDonation.Email;
            cmd.Parameters["@NewGivenName"].Value = (object)newDonation.GivenName ?? DBNull.Value;
            cmd.Parameters["@NewFamilyName"].Value = (object)newDonation.FamilyName ?? DBNull.Value;
            cmd.Parameters["@NewDonationDescription"].Value = (object)newDonation.DonationDescription ?? DBNull.Value;
            cmd.Parameters["@NewDonationDate"].Value = newDonation.DonationDate;
            cmd.Parameters["@NewProviderID"].Value = (object)newDonation.ProviderID ?? DBNull.Value;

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