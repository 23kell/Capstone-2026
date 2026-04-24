using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            03/29/2026
    /// Summary:            ADO.NET data access implementation for the
    ///                     ServiceProviderApplication table. Calls stored procedures
    ///                     to support the provider application and admin review workflow.
    ///                     CRS-SP-81  — Submit Service Provider Application
    ///                     CRS-SYS-104 — View Pending Applications
    ///                     CRS-SYS-105 — View Application Details
    ///                     CRS-SYS-106 — Approve or Deny Application
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       03/29/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    public class ServiceProviderApplicationAccessor : IServiceProviderApplicationAccessor
    {
        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Private helper that maps a SqlDataReader row to a
        ///                     ServiceProviderApplication domain object. Called by
        ///                     every SELECT method to avoid duplicated mapping logic.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        private ServiceProviderApplication MapReaderToApplication(SqlDataReader reader)
        {
            return new ServiceProviderApplication
            {
                ApplicationID = reader.GetInt32(reader.GetOrdinal("ApplicationID")),
                UserID = reader.GetString(reader.GetOrdinal("UserID")),
                OrganizationName = reader.GetString(reader.GetOrdinal("OrganizationName")),
                ContactName = reader.GetString(reader.GetOrdinal("ContactName")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                PhoneNumber = reader.GetString(reader.GetOrdinal("PhoneNumber")),
                Address = reader.GetString(reader.GetOrdinal("Address")),
                City = reader.GetString(reader.GetOrdinal("City")),
                State = reader.GetString(reader.GetOrdinal("State")),
                ZipCode = reader.GetString(reader.GetOrdinal("ZipCode")),
                ServiceType = reader.GetString(reader.GetOrdinal("ServiceType")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                                        ? null
                                        : reader.GetString(reader.GetOrdinal("Description")),
                Website = reader.IsDBNull(reader.GetOrdinal("Website"))
                                        ? null
                                        : reader.GetString(reader.GetOrdinal("Website")),
                OperatingHours = reader.IsDBNull(reader.GetOrdinal("OperatingHours"))
                                        ? null
                                        : reader.GetString(reader.GetOrdinal("OperatingHours")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                ReviewNotes = reader.IsDBNull(reader.GetOrdinal("ReviewNotes"))
                                        ? null
                                        : reader.GetString(reader.GetOrdinal("ReviewNotes")),
                ReviewedByUserID = reader.IsDBNull(reader.GetOrdinal("ReviewedByUserID"))
                                        ? null
                                        : reader.GetString(reader.GetOrdinal("ReviewedByUserID")),
                ReviewedAt = reader.IsDBNull(reader.GetOrdinal("ReviewedAt"))
                                        ? (DateTime?)null
                                        : reader.GetDateTime(reader.GetOrdinal("ReviewedAt")),
                SubmittedAt = reader.GetDateTime(reader.GetOrdinal("SubmittedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Inserts a new ServiceProviderApplication with Status = Pending.
        ///                     Calls: sp_insert_service_provider_application
        ///                     CRS-SP-81 — Submit Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public int InsertServiceProviderApplication(ServiceProviderApplication application)
        {
            if (application == null)
            {
                throw new ArgumentNullException(nameof(application));
            }

            int newApplicationID = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_service_provider_application", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", application.UserID);
            cmd.Parameters.AddWithValue("@OrganizationName", application.OrganizationName);
            cmd.Parameters.AddWithValue("@ContactName", application.ContactName);
            cmd.Parameters.AddWithValue("@Email", application.Email);
            cmd.Parameters.AddWithValue("@PhoneNumber", application.PhoneNumber);
            cmd.Parameters.AddWithValue("@Address", application.Address);
            cmd.Parameters.AddWithValue("@City", application.City);
            cmd.Parameters.AddWithValue("@State", application.State);
            cmd.Parameters.AddWithValue("@ZipCode", application.ZipCode);
            cmd.Parameters.AddWithValue("@ServiceType", application.ServiceType);
            cmd.Parameters.AddWithValue("@Description",
                (object)application.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Website",
                (object)application.Website ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OperatingHours",
                (object)application.OperatingHours ?? DBNull.Value);

            var returnParam = new SqlParameter("@ReturnValue", SqlDbType.Int)
            {
                Direction = ParameterDirection.ReturnValue
            };
            cmd.Parameters.Add(returnParam);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                newApplicationID = (int)returnParam.Value;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return newApplicationID;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Retrieves all applications with Status = Pending.
        ///                     Calls: sp_select_service_provider_applications_pending
        ///                     CRS-SYS-104 — View Pending Service Provider Applications.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public List<ServiceProviderApplication> SelectPendingApplications()
        {
            var applications = new List<ServiceProviderApplication>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_service_provider_applications_pending", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        applications.Add(MapReaderToApplication(reader));
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return applications;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Retrieves applications filtered by status. Null returns all.
        ///                     Calls: sp_select_service_provider_applications_by_status
        ///                     CRS-SYS-104 / CRS-SYS-107 — View and Filter Applications.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public List<ServiceProviderApplication> SelectApplicationsByStatus(string status = null)
        {
            var applications = new List<ServiceProviderApplication>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_service_provider_applications_by_status", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Status", (object)status ?? DBNull.Value);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        applications.Add(MapReaderToApplication(reader));
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return applications;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Retrieves a single application by ApplicationID.
        ///                     Calls: sp_select_service_provider_application_by_id
        ///                     CRS-SYS-105 — View Service Provider Application Details.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public ServiceProviderApplication SelectApplicationByID(int applicationID)
        {
            ServiceProviderApplication application = null;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_service_provider_application_by_id", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ApplicationID", applicationID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows && reader.Read())
                {
                    application = MapReaderToApplication(reader);
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return application;
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Approves an application and inserts into ServiceProvider
        ///                     within a single SQL transaction.
        ///                     Calls: sp_approve_service_provider_application
        ///                     CRS-SYS-106 — Approve a Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public int ApproveApplication(int applicationID, string reviewedByUserID,
                                      string newProviderID, string reviewNotes = null)
        {
            if (string.IsNullOrWhiteSpace(reviewedByUserID))
            {
                throw new ArgumentException("ReviewedByUserID is required.", nameof(reviewedByUserID));
            }

            if (string.IsNullOrWhiteSpace(newProviderID))
            {
                throw new ArgumentException("NewProviderID is required.", nameof(newProviderID));
            }

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_approve_service_provider_application", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
            cmd.Parameters.AddWithValue("@ReviewedByUserID", reviewedByUserID);
            cmd.Parameters.AddWithValue("@NewProviderID", newProviderID);
            cmd.Parameters.AddWithValue("@ReviewNotes",
                (object)reviewNotes ?? DBNull.Value);

            var returnParam = new SqlParameter("@ReturnValue", SqlDbType.Int)
            {
                Direction = ParameterDirection.ReturnValue
            };
            cmd.Parameters.Add(returnParam);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                return (int)returnParam.Value;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Denies an application and records the denial reason.
        ///                     Calls: sp_deny_service_provider_application
        ///                     CRS-SYS-106 — Deny a Service Provider Application.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        public int DenyApplication(int applicationID, string reviewedByUserID,
                                   string reviewNotes = null)
        {
            if (string.IsNullOrWhiteSpace(reviewedByUserID))
            {
                throw new ArgumentException("ReviewedByUserID is required.", nameof(reviewedByUserID));
            }

            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_deny_service_provider_application", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ApplicationID", applicationID);
            cmd.Parameters.AddWithValue("@ReviewedByUserID", reviewedByUserID);
            cmd.Parameters.AddWithValue("@ReviewNotes",
                (object)reviewNotes ?? DBNull.Value);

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