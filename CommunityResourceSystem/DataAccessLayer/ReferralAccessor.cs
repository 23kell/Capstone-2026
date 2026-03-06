using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator:    Celeste Brammer
    /// Created:    3/4/2026
    /// Summary:    Class for dealing with Referral objects in the database
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 3/4/2026
    /// What Was Changed: Initial creation
    /// </summary>
    public class ReferralAccessor : IReferralAccessor
    {
        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/5/2026
        /// Summary:    Creates an account by reading from a Referral object
        ///             and returns the id as an int
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/5/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="referral">The Referral object used to create a referral</param>
        /// <returns>The auto-incrementing id of the created referral</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        public int InsertReferral(Referral referral)
        {
            int id = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_referral";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", referral.UserID);
            cmd.Parameters.AddWithValue("@ProviderID", referral.ProviderID);
            cmd.Parameters.AddWithValue("@Title", referral.Title);
            cmd.Parameters.AddWithValue("@Description", referral.Description);
            cmd.Parameters.AddWithValue("@Priority", referral.Priority);
            cmd.Parameters.AddWithValue("@ReferredGivenName", referral.ReferredGivenName);
            cmd.Parameters.AddWithValue("@ReferredFamilyName", referral.ReferredFamilyName);
            cmd.Parameters.AddWithValue("@ReferredEmail", referral.ReferredEmail);
            cmd.Parameters.AddWithValue("@ReferredPhone", referral.ReferredPhone);
            cmd.Parameters.AddWithValue("@PreferredContactMethod", referral.PreferredContactMethod);
            cmd.Parameters.AddWithValue("@IsVeteran", referral.IsVeteran);
            cmd.Parameters.AddWithValue("@Considerations", referral.Considerations);
            cmd.Parameters.AddWithValue("@HasDisability", referral.HasDisability);
            cmd.Parameters.AddWithValue("@IsSenior", referral.IsSenior);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        id = reader.GetInt32(0);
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
            return id;
        }

        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/4/2026
        /// Summary:    Updates the chosen referral record based on the provided id value
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/4/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="referral">The Referral object that the chosen record will update to</param>
        /// <param name="id">The id of the record to update</param>
        /// <returns>The number of rows affected. Should typically be 1</returns>
        /// <exception cref="Microsoft.Data.SqlClient.SqlException">Database error</exception>
        public int UpdateReferral(Referral referral, int id)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_referral";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReferralID", id);
            cmd.Parameters.AddWithValue("@UserID", referral.UserID);
            cmd.Parameters.AddWithValue("@ProviderID", referral.ProviderID);
            cmd.Parameters.AddWithValue("@Title", referral.Title);
            cmd.Parameters.AddWithValue("@Description", referral.Description);
            cmd.Parameters.AddWithValue("@Priority", referral.Priority);
            cmd.Parameters.AddWithValue("@ReferredGivenName", referral.ReferredGivenName);
            cmd.Parameters.AddWithValue("@ReferredFamilyName", referral.ReferredFamilyName);
            cmd.Parameters.AddWithValue("@ReferredEmail", referral.ReferredEmail);
            cmd.Parameters.AddWithValue("@ReferredPhone", referral.ReferredPhone);
            cmd.Parameters.AddWithValue("@PreferredContactMethod", referral.PreferredContactMethod);
            cmd.Parameters.AddWithValue("@IsVeteran", referral.IsVeteran);
            cmd.Parameters.AddWithValue("@Considerations", referral.Considerations);
            cmd.Parameters.AddWithValue("@HasDisability", referral.HasDisability);
            cmd.Parameters.AddWithValue("@IsSenior", referral.IsSenior);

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
    }
}
