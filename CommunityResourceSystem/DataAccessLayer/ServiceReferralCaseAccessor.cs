using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator:          Edward McKeown
    /// Created:          04/18/2026
    /// Summary:          ADO.NET accessor for the ServiceReferralCase and
    ///                   ServiceReferralCaseNote tables. Implements
    ///                   IServiceReferralCaseAccessor. Serves CRS-SYS-55
    ///                   through CRS-SYS-61 (Employee actor).
    /// Last Updated By:  Edward McKeown
    /// Last Updated:     04/18/2026
    /// What Was Changed: Initial creation.
    /// </summary>
    public class ServiceReferralCaseAccessor : IServiceReferralCaseAccessor
    {
        // =====================================================================
        // CRS-SYS-55 — Insert
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Inserts a new case via sp_insert_service_referral_case.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/19/2026
        /// What Was Changed: Switched from ExecuteReader to ExecuteScalar so
        ///                   the OUTPUT INSERTED.CaseID value is reliably
        ///                   returned. Added explicit null check on the scalar
        ///                   result and a descriptive exception if the insert
        ///                   returns no value (previously the caller got
        ///                   CaseID=0 silently and hit "Case not available"
        ///                   on the subsequent Details redirect).
        /// </summary>
        public int InsertServiceReferralCase(ServiceReferralCase theCase)
        {
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_service_referral_case", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@ClientUserID", theCase.ClientUserID);
            cmd.Parameters.AddWithValue("@CreatedByEmployeeID", theCase.CreatedByEmployeeID);
            cmd.Parameters.AddWithValue("@AssignedEmployeeID",
                (object)theCase.AssignedEmployeeID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AssignedServiceProviderID",
                (object)theCase.AssignedServiceProviderID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AssignedServiceListID",
                (object)theCase.AssignedServiceListID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CaseTitle", theCase.CaseTitle);
            cmd.Parameters.AddWithValue("@CaseDescription",
                theCase.CaseDescription ?? string.Empty);
            cmd.Parameters.AddWithValue("@ReferralType",
                theCase.ReferralType ?? "General");
            cmd.Parameters.AddWithValue("@Priority",
                theCase.Priority ?? "Normal");
            cmd.Parameters.AddWithValue("@SourceRecipientReferralID",
                (object)theCase.SourceRecipientReferralID ?? DBNull.Value);

            try
            {
                conn.Open();
                // ExecuteScalar returns the first column of the first row,
                // which is exactly the OUTPUT INSERTED.CaseID from the proc.
                // Returns null if no rows were produced.
                var result = cmd.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                {
                    throw new InvalidOperationException(
                        "Insert succeeded but no CaseID was returned by the " +
                        "stored procedure. Check that OUTPUT INSERTED.CaseID " +
                        "is present in sp_insert_service_referral_case.");
                }
                return Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
        }

        // =====================================================================
        // CRS-SYS-57 — Update
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Updates editable fields of an existing case.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public int UpdateServiceReferralCase(ServiceReferralCase theCase)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_service_referral_case", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@CaseID", theCase.CaseID);
            cmd.Parameters.AddWithValue("@CaseTitle", theCase.CaseTitle);
            cmd.Parameters.AddWithValue("@CaseDescription",
                theCase.CaseDescription ?? string.Empty);
            cmd.Parameters.AddWithValue("@ReferralType",
                theCase.ReferralType ?? "General");
            cmd.Parameters.AddWithValue("@Priority",
                theCase.Priority ?? "Normal");
            cmd.Parameters.AddWithValue("@Status",
                theCase.Status ?? "Open");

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

        // =====================================================================
        // CRS-SYS-59 — Assign
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Assigns a case to an employee, provider, and/or
        ///                   service list. Any combination may be null.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public int AssignServiceReferralCase(
            int caseID,
            string assignedEmployeeID,
            string assignedServiceProviderID,
            int? assignedServiceListID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_assign_service_referral_case", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@CaseID", caseID);
            cmd.Parameters.AddWithValue("@AssignedEmployeeID",
                (object)assignedEmployeeID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AssignedServiceProviderID",
                (object)assignedServiceProviderID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AssignedServiceListID",
                (object)assignedServiceListID ?? DBNull.Value);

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

        // =====================================================================
        // CRS-SYS-58 — Close
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Closes a case. Returns rows affected.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public int CloseServiceReferralCase(
            int caseID, string closureReason, string closedByEmployeeID)
        {
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_close_service_referral_case", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@CaseID", caseID);
            cmd.Parameters.AddWithValue("@ClosureReason",
                closureReason ?? string.Empty);
            cmd.Parameters.AddWithValue("@ClosedByEmployeeID", closedByEmployeeID);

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

        // =====================================================================
        // CRS-SYS-56 — Select by ID
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Returns a single case by CaseID, or null.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public ServiceReferralCase SelectServiceReferralCaseById(int caseID)
        {
            ServiceReferralCase theCase = null;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_service_referral_case_by_id", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@CaseID", caseID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows && reader.Read())
                    theCase = MapCaseFromReader(reader);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return theCase;
        }

        // =====================================================================
        // CRS-SYS-56 — Select by assigned employee
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Returns all cases assigned to the given employee.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public List<ServiceReferralCase> SelectCasesByAssignedEmployee(
            string employeeID, bool includeClosed)
        {
            var list = new List<ServiceReferralCase>();
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand(
                "sp_select_service_referral_cases_by_assigned_employee", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@AssignedEmployeeID", employeeID);
            cmd.Parameters.AddWithValue("@IncludeClosed", includeClosed);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                    while (reader.Read())
                        list.Add(MapCaseFromReader(reader));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return list;
        }

        // =====================================================================
        // CRS-SYS-60 — Select by client
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Returns all cases (including closed) for the
        ///                   given client, newest first.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public List<ServiceReferralCase> SelectCasesByClient(string clientUserID)
        {
            var list = new List<ServiceReferralCase>();
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand(
                "sp_select_service_referral_cases_by_client", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@ClientUserID", clientUserID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                    while (reader.Read())
                        list.Add(MapCaseFromReader(reader));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return list;
        }

        // =====================================================================
        // CRS-SYS-56 supervisor / CRS-SYS-61 — Select all
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Returns all cases (supervisor view).
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public List<ServiceReferralCase> SelectAllServiceReferralCases(bool includeClosed)
        {
            var list = new List<ServiceReferralCase>();
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand(
                "sp_select_all_service_referral_cases", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@IncludeClosed", includeClosed);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                    while (reader.Read())
                        list.Add(MapCaseFromReader(reader));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return list;
        }

        // =====================================================================
        // CRS-SYS-61 — Report
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Returns grouped counts by ReferralType / Status /
        ///                   Priority for the CRS-SYS-61 report view.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public List<ServiceReferralCaseReportRow> SelectServiceReferralCaseReport(
            DateTime? startDate, DateTime? endDate)
        {
            var list = new List<ServiceReferralCaseReportRow>();
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand(
                "sp_select_service_referral_case_report", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@StartDate",
                (object)startDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EndDate",
                (object)endDate ?? DBNull.Value);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        list.Add(new ServiceReferralCaseReportRow
                        {
                            ReferralType = reader.GetString(reader.GetOrdinal("ReferralType")),
                            Status = reader.GetString(reader.GetOrdinal("Status")),
                            Priority = reader.GetString(reader.GetOrdinal("Priority")),
                            CaseCount = reader.GetInt32(reader.GetOrdinal("CaseCount"))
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
            return list;
        }

        // =====================================================================
        // CRS-SYS-57 — Progress notes
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Inserts a progress note and returns the new NoteID.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public int InsertServiceReferralCaseNote(ServiceReferralCaseNote note)
        {
            int newID = 0;
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand(
                "sp_insert_service_referral_case_note", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@CaseID", note.CaseID);
            cmd.Parameters.AddWithValue("@AuthorEmployeeID", note.AuthorEmployeeID);
            cmd.Parameters.AddWithValue("@NoteText", note.NoteText);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows && reader.Read())
                    newID = reader.GetInt32(0);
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
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Returns all progress notes for a case, newest first.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public List<ServiceReferralCaseNote> SelectNotesByCase(int caseID)
        {
            var list = new List<ServiceReferralCaseNote>();
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand(
                "sp_select_service_referral_case_notes_by_case", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@CaseID", caseID);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        list.Add(new ServiceReferralCaseNote
                        {
                            NoteID = reader.GetInt32(reader.GetOrdinal("NoteID")),
                            CaseID = reader.GetInt32(reader.GetOrdinal("CaseID")),
                            AuthorEmployeeID =
                                reader.GetString(reader.GetOrdinal("AuthorEmployeeID")),
                            NoteText = reader.GetString(reader.GetOrdinal("NoteText")),
                            CreatedDate =
                                reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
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
            return list;
        }

        // =====================================================================
        // Private helper
        // =====================================================================

        /// <summary>
        /// Creator:          Edward McKeown
        /// Created:          04/18/2026
        /// Summary:          Maps a reader row to a ServiceReferralCase domain
        ///                   object. Nullable columns (AssignedEmployeeID,
        ///                   AssignedServiceProviderID, AssignedServiceListID,
        ///                   ClosedDate, ClosureReason, ClosedByEmployeeID,
        ///                   SourceRecipientReferralID) are checked with
        ///                   IsDBNull before reading.
        /// Last Updated By:  Edward McKeown
        /// Last Updated:     04/18/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        private ServiceReferralCase MapCaseFromReader(SqlDataReader r)
        {
            return new ServiceReferralCase
            {
                CaseID = r.GetInt32(r.GetOrdinal("CaseID")),
                ClientUserID = r.GetString(r.GetOrdinal("ClientUserID")),
                CreatedByEmployeeID = r.GetString(r.GetOrdinal("CreatedByEmployeeID")),

                AssignedEmployeeID = r.IsDBNull(r.GetOrdinal("AssignedEmployeeID"))
                    ? null : r.GetString(r.GetOrdinal("AssignedEmployeeID")),

                AssignedServiceProviderID = r.IsDBNull(r.GetOrdinal("AssignedServiceProviderID"))
                    ? null : r.GetString(r.GetOrdinal("AssignedServiceProviderID")),

                AssignedServiceListID = r.IsDBNull(r.GetOrdinal("AssignedServiceListID"))
                    ? (int?)null : r.GetInt32(r.GetOrdinal("AssignedServiceListID")),

                CaseTitle = r.GetString(r.GetOrdinal("CaseTitle")),
                CaseDescription = r.GetString(r.GetOrdinal("CaseDescription")),
                ReferralType = r.GetString(r.GetOrdinal("ReferralType")),
                Priority = r.GetString(r.GetOrdinal("Priority")),
                Status = r.GetString(r.GetOrdinal("Status")),
                OpenedDate = r.GetDateTime(r.GetOrdinal("OpenedDate")),

                ClosedDate = r.IsDBNull(r.GetOrdinal("ClosedDate"))
                    ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("ClosedDate")),

                ClosureReason = r.IsDBNull(r.GetOrdinal("ClosureReason"))
                    ? null : r.GetString(r.GetOrdinal("ClosureReason")),

                ClosedByEmployeeID = r.IsDBNull(r.GetOrdinal("ClosedByEmployeeID"))
                    ? null : r.GetString(r.GetOrdinal("ClosedByEmployeeID")),

                SourceRecipientReferralID = r.IsDBNull(r.GetOrdinal("SourceRecipientReferralID"))
                    ? (int?)null : r.GetInt32(r.GetOrdinal("SourceRecipientReferralID"))
            };
        }
    }
}