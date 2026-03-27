/*
================================================================================
    Community Resource Support (CRS) System
    Resource Update Module - Complete Database Script
================================================================================

    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Creates ResourceUpdate table and all stored procedures for
             managing communications sent about ServiceList programs.
             A ResourceUpdate is a post/communication linked to a ServiceList
             entry — used by non-provider service coordinators to track
             what has been communicated about programs.

    User Stories Covered:
		CRS-SP-44: Create Resource Updates
        CRS-SP-45: View All Resource Updates
        CRS-SP-46: Filter Resource Updates by Date or Program Type
        CRS-SP-47: View Detailed Resource Update Information
		CRS-SP-48: Modify Resource Updates
        CRS-SP-49: Remove Resource Updates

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

print '' print '*** Beginning Edward McKeown: Resource Create, Update, Delete Module ***'
GO

-- ============================================================================
-- TABLE CREATION
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: ResourceUpdate table stores communications sent about ServiceList
             programs. Each update links to a ServiceList via ServiceListID FK.
             UpdateType categorizes the communication (General Update, Program
             Change, New Service, Schedule Change, Cancellation, Emergency Notice).
             Active = 1 means currently visible; 0 means deactivated.
    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating ResourceUpdate Table ***'
GO
CREATE TABLE [dbo].[ResourceUpdate]
(
    [ResourceUpdateID]  [int]           IDENTITY(10000,1)   NOT NULL,
    [ServiceListID]     [int]                               NOT NULL,
    [UpdateTitle]       [nvarchar](200)                     NOT NULL,
    [UpdateBody]        [nvarchar](max)                     NOT NULL,
    [UpdateType]        [nvarchar](50)                      NOT NULL,
    [CreatedAt]         [datetime]      DEFAULT GETDATE()   NOT NULL,
    [Active]            [bit]           DEFAULT 1           NOT NULL,

    CONSTRAINT [pk_resourceupdate]
        PRIMARY KEY ([ResourceUpdateID] ASC),
    CONSTRAINT [fk_resourceupdate_servicelistid]
        FOREIGN KEY ([ServiceListID]) REFERENCES [dbo].[ServiceList]([ServiceListID])
)
GO

-- ============================================================================
-- SAMPLE DATA
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Inserts sample ResourceUpdate records linked to the first
             active ServiceList entries. Covers all six update types.
    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Inserting ResourceUpdate sample data ***'
GO
DECLARE @SL1 INT, @SL2 INT, @SL3 INT, @SL4 INT, @SL5 INT;

SELECT @SL1 = MIN(ServiceListID) FROM [dbo].[ServiceList] WHERE [Active] = 1;
SELECT @SL2 = MIN(ServiceListID) FROM [dbo].[ServiceList]
    WHERE [Active] = 1 AND ServiceListID > @SL1;
SELECT @SL3 = MIN(ServiceListID) FROM [dbo].[ServiceList]
    WHERE [Active] = 1 AND ServiceListID > @SL2;
SELECT @SL4 = MIN(ServiceListID) FROM [dbo].[ServiceList]
    WHERE [Active] = 1 AND ServiceListID > @SL3;
SELECT @SL5 = MIN(ServiceListID) FROM [dbo].[ServiceList]
    WHERE [Active] = 1 AND ServiceListID > @SL4;

IF @SL1 IS NOT NULL
BEGIN
    INSERT INTO [dbo].[ResourceUpdate]
        ([ServiceListID],[UpdateTitle],[UpdateBody],[UpdateType],[CreatedAt],[Active])
    VALUES
    (@SL1,
     'Legal Aid Update - September Availability',
     'We regret to inform that our availability for the month of September is closed due to health issues. We will be unable to do any meetings during the entire month but we will be back at it by October!',
     'General Update',
     DATEADD(DAY,-2, GETDATE()), 1),

    (@SL1,
     'New Online Application Portal Now Available',
     'We are excited to announce that our new online application portal is now live. Clients can now submit requests, upload documents, and track their case status from any device.',
     'New Service',
     DATEADD(DAY,-10, GETDATE()), 1),

    (@SL2,
     'Blood Drive - October 1st',
     'On October 1st we will be running a blood drive to help our community. People who donate will receive a voucher for one free consultation session with our intake team.',
     'General Update',
     DATEADD(DAY,-5, GETDATE()), 1),

    (@SL2,
     'Updated Eligibility Requirements for Food Assistance',
     'Effective November 1st, eligibility requirements for our food assistance program will be updated. Please review the new guidelines on our website before applying.',
     'Program Change',
     DATEADD(DAY,-15, GETDATE()), 1),

    (@SL3,
     'Open Interviews - October 9th',
     'We will be hosting open interviews with multiple local employers on October 9th at our Cedar Rapids location. Bring your resume and be prepared for on-the-spot interviews.',
     'General Update',
     DATEADD(DAY,-3, GETDATE()), 1),

    (@SL3,
     'Winter Schedule Change Effective December 1st',
     'Starting December 1st our hours of operation will change to Monday through Thursday 8am to 4pm. Friday through Sunday we will be closed. Please plan your visits accordingly.',
     'Schedule Change',
     DATEADD(DAY,-20, GETDATE()), 1),

    (@SL4,
     'Mental Health and Wellness Seminar - November 13th',
     'Our center is hosting a seminar for mental health and wellness on November 13th at the Cedar Rapids Community Center. Registration is free but required. Call 319-555-0100 to reserve your spot.',
     'New Service',
     DATEADD(DAY,-1, GETDATE()), 1),

    (@SL4,
     'Emergency Closure - System Maintenance',
     'Our offices will be closed on October 15th for emergency system maintenance. All scheduled appointments will be rescheduled. We apologize for the inconvenience.',
     'Emergency Notice',
     DATEADD(DAY,-7, GETDATE()), 1),

    (@SL5,
     'Extra Openings - October and November',
     'For the months of October and November we will have additional openings and appointments available on various days. Contact us to schedule at your convenience.',
     'General Update',
     DATEADD(HOUR,-6, GETDATE()), 1),

    (@SL5,
     'Cancellation - Group Therapy Sessions Suspended',
     'Due to staffing shortages, all group therapy sessions have been suspended until further notice. Individual sessions remain available. We will notify all subscribers when group sessions resume.',
     'Cancellation',
     DATEADD(DAY,-12, GETDATE()), 1);
END
GO

print '' print '*** ResourceUpdate sample data inserted ***'
GO

-- ============================================================================
-- STORED PROCEDURES
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Retrieves all active resource updates with their linked
             ServiceList name for display in the list view.
             Orders by CreatedAt DESC so newest appear first.
             Used by CRS-SP-45 (View All Resource Updates).
    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_resource_updates_active ***'
GO
CREATE PROCEDURE [dbo].[sp_select_resource_updates_active]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [dbo].[ResourceUpdate].[ResourceUpdateID],
        [dbo].[ResourceUpdate].[ServiceListID],
        [dbo].[ServiceList].[ServiceName],
        [dbo].[ResourceUpdate].[UpdateTitle],
        [dbo].[ResourceUpdate].[UpdateBody],
        [dbo].[ResourceUpdate].[UpdateType],
        [dbo].[ResourceUpdate].[CreatedAt],
        [dbo].[ResourceUpdate].[Active]
FROM    [dbo].[ResourceUpdate]
JOIN    [dbo].[ServiceList]
        ON [dbo].[ResourceUpdate].[ServiceListID] = [dbo].[ServiceList].[ServiceListID]
WHERE   [dbo].[ResourceUpdate].[Active] = 1
ORDER BY [dbo].[ResourceUpdate].[CreatedAt] DESC;
END
GO

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Retrieves active resource updates filtered by UpdateType
             and/or a date range. NULL parameters are treated as
             "no filter" so callers can pass any combination.
             Used by CRS-SP-46 (Filter Resource Updates by Date or Type).
    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_resource_updates_filtered ***'
GO
CREATE PROCEDURE [dbo].[sp_select_resource_updates_filtered]
(
    @UpdateType [nvarchar](50) = NULL,
    @DateFrom   [datetime]     = NULL,
    @DateTo     [datetime]     = NULL,
    @Active     [bit]          = 1
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [dbo].[ResourceUpdate].[ResourceUpdateID],
        [dbo].[ResourceUpdate].[ServiceListID],
        [dbo].[ServiceList].[ServiceName],
        [dbo].[ResourceUpdate].[UpdateTitle],
        [dbo].[ResourceUpdate].[UpdateBody],
        [dbo].[ResourceUpdate].[UpdateType],
        [dbo].[ResourceUpdate].[CreatedAt],
        [dbo].[ResourceUpdate].[Active]
FROM    [dbo].[ResourceUpdate]
JOIN    [dbo].[ServiceList]
        ON [dbo].[ResourceUpdate].[ServiceListID] = [dbo].[ServiceList].[ServiceListID]
WHERE  (@Active     IS NULL OR [dbo].[ResourceUpdate].[Active]     = @Active)
  AND  (@UpdateType IS NULL OR [dbo].[ResourceUpdate].[UpdateType] = @UpdateType)
  AND  (@DateFrom   IS NULL OR [dbo].[ResourceUpdate].[CreatedAt] >= @DateFrom)
  AND  (@DateTo     IS NULL OR [dbo].[ResourceUpdate].[CreatedAt] <= @DateTo)
ORDER BY [dbo].[ResourceUpdate].[CreatedAt] DESC;
END
GO

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/20/2026
    Summary: Retrieves the full detail of a single resource update by ID,
             including the linked ServiceList contact information for the
             "Go to this provider" and "Contact Provider" wireframe buttons.
             Used by CRS-SP-47 (View Detailed Resource Update Information).
    Last Updated By: Edward G. McKeown
    Last Updated: 03/20/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_resource_update_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_resource_update_by_id]
(
    @ResourceUpdateID [int]
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  [dbo].[ResourceUpdate].[ResourceUpdateID],
        [dbo].[ResourceUpdate].[ServiceListID],
        [dbo].[ServiceList].[ServiceName],
        [dbo].[ServiceList].[WebsiteLink],
        [dbo].[ServiceList].[Email],
        [dbo].[ServiceList].[Phone],
        [dbo].[ResourceUpdate].[UpdateTitle],
        [dbo].[ResourceUpdate].[UpdateBody],
        [dbo].[ResourceUpdate].[UpdateType],
        [dbo].[ResourceUpdate].[CreatedAt],
        [dbo].[ResourceUpdate].[Active]
FROM    [dbo].[ResourceUpdate]
JOIN    [dbo].[ServiceList]
        ON [dbo].[ResourceUpdate].[ServiceListID] = [dbo].[ServiceList].[ServiceListID]
WHERE   [dbo].[ResourceUpdate].[ResourceUpdateID] = @ResourceUpdateID;
END
GO

-- ============================================================================
-- CRS-SP-44: INSERT RESOURCE UPDATE
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/21/2026
    Summary: Inserts a new ResourceUpdate record linked to a ServiceList.
             CreatedAt defaults to GETDATE(). Active defaults to 1.
             Returns the new ResourceUpdateID via SCOPE_IDENTITY().
             Used by CRS-SP-44 (Create Resource Updates).
    Last Updated By: Edward G. McKeown
    Last Updated: 03/21/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_insert_resource_update ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_resource_update]
(
    @ServiceListID  [int],
    @UpdateTitle    [nvarchar](200),
    @UpdateBody     [nvarchar](max),
    @UpdateType     [nvarchar](50)
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[ResourceUpdate]
        ([ServiceListID], [UpdateTitle], [UpdateBody], [UpdateType])
    VALUES
        (@ServiceListID, @UpdateTitle, @UpdateBody, @UpdateType);

    SELECT SCOPE_IDENTITY() AS [NewResourceUpdateID];
END
GO

-- ============================================================================
-- CRS-SP-48: UPDATE RESOURCE UPDATE
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/21/2026
    Summary: Updates the editable fields of an existing ResourceUpdate record.
             Only UpdateTitle, UpdateBody, and UpdateType are modifiable —
             ServiceListID and CreatedAt are immutable after creation.
             Returns @@ROWCOUNT to confirm one row was updated.
             Used by CRS-SP-48 (Modify Resource Updates).
    Last Updated By: Edward G. McKeown
    Last Updated: 03/21/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_update_resource_update ***'
GO
CREATE PROCEDURE [dbo].[sp_update_resource_update]
(
    @ResourceUpdateID   [int],
    @UpdateTitle        [nvarchar](200),
    @UpdateBody         [nvarchar](max),
    @UpdateType         [nvarchar](50)
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE  [dbo].[ResourceUpdate]
    SET     [UpdateTitle] = @UpdateTitle,
            [UpdateBody]  = @UpdateBody,
            [UpdateType]  = @UpdateType
    WHERE   [ResourceUpdateID] = @ResourceUpdateID
      AND   [Active] = 1;

    RETURN @@ROWCOUNT;
END
GO

-- ============================================================================
-- CRS-SP-49: DEACTIVATE RESOURCE UPDATE
-- ============================================================================

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/21/2026
    Summary: Soft-deletes a ResourceUpdate by setting Active = 0.
             Record is preserved for audit purposes — no hard delete.
             Returns @@ROWCOUNT to confirm one row was deactivated.
             Used by CRS-SP-49 (Remove Resource Updates).
    Last Updated By: Edward G. McKeown
    Last Updated: 03/21/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_deactivate_resource_update ***'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_resource_update]
(
    @ResourceUpdateID [int]
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE  [dbo].[ResourceUpdate]
    SET     [Active] = 0
    WHERE   [ResourceUpdateID] = @ResourceUpdateID
      AND   [Active] = 1;

    RETURN @@ROWCOUNT;
END
GO

/*
    <summary>
    Creator: Edward G. McKeown
    Created: 03/21/2026
    Summary: Reactivates a deactivated ResourceUpdate by setting Active = 1.
             Mirrors sp_deactivate_resource_update. Returns @@ROWCOUNT.
             Used by CRS-SP-49 extension: Reactivate Resource Update.
    Last Updated By: Edward G. McKeown
    Last Updated: 03/21/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_reactivate_resource_update ***'
GO
CREATE PROCEDURE [dbo].[sp_reactivate_resource_update]
(
    @ResourceUpdateID [int]
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE  [dbo].[ResourceUpdate]
    SET     [Active] = 1
    WHERE   [ResourceUpdateID] = @ResourceUpdateID
      AND   [Active] = 0;

    RETURN @@ROWCOUNT;
END
GO


print '' print '*** End of Edward McKeown: Resource Create, Update, Delete Module ***'
GO

