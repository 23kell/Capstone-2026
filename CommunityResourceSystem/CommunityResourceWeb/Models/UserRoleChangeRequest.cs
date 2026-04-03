namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Gabriel Dillon
    /// Created: 04/03/2026
    /// Summary: The UserRoleChangeRequest class is a model used to represent a request to change a user's role in the system.
    /// Last Updated By: Gabriel Dillon
    /// Last Updated: 04/03/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class UserRoleChangeRequest
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string UserRole { get; set; }
        public string SystemRole { get; set; }
        public string Action { get; set; }
    }
}
