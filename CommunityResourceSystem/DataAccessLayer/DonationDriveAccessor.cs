using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/06/2026
    /// Summary: Accesses DonationDrive data in SQL database.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/06/2026
    /// What Was Changed: Initial Creation
    
    /// </summary>
    public class DonationDriveAccessor : IDonationDriveAccessor
    {
        public List<DonationDrive> SelectAllDonationDrives()
        {
            var drives = new List<DonationDrive>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_donation_drives", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var drive = new DonationDrive();
                        drive.DriveID = reader.GetInt32(0);
                        drive.DriveName = reader.GetString(1);
                        drive.Location = reader.GetString(2);
                        drive.StartDate = reader.GetDateTime(3);
                        drive.EndDate = reader.GetDateTime(4);
                        drive.TotalDonationAmount = reader.GetDecimal(5);
                        drives.Add(drive);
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

            return drives;
        }

        public int UpdateDonationDriveTotal(int driveID, decimal oldTotal, decimal newTotal)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_donation_drive_total", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@DriveID", driveID);
            cmd.Parameters.AddWithValue("@OldTotalDonationAmount", oldTotal);
            cmd.Parameters.AddWithValue("@NewTotalDonationAmount", newTotal);

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    rows = Convert.ToInt32(result);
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

            return rows;
        }
    }
}
