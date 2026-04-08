using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-16
    /// Summary: Connects to the database to access the 
    /// AppointmentService table, and any other ralated ones
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-03-23
    /// What Was Changed: Added implementation for SelectAppointmentServicePaginated
    /// </summary>
    public class AppointmentServiceAccessor : IAppointmentServiceAccessor
    {
        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Selects an Appointment Service by the id
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-25
        /// What Was Changed: Added new properties to match the database
        /// </summary>
        public AppointmentService SelectAppointmentServiceByID(int appointmentSlotID)
        {
            AppointmentService appointmentService = null;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_appointment_service_by_id";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@AppointmentSlotID", System.Data.SqlDbType.Int);

            cmd.Parameters["@AppointmentSlotID"].Value = appointmentSlotID;

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    appointmentService = new AppointmentService()
                    {
                        AppointmentSlotID = reader.GetInt32(0),
                        ProviderID = reader.GetString(1),
                        ServiceName = reader.GetString(2),
                        ServiceDescription = reader.GetString(3),
                        SlotDate = DateOnly.FromDateTime(reader.GetDateTime(4)),
                        SlotTime = TimeOnly.FromTimeSpan(reader.GetTimeSpan(5)),
                        DurationMinutes = reader.GetInt32(6),
                        ServiceType = reader.GetString(7),
                        Capacity = reader.GetInt32(8),
                        BookedCount = reader.GetInt32(9),
                        Status = reader.GetString(10),
                        StreetAddress = reader.GetString(11),
                        City = reader.GetString(12),
                        State = reader.GetString(13),
                        ZipCode = reader.GetString(14),
                        Phone = reader.IsDBNull(15) ? null : reader.GetString(15),
                        Email = reader.IsDBNull(16) ? null : reader.GetString(16),
                        Website = reader.IsDBNull(17) ? null : reader.GetString(17),
                        ServiceSpecialties = reader.GetString(18),
                        Requirements = reader.GetString(19),
                        BeforeInstructions = reader.GetString(20),
                        DuringInstructions = reader.GetString(21),
                        AfterInstructions = reader.GetString(22),
                        OnlineBooking = reader.GetBoolean(23),
                        PhoneCheckIn = reader.GetBoolean(24),
                        OnlineQueueSystem = reader.GetBoolean(25),
                        AdvanceNotice = reader.GetString(26),
                        SpecialRequirements = reader.IsDBNull(27) ? null : reader.GetString(27),
                        DeactivationReason = reader.IsDBNull(28) ? null : reader.GetString(28),
                        DeactivationNotes = reader.IsDBNull(29) ? null : reader.GetString(29),
                        DeactivationTiming = reader.IsDBNull(30) ? null : reader.GetString(30),
                        ModificationReason = reader.IsDBNull(31) ? null : reader.GetString(31),
                        Active = reader.GetBoolean(32),
                        CreatedAt = reader.GetDateTime(33),
                        UpdatedAt = reader.GetDateTime(34),
                        DeactivatedAt = reader.IsDBNull(35) ? null : reader.GetDateTime(35),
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

            return appointmentService;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Selects AppointmentServices that are active,
        ///          have not passed and have the same serviceType from the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<AppointmentServiceVM> SelectRelatedAppointmentServices(int appointmentSlotID, string serviceType)
        {
            List<AppointmentServiceVM> results = new List<AppointmentServiceVM>();

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_related_appointment_services";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@AppointmentSlotID", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@ServiceType", System.Data.SqlDbType.NVarChar, 50);

            cmd.Parameters["@ServiceType"].Value = serviceType;
            cmd.Parameters["@AppointmentSlotID"].Value = appointmentSlotID;

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        results.Add(new AppointmentServiceVM()
                        {
                            AppointmentSlotID = reader.GetInt32(0),
                            ServiceName = reader.GetString(1),
                            ServiceType = reader.GetString(2),
                            SlotDate = DateOnly.FromDateTime(reader.GetDateTime(3)),
                            ProviderName = reader.GetString(4),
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

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Returns a PaginatedResults list of ApppointmentServiceVMs
        ///          where the providerID match and the status match
        ///          if status or servicetype are all don't insert parameters
        ///          so the stored procedures use the default and return all rows by the provider
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-23
        /// What Was Changed: Updated the if statements for status and serviceType to ignore case sensitivity
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> SelectAppointmentServiceByProviderPaginated(string providerID, string status = "All", string serviceType = "All", int pageNumber = 1, int pageSize = 20)
        {
            PaginatedResult<AppointmentServiceVM> results = new PaginatedResult<AppointmentServiceVM>();
            results.Item = new List<AppointmentServiceVM>();

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_appointment_service_by_provider_paginated";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@ProviderID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@PageNumber", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@PageSize", System.Data.SqlDbType.NVarChar, 50);

            cmd.Parameters["@ProviderID"].Value = providerID;
            cmd.Parameters["@PageNumber"].Value = pageNumber;
            cmd.Parameters["@PageSize"].Value = pageSize;

            if (status.ToLower() != "all")
            {
                cmd.Parameters.Add("@Status", System.Data.SqlDbType.NVarChar, 50);
                cmd.Parameters["@Status"].Value = status;
            }
            if (serviceType.ToLower() != "all")
            {
                cmd.Parameters.Add("@ServiceType", System.Data.SqlDbType.NVarChar, 50);
                cmd.Parameters["@ServiceType"].Value = serviceType;
            }

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        results.Item.Add(new AppointmentServiceVM()
                        {
                            AppointmentSlotID = reader.GetInt32(0),
                            ProviderID = reader.GetString(1),
                            ServiceName = reader.GetString(2),
                            ProviderName = reader.GetString(3),
                            ServiceDescription = reader.GetString(4),
                            SlotDate = DateOnly.FromDateTime(reader.GetDateTime(5)),
                            SlotTime = TimeOnly.FromTimeSpan(reader.GetTimeSpan(6)),
                            StreetAddress = reader.GetString(7),
                            City = reader.GetString(8),
                            State = reader.GetString(9),
                            ZipCode = reader.GetString(10),
                            DurationMinutes = reader.GetInt32(11),
                            Status = reader.GetString(12),
                            Active = reader.GetBoolean(13),
                        });

                        results.TotalCount = reader.GetInt32(14);
                        results.PageNumber = reader.GetInt32(15);
                        results.PageSize = reader.GetInt32(16);
                        results.TotalPages = Convert.ToInt32(reader.GetDecimal(17));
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

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-23
        /// Summary: Returns a PaginatedResults list of ApppointmentServiceVMs
        ///          of all providers
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-23
        /// What Was Changed: Inital Creation
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> SelectAppointmentServicePaginated(string status = "All", string serviceType = "All", int pageNumber = 1, int pageSize = 20)
        {
            PaginatedResult<AppointmentServiceVM> results = new PaginatedResult<AppointmentServiceVM>();
            results.Item = new List<AppointmentServiceVM>();

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_appointment_services_paginated";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@PageNumber", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@PageSize", System.Data.SqlDbType.NVarChar, 50);

            cmd.Parameters["@PageNumber"].Value = pageNumber;
            cmd.Parameters["@PageSize"].Value = pageSize;

            if (status.ToLower() != "all")
            {
                cmd.Parameters.Add("@Status", System.Data.SqlDbType.NVarChar, 50);
                cmd.Parameters["@Status"].Value = status;
            }
            if (serviceType.ToLower() != "all")
            {
                cmd.Parameters.Add("@ServiceType", System.Data.SqlDbType.NVarChar, 50);
                cmd.Parameters["@ServiceType"].Value = serviceType;
            }

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        results.Item.Add(new AppointmentServiceVM()
                        {
                            AppointmentSlotID = reader.GetInt32(0),
                            ProviderID = reader.GetString(1),
                            ServiceName = reader.GetString(2),
                            ProviderName = reader.GetString(3),
                            ServiceDescription = reader.GetString(4),
                            SlotDate = DateOnly.FromDateTime(reader.GetDateTime(5)),
                            SlotTime = TimeOnly.FromTimeSpan(reader.GetTimeSpan(6)),
                            StreetAddress = reader.GetString(7),
                            City = reader.GetString(8),
                            State = reader.GetString(9),
                            ZipCode = reader.GetString(10),
                            DurationMinutes = reader.GetInt32(11),
                            Status = reader.GetString(12),
                            Active = reader.GetBoolean(13),
                        });

                        results.TotalCount = reader.GetInt32(14);
                        results.PageNumber = reader.GetInt32(15);
                        results.PageSize = reader.GetInt32(16);
                        results.TotalPages = Convert.ToInt32(reader.GetDecimal(17));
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

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Selects distinct ServiceTypes connected to
        ///          the providerID from the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<string> SelectServiceTypesByProviderID(string providerID)
        {
            List<string> results = new List<string>();

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_appointment_service_types_by_providerid";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@ProviderID", System.Data.SqlDbType.NVarChar, 50);

            cmd.Parameters["@ProviderID"].Value = providerID;

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        results.Add(reader.GetString(0));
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

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Selects distinct Statuses from throughout the whole AppointmentServices table
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<string> SelectStatuses()
        {
            List<string> results = new List<string>();

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_appointment_service_statuses";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        results.Add(reader.GetString(0));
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

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Selects distinct ServiceTypes from the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<string> SelectAppointmentServiceTypes()
        {
            List<string> results = new List<string>();
            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_select_appointment_service_types";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        results.Add(reader.GetString(0));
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

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-27
        /// Summary: Inserts a new AppointmentService into the database
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-27
        /// What Was Changed: Inital Creation
        /// </summary>
        public int InsertAppointmentService(AppointmentService appointmentService)
        {
            int newID = 0;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_insert_appointment_service";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ProviderID", appointmentService.ProviderID);
            cmd.Parameters.AddWithValue("@ServiceName", appointmentService.ServiceName);
            cmd.Parameters.AddWithValue("@ServiceDescription", appointmentService.ServiceDescription);
            cmd.Parameters.AddWithValue("@SlotDate", appointmentService.SlotDate);
            cmd.Parameters.AddWithValue("@SlotTime", appointmentService.SlotTime);
            cmd.Parameters.AddWithValue("@DurationMinutes", appointmentService.DurationMinutes);
            cmd.Parameters.AddWithValue("@ServiceType", appointmentService.ServiceType);
            cmd.Parameters.AddWithValue("@Capacity", appointmentService.Capacity);
            cmd.Parameters.AddWithValue("@BookedCount", appointmentService.BookedCount);
            cmd.Parameters.AddWithValue("@StreetAddress", appointmentService.StreetAddress);
            cmd.Parameters.AddWithValue("@City", appointmentService.City);
            cmd.Parameters.AddWithValue("@State", appointmentService.State);
            cmd.Parameters.AddWithValue("@ZipCode", appointmentService.ZipCode);            
            cmd.Parameters.AddWithValue("@Phone",(object) appointmentService.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email",(object) appointmentService.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Website", (object)appointmentService.Website ?? DBNull.Value);            
            cmd.Parameters.AddWithValue("@ServiceSpecialties", appointmentService.ServiceSpecialties);
            cmd.Parameters.AddWithValue("@Requirements", appointmentService.Requirements);
            cmd.Parameters.AddWithValue("@BeforeInstructions", appointmentService.BeforeInstructions);
            cmd.Parameters.AddWithValue("@DuringInstructions", appointmentService.DuringInstructions);
            cmd.Parameters.AddWithValue("@AfterInstructions", appointmentService.AfterInstructions);
            cmd.Parameters.AddWithValue("@OnlineBooking", appointmentService.OnlineBooking);
            cmd.Parameters.AddWithValue("@PhoneCheckIn", appointmentService.PhoneCheckIn);
            cmd.Parameters.AddWithValue("@OnlineQueueSystem", appointmentService.OnlineQueueSystem);
            cmd.Parameters.AddWithValue("@AdvanceNotice", appointmentService.AdvanceNotice);
            cmd.Parameters.AddWithValue("@SpecialRequirements",(object)appointmentService.SpecialRequirements ?? DBNull.Value);

            try
            {
                conn.Open();
                newID = Convert.ToInt32(cmd.ExecuteScalar());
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
        /// Creator: Hunter Jordan
        /// Created: 2026-03-03
        /// Summary: Updates an existing Appointment Service in the database where the 
        ///          AppointmentSlotID, ServiceName, ServiceType,SlotDate, SlotTime match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-03
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateAppointmentService(AppointmentService newAppointmentService, AppointmentService oldAppointmentService)
        {
            int rowCount = 0;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_update_appointment_service";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@AppointmentSlotID",oldAppointmentService.AppointmentSlotID);
            cmd.Parameters.AddWithValue("@ProviderID", oldAppointmentService.ProviderID);
            cmd.Parameters.AddWithValue("@OldServiceName", oldAppointmentService.ServiceName);
            cmd.Parameters.AddWithValue("@OldServiceType", oldAppointmentService.ServiceType);
            cmd.Parameters.AddWithValue("@OldSlotDate", oldAppointmentService.SlotDate);
            cmd.Parameters.AddWithValue("@OldSlotTime", oldAppointmentService.SlotTime);

            cmd.Parameters.AddWithValue("@NewServiceName", newAppointmentService.ServiceName);
            cmd.Parameters.AddWithValue("@NewServiceDescription", newAppointmentService.ServiceDescription);
            cmd.Parameters.AddWithValue("@NewSlotDate", newAppointmentService.SlotDate);
            cmd.Parameters.AddWithValue("@NewSlotTime", newAppointmentService.SlotTime);
            cmd.Parameters.AddWithValue("@NewDurationMinutes", newAppointmentService.DurationMinutes);
            cmd.Parameters.AddWithValue("@NewServiceType", newAppointmentService.ServiceType);
            cmd.Parameters.AddWithValue("@NewCapacity", newAppointmentService.Capacity);
            cmd.Parameters.AddWithValue("@NewBookedCount", newAppointmentService.BookedCount);
            cmd.Parameters.AddWithValue("@NewStatus", newAppointmentService.Status);
            cmd.Parameters.AddWithValue("@NewStreetAddress", newAppointmentService.StreetAddress);
            cmd.Parameters.AddWithValue("@NewCity", newAppointmentService.City);
            cmd.Parameters.AddWithValue("@NewState", newAppointmentService.State);
            cmd.Parameters.AddWithValue("@NewZipCode", newAppointmentService.ZipCode);
            cmd.Parameters.AddWithValue("@NewPhone", (object)newAppointmentService.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NewEmail", (object)newAppointmentService.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NewWebsite", (object)newAppointmentService.Website ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NewServiceSpecialties", newAppointmentService.ServiceSpecialties);
            cmd.Parameters.AddWithValue("@NewRequirements", newAppointmentService.Requirements);
            cmd.Parameters.AddWithValue("@NewBeforeInstructions", newAppointmentService.BeforeInstructions);
            cmd.Parameters.AddWithValue("@NewDuringInstructions", newAppointmentService.DuringInstructions);
            cmd.Parameters.AddWithValue("@NewAfterInstructions", newAppointmentService.AfterInstructions);
            cmd.Parameters.AddWithValue("@NewOnlineBooking", newAppointmentService.OnlineBooking);
            cmd.Parameters.AddWithValue("@NewPhoneCheckIn", newAppointmentService.PhoneCheckIn);
            cmd.Parameters.AddWithValue("@NewOnlineQueueSystem", newAppointmentService.OnlineQueueSystem);
            cmd.Parameters.AddWithValue("@NewAdvanceNotice", newAppointmentService.AdvanceNotice);
            cmd.Parameters.AddWithValue("@NewSpecialRequirements", (object)newAppointmentService.SpecialRequirements ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NewModificationReason", (object)newAppointmentService.ModificationReason ?? DBNull.Value);

            try
            {
                conn.Open();
                rowCount = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return rowCount;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-03
        /// Summary: Deactivate the service from the database 
        ///          where the AppointmentSlotIDs match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-03
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateAppointmentService(int appointmentSlotID, string reason, string? notes = null, string timing = "Immediate")
        {
            int rowCount = 0;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_deactivate_appointment_service";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@AppointmentSlotID",appointmentSlotID);
            cmd.Parameters.AddWithValue("@DeactivationReason", reason);
            cmd.Parameters.AddWithValue("@DeactivationNotes", notes);
            cmd.Parameters.AddWithValue("@DeactivationTiming", timing);

            try
            {
                conn.Open();
                rowCount = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }



            return rowCount;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-03
        /// Summary: Reactivate the service from the database 
        ///          where the AppointmentSlotIDs match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-03
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivateAppointmentService(int appointmentSlotID)
        {
            int rowCount = 0;

            SqlConnection conn = DBConnection.GetConnection();
            string cmdText = "sp_reactivate_appointment_service";
            SqlCommand cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@AppointmentSlotID",appointmentSlotID);

            try
            {
                conn.Open();
                rowCount = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }



            return rowCount;
        } 
    }
}
