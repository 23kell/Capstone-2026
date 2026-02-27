using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataDomain;
using System.Threading.Tasks;

namespace LogicLayerInterfaces
{

    ///<summary>
    /// Creator: Luke Hackman
    /// Created: 01/27/2026
    /// Summary: This interface contains methods that make assist with the password reset process
    ///          for users, ONLY EMAIL-BASED PASSWORD RESETS.
    /// Last updated by: Luke Hackman
    /// Last updated:
    /// Changes:
    /// </summary>
    public interface IPasswordResetTokenManager
    {
        ///<summary>
        /// Creator: Luke Hackman
        /// Created: 02/27/2026
        /// Summary: this method sends an OTP code via email
        /// Last updated by:
        /// Last updated: 
        /// Changes:
        /// </summary>
        bool SendOTP(string email);
        ///<summary>
        /// Creator: Luke Hackman
        /// Created: 02/27/2026
        /// Summary: this method verifies that the otp is correct for the email provided.
        /// Last updated by:
        /// Last updated: 
        /// Changes: 
        /// </summary>
        UserVM VerifyOTP(string email, string otpCode);
        ///<summary>
        /// Creator: Luke Hackman
        /// Created: 01/22/2026
        /// Summary: this method resets the user's password to the new password provided
        ///          if the userID is valid and the user is verified.
        /// Last updated by:
        /// Last updated: 
        /// Changes:
        /// </summary>
        bool ResetUserPasswordViaEmail(string userID, string newPassword);
    }
}
