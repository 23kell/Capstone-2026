/*
================================================================================
    Community Resource Support (CRS) System
    Admin Reset User Password - Documentation Script
================================================================================

    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Documents which existing database objects are reused by the
             admin-initiated password reset feature (CRS-SYS-26). No new
             tables or stored procedures are required — the admin reset path
             shares sp_reset_user_password_via_email with the email-OTP path.

    Reused objects (created by Luke Hackman in password_reset_token.sql):
        sp_reset_user_password_via_email — updates [User].[PasswordHash] for
                                           a given @UserID where [IsActive] = 1.
        sp_insert_user_otp / sp_select_otp_by_email / sp_set_otp_used — used
                                           only by the email OTP path, not admin.

    Security notes:
        The admin reset flow NEVER touches [UserOTPCode].
        Passwords are SHA-256 hashed in the logic layer before reaching SQL.
        The SP only updates rows where [IsActive] = 1.
        Admin access is enforced by [Authorize(Roles = "Admin")] in MVC and
        by an explicit Roles.Contains("Admin") check in the WPF page constructor.

    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>

================================================================================
*/

print '' print '*** Using database communityDb ***'
GO
USE [communityDb]
GO

print '' print '*** Beginning Mouftaou Orou Dramani ***'
GO

-- ============================================================================
-- VERIFICATION QUERY
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Run this query manually to confirm all required stored procedures
             exist before testing the admin reset feature.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/

-- SELECT name FROM sys.procedures
-- WHERE name IN (
--     'sp_reset_user_password_via_email',
--     'sp_insert_user_otp',
--     'sp_select_otp_by_email',
--     'sp_set_otp_used'
-- )
-- ORDER BY name;

print '' print '*** Ending Mouftaou Orou Dramani ***'
GO
