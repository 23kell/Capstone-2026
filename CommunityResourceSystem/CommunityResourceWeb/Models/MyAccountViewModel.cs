// Creator:        Edward McKeown
// Created:        04/19/2026
// Summary:        Web-layer ViewModel for CRS-SYS-121 (View My Account).
//                 Read-only projection of the signed-in user's profile.
//                 Carries display-only fields plus the user's roles list
//                 so the Profile view can render role pills. No validation
//                 attributes — this VM is never POSTed back to the server;
//                 edits go through AccountController.Edit / Register.cshtml.
// Last Updated By: Edward McKeown
// Last Updated:    04/19/2026
// What Was Changed: Initial Creation.

using System.Collections.Generic;

namespace CommunityResourceWeb.Models
{
    /// <summary>
    /// Creator: Edward McKeown
    /// Created: 04/19/2026
    /// Summary: Read-only view model for the signed-in user's "View My Account"
    ///          page (CRS-SYS-121). Populated by AccountController.Profile from
    ///          the existing UserVM stored on the auth cookie / UserManager lookup.
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/19/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    public class MyAccountViewModel
    {
        // ── Identity ──────────────────────────────────────────────────────────
        public string UserID { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // ── Name ──────────────────────────────────────────────────────────────
        public string GivenName { get; set; } = string.Empty;
        public string FamilyName { get; set; } = string.Empty;

        /// <summary>Convenience full-name for page display.</summary>
        public string FullName =>
            $"{GivenName} {FamilyName}".Trim();

        /// <summary>Upper-case first initial for the avatar circle.</summary>
        public string Initial =>
            string.IsNullOrWhiteSpace(GivenName)
                ? (string.IsNullOrWhiteSpace(Email) ? "?" : Email.Substring(0, 1).ToUpper())
                : GivenName.Substring(0, 1).ToUpper();

        // ── Contact ───────────────────────────────────────────────────────────
        public string PhoneNumber { get; set; } = string.Empty;
        public string StreetAddress { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;

        // ── Status ────────────────────────────────────────────────────────────
        public bool IsActive { get; set; }

        // ── Roles / Groups ────────────────────────────────────────────────────
        public List<string> Roles { get; set; } = new();
    }
}
