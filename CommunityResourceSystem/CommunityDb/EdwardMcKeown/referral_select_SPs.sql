/*
================================================================================
    Community Resource Support (CRS) System
    Recipient Referral Module - Select Stored Procedures
================================================================================

    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Adds select stored procedures to the Recipient Referral module for
             retrieving referral records by ID and by UserID (the civilian who
             submitted the referral). The Referral table and insert/update
             procedures were created by Celeste Brammer in
             create_update_referral_record.sql. This file adds the select
             procedures needed for Celeste's Recipient-side detail and list views.

    User Stories Covered:
        CRS-SYS-49: View status and details of a submitted referral (Recipient)
        CRS-SYS-54: Access history of all referrals made (Recipient)

    Last Updated By: Edward McKeown
    Last Updated: 04/18/2026
    What was changed: Re-attributed CRS-SYS-56 references to CRS-SYS-54. The
                      sp_select_referrals_by_user procedure filters on the
                      submitting civilian's UserID — that is Recipient-actor
                      history (CRS-SYS-54), not Employee-actor assignment
                      tracking (CRS-SYS-56). Employee-actor assignment tracking
                      is implemented in a separate module against the new
                      ServiceReferralCase table (see
                      service_referral_case_db.sql). Clarified the SP comment
                      that previously read "each employee sees only their own
                      submitted referrals" — it now correctly says "each
                      civilian sees only the referrals they submitted."
    </summary>

================================================================================
*/

print '' print '*** Using database communityDb ***'
GO
USE [communityDb]
GO

print '' print '*** Beginning Edward McKeown: Recipient Referral Select Procedures ***'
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
             detail view. Used by CRS-SYS-49 (Recipient: View Referral
             Status and Details). Access control (ownership check) is
             enforced in the Logic Layer, not here.
    Last Updated By: Edward McKeown
    Last Updated: 04/18/2026
    What was changed: No behaviour change. Comment clarified to confirm
                      this SP supports the Recipient actor (CRS-SYS-49)
                      only. Employee-actor case retrieval lives in
                      sp_select_service_referral_case_by_id.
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
-- CRS-SYS-54: ACCESS HISTORY OF ALL REFERRALS MADE (by submitting UserID)
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Retrieves all referral records submitted by a specific civilian,
             ordered newest first (ReferralID DESC). Returns all columns
             from the Referral table. Used by CRS-SYS-54 (Recipient: Access
             History of All Referrals Made). The UserID parameter is the
             logged-in civilian's ID from the auth token — each civilian
             sees only the referrals they themselves submitted.
    Last Updated By: Edward McKeown
    Last Updated: 04/18/2026
    What was changed: Re-attributed from CRS-SYS-56 (Employee: View All
                      Assigned Referrals) to CRS-SYS-54 (Recipient: Access
                      History of All Referrals Made). The query
                      WHERE UserID = @UserID returns referrals filtered by
                      the submitting user — that is Recipient-actor history,
                      not Employee-actor assignment. The Employee-actor
                      "View Assigned Cases" feature is implemented in
                      sp_select_service_referral_cases_by_assigned_employee
                      against the new ServiceReferralCase table.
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
/*
<summary>
    Creator:         Edward McKeown
    Created:         04/19/2026
    Summary:         Retrieves every referral in the database, newest first,
                     for the "Source Referral" linking dropdown on the
                     Create Case form (CRS-SYS-55). Filtering by status is
                     handled client-side in the WPF and web layers so a
                     single SP call populates all three radio-filter views
                     (All / Active / Submitted only) without extra
                     round-trips when the user switches the filter.
    Last Updated By: Edward McKeown
    Last Updated:    04/19/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_all_referrals ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_referrals]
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
    ORDER BY [ReferralID] DESC;
END
GO


print '' print '*** End of Edward McKeown: Recipient Referral Select Procedures ***'
GO
