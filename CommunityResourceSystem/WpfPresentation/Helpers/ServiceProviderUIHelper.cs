using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
namespace WpfPresentation.Helpers
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 01/31/2026
    /// Summary: Static helper class for Service Provider UI presentation logic that converts
    ///          ServiceType and Active status to colors and display text. Lives in the
    ///          Presentation Layer and handles all UI-specific concerns including badge
    ///          colors, status indicators, and formatted display text.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 01/31/2026
    /// What was Changed: Initial Creation.
    /// </summary>
    public static class ServiceProviderUIHelper
    {
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Gets the badge color for a service type based on database values
        ///          (Appointment, Walk-in, Emergency, Classroom, Group). Returns appropriate
        ///          SolidColorBrush for UI binding with distinct colors for each service type.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <param name="serviceType">Service type from database</param>
        /// <returns>SolidColorBrush for UI binding</returns>
        public static SolidColorBrush GetServiceTypeBadgeColor(string serviceType)
        {
            if (string.IsNullOrWhiteSpace(serviceType))
            {
                return new SolidColorBrush(Color.FromRgb(128, 128, 128)); // Gray - Unknown
            }
            switch (serviceType.ToLower())
            {
                case "walk-in":
                    return new SolidColorBrush(Color.FromRgb(255, 140, 0)); // Orange
                case "appointment":
                    return new SolidColorBrush(Color.FromRgb(50, 205, 50)); // Green
                case "group":
                    return new SolidColorBrush(Color.FromRgb(138, 43, 226)); // Purple
                case "emergency":
                    return new SolidColorBrush(Color.FromRgb(220, 20, 60)); // Crimson Red
                case "classroom":
                    return new SolidColorBrush(Color.FromRgb(218, 112, 214)); // Orchid Pink
                default:
                    return new SolidColorBrush(Color.FromRgb(70, 130, 180)); // Steel Blue
            }
        }
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Gets the status badge color based on the Active flag from the database.
        ///          Returns light green for active providers and light pink for inactive
        ///          providers as SolidColorBrush for UI binding.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <param name="active">Active status from database</param>
        /// <returns>SolidColorBrush for UI binding</returns>
        public static SolidColorBrush GetStatusBadgeColor(bool active)
        {
            return active
                ? new SolidColorBrush(Color.FromRgb(144, 238, 144))  // Light Green - Active
                : new SolidColorBrush(Color.FromRgb(255, 182, 193)); // Light Pink - Inactive
        }
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Gets the status text based on the Active flag from the database.
        ///          Returns "Active" for true and "Inactive" for false as display
        ///          text for UI elements.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <param name="active">Active status from database</param>
        /// <returns>Display text for UI</returns>
        public static string GetStatusText(bool active)
        {
            return active ? "Active" : "Inactive";
        }
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Gets a formatted subtitle for provider cards that combines the
        ///          organization name and service type into a descriptive string
        ///          for display in provider listings.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <param name="organizationName">Organization name</param>
        /// <param name="serviceType">Service type</param>
        /// <returns>Formatted subtitle string</returns>
        public static string GetProviderSubtitle(string organizationName, string serviceType)
        {
            return $"{organizationName} - {serviceType} Services";
        }
        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 01/31/2026
        /// Summary: Gets display text for service type badge converted to uppercase
        ///          for consistency across the UI. Returns "UNKNOWN" for null or
        ///          empty service types.
        /// Last updated by: Edward McKeown
        /// Last updated: 01/31/2026
        /// Changes: Initial Creation.
        /// </summary>
        /// <param name="serviceType">Service type from database</param>
        /// <returns>Uppercase service type text</returns>
        public static string GetServiceTypeBadgeText(string serviceType)
        {
            return serviceType?.ToUpper() ?? "UNKNOWN";
        }
    }
}