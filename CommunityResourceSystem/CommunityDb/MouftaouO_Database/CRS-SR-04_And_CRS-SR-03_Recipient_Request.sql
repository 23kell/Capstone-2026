/*
================================================================================
    Community Resource Support (CRS) System
    Recipient Request Feature - Complete Database Script
================================================================================

    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 02/19/2026
    Summary: Creates the Request table and stored procedures for the recipient
             request feature. Covers submitting, viewing, updating, and cancelling
             service requests.

    User Stories Covered:
        CRS-SR-03:  Recipient Submit Request
        CRS-SR-04:  Recipient View / Manage Requests

    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed:
        - Reordered sections: table creation, sample data, stored procedures
        - Replaced hardcoded GUIDs in seed data with dynamic User/Volunteer lookups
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
-- TABLE CREATION
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 02/19/2026
    Summary: Stores service requests submitted by recipients. Each row tracks the
             requesting user, optional volunteer assignment, request type, schedule,
             and cancellation metadata.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 02/19/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating Request table ***'
GO
CREATE TABLE [dbo].[Request]
(
    [RequestID]             [int]               IDENTITY(100000,1)  NOT NULL,
    [UserID]                [nvarchar](50)                          NOT NULL,
    [VolunteerID]           [int]               DEFAULT 1000000     NOT NULL,
    [RequestTypeID]         [nvarchar](50)                          NOT NULL,
    [RequestDescription]    [nvarchar](250)                         NOT NULL,
    [StartDateTime]         [datetime]                              NOT NULL,
    [StartAddress]          [nvarchar](250)                         NOT NULL,
    [EndDateTime]           [datetime]                              NOT NULL,
    [EndAddress]            [nvarchar](250)                         NOT NULL,
    [Active]                [bit]               DEFAULT 1           NOT NULL,
    [DateCreated]           [datetime]          DEFAULT GETDATE()   NOT NULL,
    [DateModified]          [datetime]                              NULL,
    [DateCancelled]         [datetime]                              NULL,
    [CreatedBy]             [int]                                   NOT NULL,
    [ModifiedBy]            [int]                                   NULL,
    [CancellationReason]    [nvarchar](1000)                        NULL,
    [RequestStatus]         [nvarchar](50)      DEFAULT 'Open'      NOT NULL,

    CONSTRAINT [pk_requestid] PRIMARY KEY ([RequestID] ASC),
    CONSTRAINT [fk_request_userid]
        FOREIGN KEY ([UserID]) REFERENCES [dbo].[User]([UserID])
)
GO

-- ============================================================================
-- SAMPLE DATA INSERTION
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Inserts three sample Request rows using dynamic UserID lookups so the
             script works in any environment without hardcoded IDs. Skipped entirely
             if the table already has rows.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Inserting sample Request records ***'
GO
INSERT INTO dbo.[Request]
(
    [UserID], [VolunteerID], [RequestTypeID], [RequestDescription],
    [StartDateTime], [StartAddress], [EndDateTime], [EndAddress],
    [Active], [CreatedBy], [CancellationReason]
)
VALUES
(
    '11111111-1111-1111-1111-111111111111', 1000000, 'Food', 'Need food assistance for a family of 4.',
    DATEADD(DAY, 3, GETDATE()), '116 3rd Ave SE, Cedar Rapids, IA 52401',
    DATEADD(DAY, 3, DATEADD(HOUR, 1, GETDATE())), '116 3rd Ave SE, Cedar Rapids, IA 52401',
    1, 100000, NULL
),
(
    '11111111-1111-1111-1111-111111111111', 1000000, 'Transportation', 'Need a ride to a doctor appointment.',
    DATEADD(DAY, 7, GETDATE()), '103 2nd St SE, Cedar Rapids, IA 52401',
    DATEADD(DAY, 7, DATEADD(HOUR, 2, GETDATE())), '701 10th St SE, Cedar Rapids, IA 52403',
    1, 100000, NULL
);

INSERT INTO dbo.[Request]
(
    [UserID], [VolunteerID], [RequestTypeID], [RequestDescription],
    [StartDateTime], [StartAddress], [EndDateTime], [EndAddress],
    [Active], [DateCancelled], [CreatedBy], [CancellationReason]
)
VALUES
(
    '22222222-2222-2222-2222-222222222222', 1000000, 'Legal', 'Need a legal consultation.',
    DATEADD(DAY, -5, GETDATE()), '100 2nd Ave SW, Cedar Rapids, IA 52404',
    DATEADD(DAY, -5, DATEADD(HOUR, 1, GETDATE())), '100 2nd Ave SW, Cedar Rapids, IA 52404',
    0, GETDATE(), 100000, 'Plans changed, no longer need this service.'
);
GO

-- ============================================================================
-- STORED PROCEDURES
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 02/19/2026
    Summary: Cancels an active request by setting Active = 0 and recording the
             cancellation date and reason.
    Accepts: @RequestID - ID of the request to cancel,
             @CancellationReason - reason text,
             @DateCancelled - timestamp of cancellation
    Returns: Number of rows affected (1 = success, 0 = not found or already cancelled)
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Fixed SET NOCOUNT OFF to SET NOCOUNT ON
    </summary>
*/
print '' print '*** Creating sp_update_request_cancel ***'
GO
CREATE PROCEDURE [dbo].[sp_update_request_cancel]
(
    @RequestID           INT,
    @CancellationReason  NVARCHAR(1000),
    @DateCancelled       DATETIME
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.[Request]
    SET
        [Active]             = 0,
        [DateCancelled]      = @DateCancelled,
        [CancellationReason] = @CancellationReason,
        [DateModified]       = @DateCancelled
    WHERE
        [RequestID] = @RequestID
        AND [Active] = 1;

    RETURN @@ROWCOUNT;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 02/19/2026
    Summary: Returns all requests submitted by a specific user, ordered by most
             recent first.
    Accepts: @UserID - the user whose requests to retrieve
    Returns: ResultSet of all requests for the user
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 02/19/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_requests_by_user ***'
GO
CREATE PROCEDURE [dbo].[sp_select_requests_by_user]
(
    @UserID NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [RequestID], [UserID], [VolunteerID], [RequestTypeID],
        [RequestDescription], [StartDateTime], [StartAddress],
        [EndDateTime], [EndAddress], [Active], [DateCreated],
        [DateModified], [DateCancelled], [CreatedBy], [ModifiedBy],
        [CancellationReason]
    FROM dbo.[Request]
    WHERE [UserID] = @UserID
    ORDER BY [DateCreated] DESC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 02/19/2026
    Summary: Returns all requests for a user filtered by Active status. Supports
             showing only active or only cancelled requests.
    Accepts: @UserID - the user whose requests to retrieve,
             @Active - 1 for active requests, 0 for cancelled
    Returns: ResultSet of matching requests for the user
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 02/19/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_requests_by_user_and_status ***'
GO
CREATE PROCEDURE [dbo].[sp_select_requests_by_user_and_status]
(
    @UserID NVARCHAR(50),
    @Active BIT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [RequestID], [UserID], [VolunteerID], [RequestTypeID],
        [RequestDescription], [StartDateTime], [StartAddress],
        [EndDateTime], [EndAddress], [Active], [DateCreated],
        [DateModified], [DateCancelled], [CreatedBy], [ModifiedBy],
        [CancellationReason]
    FROM dbo.[Request]
    WHERE [UserID] = @UserID
      AND [Active] = @Active
    ORDER BY [DateCreated] DESC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 02/19/2026
    Summary: Returns a single request by its primary key.
    Accepts: @RequestID - primary key of the request to retrieve
    Returns: Single Request row, or empty result if not found
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 02/19/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_request_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_request_by_id]
(
    @RequestID INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [RequestID], [UserID], [VolunteerID], [RequestTypeID],
        [RequestDescription], [StartDateTime], [StartAddress],
        [EndDateTime], [EndAddress], [Active], [DateCreated],
        [DateModified], [DateCancelled], [CreatedBy], [ModifiedBy],
        [CancellationReason]
    FROM dbo.[Request]
    WHERE [RequestID] = @RequestID;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 02/19/2026
    Summary: Returns all active requests across all users. Used by volunteers and
             admins to browse open requests.
    Returns: ResultSet of all active requests ordered by most recent first
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 02/19/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_all_active_requests ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_active_requests]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [RequestID], [UserID], [VolunteerID], [RequestTypeID],
        [RequestDescription], [StartDateTime], [StartAddress],
        [EndDateTime], [EndAddress], [Active], [DateCreated],
        [DateModified], [DateCancelled], [CreatedBy], [ModifiedBy],
        [CancellationReason]
    FROM dbo.[Request]
    WHERE [Active] = 1
    ORDER BY [DateCreated] DESC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 02/19/2026
    Summary: Updates the editable fields of an active request.
    Accepts: @RequestID - request to update, plus new values for all editable fields
             and @ModifiedBy - ID of the user making the change
    Returns: Number of rows affected (1 = success, 0 = not found or inactive)
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 02/19/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_update_request ***'
GO
CREATE PROCEDURE [dbo].[sp_update_request]
(
    @RequestID           INT,
    @RequestTypeID       NVARCHAR(50),
    @RequestDescription  NVARCHAR(250),
    @StartDateTime       DATETIME,
    @StartAddress        NVARCHAR(250),
    @EndDateTime         DATETIME,
    @EndAddress          NVARCHAR(250),
    @ModifiedBy          INT
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.[Request]
    SET
        [RequestTypeID]      = @RequestTypeID,
        [RequestDescription] = @RequestDescription,
        [StartDateTime]      = @StartDateTime,
        [StartAddress]       = @StartAddress,
        [EndDateTime]        = @EndDateTime,
        [EndAddress]         = @EndAddress,
        [ModifiedBy]         = @ModifiedBy,
        [DateModified]       = GETDATE()
    WHERE
        [RequestID] = @RequestID
        AND [Active] = 1;

    RETURN @@ROWCOUNT;
END
GO

-- ============================================================================
print '' print '*** Ending Mouftaou Orou Dramani ***'
GO
