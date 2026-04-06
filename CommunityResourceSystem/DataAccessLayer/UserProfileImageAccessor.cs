using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DataAccessLayer
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/25/2026
    /// Summary: Implements IUserProfileImageAccessor by calling stored procedures to insert and retrieve user profile images.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 02/25/2026
    /// What Was Changed: Initial Creation
    /// </Summary>
    /// </summary>
    public class UserProfileImageAccessor : IUserProfileImageAccessor
    {
        private const string _insertUserProfileImageProcedureName = "sp_insert_uploaded_image";
        private const string _selectActiveByUserIdProcedureName = "sp_select_images_by_owner";
        private const string _selectDataByIdProcedureName = "sp_select_image_data_by_id";
        private const string _deactivateActiveByUserIdProcedureName = "sp_deactivate_active_user_image_by_user_id";

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Inserts a user profile image by calling sp_insert_uploaded_image.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public int InsertUserProfileImage(UserProfileImage userProfileImage)
        {
            int rowsAffected = 0;

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(_insertUserProfileImageProcedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ImageID", userProfileImage.UserProfileImageId);
                    command.Parameters.AddWithValue("@OwnerType", "User");
                    command.Parameters.AddWithValue("@OwnerID", userProfileImage.UserId);
                    command.Parameters.AddWithValue("@FileName", userProfileImage.FileName);
                    command.Parameters.AddWithValue("@ContentType", userProfileImage.ContentType);
                    command.Parameters.AddWithValue("@FileSizeBytes", userProfileImage.FileSizeBytes);

                    SqlParameter imageParam = new SqlParameter("@ImageData", SqlDbType.VarBinary, -1);

                    if (Object.Equals(userProfileImage.ImageData, null))
                    {
                        imageParam.Value = DBNull.Value;
                    }
                    else
                    {
                        imageParam.Value = userProfileImage.ImageData;
                    }

                    command.Parameters.Add(imageParam);

                    AddParameterStringOrDbNull(command, "@Sha256Hex", userProfileImage.Sha256Hex);

                    command.Parameters.AddWithValue("@CreatedByUserID", userProfileImage.UserId);
                    command.Parameters.AddWithValue("@Active", userProfileImage.Active);

                    SqlParameter returnValue = CreateReturnValueParameter();
                    command.Parameters.Add(returnValue);

                    connection.Open();
                    command.ExecuteNonQuery();

                    rowsAffected = Convert.ToInt32(returnValue.Value);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "An error occurred while inserting the user profile image.",
                    ex);
            }

            return rowsAffected;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Selects the active user profile image metadata for a user by calling sp_select_images_by_owner.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public UserProfileImage SelectActiveUserProfileImageByUserId(string userId)
        {
            UserProfileImage userProfileImage = null;

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(_selectActiveByUserIdProcedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@OwnerType", "User");
                    command.Parameters.AddWithValue("@OwnerID", userId);
                    command.Parameters.AddWithValue("@ActiveOnly", 1);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userProfileImage = new UserProfileImage
                            {
                                UserProfileImageId = reader["ImageID"].ToString(),
                                UserId = reader["OwnerID"].ToString(),
                                FileName = reader["FileName"].ToString(),
                                ContentType = reader["ContentType"].ToString(),
                                FileSizeBytes = Convert.ToInt32(reader["FileSizeBytes"]),
                                Sha256Hex = Object.Equals(reader["Sha256Hex"], DBNull.Value) ? null : reader["Sha256Hex"].ToString(),
                                Active = Convert.ToBoolean(reader["Active"])
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "An error occurred while selecting the active user profile image by user id.",
                    ex);
            }

            return userProfileImage;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Selects profile image data by image id by calling sp_select_image_data_by_id.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public UserProfileImage SelectUserProfileImageDataById(string userProfileImageId)
        {
            UserProfileImage userProfileImage = null;

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(_selectDataByIdProcedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ImageID", userProfileImageId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userProfileImage = new UserProfileImage
                            {
                                UserProfileImageId = reader["ImageID"].ToString(),
                                UserId = reader["OwnerID"].ToString(),
                                FileName = reader["FileName"].ToString(),
                                ContentType = reader["ContentType"].ToString(),
                                FileSizeBytes = Convert.ToInt32(reader["FileSizeBytes"]),
                                ImageData = Object.Equals(reader["ImageData"], DBNull.Value) ? null : (byte[])reader["ImageData"],
                                Sha256Hex = Object.Equals(reader["Sha256Hex"], DBNull.Value) ? null : reader["Sha256Hex"].ToString(),
                                Active = Convert.ToBoolean(reader["Active"])
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "An error occurred while selecting the user profile image data by id.",
                    ex);
            }

            return userProfileImage;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/18/2026
        /// Summary: Deactivates the active user profile image for the provided user id by calling sp_deactivate_active_user_image_by_user_id.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/18/2026
        /// What Was Changed: Added support for saving the Use No Image option.
        /// </Summary>
        /// </summary>
        public int DeactivateActiveUserProfileImageByUserId(string userId)
        {
            int rowsAffected = 0;

            try
            {
                using (SqlConnection connection = DBConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(_deactivateActiveByUserIdProcedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@OwnerType", "User");
                    command.Parameters.AddWithValue("@OwnerID", userId);

                    SqlParameter returnValue = CreateReturnValueParameter();
                    command.Parameters.Add(returnValue);

                    connection.Open();
                    command.ExecuteNonQuery();

                    rowsAffected = Convert.ToInt32(returnValue.Value);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    "An error occurred while deactivating the active user profile image by user id.",
                    ex);
            }

            return rowsAffected;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Adds a string SqlParameter using DBNull.Value when the value is null or whitespace.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void AddParameterStringOrDbNull(SqlCommand command, string parameterName, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                command.Parameters.AddWithValue(parameterName, DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue(parameterName, value);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/25/2026
        /// Summary: Creates a SqlParameter configured to capture a stored procedure return value.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/25/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private SqlParameter CreateReturnValueParameter()
        {
            return new SqlParameter
            {
                Direction = ParameterDirection.ReturnValue
            };
        }
    }
}