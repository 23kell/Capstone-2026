using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Abraham Kidane
    /// Created: 02/01/2026
    /// Summary: Manages Section business logic by validating input, applying default values, and calling ISectionAccessor to create and update Section records.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/28/2026
    /// What Was Changed: Added a parameterless constructor so the presentation layer can use SectionManager without directly referencing DataAccessLayer.
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 04/08/2026
    /// What Was Changed: Implemented updated interface
    /// </summary>
    public class SectionManager : ISectionManager
    {
        private ISectionAccessor _sectionAccessor;

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/28/2026
        /// Summary: Initializes a SectionManager with the default SectionAccessor implementation.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public SectionManager()
        {
            _sectionAccessor = new SectionAccessor();
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/01/2026
        /// Summary: Initializes a SectionManager using the provided ISectionAccessor dependency for data access.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/16/2026
        /// What Was Changed: moved to new repo
        /// </Summary>
        /// </summary>
        public SectionManager(ISectionAccessor accessor)
        {
            _sectionAccessor = accessor;
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/02/2026
        /// Summary: Validates the provided SectionRequest, applies default values, attempts to insert the section using the data accessor, and returns any validation or insert errors.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Added UserCapacity validation support and updated comments.
        /// </Summary>
        /// </summary>
        
        public string[] CreateSection(SectionRequest request)
        {
            string[] errors = Validate(request);
            if (errors.Length > 0)
            {
                return errors;
            }

            ApplyDefaults(request);

            try
            {
                int rows = _sectionAccessor.InsertSection(request);
                if (rows == 0)
                {
                    return new string[] { "Insert failed." };
                }

                return Array.Empty<string>();
            }
            catch (Exception ex)
            {
                return new string[] { "Insert failed: " + ex.Message };
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/04/2026
        /// Summary: Validates required fields in a SectionRequest and returns an array of error messages when validation fails.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Added validation to require UserCapacity greater than zero.
        /// </Summary>
        /// </summary>
        public string[] Validate(SectionRequest request)
        {
            List<string> errors = new List<string>();

            if (Object.Equals(request, null))
            {
                errors.Add("Section data is missing.");
                return errors.ToArray();
            }

            if (string.IsNullOrWhiteSpace(request.SectionSummary))
            {
                errors.Add("Section summary is required.");
            }

            if (string.IsNullOrWhiteSpace(request.SectionDetails))
            {
                errors.Add("Section details are required.");
            }

            if (request.UserCapacity <= 0)
            {
                errors.Add("User capacity must be greater than zero.");
            }

            return errors.ToArray();
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/04/2026
        /// Summary: Applies default values to a SectionRequest when fields are missing, including generating a SectionId, marking active, and setting default dates.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Removed default capacity override so invalid UserCapacity is handled by validation instead.
        /// </Summary>
        /// </summary>
        private void ApplyDefaults(SectionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SectionId))
            {
                request.SectionId = Guid.NewGuid().ToString().ToLower();
            }

            request.Active = true;

            if (Object.Equals(request.SectionStartDate, default(DateTime)))
            {
                request.SectionStartDate = DateTime.Today;
            }

            if (Object.Equals(request.SectionEndDate, default(DateTime)))
            {
                request.SectionEndDate = DateTime.Today.AddDays(30);
            }

            if (!request.LastDayToDrop.HasValue)
            {
                request.LastDayToDrop = DateTime.Today.AddDays(7);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/25/2026
        /// Summary: Retrieves the first valid CourseId from the accessor for use when creating a new section.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Added manager-level CourseId lookup so presentation does not call the accessor directly.
        /// </Summary>
        /// </summary>
        public int SelectFirstValidCourseId()
        {
            try
            {
                return _sectionAccessor.SelectFirstValidCourseId();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Unable to retrieve a valid CourseId.", ex);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/28/2026
        /// Summary: Retrieves all active sections through the accessor for presentation-layer display.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public List<SectionRequest> SelectSections()
        {
            try
            {
                return _sectionAccessor.SelectSections();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Unable to retrieve sections.", ex);
            }
        }


        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/30/2026
        /// Summary: Retrieves all sections for the provided CourseId through the accessor.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/30/2026
        /// What Was Changed: Added method required by repo classes that load sections by course.
        /// </Summary>
        /// </summary>
        public List<SectionRequest> GetSectionsForCourseID(int courseId)
        {
            try
            {
                return _sectionAccessor.GetSectionsForCourseID(courseId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Unable to retrieve sections for the selected course.", ex);
            }
        }
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/07/2026
        /// Summary: Validates the provided SectionRequest for update requirements, then calls the data accessor to update the section and returns any validation or update errors.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Added UserCapacity validation support and updated comments.
        /// </Summary>
        /// </summary>
        public string[] UpdateSection(SectionRequest request)
        {
            List<string> errors = new List<string>();

            if (Object.Equals(request, null))
            {
                errors.Add("Section data is missing.");
                return errors.ToArray();
            }

            if (string.IsNullOrWhiteSpace(request.SectionId))
            {
                errors.Add("SectionId is required to update.");
                return errors.ToArray();
            }

            string[] validationErrors = Validate(request);
            if (validationErrors.Length > 0)
            {
                return validationErrors;
            }

            try
            {
                int rows = _sectionAccessor.UpdateSection(request);
                if (rows == 0)
                {
                    return new string[] { "Update failed." };
                }

                return Array.Empty<string>();
            }
            catch (Exception ex)
            {
                return new string[] { "Update failed: " + ex.Message };
            }
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Cancels a user's enrollment from a section after validating required inputs and calls the accessor to perform the operation.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        public int CancelUserFromSection(string sectionId, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sectionId))
                {
                    throw new ApplicationException("SectionId is required.");
                }

                if (string.IsNullOrWhiteSpace(userId))
                {
                    throw new ApplicationException("UserId is required.");
                }

                return _sectionAccessor.CancelSectionUser(sectionId, userId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Unable to cancel user from section.", ex);
            }
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Retrieves all sections that a user is currently signed up for after validating the user ID.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        public List<SectionRequest> GetSignedUpSectionsForUser(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                {
                    throw new ApplicationException("UserId is required.");
                }

                return _sectionAccessor.GetSignedUpSectionsForUser(userId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Unable to retrieve signed-up sections for the user.", ex);
            }
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Signs a user up for a section by reactivating an existing record or inserting a new one if necessary.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        public int SignUpUserForSection(string sectionId, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sectionId))
                {
                    throw new ApplicationException("SectionId is required.");
                }

                if (string.IsNullOrWhiteSpace(userId))
                {
                    throw new ApplicationException("UserId is required.");
                }

                int rowsAffected = _sectionAccessor.ReactivateSectionUser(sectionId, userId);

                if (rowsAffected > 0)
                {
                    return rowsAffected;
                }

                return _sectionAccessor.InsertSectionUser(sectionId, userId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Unable to sign up user for section.", ex);
            }
        }

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Checks whether a user is already signed up for a specific section.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        public bool IsUserSignedUpForSection(string sectionId, string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sectionId))
                {
                    throw new ApplicationException("SectionId is required.");
                }

                if (string.IsNullOrWhiteSpace(userId))
                {
                    throw new ApplicationException("UserId is required.");
                }

                return _sectionAccessor.IsUserSignedUpForSection(sectionId, userId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Unable to check sign-up status.", ex);
            }
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Returns a SectionRequest with data based on the given Section ID
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="id">The id of the section</param>
        /// <returns>A SectionRequest object containing Section data</returns>
        public SectionRequest GetSection(string id)
        {
            SectionRequest section = null;

            try
            {
                section = _sectionAccessor.SelectSectionByID(id);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Section retrieval failed.", ex);
            }

            if(section == null)
            {
                throw new ArgumentException("No sections were found with the id: \"" + id + "\"");
            }

            return section;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Deactivates a section with the given id
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="id">The id of the section</param>
        /// <returns>True if deactivation was successful, false otherwise</returns>
        public bool DeactivateSection(string id)
        {
            bool result = false;

            try
            {
                result = 1 == _sectionAccessor.DeactivateSectionByID(id);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to deactivate section", ex);
            }

            return result;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Filters and sorts through the given IEnumerable collection of requests based on the filters given
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="sections">The IEnumerable collection to filter</param>
        /// <param name="courseFilter">The course to filter for, defaulting to none</param>
        /// <param name="searchText">The text to match. Will search through SectionId and description. Defaults to an empty string</param>
        /// <param name="sortAscending">Whether to sort in ascending order, ordered by SectionId, with a false value sorting in descending order. Defaults to true</param>
        /// <returns>The filtered/sorted IEnumerable collection</returns>
        public List<SectionRequest> FilterAndSortSections(IEnumerable<SectionRequest> sections, Course? courseFilter = null, string searchText = "", bool sortAscending = true)
        {
            IEnumerable<SectionRequest> filteredSections = null;
            
            filteredSections = SearchSections(sections, searchText.ToLower());

            if (courseFilter != null)
            {
                filteredSections = FilterByCourse(filteredSections, courseFilter);
            }

            filteredSections = SortSections(filteredSections, sortAscending);

            return filteredSections.ToList();
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Handles the sorting functionality of FilterAndSortSections
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="sections">The IEnumerable collection to filter</param>
        /// <param name="sortAscending">Whether to sort in ascending order, ordered by SectionId, with a false value sorting in descending order. Defaults to true</param>
        /// <returns></returns>
        private IEnumerable<SectionRequest> SortSections(IEnumerable<SectionRequest> sections, bool sortAscending)
        {
            List<SectionRequest> filteredSections = new List<SectionRequest>();

            if (sortAscending)
            {
                filteredSections = sections.OrderBy(r => (r.SectionId)).ToList();
            }
            else
            {
                filteredSections = sections.OrderByDescending(r => (r.SectionId)).ToList();
            }

            return filteredSections;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Handles the course filtering functionality of FilterAndSortSections
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="sections">The IEnumerable collection to filter</param>
        /// <param name="courseFilter">The course to filter for</param>
        /// <returns></returns>
        private IEnumerable<SectionRequest> FilterByCourse(IEnumerable<SectionRequest> sections, Course courseFilter)
        {
            List<SectionRequest> filteredSections = new List<SectionRequest>();

            filteredSections = sections.Where(r =>
            (r.CourseId).Equals(courseFilter.CourseID)
            ).ToList();

            return filteredSections;
        }

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/10/2026
        /// Summary: Handles the searching functionality of FilterAndSortSections
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/10/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="sections">The IEnumerable collection to filter</param>
        /// <param name="searchText">The text to match. Will search through SectionId and description</param>
        /// <returns></returns>
        private IEnumerable<SectionRequest> SearchSections(IEnumerable<SectionRequest> sections, string searchText)
        {
            List<SectionRequest> filteredSections = new List<SectionRequest>();

            if (String.IsNullOrEmpty(searchText))
            {
                filteredSections = sections.ToList();
            }
            else
            {
                filteredSections = sections.Where(r =>
                    (r.SectionId ?? "").ToLower().Contains(searchText) ||
                    (r.SectionDetails ?? "").ToLower().Contains(searchText))
                    .ToList();
            }

            return filteredSections;
        }
    }
}