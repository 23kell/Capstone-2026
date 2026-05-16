using System;
using DataDomain;

namespace LogicLayerInterfaces
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 01/27/2026
    /// Summary: Defines methods for email-based password reset (OTP flow).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/05/2026
    /// What Was Changed: Added LastFallbackOtp property to support graceful fallback
    ///                   when SMTP is unconfigured or email delivery fails.
    /// </summary>
    public interface IPasswordResetTokenManager
    {
        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/27/2026
        /// Summary: Generates and stores a 6-digit OTP, then attempts to email it.
        ///          Returns true if the email was delivered successfully.
        ///          Returns false if SMTP is unconfigured or the send failed — in that
        ///          case the caller should read LastFallbackOtp and display it in the UI.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Updated summary to document fallback behavior.
        /// </summary>
        bool SendOTP(string email);

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Contains the most recently generated OTP code when email delivery
        ///          failed or SMTP is not configured. Null when email was sent successfully.
        ///          The UI reads this property to display the code directly in demo/
        ///          unconfigured environments.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        string LastFallbackOtp { get; }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/27/2026
        /// Summary: Verifies the OTP entered by the user against the database.
        ///          Returns a populated UserVM on success; null on failure.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: No logic changes — doc header updated.
        /// </summary>
        UserVM VerifyOTP(string email, string otpCode);

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 01/22/2026
        /// Summary: Resets the user's password to the new value provided, identified
        ///          by UserID. Does not require the old password (OTP already verified).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: No logic changes — doc header updated.
        /// </summary>
        bool ResetUserPasswordViaEmail(string userID, string newPassword);
    }
}
