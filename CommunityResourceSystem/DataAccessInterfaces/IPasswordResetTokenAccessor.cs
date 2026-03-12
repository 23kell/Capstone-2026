using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace DataAccessInterfaces
{
    /// <summary>
    /// Creator: Luke Hackman
    /// Created: 2026-02-26
    /// Summary: Interface for OTP code data access. This interface defines the methods for inserting a new OTP code,
    ///          selecting an OTP code by email, marking an OTP code as used, and resetting a user's password via email.
    /// Last Updated By: Luke Hackman
    /// Last Updated: 2026-02-26
    /// What Was Changed: Initial Creation
    /// </summary>
    public interface IPasswordResetTokenAccessor
    {
        public String? InsertPasswordResetToken(string email, string token);

        public ResetPasswordToken? SelectOTPByEmail(string email);

        public void SetOTPUsed(int otpCodeID);

        int ResetUserPasswordViaEmail(string userID, string newPasswordHash);
    }
}
