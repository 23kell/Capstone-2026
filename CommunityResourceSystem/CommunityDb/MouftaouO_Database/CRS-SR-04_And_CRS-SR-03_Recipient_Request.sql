/*
<Summary>
Creator: Mouftaou Orou Dramani
Created: 02/19/2026
Summary: Recipient Requests feature - Request table + stored procedures
Last Updated By: Cameron Bredberg
Last Updated: 04/23/2026
What Was Changed: Updated printed messages to coding standards, 
	added summaries to tables and stored procedures
</Summary>
*/

print '' PRINT '*** Begin Mouftaou file CRS-SR-04_And_CRS-SR-03_Recipient_Request  ***'
GO
print '' PRINT '*** Using communityDb ***'
GO
USE [communityDb]
GO

/* ---------------- Table ---------------- */

/*
<Summary>
Creator: Mouftaou Orou Dramani
Created: 02/19/2026
Summary: Creates Request table
</Summary>
*/
IF OBJECT_ID('dbo.[Request]', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Request]
    (
        [RequestID]             [INT] IDENTITY(100000,1)     NOT NULL,
        [UserID]                [NVARCHAR](50)               NOT NULL,
        [VolunteerID]           [INT]                        NOT NULL DEFAULT 1000000,
        [RequestTypeID]         [NVARCHAR](50)               NOT NULL,
        [RequestDescription]    [NVARCHAR](250)              NOT NULL,
        [StartDateTime]         [DATETIME]                   NOT NULL,
        [StartAddress]          [NVARCHAR](250)              NOT NULL,
        [EndDateTime]           [DATETIME]                   NOT NULL,
        [EndAddress]            [NVARCHAR](250)              NOT NULL,
        [Active]                [BIT]                        NOT NULL DEFAULT 1,
        [DateCreated]           [DATETIME]                   NOT NULL DEFAULT GETDATE(),
        [DateModified]          [DATETIME]                   NULL,
        [DateCancelled]         [DATETIME]                   NULL,
        [CreatedBy]             [INT]                        NOT NULL,
        [ModifiedBy]            [INT ]                       NULL,
        [CancellationReason]    [NVARCHAR](1000)             NULL,

        CONSTRAINT [pk_requestid] PRIMARY KEY ([RequestID] ASC),
        CONSTRAINT [fk_request_userid]
            FOREIGN KEY ([UserID]) REFERENCES [dbo].[User]([UserID])
    );
END
GO

/* ---------------- Stored Procedures ---------------- */

/*
<Summary>
Creator: Mouftaou Orou Dramani
Created: 02/19/2026
Summary: Creates procedure sp_update_request_cancel
</Summary>
*/
print '' PRINT '*** Creating Request table (if missing) ***'
PRINT '*** Creating sp_update_request_cancel ***'
GO

GO
CREATE PROCEDURE dbo.sp_update_request_cancel
(
    @RequestID           INT,
    @CancellationReason  NVARCHAR(1000),
    @DateCancelled       DATETIME
)
AS
BEGIN
    
    SET NOCOUNT OFF;

    UPDATE dbo.[Request]
    SET
        [Active] = 0,
        [DateCancelled] = @DateCancelled,
        [CancellationReason] = @CancellationReason,
        [DateModified] = @DateCancelled
    WHERE
        [RequestID] = @RequestID
        AND [Active] = 1;
	RETURN @@ROWCOUNT
END
GO

/*
<Summary>
Creator: Mouftaou Orou Dramani
Created: 02/19/2026
Summary: Creates procedure to return all requests for a single user
</Summary>
*/
print '' PRINT '*** Creating sp_select_requests_by_user ***'
GO

