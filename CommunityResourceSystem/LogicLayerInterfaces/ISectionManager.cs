using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// <Summary>
    /// Creator: Abraham Kidane
    /// Created: 02/04/2026
    /// Summary: Defines the logic-layer contract for section-related operations that can be implemented by manager classes.
    /// Last Updated By: Abraham Kidane
    /// Last Updated: 2026-03-20
    /// What Was Changed: Changed name to Section Manager, added methods from Manager class
    /// </Summary>
    /// </summary>
    public interface ISectionManager
    {

        /// <summary>
        /// Creator:Cameron Bredberg
        /// Created: 03/20/2026
        /// Summary: Retrieves the list of sections for courses/classes
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-20
        /// What Was Changed: Initial Creation
        /// </summary>
        List<SectionRequest> GetSectionList();

        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/02/2026
        /// Summary: Validates the provided SectionRequest, applies default values, 
        /// attempts to insert the section using the data accessor, 
        /// and returns any validation or insert errors.
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 2026-03-20
        /// What Was Changed: Added to the section interface
        /// </Summary>
        string[] CreateSection(SectionRequest request);

        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/07/2026
        /// Summary: Validates the provided SectionRequest for update requirements, 
        /// then calls the data accessor to update the section and 
        /// returns any validation or update errors.
        /// Last Updated By: Cameron Bredberg
        /// Last Updated: 03/20/2026
        /// What Was Changed: Added method to the interface
        /// </Summary>
        string[] UpdateSection(SectionRequest request);



        /// <summary>
        /// <Summary>
        /// Creator: Abraham Kidane
        /// Created: 02/04/2026
        /// Summary: Inserts a new section using the provided SectionRequest and returns an integer indicating success.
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
        /// Summary: Retrieves a list of sections available to the logic layer.
        /// Last Updated By: Abraham Kidane
        /// Last Updated: 02/04/2026
        /// What Was Changed: Initial Creation
        /// </Summary>
        /// </summary>
        List<SectionRequest> SelectSections();

        List<SectionRequest> GetSectionsForCourseID(int id);
    }
}
