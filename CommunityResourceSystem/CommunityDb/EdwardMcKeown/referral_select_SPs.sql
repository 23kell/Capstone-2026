/*
================================================================================
    Community Resource Support (CRS) System
    Referral Module - Select Stored Procedures
================================================================================

    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Adds select stored procedures to the Referral module for
             retrieving referral records by ID and by UserID.
             The Referral table and insert/update procedures were created
             by Celeste Brammer in create_update_referral_record.sql.
             This file adds the select procedures needed for the
             detail and list views.

    User Stories Covered:
        CRS-SYS-49: View Referral Status and Details
        CRS-SYS-56: View All Assigned Referrals

    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>

================================================================================
*/

print '' print '*** Using database communityDb ***'
GO
USE [communityDb]
GO

print '' print '*** Beginning Edward McKeown: Referral Select Procedures ***'
GO

-- ============================================================================
-- CRS-SYS-49: VIEW REFERRAL STATUS AND DETAILS (by ReferralID)
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Retrieves a single referral record by its ReferralID.
             Returns all columns from the Referral table for the
             detail view. Used by CRS-SYS-49 (View Referral Status
             and Details). Access control (ownership check) is
             enforced in the Logic Layer, not here.
    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_referral_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_referral_by_id]
(
    @ReferralID     [int]
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [ReferralID],
            [UserID],
            [ProviderID],
            [Title],
            [Description],
            [Status],
            [Priority],
            [ReferredGivenName],
            [ReferredFamilyName],
            [ReferredEmail],
            [ReferredPhone],
            [PreferredContactMethod],
            [Considerations],
            [IsVeteran],
            [HasDisability],
            [IsSenior]
    FROM    [dbo].[Referral]
    WHERE   [ReferralID] = @ReferralID;
END
GO

-- ============================================================================
-- CRS-SYS-56: VIEW ALL ASSIGNED REFERRALS (by UserID)
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Retrieves all referral records created by a specific user,
             ordered newest first (ReferralID DESC). Returns all columns
             from the Referral table. Used by CRS-SYS-56 (View All
             Assigned Referrals). The UserID matches the logged-in
             employee's ID from the auth token — each employee sees
             only their own submitted referrals.
    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_referrals_by_user ***'
GO
CREATE PROCEDURE [dbo].[sp_select_referrals_by_user]
(
    @UserID         [nvarchar](50)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [ReferralID],
            [UserID],
            [ProviderID],
            [Title],
            [Description],
            [Status],
            [Priority],
            [ReferredGivenName],
            [ReferredFamilyName],
            [ReferredEmail],
            [ReferredPhone],
            [PreferredContactMethod],
            [Considerations],
            [IsVeteran],
            [HasDisability],
            [IsSenior]
    FROM    [dbo].[Referral]
    WHERE   [UserID] = @UserID
    ORDER BY [ReferralID] DESC;
END
GO

print '' print '*** End of Edward McKeown: Referral Select Procedures ***'
GO