GO
CREATE PROCEDURE dbo.sp_select_requests_by_user
(
    @UserID NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [RequestID],
        [UserID],
        [VolunteerID],
        [RequestTypeID],
        [RequestDescription],
        [StartDateTime],
        [StartAddress],
        [EndDateTime],
        [EndAddress],
        [Active],
        [DateCreated],
        [DateModified],
        [DateCancelled],
        [CreatedBy],
        [ModifiedBy],
        [CancellationReason]
    FROM dbo.[Request]
    WHERE [UserID] = @UserID
    ORDER BY [DateCreated] DESC;
END
GO


/*
<Summary>
Creator: Mouftaou Orou Dramani
Created: 02/19/2026
Summary: Creates procedure to select requests by user and status
</Summary>
*/
print '' PRINT '*** Creating sp_select_requests_by_user_and_status ***'
GO
CREATE PROCEDURE dbo.sp_select_requests_by_user_and_status
(
    @UserID NVARCHAR(50),
    @Active BIT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [RequestID],
        [UserID],
        [VolunteerID],
        [RequestTypeID],
        [RequestDescription],
        [StartDateTime],
        [StartAddress],
        [EndDateTime],
        [EndAddress],
        [Active],
        [DateCreated],
        [DateModified],
        [DateCancelled],
        [CreatedBy],
        [ModifiedBy],
        [CancellationReason]
    FROM dbo.[Request]
    WHERE [UserID] = @UserID
      AND [Active] = @Active
    ORDER BY [DateCreated] DESC;
END
GO


/*
<Summary>
Creator: Mouftaou Orou Dramani
Created: 02/19/2026
Summary: Creates procedure to return a single request by its ID
</Summary>
*/
print '' PRINT '*** Creating sp_select_request_by_id ***'
GO

CREATE PROCEDURE dbo.sp_select_request_by_id
(
    @RequestID INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [RequestID],
        [UserID],
        [VolunteerID],
        [RequestTypeID],
        [RequestDescription],
        [StartDateTime],
        [StartAddress],
        [EndDateTime],
        [EndAddress],
        [Active],
        [DateCreated],
        [DateModified],
        [DateCancelled],
        [CreatedBy],
        [ModifiedBy],
        [CancellationReason]
    FROM dbo.[Request]
    WHERE [RequestID] = @RequestID;
END
GO


/*
<Summary>
Creator: Mouftaou Orou Dramani
Created: 02/19/2026
Summary: Creates procedure that returns all active requests
</Summary>
*/
print '' PRINT '*** Creating sp_select_all_active_requests ***'
GO

CREATE PROCEDURE dbo.sp_select_all_active_requests
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [RequestID],
        [UserID],
        [VolunteerID],
        [RequestTypeID],
        [RequestDescription],
        [StartDateTime],
        [StartAddress],
        [EndDateTime],
        [EndAddress],
        [Active],
        [DateCreated],
        [DateModified],
        [DateCancelled],
        [CreatedBy],
        [ModifiedBy],
        [CancellationReason]
    FROM dbo.[Request]
    WHERE [Active] = 1
    ORDER BY [DateCreated] DESC;
END
GO


/*
<Summary>
Creator: Mouftaou Orou Dramani
Created: 02/19/2026
Summary: Inserts dample data into the Request tables
</Summary>
*/
print '' PRINT '*** Seeding Request rows (only if empty) ***'
GO
IF NOT EXISTS (SELECT 1 FROM dbo.[Request])
BEGIN
    INSERT INTO dbo.[Request]
    (
        [UserID],
        [VolunteerID],
        [RequestTypeID],
        [RequestDescription],
        [StartDateTime],
        [StartAddress],
        [EndDateTime],
        [EndAddress],
        [Active],
        [CreatedBy],
        [CancellationReason]
    )
    VALUES
    ('11111111-1111-1111-1111-111111111111', 1000001, 'Food', 'Need food assistance for family of 4',
     '2026-02-07 10:00:00', '116 3rd Ave SE, Cedar Rapids, IA 52401',
     '2026-02-07 11:00:00', '116 3rd Ave SE, Cedar Rapids, IA 52401',
     1, 1000001, NULL),

    ('11111111-1111-1111-1111-111111111111', 1000002, 'Transportation', 'Need ride to doctor appointment',
     '2026-02-10 14:00:00', '103 2nd St SE, Cedar Rapids, IA 52401',
     '2026-02-10 16:00:00', '701 10th St SE, Cedar Rapids, IA 52403',
     1, 1000001, NULL),

    ('22222222-2222-2222-2222-222222222222', 1000006, 'Legal', 'Need legal consultation',
     '2026-02-20 13:00:00', '100 2nd Ave SW, Cedar Rapids, IA 52404',
     '2026-02-20 14:00:00', '100 2nd Ave SW, Cedar Rapids, IA 52404',
     0, 1000001, 'Plans changed, no longer need this service.');
END
GO

/* =========================================================
   CREATE REQUEST
   ========================================================= */
   
/*
<Summary>
Creator: Mouftaou Orou Dramani
Created: 02/19/2026
Summary: Creates procedure to insert a new request
</Summary>
*/
print '' PRINT '*** Creating sp_insert_request ***'
GO

CREATE PROCEDURE dbo.sp_insert_request
(
    @UserID              NVARCHAR(50),
    @VolunteerID         INT = 1000000,
    @RequestTypeID       NVARCHAR(50),
    @RequestDescription  NVARCHAR(250),
    @StartDateTime       DATETIME,
    @StartAddress        NVARCHAR(250),
    @EndDateTime         DATETIME,
    @EndAddress          NVARCHAR(250),
    @CreatedBy           INT
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.[Request]
    (
        [UserID], [VolunteerID], [RequestTypeID], [RequestDescription],
        [StartDateTime], [StartAddress],
        [EndDateTime], [EndAddress],
        [Active], [CreatedBy]
    )
    VALUES
    (
        @UserID, @VolunteerID, @RequestTypeID, @RequestDescription,
        @StartDateTime, @StartAddress,
        @EndDateTime, @EndAddress,
        1, @CreatedBy
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewRequestID;
END
GO


/*
<Summary>
Creator: Mouftaou Orou Dramani
Created: 02/19/2026
Summary: Creates procedure to update an existing request
</Summary>
*/
print '' PRINT '*** Creating sp_update_request ***'
GO

CREATE PROCEDURE dbo.sp_update_request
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
        [RequestTypeID] = @RequestTypeID,
        [RequestDescription] = @RequestDescription,
        [StartDateTime] = @StartDateTime,
        [StartAddress] = @StartAddress,
        [EndDateTime] = @EndDateTime,
        [EndAddress] = @EndAddress,
        [ModifiedBy] = @ModifiedBy,
        [DateModified] = GETDATE()
    WHERE
        [RequestID] = @RequestID
        AND [Active] = 1;

    RETURN @@ROWCOUNT;
END
GO

print '' PRINT '*** End Mouftaou file CRS-SR-04_And_CRS-SR-03_Recipient_Request  ***'
GO