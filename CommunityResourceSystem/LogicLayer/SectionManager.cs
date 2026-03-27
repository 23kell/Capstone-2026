using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using System;
using System.Collections.Generic;

namespace LogicLayer
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/01/2026
    /// Summary: Manages Section business logic by validating input, applying default values, and calling ISectionManager to create and update Section records.
    /// Last Updated By: Cameron Bredberg
    /// Last Updated: 2026-03-20
    /// What Was Changed: Implemented ISectionManager, added using DataAccessLayer
    /// </Summary>
    /// </summary>
    public class SectionManager : ISectionManager
    {
        private ISectionAccessor _sectionAccessor;

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/01/2026
        /// Summary: Initializes a SectionManager using the provided 
        /// ISectionManager dependency for data access.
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
        /// Creator:Cameron Bredberg
        /// Created: 03/20/2026
        /// Summary: A default constructor
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-20
        /// What Was Changed: Initial Creation
        /// </summary>
        public SectionManager()
        {
            _sectionAccessor = new SectionAccessor();
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/02/2026
        /// Summary: Validates the provided SectionRequest, applies default values, 
        /// attempts to insert the section using the data accessor, 
        /// and returns any validation or insert errors.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/20/2026
        /// What Was Changed: added try catch and validation for Create Section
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
        /// Summary: Validates required fields in a SectionRequest and 
        /// returns an array of error messages when validation fails.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/04/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        public string[] Validate(SectionRequest request)
        {
            List<string> errors = new List<string>();

            if (object.Equals(request, null))
            {
                errors.Add("Section data is missing.");
                return errors.ToArray();
            }

            if (request.CourseId == 0)
            {
                errors.Add("Course ID is required.");
            }

            if (string.IsNullOrWhiteSpace(request.SectionSummary))
            {
                errors.Add("Section summary is required.");
            }

            if (string.IsNullOrWhiteSpace(request.SectionDetails))
            {
                errors.Add("Section details are required.");
            }

            return errors.ToArray();
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/04/2026
        /// Summary: Applies default values to a SectionRequest when fields are missing, 
        /// including generating a SectionId, setting capacity, marking active, and setting default dates.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/04/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        private void ApplyDefaults(SectionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SectionId))
            {
                request.SectionId = Guid.NewGuid().ToString().ToLower();
            }

            if (request.UserCapacity <= 0)
            {
                request.UserCapacity = 30;
            }

            request.Active = true;

            if (object.Equals(request.SectionStartDate, default(DateTime)))
            {
                request.SectionStartDate = DateTime.Today;
            }

            if (object.Equals(request.SectionEndDate, default(DateTime)))
            {
                request.SectionEndDate = DateTime.Today.AddDays(30);
            }

            if (object.Equals(request.LastDayToDrop, default(DateTime)))
            {
                request.LastDayToDrop = DateTime.Today.AddDays(7);
            }
        }

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/07/2026
        /// Summary: Validates the provided SectionRequest for update requirements, 
        /// then calls the data accessor to update the section and returns any validation or update errors.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/07/2026
        /// What Was Changed: added try catch and validation for Update Section
        /// </Summary>
        /// </summary>
        public string[] UpdateSection(SectionRequest request)
        {
            List<string> errors = new List<string>();

            if (object.Equals(request, null))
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
        /// Creator:Cameron Bredberg
        /// Created: 03/20/2026
        /// Summary: Throws an exception
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-20
        /// What Was Changed: Initial Creation
        /// </summary>
        public int InsertSection(SectionRequest request)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creator:Cameron Bredberg
        /// Created: 03/20/2026
        /// Summary: throws an exception
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-20
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<SectionRequest> SelectSections()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creator:Cameron Bredberg
        /// Created: 03/20/2026
        /// Summary: Retrieves the list of sections for courses/classes
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-20
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<SectionRequest> GetSectionList()
        {
            List<SectionRequest> sections = new List<SectionRequest>();
            try
            {
                sections = _sectionAccessor.SelectSections();
                if (sections.Count == 0)
                {
                    throw new ApplicationException("Section list is empty");
                }
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Data not available", ex);
            }
            return sections;
        }

        /// <summary>
        /// Creator:Cameron Bredberg
        /// Created: 2026-03-24
        /// Summary: Retrieves the list of sections for a course ID
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-24
        /// What Was Changed: Initial Creation
        /// </summary>
        public List<SectionRequest> GetSectionsForCourseID(int id)
        {
            List<SectionRequest> sections = new List<SectionRequest>();

            try
            {
                sections = _sectionAccessor.SelectSectionsForCourseID(id);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Data not available", ex);
            }

            return sections;
        }
    }
}