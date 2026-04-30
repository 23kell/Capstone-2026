/*
================================================================================
    Community Resource Support (CRS) System
    Announcement Subscription Module - Sample Data
================================================================================

    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Inserts sample AnnouncementSubscription records for testing
             and design purposes. Uses SELECT TOP to pull real UserIDs
             from the User table so the data survives database rebuilds
             without hardcoded IDs that may not exist.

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

print '' print '*** Beginning Edward McKeown: Announcement Subscription Sample Data ***'
GO

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Inserts sample subscription records using real UserIDs from the
             User table. The first two users are subscribed to different groups
             to demonstrate the two-panel subscription UI (subscribed vs available).
             GroupsNames match the GroupsName in Robert's Announcement sample data.
    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Inserting AnnouncementSubscription sample data ***'
GO

DECLARE @User1 NVARCHAR(50);
DECLARE @User2 NVARCHAR(50);
DECLARE @User3 NVARCHAR(50);

-- Pull the first three active users from the User table
SELECT @User1 = UserID FROM (
    SELECT TOP 1 UserID FROM [dbo].[User] WHERE [IsActive] = 1
    ORDER BY [CreatedAt] ASC
) AS U1;

SELECT @User2 = UserID FROM (
    SELECT TOP 1 UserID FROM [dbo].[User] WHERE [IsActive] = 1
      AND UserID != @User1
    ORDER BY [CreatedAt] ASC
) AS U2;

SELECT @User3 = UserID FROM (
    SELECT TOP 1 UserID FROM [dbo].[User] WHERE [IsActive] = 1
      AND UserID != @User1
      AND UserID != @User2
    ORDER BY [CreatedAt] ASC
) AS U3;

-- User 1: subscribed to two groups
IF @User1 IS NOT NULL
BEGIN
    INSERT INTO [dbo].[AnnouncementSubscription] ([UserID], [GroupsName])
    VALUES (@User1, 'Bobs Class');

    INSERT INTO [dbo].[AnnouncementSubscription] ([UserID], [GroupsName])
    VALUES (@User1, 'Kirkwood Campus');
END

-- User 2: subscribed to one group
IF @User2 IS NOT NULL
BEGIN
    INSERT INTO [dbo].[AnnouncementSubscription] ([UserID], [GroupsName])
    VALUES (@User2, 'Jims Class');
END

-- User 3: subscribed to all three groups
IF @User3 IS NOT NULL
BEGIN
    INSERT INTO [dbo].[AnnouncementSubscription] ([UserID], [GroupsName])
    VALUES (@User3, 'Bobs Class');

    INSERT INTO [dbo].[AnnouncementSubscription] ([UserID], [GroupsName])
    VALUES (@User3, 'Kirkwood Campus');

    INSERT INTO [dbo].[AnnouncementSubscription] ([UserID], [GroupsName])
    VALUES (@User3, 'Jims Class');
END

print '' print '*** AnnouncementSubscription sample data inserted ***'
GO

print '' print '*** End of Edward McKeown: Announcement Subscription Sample Data ***'
GO