using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;
using DataAccessInterfaces;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Former Team Member
    /// Created: 02/27/2026
    /// Summary: Provides fake ResetPasswordToken objects for testing. Interacts
    ///          with the IPasswordResetTokenAccessor.
    /// Last Updated By:
    /// Last Updated:
    /// Changes:
    /// </summary>
    public class PasswordResetTokenAccessorFake : IPasswordResetTokenAccessor
    {
        private List<ResetPasswordToken> _tokens = new List<ResetPasswordToken>();
        private List<FakeUser> _users = new List<FakeUser>();

        private class FakeUser
        {
            public string UserID { get; set; }
            public string Email { get; set; }
            public string PasswordHash { get; set; }
            public bool IsActive { get; set; }
        }

        public PasswordResetTokenAccessorFake()
        {
            _users.Add(new FakeUser()
            {
                UserID = "22222222-2222-2222-2222-222222222222",
                Email = "John.S@CommunityResource.com",
                PasswordHash = "5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8",
                IsActive = true
            });

            _tokens.Add(new ResetPasswordToken()
            {
                OTPCodeID = 1,
                UserID = "22222222-2222-2222-2222-222222222222",
                OTPCode = "123456",
                CreatedAt = DateTime.Now,
                ExpiresAt = DateTime.Now.AddMinutes(10),
                IsUsed = false
            });
        }

        public string InsertPasswordResetToken(string email, string otpCode)
        {
            FakeUser foundUser = null;

            foreach (FakeUser user in _users)
            {
                if (user.Email == email && user.IsActive)
                {
                    foundUser = user;
                    break;
                }
            }

            if (foundUser == null)
                return null;

            foreach (ResetPasswordToken token in _tokens)
            {
                if (token.UserID == foundUser.UserID && !token.IsUsed)
                {
                    token.IsUsed = true;
                }
            }

            _tokens.Add(new ResetPasswordToken()
            {
                OTPCodeID = _tokens.Count + 1,
                UserID = foundUser.UserID,
                OTPCode = otpCode,
                CreatedAt = DateTime.Now,
                ExpiresAt = DateTime.Now.AddMinutes(10),
                IsUsed = false
            });

            return otpCode;
        }

        public ResetPasswordToken SelectOTPByEmail(string email)
        {
            FakeUser foundUser = null;

            foreach (FakeUser user in _users)
            {
                if (user.Email == email)
                {
                    foundUser = user;
                    break;
                }
            }

            if (foundUser == null)
                return null;

            foreach (ResetPasswordToken token in _tokens)
            {
                if (token.UserID == foundUser.UserID &&
                    !token.IsUsed &&
                    token.ExpiresAt > DateTime.Now)
                {
                    return token;
                }
            }

            return null;
        }

        public void SetOTPUsed(int otpCodeID)
        {
            foreach (ResetPasswordToken token in _tokens)
            {
                if (token.OTPCodeID == otpCodeID)
                {
                    token.IsUsed = true;
                    break;
                }
            }
        }

        public int ResetUserPasswordViaEmail(string userID, string newPasswordHash)
        {
            int result = 0;

            foreach (FakeUser user in _users)
            {
                if (user.UserID == userID && user.IsActive)
                {
                    user.PasswordHash = newPasswordHash;
                    result = 1;
                    break;
                }
            }

            return result;
        }
    }
}