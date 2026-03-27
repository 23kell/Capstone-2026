using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/04/2026
    /// Summary: Defines the contract for section data access operations, including inserting, updating, and retrieving section records.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 02/04/2026
    /// What Was Changed: Initial Creation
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

        int InsertSection(SectionRequest request);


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

        /// <summary>
        /// Creator: Cameron Bredberg
        /// Created: 03/24/2026
        /// Summary: Retrieves a list of all sections for a course ID
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 03/24/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        List<SectionRequest> SelectSectionsForCourseID(int id);
    }
}
