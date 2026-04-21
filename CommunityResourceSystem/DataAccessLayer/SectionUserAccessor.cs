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
    /// <summary>
    /// Creator: Ryan VandenBerg
    /// Created: 04/14/2026
    /// Summary: This class provides data access implementation for SectionUser methods.
    /// Last updated by: Ryan VandenBerg
    /// Last updated: 04/15/2026
    /// Changes: Added method-level documentation.
    /// </summary>
    public class SectionUserAccessor : ISectionUserAccessor
    {
        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This method calls the sp_insert_sectionuser stored procedure to insert a new section user into the database.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: InsertSectionUser Initial Creation.
        /// </summary>
        public int InsertSectionUser(SectionUser sectionUser)
        {
            int result = 0;
            if (sectionUser == null)
            {
                throw new ArgumentNullException(nameof(sectionUser));
            }
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_sectionuser";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@SectionID", sectionUser.SectionID);
            cmd.Parameters.AddWithValue("@UserID", sectionUser.UserID);
            cmd.Parameters.AddWithValue("@LetterGrade", sectionUser.LetterGrade);
            cmd.Parameters.AddWithValue("@Active", sectionUser.Active);

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }
            return result;
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This method calls the sp_select_sectionusers_by_active stored procedure to retrieve section users based on their active status.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: SelectSectionUsersByActive Initial Creation.
        /// </summary>
        public List<SectionUser> SelectSectionUsersByActive(bool active)
        {
            List<SectionUser> sectionUsers = new List<SectionUser>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_sectionusers_by_active";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Active", active);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        sectionUsers.Add(new SectionUser()
                        {
                            SectionID = reader.GetString(0),
                            UserID = reader.GetString(1),
                            LetterGrade = reader.GetString(2)[0],
                            CreatedAt = reader.GetDateTime(3),
                            UpdatedAt = reader.GetDateTime(4),
                            Active = reader.GetBoolean(5)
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

            return sectionUsers;
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This method calls the sp_select_sectionusers_by_grade stored procedure to retrieve section users matching a specific letter grade.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: SelectSectionUsersByGrade Initial Creation.
        /// </summary>
        public List<SectionUser> SelectSectionUsersByGrade(char grade)
        {
            List<SectionUser> sectionUsers = new List<SectionUser>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_sectionusers_by_grade";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@LetterGrade", grade);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        sectionUsers.Add(new SectionUser()
                        {
                            SectionID = reader.GetString(0),
                            UserID = reader.GetString(1),
                            LetterGrade = reader.GetString(2)[0],
                            CreatedAt = reader.GetDateTime(3),
                            UpdatedAt = reader.GetDateTime(4),
                            Active = reader.GetBoolean(5)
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

            return sectionUsers;
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This method calls the sp_select_sectionuser_by_userid stored procedure to retrieve a specific section user by their UserID.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: SelectSectionUserById Initial Creation.
        /// </summary>
        public SectionUser SelectSectionUserById(string sectionId, string userId)
        {
            SectionUser sectionUser = new SectionUser();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_sectionuser_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserID", userId);
            cmd.Parameters.AddWithValue("@SectionID", sectionId);

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        sectionUser = new SectionUser()
                        {
                            SectionID = reader.GetString(0),
                            UserID = reader.GetString(1),
                            LetterGrade = reader.GetString(2)[0],
                            CreatedAt = reader.GetDateTime(3),
                            UpdatedAt = reader.GetDateTime(4),
                            Active = reader.GetBoolean(5)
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

            return sectionUser;
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This method calls the sp_select_all_sectionusers stored procedure to retrieve a comprehensive list of all section users.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: SelectSectionUsers Initial Creation.
        /// </summary>
        public List<SectionUser> SelectSectionUsers()
        {
            List<SectionUser> sectionUsers = new List<SectionUser>();

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_sectionusers";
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
                        sectionUsers.Add(new SectionUser()
                        {
                            SectionID = reader.GetString(0),
                            UserID = reader.GetString(1),
                            LetterGrade = reader.GetString(2)[0],
                            CreatedAt = reader.GetDateTime(3),
                            UpdatedAt = reader.GetDateTime(4),
                            Active = reader.GetBoolean(5)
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

            return sectionUsers;
        }

        /// <summary>
        /// Creator: Ryan VandenBerg
        /// Created: 04/15/2026
        /// Summary: This method calls the sp_update_sectionuser_by_id stored procedure to apply updates to an existing section user record.
        /// Last updated by: Ryan VandenBerg
        /// Last updated: 04/15/2026
        /// Changes: UpdateSectionUser Initial Creation.
        /// </summary>
        public int UpdateSectionUser(SectionUser sectionUser)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_sectionuser_by_id";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SectionID", sectionUser.SectionID);
            cmd.Parameters.AddWithValue("@UserID", sectionUser.UserID);
            cmd.Parameters.AddWithValue("@LetterGrade", sectionUser.LetterGrade);
            cmd.Parameters.AddWithValue("@Active", sectionUser.Active);

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return result;
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 04/17/2026
        /// Summary: Method for deactivating a section user
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 04/17/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateSectionUser(SectionUser sectionUser)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_deactivate_section_user";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SectionID", sectionUser.SectionID);
            cmd.Parameters.AddWithValue("@UserID", sectionUser.UserID);
            cmd.Parameters.AddWithValue("@CreatedAt", sectionUser.CreatedAt);


            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                conn.Close();
            }

            return result;
        }
    }
}
