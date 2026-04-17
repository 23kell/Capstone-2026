using System.Collections.Generic;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Abraham Kidane
    /// Created: 02/04/2026
    /// Summary: Defines the contract for section data access operations, including inserting, updating, and retrieving section records.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/25/2026
    /// What Was Changed: Added SelectFirstValidCourseId for section creation support.
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 04/08/2026
    /// What Was Changed: Added SelectSectionByID and DeactivateSectionByID
    /// </summary>
    public interface ISectionAccessor
    {
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/04/2026
        /// Summary: Inserts a new section record into the data source and returns an integer indicating success.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/04/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        int InsertSection(SectionRequest request);

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/04/2026
        /// Summary: Updates an existing section record in the data source and returns an integer indicating success.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/04/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        int UpdateSection(SectionRequest request);

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/04/2026
        /// Summary: Retrieves a list of all section records from the data source.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/04/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        List<SectionRequest> SelectSections();


        List<SectionRequest> GetSectionsForCourseID(int courseId);
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/25/2026
        /// Summary: Retrieves the first valid CourseId from the database.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Added method to support CourseId lookup for section creation.
        /// </Summary>
        /// </summary>
        int SelectFirstValidCourseId();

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
        SectionRequest SelectSectionByID(string id);

        /// <summary>
        /// Creator: Celeste Brammer
        /// Created: 04/08/2026
        /// Summary: Deactivates a section with the given id, returning the number of rows affected
        /// Last Updated By: Celeste Brammer
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial creation
        /// </summary>
        /// <param name="id">The id of the section</param>
        /// <returns>The number of rows affected</returns>
        int DeactivateSectionByID(string id);
    }
}