using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Emilia Keller
    /// Created: 01/27/2026     
    /// Summary: data defenition of a servicelist.
    /// Last Updated By: Emilia Keller
    /// Last Updated: 01/27/2026
    /// What Was Changed: inital creation
    /// </summary>
    public class ServiceList
    {
        public int ServiceListID { get; set; }
        
        public string? ServiceName { get; set; }
        public string? ServiceDescription { get; set; }
        public string? ListingRequirements { get; set; }
        public string? WebsiteLink { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? GeneralAvailability { get; set; }
        public bool Active { get; set; }
    }
    /// <summary>
    /// Creator: Emilia Keller
    /// Created: 01/27/2026     
    /// Summary: data defenition of a servicelistvm relating to the optional location information.
    /// Last Updated By: Emilia Keller
    /// Last Updated: 01/27/2026
    /// What Was Changed: inital creation
    /// </summary>
    public class ServiceListVM : ServiceList
    {

        public string? USState { get; set; }
        public string? City { get; set; }
        public string? ZipCode { get; set; }
        public string? Address { get; set; }
    }
}
