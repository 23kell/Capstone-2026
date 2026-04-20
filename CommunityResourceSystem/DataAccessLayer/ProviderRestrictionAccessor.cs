using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    public class ProviderRestrictionAccessor : IProviderRestrictionAccessor
    {
        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/27/2026
        /// Summary: The data access method for creating a provider restriction by passing in
        ///     an object and converting it into something that can be used by the database.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/27/2026
        /// What was Changed: Initial Creation
        /// </summary>
        public int CreateProviderRestriction(ProviderRestriction restriction)
        {
            int newRestrictionID;

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_create_new_provider_restriction";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.Parameters.Add("@ProviderID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@RestrictionType", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@RestrictionReason", System.Data.SqlDbType.Text);
            cmd.Parameters.Add("@RestrictionDuration", System.Data.SqlDbType.DateTime);
            cmd.Parameters.Add("@AdditionalNotes", System.Data.SqlDbType.Text);

            cmd.Parameters["@ProviderID"].Value = restriction.ProviderID;
            cmd.Parameters["@UserID"].Value = restriction.UserID;
            cmd.Parameters["@RestrictionType"].Value = restriction.RestrictionType;
            cmd.Parameters["@RestrictionReason"].Value = restriction.RestrictionReason;
            cmd.Parameters["@RestrictionDuration"].Value = restriction.RestrictionDuration ?? (object)DBNull.Value;
            cmd.Parameters["@AdditionalNotes"].Value = restriction.AdditionalNotes;

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();
                newRestrictionID = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to add a provider restriction, " + ex);
            }
            finally
            {
                conn.Close();
            }

            return newRestrictionID;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: The method for deactiving a specific provider restriction by its id.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateProviderRestriction(int restrictionID)
        {
            int count = 0;

            var conn = DBConnection.GetConnection();


            var cmdText = "sp_deactivate_provider_restriction";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RestrictionID", restrictionID);

            try
            {
                conn.Open();
                count = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to deactivate a restriction record, " + ex);
            }
            finally
            {
                conn.Close();
            }
            return count;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/22/2026
        /// Summary: The method for grabbing all restrictions given out by a specific provider.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/22/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestrictionVM> GetAllProviderRestrictions(string ProviderID, bool active = true)
        {
            List<ProviderRestrictionVM> providerRestrictions = new List<ProviderRestrictionVM>();

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_select_all_restrictions_by_active";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.Parameters.
                Add("@ProviderID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@Active", System.Data.SqlDbType.Bit);

            cmd.Parameters["@ProviderID"].Value = ProviderID;
            cmd.Parameters["@Active"].Value = active;

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();

                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        providerRestrictions.Add(new ProviderRestrictionVM
                        {
                            RestrictionID = reader.GetInt32(0),
                            FullName = reader.GetString(1) + " " + reader.GetString(2),
                            UserID = reader.GetString(3),
                            RestrictionType = reader.GetString(4),
                            RestrictionReason = reader.GetString(5),
                            RestrictionDuration = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                            CreatedAt = reader.GetDateTime(7),
                            Active = reader.GetBoolean(8),
                            AdditionalNotes = reader.GetString(9),
                        });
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

            return providerRestrictions;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/24/2026
        /// Summary: The method for getting all restrictions on a given user.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/24/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestrictionVM> GetAllProviderRestrictionsByUserID(string userID, bool active = true)
        {
            List<ProviderRestrictionVM> providerRestrictionVMs = new List<ProviderRestrictionVM>();
            
            var conn = DBConnection.GetConnection();

            var cmdText = "sp_select_all_restrictions_by_user";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.Parameters.
                Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.
                Add("@Active", System.Data.SqlDbType.Bit);

            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters["@Active"].Value = active;

            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            try
            {
                conn.Open();

                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        providerRestrictionVMs.Add(new ProviderRestrictionVM
                        {
                            ProviderID = reader.GetString(0),
                            RestrictionType = reader.GetString(1),
                        });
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

            return providerRestrictionVMs;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/23/2026
        /// Summary: The method for getting a specific restriction by its id.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/23/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public ProviderRestrictionVM GetARestrictionByID(int restrictionID)
        {
            ProviderRestrictionVM providerRestriction = new ProviderRestrictionVM();

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_select_a_restriction_by_id";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.Parameters.
                Add("@RestrictionID", System.Data.SqlDbType.Int);

            cmd.Parameters["@RestrictionID"].Value = restrictionID;

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();

                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        providerRestriction = new ProviderRestrictionVM
                        {
                            FullName = reader.GetString(0) + " " + reader.GetString(1),
                            UserID = reader.GetString(2),
                            OrganizationName = reader.GetString(3),
                            RestrictionType = reader.GetString(4),
                            RestrictionReason = reader.GetString(5),
                            RestrictionDuration = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                            CreatedAt = reader.GetDateTime(7),
                            Active = reader.GetBoolean(8),
                            AdditionalNotes = reader.GetString(9),
                        };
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

            return providerRestriction;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: The method for getting all expired provider
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestriction> GetExpiredProviderRestrictions()
        {
            List<ProviderRestriction> providerRestrictions = new List<ProviderRestriction>();

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_get_all_expired_restrictions";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();

                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        providerRestrictions.Add(new ProviderRestriction
                        {
                            RestrictionID = reader.GetInt32(0),
                        });
                    }
                }
            }
            catch (Exception ex)
            {

                throw new ApplicationException("There was an issue getting a list of expired restrictions, " + ex);
            }
            finally
            {
                conn.Close();
            }

            return providerRestrictions;
        }


        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/02/2026
        /// Summary: The method for getting a list of ProviderRestrictionVMs by different filters.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/02/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<ProviderRestrictionVM> GetFilteredListOfProviderRestriction(bool? active, string? restrictionType, string? providerID, DateTime? startDate, DateTime? endDate)
        {
            List<ProviderRestrictionVM> providerRestrictionVMs = new List<ProviderRestrictionVM>();

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_get_filtered_list_of_provider_restrictions";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.Parameters.Add("@Active", System.Data.SqlDbType.Bit);
            cmd.Parameters.Add("@RestrictionType", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@StartDate", System.Data.SqlDbType.DateTime);
            cmd.Parameters.Add("@EndDate", System.Data.SqlDbType.DateTime);
            cmd.Parameters.Add("@ProviderID", System.Data.SqlDbType.NVarChar, 50);

            cmd.Parameters["@ProviderID"].Value = providerID ?? (object)DBNull.Value;
            cmd.Parameters["@EndDate"].Value = endDate ?? (object)DBNull.Value;
            cmd.Parameters["@StartDate"].Value = startDate ?? (object)DBNull.Value;
            cmd.Parameters["@Active"].Value = active ?? (object)DBNull.Value;
            cmd.Parameters["@RestrictionType"].Value = restrictionType ?? (object)DBNull.Value;

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();

                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        providerRestrictionVMs.Add(new ProviderRestrictionVM
                        {
                            RestrictionID = reader.GetInt32(0),
                            FullName = reader.GetString(1) + " " + reader.GetString(2),
                            UserID = reader.GetString(3),
                            RestrictionType = reader.GetString(4),
                            RestrictionReason = reader.GetString(5),
                            RestrictionDuration = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                            CreatedAt = reader.GetDateTime(7),
                            Active = reader.GetBoolean(8),
                            AdditionalNotes = reader.GetString(9),
                        });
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

            return providerRestrictionVMs;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 02/26/2026
        /// Summary: The method for getting all restriction types.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 02/26/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<String> GetProviderRestrictionTypes()
        {
            List<string> restrictionTypes = new List<string>();

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_select_all_restriction_types";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();

                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        restrictionTypes.Add(reader.GetString(0));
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
            restrictionTypes.Insert(0, "<-- Select one -->");

            return restrictionTypes;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 03/01/2026
        /// Summary: The method for modifying a provider restriction.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 03/01/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ModifyProviderRestriction(ProviderRestriction newRestriction)
        {

            int rowsAffected = 0;

            var conn = DBConnection.GetConnection();

            var cmdText = "sp_update_provider_restriction";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.Parameters.Add("@RestrictionID", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@RestrictionType", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@RestrictionReason", System.Data.SqlDbType.Text);
            cmd.Parameters.Add("@RestrictionDuration", System.Data.SqlDbType.DateTime);
            cmd.Parameters.Add("@AdditionalNotes", System.Data.SqlDbType.Text);

            cmd.Parameters["@RestrictionID"].Value = newRestriction.RestrictionID;
            cmd.Parameters["@RestrictionType"].Value = newRestriction.RestrictionType;
            cmd.Parameters["@RestrictionReason"].Value = newRestriction.RestrictionReason;
            cmd.Parameters["@RestrictionDuration"].Value = newRestriction.RestrictionDuration ?? (object)DBNull.Value;
            cmd.Parameters["@AdditionalNotes"].Value = newRestriction.AdditionalNotes;

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to modify a provider restriction, " + ex);
            }
            finally
            {
                conn.Close();
            }

            return rowsAffected;
        }

        /// <summary>
        /// Creator: Lawson Brandenburg
        /// Created: 04/17/2026
        /// Summary: The method for reactiving a specific provider restriction by its id.
        /// Last Updated By: Lawson Brandenburg
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivateProviderRestriction(int restrictionID)
        {
            int count = 0;

            var conn = DBConnection.GetConnection();


            var cmdText = "sp_reactivate_provider_restriction";

            var cmd = new SqlCommand(cmdText, conn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RestrictionID", restrictionID);

            try
            {
                conn.Open();
                count = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to reactivate a restriction record, " + ex);
            }
            finally
            {
                conn.Close();
            }
            return count;
        }
    }
}
