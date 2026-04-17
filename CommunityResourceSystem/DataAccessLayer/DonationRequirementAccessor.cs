using System.Data;
using Microsoft.Data.SqlClient;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessLayer
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 03/08/2026
    /// Summary: Data access layer for donation requirements.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 03/08/2026
    /// What Was Changed: Initial Creation - Added for UC-REQ-25 See Requirements for Donation
    /// </summary>
    public class DonationRequirementAccessor : IDonationRequirementAccessor
    {
        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves all active donation requirements from the database.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>List of all active donation requirements</returns>
        public List<DonationRequirement> SelectAllDonationRequirements()
        {
            List<DonationRequirement> requirements = new List<DonationRequirement>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_all_donation_requirements";

            try
            {
                conn.Open();
                using (var cmd = new SqlCommand(cmdText, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            requirements.Add(ReadDonationRequirementFromReader(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving donation requirements: " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }

            return requirements;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves donation requirements filtered by category.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="category">The category to filter by (e.g., "Quickly Perishable")</param>
        /// <returns>List of donation requirements for the specified category</returns>
        public List<DonationRequirement> SelectDonationRequirementsByCategory(string category)
        {
            List<DonationRequirement> requirements = new List<DonationRequirement>();
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_donation_requirements_by_category";

            try
            {
                conn.Open();
                using (var cmd = new SqlCommand(cmdText, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100).Value = category;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            requirements.Add(ReadDonationRequirementFromReader(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving donation requirements for category '{category}': " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }

            return requirements;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves a single donation requirement by its ID.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirementID">The ID of the requirement to retrieve</param>
        /// <returns>The donation requirement if found, null otherwise</returns>
        public DonationRequirement? SelectDonationRequirementByID(string requirementID)
        {
            DonationRequirement? requirement = null;
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_select_donation_requirement_by_id";

            try
            {
                conn.Open();
                using (var cmd = new SqlCommand(cmdText, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@RequirementID", SqlDbType.NVarChar, 50).Value = requirementID;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            requirement = ReadDonationRequirementFromReader(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving donation requirement with ID '{requirementID}': " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }

            return requirement;
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Inserts a new donation requirement into the database.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirement">The donation requirement to insert</param>
        /// <returns>The requirement ID if successful, throws exception if failed</returns>
        public string InsertDonationRequirement(DonationRequirement requirement)
        {
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_insert_donation_requirement";

            try
            {
                conn.Open();
                using (var cmd = new SqlCommand(cmdText, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@RequirementID", SqlDbType.NVarChar, 50).Value = requirement.RequirementID;
                    cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100).Value = requirement.Category;
                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = requirement.Title;
                    cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value = requirement.Description;
                    cmd.Parameters.Add("@Guidelines", SqlDbType.NVarChar, -1).Value = (object?)requirement.Guidelines ?? DBNull.Value;
                    cmd.Parameters.Add("@Requirements", SqlDbType.NVarChar, -1).Value = (object?)requirement.Requirements ?? DBNull.Value;
                    cmd.Parameters.Add("@ProhibitedItems", SqlDbType.NVarChar, -1).Value = (object?)requirement.ProhibitedItems ?? DBNull.Value;
                    cmd.Parameters.Add("@StorageRequirements", SqlDbType.NVarChar, 500).Value = (object?)requirement.StorageRequirements ?? DBNull.Value;
                    cmd.Parameters.Add("@ExpirationInfo", SqlDbType.NVarChar, 500).Value = (object?)requirement.ExpirationInfo ?? DBNull.Value;
                    cmd.Parameters.Add("@ContactInfo", SqlDbType.NVarChar, 500).Value = (object?)requirement.ContactInfo ?? DBNull.Value;
                    cmd.Parameters.Add("@DownloadURL", SqlDbType.NVarChar, 500).Value = (object?)requirement.DownloadURL ?? DBNull.Value;
                    cmd.Parameters.Add("@DisplayOrder", SqlDbType.Int).Value = requirement.DisplayOrder;
                    cmd.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 50).Value = (object?)requirement.UpdatedBy ?? DBNull.Value;

                    var result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        return result.ToString()!;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting donation requirement: " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }

            throw new Exception("Failed to insert donation requirement - no result returned from database.");
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Updates an existing donation requirement in the database.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirement">The donation requirement with updated values</param>
        /// <returns>Number of rows affected</returns>
        public int UpdateDonationRequirement(DonationRequirement requirement)
        {
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_update_donation_requirement";

            try
            {
                conn.Open();
                using (var cmd = new SqlCommand(cmdText, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@RequirementID", SqlDbType.NVarChar, 50).Value = requirement.RequirementID;
                    cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100).Value = requirement.Category;
                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = requirement.Title;
                    cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value = requirement.Description;
                    cmd.Parameters.Add("@Guidelines", SqlDbType.NVarChar, -1).Value = (object?)requirement.Guidelines ?? DBNull.Value;
                    cmd.Parameters.Add("@Requirements", SqlDbType.NVarChar, -1).Value = (object?)requirement.Requirements ?? DBNull.Value;
                    cmd.Parameters.Add("@ProhibitedItems", SqlDbType.NVarChar, -1).Value = (object?)requirement.ProhibitedItems ?? DBNull.Value;
                    cmd.Parameters.Add("@StorageRequirements", SqlDbType.NVarChar, 500).Value = (object?)requirement.StorageRequirements ?? DBNull.Value;
                    cmd.Parameters.Add("@ExpirationInfo", SqlDbType.NVarChar, 500).Value = (object?)requirement.ExpirationInfo ?? DBNull.Value;
                    cmd.Parameters.Add("@ContactInfo", SqlDbType.NVarChar, 500).Value = (object?)requirement.ContactInfo ?? DBNull.Value;
                    cmd.Parameters.Add("@DownloadURL", SqlDbType.NVarChar, 500).Value = (object?)requirement.DownloadURL ?? DBNull.Value;
                    cmd.Parameters.Add("@DisplayOrder", SqlDbType.Int).Value = requirement.DisplayOrder;
                    cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = requirement.IsActive;
                    cmd.Parameters.Add("@UpdatedBy", SqlDbType.NVarChar, 50).Value = (object?)requirement.UpdatedBy ?? DBNull.Value;

                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating donation requirement with ID '{requirement.RequirementID}': " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Soft deletes a donation requirement by setting IsActive to false.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="requirementID">The ID of the requirement to delete</param>
        /// <returns>Number of rows affected</returns>
        public int DeleteDonationRequirement(string requirementID)
        {
            var conn = DBConnection.GetConnection();
            var cmdText = "sp_delete_donation_requirement";

            try
            {
                conn.Open();
                using (var cmd = new SqlCommand(cmdText, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@RequirementID", SqlDbType.NVarChar, 50).Value = requirementID;

                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting donation requirement with ID '{requirementID}': " + ex.Message, ex);
            }
            finally
            {
                conn.Close();
            }
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves donation requirements with pagination and filtering.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="filter">Filter criteria including category, search term, and pagination</param>
        /// <returns>Paginated result of donation requirements</returns>
        public DonationRequirementPaginatedResult SelectDonationRequirementsWithFilter(DonationRequirementFilter filter)
        {
            // For now, implement basic filtering using existing stored procedures
            // In a production environment, you might want to create a more sophisticated stored procedure
            var allRequirements = string.IsNullOrEmpty(filter.Category)
                ? SelectAllDonationRequirements()
                : SelectDonationRequirementsByCategory(filter.Category);

            // Apply search term filter if provided
            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                allRequirements = allRequirements.Where(r =>
                    r.Title.ToLower().Contains(searchTerm) ||
                    r.Description.ToLower().Contains(searchTerm) ||
                    (r.Category?.ToLower().Contains(searchTerm) ?? false)
                ).ToList();
            }

            // Apply active filter
            if (filter.IsActive.HasValue)
            {
                allRequirements = allRequirements.Where(r => r.IsActive == filter.IsActive.Value).ToList();
            }

            // Apply pagination
            var totalCount = allRequirements.Count;
            var pagedRequirements = allRequirements
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToList();

            return new DonationRequirementPaginatedResult
            {
                Requirements = pagedRequirements,
                TotalCount = totalCount,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Retrieves all distinct categories for donation requirements.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <returns>List of distinct category names</returns>
        public List<string> SelectDistinctCategories()
        {
            var requirements = SelectAllDonationRequirements();
            return requirements
                .Where(r => !string.IsNullOrEmpty(r.Category))
                .Select(r => r.Category!)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }

        /// <summary>
        /// Creator: Yahya Halim
        /// Created: 03/08/2026
        /// Summary: Helper method to read a DonationRequirement from a SqlDataReader.
        /// Last Updated By: Yahya Halim
        /// Last Updated: 03/08/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        /// <param name="reader">The SqlDataReader containing the data</param>
        /// <returns>A DonationRequirement object</returns>
        private DonationRequirement ReadDonationRequirementFromReader(SqlDataReader reader)
        {
            return new DonationRequirement
            {
                RequirementID = reader.GetString(reader.GetOrdinal("RequirementID")),
                Category = reader.GetString(reader.GetOrdinal("Category")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Description = reader.GetString(reader.GetOrdinal("Description")),
                Guidelines = reader.IsDBNull(reader.GetOrdinal("Guidelines")) ? null : reader.GetString(reader.GetOrdinal("Guidelines")),
                Requirements = reader.IsDBNull(reader.GetOrdinal("Requirements")) ? null : reader.GetString(reader.GetOrdinal("Requirements")),
                ProhibitedItems = reader.IsDBNull(reader.GetOrdinal("ProhibitedItems")) ? null : reader.GetString(reader.GetOrdinal("ProhibitedItems")),
                StorageRequirements = reader.IsDBNull(reader.GetOrdinal("StorageRequirements")) ? null : reader.GetString(reader.GetOrdinal("StorageRequirements")),
                ExpirationInfo = reader.IsDBNull(reader.GetOrdinal("ExpirationInfo")) ? null : reader.GetString(reader.GetOrdinal("ExpirationInfo")),
                ContactInfo = reader.IsDBNull(reader.GetOrdinal("ContactInfo")) ? null : reader.GetString(reader.GetOrdinal("ContactInfo")),
                DownloadURL = reader.IsDBNull(reader.GetOrdinal("DownloadURL")) ? null : reader.GetString(reader.GetOrdinal("DownloadURL")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
                UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy")) ? null : reader.GetString(reader.GetOrdinal("UpdatedBy"))
            };
        }
    }
}