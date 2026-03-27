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
    /// Creator:			Celeste Brammer
    /// Created:			3/25/2026
    /// Summary:			Accessor for Volunteers
    /// Last Updated By:	Celeste Brammer
    /// Last Updated:		3/25/2026
    /// What Was Changed:	Initial creation
    /// </summary>
    public class VolunteerAccessor : IVolunteerAccessor
    {
        /// <summary>
        /// Creator:			Celeste Brammer
        /// Created:			3/25/2026
        /// Summary:			Gets volunteer data from the userId, returning null
        ///                     if user is not a volunteer
        /// Last Updated By:	Celeste Brammer
        /// Last Updated:		3/25/2026
        /// What Was Changed:	Initial creation
        /// </summary>
        public Volunteer SelectVolunteerByUserID(string userId)
        {
            Volunteer volunteer = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_volunteer_by_userid";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userId);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    volunteer = new Volunteer()
                    {
                        VolunteerID = reader.GetInt32(0),
                        UserID = reader.GetString(1),
                        GroupID = reader.GetInt32(2),
                        Description = reader.GetString(3),
                        Active = reader.GetBoolean(4),
                        StatusID = reader.GetString(5),
                        Website = reader.GetString(6),
                        WillingnessDescription = reader.GetString(7),
                        RequestsCompleted = reader.GetInt32(8),
                        RequestsInProgress = reader.GetInt32(9),
                        AvgRequestTime = reader.GetString(10),
                        SignedUp = reader.GetDateTime(11),
                        ReviewAvg = reader.GetString(12),
                        VolunteerHourTrack = reader.GetBoolean(13),
                        VolunteerHours = reader.GetInt32(14),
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

            return volunteer;
        }
    }
}
