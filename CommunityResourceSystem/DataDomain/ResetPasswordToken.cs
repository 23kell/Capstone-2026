using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
	/// Creator: Former Team Member
	/// Created: 02/06/2026
    /// Summary: A data model for the ResetPasswordToken table in the database.
    ///          This table is used to store the OTP codes for resetting passwords. It contains 
    ///          the OTP code, the user ID, the creation and expiration times, and whether the code has been used or not.
    /// 
    /// Last updated by: Former Team Member
	/// Last updated: 02/06/2026
	/// Changes: Initial Creation.
	/// </summary>
    public class ResetPasswordToken
    {
        public int OTPCodeID { get; set; }
        public String UserID { get; set; }
        public String OTPCode { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }
    }

}
