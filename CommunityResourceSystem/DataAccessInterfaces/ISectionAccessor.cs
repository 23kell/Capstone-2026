using System.Collections.Generic;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/04/2026
    /// Summary: Defines the contract for section data access operations, including inserting, updating, and retrieving section records.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/25/2026
    /// What Was Changed: Added SelectFirstValidCourseId for section creation support.
    /// </Summary>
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
    }
}