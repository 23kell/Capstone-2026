using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayerInterfaces;
using DataDomain;
using DataAccessInterfaces;
using DataAccessLayer;
using System;
using System.Net;
using System.Net.Mail;
using System.Linq.Expressions;
namespace LogicLayer
{
    public class PasswordResetTokenManager : IPasswordResetTokenManager
    {
        private IPasswordResetTokenAccessor _passwordResetTokenAccessor;
        private IUserManager _userManager;

        // Email credentials for sending OTP emails
        // Ideally, these should be stored securely in configuration or environment variables.
        private const string FromEmail = "qkJ5T1z5D9@gmail.com";
        private const string SmtpPassword = "alxqkkttrmeachsf";

        // default constructor - uses real accessor and user manager
        public PasswordResetTokenManager()
        {
            _passwordResetTokenAccessor = new PasswordResetTokenAccessor();
            _userManager = new UserManager();
        }

        // one argument constructor for testing - uses real user manager but mock accessor
        public PasswordResetTokenManager(IPasswordResetTokenAccessor passwordResetTokenAccessor)
        {
            _passwordResetTokenAccessor = passwordResetTokenAccessor;
            _userManager = new UserManager();
        }
        // two argument constructor for testing - uses mock accessor and mock user manager 
        public PasswordResetTokenManager(IPasswordResetTokenAccessor passwordResetTokenAccessor, IUserManager userManager)
        {
            _passwordResetTokenAccessor = passwordResetTokenAccessor;
            _userManager = userManager;
        }

        /// <summary>
        /// Creator: Luke Hackman
        /// Created: 02/27/2026
        /// Summary: Generates a random 6-digit OTP code, stores it in the database
        ///          via the accessor, and sends it to the provided email address.
        /// Last Updated By:
        /// Last Updated:
        /// What Was Changed:
        /// </summary>
        public bool SendOTP(string email)
        {
            // Generate a random 6-digit OTP code
            string otpCode = new Random().Next(100000, 999999).ToString();

            try
            {
                _passwordResetTokenAccessor.InsertPasswordResetToken(email, otpCode);

                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(FromEmail);
                    mail.To.Add(email);
                    mail.Subject = "Community Resource Password Recovery";
                    mail.Body = "Your recovery code is: " + otpCode;

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Timeout = 10000; // 10 seconds
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = new NetworkCredential(FromEmail, SmtpPassword);
                        smtp.EnableSsl = true; // STARTTLS
                        smtp.Send(mail);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                // add an info box of the error later
                throw ex;
            }
        }

        /// <summary>
        /// Creator: Luke Hackman
        /// Created: 02/27/2026
        /// Summary: Verifies the OTP code entered by the user against the one stored
        ///          in the database. If valid, marks the OTP as used and returns a
        ///          UserVM so the user can be logged in to reset their password.
        /// Last Updated By:
        /// Last Updated:
        /// What Was Changed:
        /// </summary>
        public UserVM VerifyOTP(string email, string otpCode)
        {
            try
            {
                // get the the valid token for the email from the database
                var token = _passwordResetTokenAccessor.SelectOTPByEmail(email);

                //if token dosen't exist, return null
                if (token == null)
                    return null;

                // if the token exists but the OTP code doesn't match, return null
                if (token.OTPCode != otpCode)
                    return null;

                // mark the OTP as used in the database so it can't be used again
                _passwordResetTokenAccessor.SetOTPUsed(token.OTPCodeID);

                // retrieve full user object to build uservm (to return to the user manager for login)
                var user = _userManager.GetUserByEmail(email);

                if (user == null)
                    return null;

                // get the user's roles separately bc GetUserByEmail returns
                // a User not a UserVM (roles are stored in a separate table)
                var roles = _userManager.GetUserRoles(email);

                //return a UserVM so the user can be passed directly without needing to log in manually (to other forum)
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
        /// Creator: Luke Hackman
        /// Created: 02/27/2026
        /// Summary: Hashes the new password and passes it to the accessor
        ///          to update the user's password in the database without
        ///          requiring the old password.
        /// Last Updated By:
        /// Last Updated:
        /// What Was Changed:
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
