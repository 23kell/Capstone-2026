using DataDomain;
using System.Collections.Generic;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/04/2026
    /// Summary: Defines the logic-layer contract for section-related operations that can be implemented by manager classes.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 03/28/2026
    /// What Was Changed: Added SelectSections so the presentation layer can load sections through the manager instead of calling the accessor directly.
    /// </Summary>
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



    }
}