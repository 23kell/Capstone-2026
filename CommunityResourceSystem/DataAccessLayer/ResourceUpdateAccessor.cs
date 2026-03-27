using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 03/20/2026
    /// Summary: Data access class for ResourceUpdate operations.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 03/21/2026
    /// What Was Changed: Added InsertResourceUpdate, UpdateResourceUpdate,
    ///                   DeactivateResourceUpdate for CRS-SP-44/48/49.
    /// </summary>
    public class ResourceUpdateAccessor : IResourceUpdateAccessor
    {
        // ── Read methods (CRS-SP-45/46/47) — unchanged ───────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves all active resource updates ordered newest first.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<ResourceUpdate> SelectAllActiveResourceUpdates()
        {
            var updates = new List<ResourceUpdate>();
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_resource_updates_active", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            try
            {
                conn.Open(); var r = cmd.ExecuteReader();
                if (r.HasRows) while (r.Read()) updates.Add(MapListRow(r));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return updates;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves active resource updates filtered by type and/or date.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public List<ResourceUpdate> SelectResourceUpdatesByFilter(
                                    string? updateType, DateTime? dateFrom, DateTime? dateTo,
                                    bool? active = true)
        {
            var updates = new List<ResourceUpdate>();
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_resource_updates_filtered", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UpdateType", (object?)updateType ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateFrom", (object?)dateFrom ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateTo", (object?)dateTo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Active", (object?)active ?? DBNull.Value);
            try
            {
                conn.Open(); var r = cmd.ExecuteReader();
                if (r.HasRows) while (r.Read()) updates.Add(MapListRow(r));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return updates;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Retrieves full detail for a single resource update.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public ResourceUpdate SelectResourceUpdateByID(int resourceUpdateID)
        {
            ResourceUpdate update = null;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_resource_update_by_id", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ResourceUpdateID", resourceUpdateID);
            try
            {
                conn.Open(); var r = cmd.ExecuteReader();
                if (r.HasRows && r.Read()) update = MapDetailRow(r);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return update;
        }

        // ── Write methods (CRS-SP-44/48/49) ─────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Inserts a new ResourceUpdate. Returns new ResourceUpdateID.
        ///          Calls sp_insert_resource_update. CRS-SP-44.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int InsertResourceUpdate(
            int serviceListID, string updateTitle,
            string updateBody, string updateType)
        {
            int newID = 0;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_resource_update", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ServiceListID", serviceListID);
            cmd.Parameters.AddWithValue("@UpdateTitle", updateTitle);
            cmd.Parameters.AddWithValue("@UpdateBody", updateBody);
            cmd.Parameters.AddWithValue("@UpdateType", updateType);
            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows && reader.Read())
                    newID = Convert.ToInt32(reader[0]);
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
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Updates editable fields of an existing ResourceUpdate.
        ///          Calls sp_update_resource_update. CRS-SP-48.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int UpdateResourceUpdate(
            int resourceUpdateID, string updateTitle,
            string updateBody, string updateType)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_resource_update", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ResourceUpdateID", resourceUpdateID);
            cmd.Parameters.AddWithValue("@UpdateTitle", updateTitle);
            cmd.Parameters.AddWithValue("@UpdateBody", updateBody);
            cmd.Parameters.AddWithValue("@UpdateType", updateType);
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
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Soft-deletes a ResourceUpdate (Active = 0).
        ///          Calls sp_deactivate_resource_update. CRS-SP-49.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int DeactivateResourceUpdate(int resourceUpdateID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_deactivate_resource_update", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ResourceUpdateID", resourceUpdateID);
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

        // ── Private helpers ───────────────────────────────────────────────────

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Maps list-query reader row to ResourceUpdate.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private ResourceUpdate MapListRow(SqlDataReader r) => new ResourceUpdate
        {
            ResourceUpdateID = r.GetInt32(r.GetOrdinal("ResourceUpdateID")),
            ServiceListID = r.GetInt32(r.GetOrdinal("ServiceListID")),
            ServiceName = r.GetString(r.GetOrdinal("ServiceName")),
            UpdateTitle = r.GetString(r.GetOrdinal("UpdateTitle")),
            UpdateBody = r.GetString(r.GetOrdinal("UpdateBody")),
            UpdateType = r.GetString(r.GetOrdinal("UpdateType")),
            CreatedAt = r.GetDateTime(r.GetOrdinal("CreatedAt")),
            Active = r.GetBoolean(r.GetOrdinal("Active"))
        };

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/20/2026
        /// Summary: Maps detail-query reader row (includes contact fields).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/20/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        private ResourceUpdate MapDetailRow(SqlDataReader r) => new ResourceUpdate
        {
            ResourceUpdateID = r.GetInt32(r.GetOrdinal("ResourceUpdateID")),
            ServiceListID = r.GetInt32(r.GetOrdinal("ServiceListID")),
            ServiceName = r.GetString(r.GetOrdinal("ServiceName")),
            UpdateTitle = r.GetString(r.GetOrdinal("UpdateTitle")),
            UpdateBody = r.GetString(r.GetOrdinal("UpdateBody")),
            UpdateType = r.GetString(r.GetOrdinal("UpdateType")),
            CreatedAt = r.GetDateTime(r.GetOrdinal("CreatedAt")),
            Active = r.GetBoolean(r.GetOrdinal("Active")),
            WebsiteLink = r.IsDBNull(r.GetOrdinal("WebsiteLink")) ? null
                                 : r.GetString(r.GetOrdinal("WebsiteLink")),
            Email = r.IsDBNull(r.GetOrdinal("Email")) ? null
                                 : r.GetString(r.GetOrdinal("Email")),
            Phone = r.IsDBNull(r.GetOrdinal("Phone")) ? null
                                 : r.GetString(r.GetOrdinal("Phone"))
        };

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 03/21/2026
        /// Summary: Reactivates a deactivated ResourceUpdate (Active = 1).
        ///          Calls sp_reactivate_resource_update.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 03/21/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public int ReactivateResourceUpdate(int resourceUpdateID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_reactivate_resource_update", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ResourceUpdateID", resourceUpdateID);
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