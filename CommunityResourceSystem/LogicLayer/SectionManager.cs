using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;

namespace LogicLayer
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/01/2026
    /// Summary: Manages Section business logic by validating input, applying default values, and calling ISectionAccessor to create and update Section records.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/28/2026
    /// What Was Changed: Added a parameterless constructor so the presentation layer can use SectionManager without directly referencing DataAccessLayer.
    /// </Summary>
    /// </summary>
    public class SectionManager : ISectionManager
    {
        private ISectionAccessor sectionAccessor;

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
            sectionAccessor = new SectionAccessor();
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
            sectionAccessor = accessor;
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
                int rows = sectionAccessor.InsertSection(request);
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
                return sectionAccessor.SelectFirstValidCourseId();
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
                return sectionAccessor.SelectSections();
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
                return sectionAccessor.GetSectionsForCourseID(courseId);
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
                int rows = sectionAccessor.UpdateSection(request);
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

    }
}