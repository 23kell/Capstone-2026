using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    ///<summary>
    /// Creator: Mohmed Ahmed
    /// Created: 02/05/2026
    /// Summary: This class provides database access functionality for event creation,
    ///          and event update using SQL stored procedures.
    /// Last updated by: Mohmed Ahmed
    /// Last updated: 02/05/2026
    /// Changes: EventAccessor Initial Creation.
    /// </summary>
    public class EventAccessor : IEventAccessor
    {
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/05/2026
        /// Summary: This method creates a new event by executing 
        ///          sp_insert_event stored procedure.
        /// Last updated by:
        /// Last updated: 
        /// Changes: InsertEvent Initial Creation.
        /// </summary>
        public int InsertEvent(Event newEvent)
        {
            int newEventId = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_event";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@GroupID", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@Location", System.Data.SqlDbType.NVarChar, 150);
            cmd.Parameters.Add("@EventDateTime", System.Data.SqlDbType.DateTime);
            cmd.Parameters.Add("@VolunteersRequested", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@VolunteersNeeded", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@EventName", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@Description", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.Add("@IsActive", System.Data.SqlDbType.Bit);
            cmd.Parameters.Add("@Notes", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.Add("@Image", System.Data.SqlDbType.VarBinary);

            cmd.Parameters["@UserID"].Value = newEvent.UserID;
            cmd.Parameters["@GroupID"].Value = newEvent.GroupID;
            cmd.Parameters["@Location"].Value = newEvent.Location;
            cmd.Parameters["@EventDateTime"].Value = newEvent.EventDateTime;
            cmd.Parameters["@VolunteersRequested"].Value = newEvent.VolunteersRequested;
            cmd.Parameters["@VolunteersNeeded"].Value = newEvent.VolunteersNeeded;
            cmd.Parameters["@EventName"].Value = newEvent.EventName;
            cmd.Parameters["@Description"].Value = newEvent.Description;
            cmd.Parameters["@IsActive"].Value = newEvent.IsActive;
            cmd.Parameters["@Notes"].Value = newEvent.Notes ?? (object)DBNull.Value;
            cmd.Parameters["@Image"].Value = newEvent.Image ?? (object)DBNull.Value;

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null)
                {
                    newEventId = Convert.ToInt32(result);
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
            return newEventId;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/05/2026
        /// Summary: This method updates current event data with a new data by executing 
        ///          sp_update_event stored procedure.
        /// Last updated by:
        /// Last updated: 
        /// Changes: UpdateEvent Initial Creation.
        /// </summary>
        public int UpdateEvent(Event newEvent, Event oldEvent)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_event";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@GroupID", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@OldGroupID", System.Data.SqlDbType.Int);

            cmd.Parameters.Add("@Location", System.Data.SqlDbType.NVarChar, 150);
            cmd.Parameters.Add("@OldLocation", System.Data.SqlDbType.NVarChar, 150);

            cmd.Parameters.Add("@EventDateTime", System.Data.SqlDbType.DateTime);
            cmd.Parameters.Add("@OldEventDateTime", System.Data.SqlDbType.DateTime);

            cmd.Parameters.Add("@VolunteersRequested", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@OldVolunteersRequested", System.Data.SqlDbType.Int);

            cmd.Parameters.Add("@VolunteersNeeded", System.Data.SqlDbType.Int);
            cmd.Parameters.Add("@OldVolunteersNeeded", System.Data.SqlDbType.Int);

            cmd.Parameters.Add("@EventName", System.Data.SqlDbType.NVarChar, 50);
            cmd.Parameters.Add("@OldEventName", System.Data.SqlDbType.NVarChar, 50);

            cmd.Parameters.Add("@Description", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.Add("@OldDescription", System.Data.SqlDbType.NVarChar, 500);

            cmd.Parameters.Add("@IsActive", System.Data.SqlDbType.Bit);
            cmd.Parameters.Add("@OldIsActive", System.Data.SqlDbType.Bit);

            cmd.Parameters.Add("@Notes", System.Data.SqlDbType.NVarChar, 500);
            cmd.Parameters.Add("@OldNotes", System.Data.SqlDbType.NVarChar, 500);

            cmd.Parameters.Add("@Image", System.Data.SqlDbType.VarBinary);
            cmd.Parameters.Add("@OldImage", System.Data.SqlDbType.VarBinary);


            cmd.Parameters["@GroupID"].Value = newEvent.GroupID;
            cmd.Parameters["@OldGroupID"].Value = oldEvent.GroupID;

            cmd.Parameters["@Location"].Value = newEvent.Location;
            cmd.Parameters["@OldLocation"].Value = oldEvent.Location;

            cmd.Parameters["@EventDateTime"].Value = newEvent.EventDateTime;
            cmd.Parameters["@OldEventDateTime"].Value = oldEvent.EventDateTime;

            cmd.Parameters["@VolunteersRequested"].Value = newEvent.VolunteersRequested;
            cmd.Parameters["@OldVolunteersRequested"].Value = oldEvent.VolunteersRequested;

            cmd.Parameters["@VolunteersNeeded"].Value = newEvent.VolunteersNeeded;
            cmd.Parameters["@OldVolunteersNeeded"].Value = oldEvent.VolunteersNeeded;

            cmd.Parameters["@EventName"].Value = newEvent.EventName;
            cmd.Parameters["@OldEventName"].Value = oldEvent.EventName;

            cmd.Parameters["@Description"].Value = newEvent.Description;
            cmd.Parameters["@OldDescription"].Value = oldEvent.Description;

            cmd.Parameters["@IsActive"].Value = newEvent.IsActive;
            cmd.Parameters["@OldIsActive"].Value = oldEvent.IsActive;

            cmd.Parameters["@Notes"].Value = newEvent.Notes ?? (object)DBNull.Value;
            cmd.Parameters["@OldNotes"].Value = oldEvent.Notes ?? (object)DBNull.Value;

            cmd.Parameters["@Image"].Value = newEvent.Image ?? (object)DBNull.Value;
            cmd.Parameters["@OldImage"].Value = oldEvent.Image ?? (object)DBNull.Value;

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
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method retrieves all events data from the database
        ///          using the sp_select_all_event stored procedure.
        /// Last updated by:
        /// Last updated: 
        /// Changes: SelectAllEvents Initial Creation.
        /// </summary>
        public List<EventVM> SelectAllEvents()
        {
            List<EventVM> events = new List<EventVM>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_event";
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
                        events.Add(new EventVM()
                        {
                            EventID = reader.GetInt32(0),
                            UserID = reader.GetString(1),
                            GroupID = reader.GetInt32(2),
                            GroupName = reader.GetString(3),
                            Location = reader.GetString(4),
                            EventDateTime = reader.GetDateTime(5),
                            VolunteersRequested = reader.GetInt32(6),
                            VolunteersNeeded = reader.GetInt32(7),
                            EventName = reader.GetString(8),
                            Description = reader.GetString(9),
                            IsActive = reader.GetBoolean(10),
                            Notes = reader.IsDBNull(11) ? null : reader.GetString(11),
                            Image = reader.IsDBNull(12) ? null : (byte[])reader[12]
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
            return events;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method retrieves only active events data from the database
        ///          using the sp_select_active_event stored procedure.
        /// Last updated by:
        /// Last updated: 
        /// Changes: SelectActiveEvents Initial Creation.
        /// </summary>
        public List<EventVM> SelectActiveEvents(bool IsActive = true)
        {
            List<EventVM> events = new List<EventVM>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_active_event";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@IsActive", System.Data.SqlDbType.Bit);
            cmd.Parameters["@IsActive"].Value = IsActive;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        events.Add(new EventVM()
                        {
                            EventID = reader.GetInt32(0),
                            UserID = reader.GetString(1),
                            GroupID = reader.GetInt32(2),
                            GroupName = reader.GetString(3),
                            Location = reader.GetString(4),
                            EventDateTime = reader.GetDateTime(5),
                            VolunteersRequested = reader.GetInt32(6),
                            VolunteersNeeded = reader.GetInt32(7),
                            EventName = reader.GetString(8),
                            Description = reader.GetString(9),
                            IsActive = reader.GetBoolean(10),
                            Notes = reader.IsDBNull(11) ? null : reader.GetString(11),
                            Image = reader.IsDBNull(12) ? null : (byte[])reader[12]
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
            return events;
        }
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method deactivate an active event from the database
        ///          using the sp_deactivate_event stored procedure.
        /// Last updated by:
        /// Last updated: 
        /// Changes: DeactivateEvent Initial Creation.
        /// </summary>
        public int DeactivateEvent(int eventId)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_deactivate_event";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@EventID", System.Data.SqlDbType.Int);
            cmd.Parameters["@EventID"].Value = eventId;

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
        ///<summary>
        /// Creator: Mohmed Ahmed
        /// Created: 02/06/2026
        /// Summary: This method reactivate deactivated event from the database
        ///          using the sp_activate_event stored procedure.
        /// Last updated by:
        /// Last updated: 
        /// Changes: ReActivateEvent Initial Creation.
        /// </summary>
        public int ReActivateEvent(int eventId)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_activate_event";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@EventID", System.Data.SqlDbType.Int);
            cmd.Parameters["@EventID"].Value = eventId;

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
