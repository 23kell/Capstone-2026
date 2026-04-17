namespace CommunityResourceWeb.Extensions
{
    /// <summary>
    /// Creator: Yahya Halim
    /// Created: 04/03/2026
    /// Summary: String extension methods for the web application.
    /// Last Updated By: Yahya Halim
    /// Last Updated: 04/03/2026
    /// What Was Changed: Initial Creation - Admin-only donation deactivation feature
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Truncates a string to a specified length and adds ellipsis if truncated.
        /// </summary>
        /// <param name="str">The string to truncate</param>
        /// <param name="maxLength">Maximum length of the string</param>
        /// <returns>Truncated string with ellipsis if needed</returns>
        public static string Truncate(this string str, int maxLength)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            if (str.Length <= maxLength)
                return str;

            return str.Substring(0, maxLength - 3) + "...";
        }
    }
}
