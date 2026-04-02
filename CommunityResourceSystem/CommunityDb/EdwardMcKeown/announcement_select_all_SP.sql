/*
================================================================================
    Community Resource Support (CRS) System
    Announcement Module - Select All Announcements Stored Procedure
================================================================================

    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Adds sp_select_all_announcements to the Announcement module.
             Robert Biggart's existing SPs cover insert, update, and select
             by ID. This procedure returns the full active announcement list
             needed for the subscribe/browse view.

    User Stories Covered:
        CRS-SR-42: Subscribe for Announcements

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

print '' print '*** Beginning Edward McKeown: Announcement Select All Procedure ***'
GO

-- ============================================================================
-- CRS-SR-42: SELECT ALL ANNOUNCEMENTS
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Retrieves all announcement records ordered by BeginDisplayAt
             descending so the most recent announcements appear first.
             Returns all columns needed for the list and detail views.
             Used by CRS-SR-42 (Subscribe for Announcements).
    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_all_announcements ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_announcements]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [AnnouncementID],
            [AnnouncementTitle],
            [AnnouncementDetails],
            [AnnouncementType],
            [Importance],
            [Location],
            [BeginDisplayAt],
            [EndDisplayAt],
            [ImportantDateTime],
            [Addressees]
    FROM    [dbo].[Announcement]
    ORDER BY [BeginDisplayAt] DESC;
END
GO

print '' print '*** End of Edward McKeown: Announcement Select All Procedure ***'
GO