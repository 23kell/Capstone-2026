namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Gabriel Dillon
    /// Created: 04/03/2026
    /// Summary: The AdminUserRolesModifyViewModel class is a view model used in the 
    /// admin user detail view for modifying a user's role assignments.
    /// Last Updated By: Gabriel Dillon
    /// Last Updated: 04/03/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class AdminUserRolesModifyViewModel
    {
        public string UserId { get; set; }


        public string Email { get; set; }


        public string Name { get; set; }

        public List<string> UserRoles { get; set; } = new List<string>();

        public List<string> AllRoles { get; set; } = new List<string>();
    }
}
