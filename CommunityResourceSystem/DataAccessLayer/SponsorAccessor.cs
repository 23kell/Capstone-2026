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
        /// Created: 03/03/2026
        /// Summary: The method used to activate a sponsor
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/03/2026
        /// Changes: ActivateSponsor Initial Creation.
        /// </summary>
        public int ActivateSponsor(string sponsorID)
        {
            if (string.IsNullOrWhiteSpace(sponsorID))
            {
                throw new ArgumentException("Sponsor ID must be populated", nameof(sponsorID));
            }

            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_activate_sponsor";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SponsorID", sponsorID);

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

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: The method used to deactivate a sponsor
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/03/2026
        /// Changes: DeactivateSponsor Initial Creation.
        /// </summary>
        public int DeactivateSponsor(string sponsorID)
        {
            if (string.IsNullOrWhiteSpace(sponsorID))
            {
                throw new ArgumentException("Sponsor ID must be populated", nameof(sponsorID));
            }

            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_deactivate_sponsor";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SponsorID", sponsorID);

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

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: The method used to insert a sponsor
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/03/2026
        /// Changes: InsertSponsor Initial Creation.
        /// </summary>
        public string InsertSponsor(Sponsor sponsor)
        {
            if (sponsor == null)
            {
                throw new ArgumentNullException(nameof(sponsor));
            }
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_sponsor";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", sponsor.UserID);
            cmd.Parameters.AddWithValue("@Name", sponsor.Name);
            cmd.Parameters.AddWithValue("@ContactPerson", sponsor.ContactPerson);
            cmd.Parameters.AddWithValue("@ContactEmail", sponsor.ContactEmail);
            cmd.Parameters.AddWithValue("@ContactPhone", sponsor.ContactPhone);
            cmd.Parameters.AddWithValue("@Description", sponsor.Description);
            cmd.Parameters.AddWithValue("@Notes", sponsor.Notes);
            cmd.Parameters.AddWithValue("@Image", sponsor.Image);
            var outputParam = new SqlParameter("@NewSponsorID", SqlDbType.NVarChar, 50)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outputParam);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                string newSponsorID = outputParam.Value?.ToString();

                if (string.IsNullOrWhiteSpace(newSponsorID))
                {
                    throw new InvalidOperationException("Failed to create SponsorID");
                }

                return newSponsorID;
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
                            Description = reader.IsDBNull(7) ? null : reader.GetString(7),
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

        ///<summary>
        /// Creator: Ryan VandenBerg
        /// Created: 03/03/2026
        /// Summary: The method used to update a sponsor
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 03/03/2026
        /// Changes: UpdateSponsor Initial Creation.
        /// </summary>
        public int UpdateSponsor(Sponsor oldSponsor, Sponsor newSponsor)
        {
            if (oldSponsor == null)
            {
                throw new ArgumentNullException(nameof(oldSponsor));
            }
            if (newSponsor == null)
            {
                throw new ArgumentNullException(nameof(newSponsor));
            }
            int rows = 0;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_sponsor";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SponsorID", newSponsor.SponsorID);
            cmd.Parameters.AddWithValue("@OldName", oldSponsor.Name);
            cmd.Parameters.AddWithValue("@OldContactPerson", oldSponsor.ContactPerson);
            cmd.Parameters.AddWithValue("@OldContactEmail", oldSponsor.ContactEmail);
            cmd.Parameters.AddWithValue("@OldContactPhone", oldSponsor.ContactPhone);
            cmd.Parameters.AddWithValue("@OldDescription", (object)oldSponsor.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OldNotes", (object)oldSponsor.Notes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OldImage", oldSponsor.Image);
            cmd.Parameters.AddWithValue("@NewName", newSponsor.Name);
            cmd.Parameters.AddWithValue("@NewContactPerson", newSponsor.ContactPerson);
            cmd.Parameters.AddWithValue("@NewContactEmail", newSponsor.ContactEmail);
            cmd.Parameters.AddWithValue("@NewContactPhone", newSponsor.ContactPhone);
            cmd.Parameters.AddWithValue("@NewDescription", (object)newSponsor.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NewNotes", (object)newSponsor.Notes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NewImage", newSponsor.Image);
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
