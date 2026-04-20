using DataDomain;
using System.Collections.Generic;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Abraham Kidane
    /// Created: 02/04/2026
    /// Summary: Defines the logic-layer contract for section-related operations that can be implemented by manager classes.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/28/2026
    /// What Was Changed: Added SelectSections so the presentation layer can load sections through the manager instead of calling the accessor directly.
    /// Last Updated By: Celeste Brammer
    /// Last Updated: 04/08/2026
    /// What Was Changed: Added GetSection, DeactivateSection, and FilterAndSortSections methods
    /// </summary>
    public interface ISectionManager
    {
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/02/2026
        /// Summary: Validates the provided SectionRequest, applies default values, attempts to insert the section, and returns any validation or insert errors.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/18/2026
        /// What Was Changed: Added to proper manager interface.
        /// </Summary>
        /// </summary>
        string[] CreateSection(SectionRequest request);

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/04/2026
        /// Summary: Validates required fields in a SectionRequest and returns an array of error messages when validation fails.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/18/2026
        /// What Was Changed: Added to proper manager interface.
        /// </Summary>
        /// </summary>
        string[] Validate(SectionRequest request);

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/25/2026
        /// Summary: Retrieves the first valid CourseId from the data source for use when creating a new section.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/25/2026
        /// What Was Changed: Added method to support presentation-layer section creation without direct accessor usage.
        /// </Summary>
        /// </summary>
        int SelectFirstValidCourseId();

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/28/2026
        /// Summary: Retrieves all active sections for display in the presentation layer.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/28/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        List<SectionRequest> SelectSections();
        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 03/30/2026
        /// Summary: Retrieves all sections for the provided CourseId.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/30/2026
        /// What Was Changed: Added method required by repo classes that load sections by course.
        /// </Summary>
        /// </summary>
        List<SectionRequest> GetSectionsForCourseID(int courseId);

      

        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/07/2026
        /// Summary: Validates the provided SectionRequest for update requirements, attempts to update the section, and returns any validation or update errors.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 03/18/2026
        /// What Was Changed: Added to proper manager interface.
        /// </Summary>
        /// </summary>
        string[] UpdateSection(SectionRequest request);

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Signs up a user for a specified section and returns the number of rows affected.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        int SignUpUserForSection(string sectionId, string userId);

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Cancels a user's enrollment from a specified section and returns the number of rows affected.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        int CancelUserFromSection(string sectionId, string userId);

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Retrieves all sections that the specified user is currently signed up for.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        List<SectionRequest> GetSignedUpSectionsForUser(string userId);

        /// <summary>
        /// Creator: Abraham Kidane
        /// Created: 04/15/2026
        /// Summary: Determines whether a user is already signed up for a specific section.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 04/15/2026
        /// What Was Changed: Added missing method documentation.
        /// </summary>
        bool IsUserSignedUpForSection(string sectionId, string userId);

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
        SectionRequest GetSection(string id);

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
        bool DeactivateSection(string id);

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
        List<SectionRequest> FilterAndSortSections(IEnumerable<SectionRequest> sections, Course? courseFilter = null, string searchText = "", bool sortAscending = true);


    }
}