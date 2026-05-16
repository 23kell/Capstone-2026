using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    public class PasswordResetTokenAccessor : IPasswordResetTokenAccessor
    {
        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/27/2026
        /// Summary: Inserts a new OTP code into the database for the given email.
        ///          Any existing unused OTPs for the user are marked as used first.
        /// Last Updated By:
        /// Last Updated:
        /// What Was Changed:
        /// </summary>
        public string? InsertPasswordResetToken(string email, string token)
        {
            // connecting to the database...
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_user_otp";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            // adding params...
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 255);
            cmd.Parameters["@Email"].Value = email;
            cmd.Parameters.Add("@OTPCode", SqlDbType.NVarChar, 6);
            cmd.Parameters["@OTPCode"].Value = token;

            // executing the command...
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                return token;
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

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/27/2026
        /// Summary: Updates the password hash for the given user ID in the database
        ///          without requiring the old password, intended for OTP password reset flow.
        /// Last Updated By:
        /// Last Updated:
        /// What Was Changed:
        /// </summary>
        public int ResetUserPasswordViaEmail(string userID, string newPasswordHash)
        {
            int rows = 0;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_reset_user_password_via_email";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@UserID", SqlDbType.NVarChar, 50);
            cmd.Parameters["@UserID"].Value = userID;
            cmd.Parameters.Add("@NewPasswordHash", SqlDbType.NVarChar, 100);
            cmd.Parameters["@NewPasswordHash"].Value = newPasswordHash;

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
        /// Creator: Former Team Member
        /// Created: 02/27/2026
        /// Summary: Retrieves the most recent unused and unexpired OTP code
        ///          for the given email address.
        /// Last Updated By:
        /// Last Updated:
        /// What Was Changed:
        /// </summary>
        public ResetPasswordToken? SelectOTPByEmail(string email)
        {
            //declaring otpCode variable
            ResetPasswordToken? otpCode = null;

            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_otp_by_email";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            // adding params
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 255);
            cmd.Parameters["@Email"].Value = email;

            try
            {
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    otpCode = new ResetPasswordToken
                    {
                        OTPCodeID = reader.GetInt32(0),
                        OTPCode = reader.GetString(1),
                        ExpiresAt = reader.GetDateTime(2),
                        IsUsed = reader.GetBoolean(3)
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
            return otpCode;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/27/2026
        /// Summary: Marks the OTP code with the given ID as used so it
        ///          cannot be reused for another password reset attempt.
        /// Last Updated By:
        /// Last Updated:
        /// What Was Changed:
        /// </summary>
        public void SetOTPUsed(int otpCodeID)
        {
            //connecting to the database...
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_set_otp_used";
            var cmd = new SqlCommand(cmdText, conn);
            cmd.CommandType = CommandType.StoredProcedure;

            // adding params...
            cmd.Parameters.Add("@OTPCodeID", SqlDbType.Int);
            cmd.Parameters["@OTPCodeID"].Value = otpCodeID;

            // executing the command...
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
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
    }
}
