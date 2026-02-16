using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    ///<summary>
    /// Creator: Ryan VandenBerg
    /// Created: 02/08/2026
    /// Summary: This class provides data access implementation for Sponsor methods.
    /// Last updated by: Ryan VandenBerg
    /// Last updated: 02/08/2026
    /// Changes: SponsorAccessor Initial Creation.
    /// </summary>
    public class SponsorAccessor : ISponsorAccessor
    {
        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/08/2026
        /// Summary: The method used to access a list of all sponsors
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/08/2026
        /// Changes: SelectSponsor Initial Creation.
        /// </summary>
        public List<Sponsor> SelectAllSponsors()
        {
            List<Sponsor> sponsors = new List<Sponsor>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_sponsors";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;


            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        sponsors.Add(new Sponsor()
                        {
                            SponsorID = reader.GetString(0),
                            UserID = reader.GetString(1),
                            Name = reader.GetString(2),
                            Active = reader.GetBoolean(3),
                            ContactPerson = reader.GetString(4),
                            ContactEmail = reader.GetString(5),
                            ContactPhone = reader.GetString(6),
                            Description = reader.IsDBNull(7) ? null: reader.GetString(7),
                            Notes = reader.IsDBNull(8) ? null : reader.GetString(8),
                            Image = reader.IsDBNull(9) ? null : (byte[])reader["Image"]
                        });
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

            return sponsors;
        }

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 02/13/2026
        /// Summary: The method used to access a specific sponsor
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 02/13/2026
        /// Changes: SelectSponsorByID Initial Creation.
        /// </summary>
        public Sponsor SelectSponsorByID(string sponsorid)
        {
            Sponsor sponsor = new Sponsor();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_sponsor_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SponsorID", sponsorid);


            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        sponsor = new Sponsor()
                        {
                            SponsorID = reader.GetString(0),
                            UserID = reader.GetString(1),
                            Name = reader.GetString(2),
                            Active = reader.GetBoolean(3),
                            ContactPerson = reader.GetString(4),
                            ContactEmail = reader.GetString(5),
                            ContactPhone = reader.GetString(6),
                            Description = reader.IsDBNull(7) ? null : reader.GetString(7),
                            Notes = reader.IsDBNull(8) ? null : reader.GetString(8),
                            Image = reader.IsDBNull(9) ? null : (byte[])reader["Image"]
                        };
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

            return sponsor;
        }
    }
}
