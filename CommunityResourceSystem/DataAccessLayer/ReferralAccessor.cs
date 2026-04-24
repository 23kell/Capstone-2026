using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator:    Celeste Brammer
    /// Created:    3/4/2026
    /// Summary:    Class for dealing with Referral objects in the database
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/20/2026
    /// What Was Changed: Added SelectReferralById (CRS-SYS-49) and
    ///                   SelectReferralsByUser (CRS-SYS-56).
    /// </summary>
    public class ReferralAccessor : IReferralAccessor
    {
        /// <summary>
        /// Creator:    Celeste Brammer
        /// Created:    3/5/2026
        /// Summary:    Creates a referral record and returns the new ReferralID.
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/5/2026
        /// What Was Changed: Initial creation
        /// </summary>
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
            cmd.Parameters.AddWithValue("@Considerations", referral.Considerations);
            cmd.Parameters.AddWithValue("@IsVeteran", referral.IsVeteran);
            cmd.Parameters.AddWithValue("@HasDisability", referral.HasDisability);
            cmd.Parameters.AddWithValue("@IsSenior", referral.IsSenior);
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                    while (reader.Read())
                        id = reader.GetInt32(0);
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
        /// Summary:    Updates the chosen referral record by ReferralID.
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 3/4/2026
        /// What Was Changed: Initial creation
        /// </summary>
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
            cmd.Parameters.AddWithValue("@Considerations", referral.Considerations);
            cmd.Parameters.AddWithValue("@IsVeteran", referral.IsVeteran);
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

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    03/20/2026
        /// Summary:    Retrieves a single referral by ReferralID.
        ///             Calls sp_select_referral_by_id.
        ///             Used by CRS-SYS-49 (View Referral Status and Details).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public Referral SelectReferralById(int referralID)
        {
            Referral referral = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_referral_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReferralID", referralID);
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows && reader.Read())
                    referral = MapReferralFromReader(reader);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return referral;
        }

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    03/20/2026
        /// Summary:    Retrieves all referrals for a given UserID, newest first.
        ///             Calls sp_select_referrals_by_user.
        ///             Used by CRS-SYS-56 (View All Assigned Referrals).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public List<Referral> SelectReferralsByUser(string userID)
        {
            var referrals = new List<Referral>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_referrals_by_user";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userID);
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                    while (reader.Read())
                        referrals.Add(MapReferralFromReader(reader));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return referrals;
        }

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    04/19/2026
        /// Summary:    Retrieves every referral in the database, newest first.
        ///             Calls sp_select_all_referrals. Used by the "Source
        ///             Referral" linking dropdown on the Create Case form
        ///             (CRS-SYS-55). Status-based filtering is applied
        ///             client-side in the presentation layer so one call
        ///             covers the All / Active / Submitted filter views.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/19/2026
        /// What Was Changed: Initial creation
        /// </summary>
        public List<Referral> SelectAllReferrals()
        {
            var referrals = new List<Referral>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_referrals";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                    while (reader.Read())
                        referrals.Add(MapReferralFromReader(reader));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return referrals;
        }

        // ── Private helper ────────────────────────────────────────────────────

        /// <summary>
        /// Creator:    Edward McKeown
        /// Created:    03/20/2026
        /// Summary:    Maps a SqlDataReader row to a Referral domain object.
        ///             Shared by SelectReferralById and SelectReferralsByUser.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial creation
        /// </summary>
        private Referral MapReferralFromReader(SqlDataReader reader)
        {
            return new Referral
            {
                ReferralID = reader.GetInt32(reader.GetOrdinal("ReferralID")),
                UserID = reader.GetString(reader.GetOrdinal("UserID")),
                ProviderID = reader.GetString(reader.GetOrdinal("ProviderID")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Description = reader.GetString(reader.GetOrdinal("Description")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                Priority = reader.GetString(reader.GetOrdinal("Priority")),
                ReferredGivenName = reader.GetString(reader.GetOrdinal("ReferredGivenName")),
                ReferredFamilyName = reader.GetString(reader.GetOrdinal("ReferredFamilyName")),
                ReferredEmail = reader.GetString(reader.GetOrdinal("ReferredEmail")),
                ReferredPhone = reader.GetString(reader.GetOrdinal("ReferredPhone")),
                PreferredContactMethod = reader.GetString(reader.GetOrdinal("PreferredContactMethod")),
                Considerations = reader.GetString(reader.GetOrdinal("Considerations")),
                IsVeteran = reader.GetBoolean(reader.GetOrdinal("IsVeteran")),
                HasDisability = reader.GetBoolean(reader.GetOrdinal("HasDisability")),
                IsSenior = reader.GetBoolean(reader.GetOrdinal("IsSenior"))
            };
        }
    }
}