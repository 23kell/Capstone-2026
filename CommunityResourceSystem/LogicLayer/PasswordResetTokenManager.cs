using System;
using System.Net;
using System.Net.Mail;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayerInterfaces;
using Microsoft.Extensions.Configuration;
using System.Configuration;

namespace LogicLayer
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 02/27/2026
    /// Summary: Manages password reset tokens. Generates OTP codes, stores them in the
    ///          database, and attempts to send them via SMTP if credentials are configured
    ///          in appsettings.json (EmailSettings section). If SMTP credentials are absent
    ///          or the send fails, the OTP is still stored and returned to the caller so
    ///          the UI can display it as a fallback (demo / unconfigured environment).
    /// Last Updated By: Edward McKeown
    /// Last Updated: 04/05/2026
    /// What Was Changed: Removed hardcoded Gmail credentials. Added IConfiguration injection
    ///                   for config-driven SMTP. Added graceful fallback: if email cannot be
    ///                   sent, OTP is surfaced to the caller via SendOtpResult instead of
    ///                   throwing. Updated constructors accordingly.
    /// </summary>
    public class PasswordResetTokenManager : IPasswordResetTokenManager
    {
        private readonly IPasswordResetTokenAccessor _passwordResetTokenAccessor;
        private readonly IUserManager _userManager;
        private readonly IConfiguration _configuration;
        private string _fromEmail;
        private string _smtpPassword;
        private string _smtpHost;
        private int _smtpPort;

        // ── Constructors ──────────────────────────────────────────────────────

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/27/2026
        /// Summary: Default constructor for WPF usage — wires up real accessors.
        ///          Configuration is left null; SMTP will use environment fallback only.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Removed hardcoded credentials. Added optional IConfiguration param.
        /// </summary>
        public PasswordResetTokenManager(IConfiguration configuration = null)
        {
            _passwordResetTokenAccessor = new PasswordResetTokenAccessor();
            _userManager = new UserManager();
            _configuration = configuration;
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/08/2026
        /// Summary: WPF constructor — accepts SMTP credentials as plain strings read
        ///          from App.config by the WPF presentation layer. Keeps LogicLayer
        ///          free of any System.Configuration dependency.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/08/2026
        /// What Was Changed: Initial Creation.
        /// </summary>
        public PasswordResetTokenManager(
            string fromEmail,
            string smtpPassword,
            string smtpHost = "smtp.gmail.com",
            string smtpPort = "587")
        {
            _passwordResetTokenAccessor = new PasswordResetTokenAccessor();
            _userManager = new UserManager();
            _fromEmail = fromEmail;
            _smtpPassword = smtpPassword;
            _smtpHost = smtpHost ?? "smtp.gmail.com";
            _smtpPort = int.TryParse(smtpPort, out int p) ? p : 587;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/27/2026
        /// Summary: Single-accessor constructor for testing — uses real UserManager.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Added IConfiguration parameter.
        /// </summary>
        public PasswordResetTokenManager(
            IPasswordResetTokenAccessor passwordResetTokenAccessor,
            IConfiguration configuration = null)
        {
            _passwordResetTokenAccessor = passwordResetTokenAccessor;
            _userManager = new UserManager();
            _configuration = configuration;
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/27/2026
        /// Summary: Full constructor for testing — uses mock accessor and mock user manager.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Added IConfiguration parameter.
        /// </summary>
        public PasswordResetTokenManager(
            IPasswordResetTokenAccessor passwordResetTokenAccessor,
            IUserManager userManager,
            IConfiguration configuration = null)
        {
            _passwordResetTokenAccessor = passwordResetTokenAccessor;
            _userManager = userManager;
            _configuration = configuration;
        }

        // ── IPasswordResetTokenManager ────────────────────────────────────────

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/27/2026
        /// Summary: Generates a 6-digit OTP, inserts it into the database, then
        ///          attempts to email it. Returns true if the email was sent
        ///          successfully; returns false (without throwing) if SMTP is
        ///          unconfigured or the send fails, so the caller can surface the
        ///          code directly in the UI as a fallback.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Replaced hardcoded credentials with config-driven SMTP.
        ///                   Added graceful fallback path when email cannot be sent.
        /// </summary>
        public bool SendOTP(string email)
        {
            string otpCode = new Random().Next(100000, 999999).ToString();

            try
            {
                // Always store the OTP regardless of whether email succeeds
                _passwordResetTokenAccessor.InsertPasswordResetToken(email, otpCode);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            // Read SMTP settings from configuration (appsettings.json EmailSettings section)
            string fromEmail = _configuration?["EmailSettings:FromEmail"] ?? _fromEmail;
            string smtpPassword = _configuration?["EmailSettings:SmtpPassword"] ?? _smtpPassword;
            string smtpHost = _configuration?["EmailSettings:SmtpHost"] ?? _smtpHost ?? "smtp.gmail.com";
            int smtpPort = _configuration != null
                ? (int.TryParse(_configuration["EmailSettings:SmtpPort"], out int p) ? p : 587)
                : (_smtpPort > 0 ? _smtpPort : 587);

            // If credentials are not configured, fall back gracefully
            if (string.IsNullOrWhiteSpace(fromEmail) || string.IsNullOrWhiteSpace(smtpPassword))
            {
                // Store OTP in a retrievable place so the UI can display it
                LastFallbackOtp = otpCode;
                return false; // caller treats false as "not emailed — show OTP on screen"
            }

            // Attempt to send via SMTP
            try
            {
                using (var mail = new MailMessage())
                {
                    mail.From = new MailAddress(fromEmail);
                    mail.To.Add(email);
                    mail.Subject = "Community Resource Password Recovery";
                    mail.Body =
                        $"Your CRS password recovery code is: {otpCode}\r\n\r\n" +
                        "This code expires in 15 minutes. Do not share it with anyone.";

                    using (var smtp = new SmtpClient(smtpHost, smtpPort))
                    {
                        smtp.Timeout = 10000; // 10 seconds
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = new NetworkCredential(fromEmail, smtpPassword);
                        smtp.EnableSsl = true;
                        smtp.Send(mail);
                    }
                }
                LastFallbackOtp = null; // clear — email was delivered
                return true;
            }
            catch (Exception)
            {
                // SMTP failed (bad credentials, network issue, etc.)
                // Surface the OTP so the UI can fall back to showing it
                LastFallbackOtp = otpCode;
                return false;
            }
        }

        /// <summary>
        /// Creator: Edward McKeown
        /// Created: 04/05/2026
        /// Summary: Holds the most recently generated OTP when email delivery fails or
        ///          SMTP is not configured. The UI reads this to display the code directly
        ///          to the user in demo / unconfigured environments.
        ///          This is intentionally a simple property — no persistence needed since
        ///          the same manager instance handles the full request lifecycle.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: Initial creation.
        /// </summary>
        public string LastFallbackOtp { get; private set; }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/27/2026
        /// Summary: Verifies the OTP code entered by the user against the one stored
        ///          in the database. If valid, marks the OTP as used and returns a
        ///          UserVM so the user can proceed to reset their password.
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: No logic changes — doc header updated.
        /// </summary>
        public UserVM VerifyOTP(string email, string otpCode)
        {
            try
            {
                var token = _passwordResetTokenAccessor.SelectOTPByEmail(email);

                if (token == null)
                    return null;

                if (token.OTPCode != otpCode)
                    return null;

                _passwordResetTokenAccessor.SetOTPUsed(token.OTPCodeID);

                var user = _userManager.GetUserByEmail(email);
                if (user == null)
                    return null;

                var roles = _userManager.GetUserRoles(email);

                return new UserVM()
                {
                    UserID = user.UserID,
                    Email = user.Email,
                    GivenName = user.GivenName,
                    FamilyName = user.FamilyName,
                    PhoneNumber = user.PhoneNumber,
                    ZipCode = user.ZipCode,
                    StreetAddress = user.StreetAddress,
                    IsActive = user.IsActive,
                    DateTimeout = user.DateTimeout,
                    CreatedAt = user.CreatedAt,
                    MessagesStatus = user.MessagesStatus,
                    Roles = roles
                };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Creator: Former Team Member
        /// Created: 02/27/2026
        /// Summary: Hashes the new password and updates it in the database without
        ///          requiring the old password (email-verified reset path only).
        /// Last Updated By: Edward McKeown
        /// Last Updated: 04/05/2026
        /// What Was Changed: No logic changes — doc header updated.
        /// </summary>
        public bool ResetUserPasswordViaEmail(string userID, string newPassword)
        {
            try
            {
                string newPasswordHash = _userManager.HashSha256(newPassword);
                return _passwordResetTokenAccessor.ResetUserPasswordViaEmail(userID, newPasswordHash) == 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}