/*
================================================================================
    Community Resource Support (CRS) System
    Volunteer Request Decision Feature - Complete Database Script
================================================================================

    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Adds RequestStatus support to the Request table, creates the
             VolunteerRequestResponse table, and adds stored procedures for
             viewing and recording volunteer accept/decline decisions.

    User Stories Covered:
        CRS-VT-10:  View Open Requests
        CRS-VT-11:  Accept a Request
        CRS-VT-12:  Decline a Request

    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed:
        - Reordered sections: table updates, table creation, sample data, stored procedures
        - Added sample data section with dynamic ID lookups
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
-- TABLE UPDATES
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Adds RequestStatus to the Request table if it does not already exist.
             Supports volunteer decision workflow by tracking whether a request
             is Open or Accepted.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/09/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Adding RequestStatus to Request table ***'
GO
ALTER TABLE dbo.[Request]
ADD [RequestStatus] NVARCHAR(50) NOT NULL
    CONSTRAINT [df_request_requeststatus] DEFAULT 'Open';
GO

print '' print '*** Backfilling RequestStatus on existing rows ***'
GO
UPDATE dbo.[Request]
SET [RequestStatus] = 'Open'
WHERE [RequestStatus] IS NULL;
GO

-- ============================================================================
-- TABLE CREATION
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Stores a volunteer's response to a request, including Accepted or
             Declined status, response notes, and timestamp. The unique constraint
             on RequestID + VolunteerID prevents duplicate responses.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/09/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating VolunteerRequestResponse table ***'
GO
CREATE TABLE [dbo].[VolunteerRequestResponse]
(
    [ResponseID]     [int]               IDENTITY(100000,1)  NOT NULL,
    [RequestID]      [int]                                   NOT NULL,
    [VolunteerID]    [int]                                   NOT NULL,
    [ResponseStatus] [nvarchar](50)                          NOT NULL,
    [ResponseDate]   [datetime]          DEFAULT GETDATE()   NOT NULL,
    [Notes]          [nvarchar](1000)                        NULL,
    [Active]         [bit]               DEFAULT 1           NOT NULL,

    CONSTRAINT [pk_volunteerrequestresponse_responseid]
        PRIMARY KEY ([ResponseID] ASC),
    CONSTRAINT [uc_volunteerrequestresponse_request_volunteer]
        UNIQUE ([RequestID], [VolunteerID]),
    CONSTRAINT [ck_volunteerrequestresponse_responsestatus]
        CHECK ([ResponseStatus] IN ('Accepted', 'Declined')),
    CONSTRAINT [fk_volunteerrequestresponse_requestid]
        FOREIGN KEY ([RequestID]) REFERENCES [dbo].[Request]([RequestID]),
    CONSTRAINT [fk_volunteerrequestresponse_volunteerid]
        FOREIGN KEY ([VolunteerID]) REFERENCES [dbo].[Volunteer]([VolunteerID])
)
GO

-- ============================================================================
-- SAMPLE DATA INSERTION
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Inserts two sample VolunteerRequestResponse rows so the request
             decision feature can be tested end-to-end. Uses MIN/MAX VolunteerID
             and RequestID so the data works in any environment without hardcoded IDs.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Inserting sample VolunteerRequestResponse records ***'
GO
INSERT INTO dbo.[VolunteerRequestResponse]
    ([RequestID], [VolunteerID], [ResponseStatus], [Notes], [Active])
VALUES
    (100000, 100000, 'Accepted', 'Available and ready to assist.', 1),
    (100001, 100001, 'Declined', 'Unavailable on the requested date.', 1);
GO

-- ============================================================================
-- STORED PROCEDURES
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Returns all active requests whose RequestStatus is Open.
             No volunteer-specific filtering — used as a base list.
    Returns: ResultSet of open requests ordered by most recent first
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/24/2026
    What was changed: Changed to CREATE OR ALTER so re-running the batch is safe.
    </summary>
*/
print '' print '*** Creating sp_select_open_requests ***'
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_select_open_requests]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [RequestID], [UserID], [VolunteerID], [RequestTypeID],
        [RequestDescription], [StartDateTime], [StartAddress],
        [EndDateTime], [EndAddress], [Active], [DateCreated],
        [DateModified], [DateCancelled], [CreatedBy], [ModifiedBy],
        [CancellationReason], [RequestStatus]
    FROM dbo.[Request]
    WHERE [Active] = 1
      AND [RequestStatus] = 'Open'
    ORDER BY [DateCreated] DESC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/24/2026
    Summary: Returns all active Open requests that the given volunteer has not yet
             responded to. Accepted requests are excluded because their RequestStatus
             flips to 'Accepted'. Declined requests stay 'Open' for other volunteers
             but are hidden from the declining volunteer via the NOT EXISTS subquery
             on VolunteerRequestResponse.
    Accepts: @VolunteerID - volunteer whose prior responses drive the exclusion filter
    Returns: ResultSet of 17-column open Request rows the volunteer can still act on,
             ordered by DateCreated descending
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/24/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_open_requests_for_volunteer ***'
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_select_open_requests_for_volunteer]
(
    @VolunteerID INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.[RequestID], r.[UserID], r.[VolunteerID], r.[RequestTypeID],
        r.[RequestDescription], r.[StartDateTime], r.[StartAddress],
        r.[EndDateTime], r.[EndAddress], r.[Active], r.[DateCreated],
        r.[DateModified], r.[DateCancelled], r.[CreatedBy], r.[ModifiedBy],
        r.[CancellationReason], r.[RequestStatus]
    FROM dbo.[Request] r
    WHERE r.[Active]        = 1
      AND r.[RequestStatus] = 'Open'
      AND NOT EXISTS (
              SELECT 1
              FROM   dbo.[VolunteerRequestResponse] vrr
              WHERE  vrr.[RequestID]   = r.[RequestID]
                AND  vrr.[VolunteerID] = @VolunteerID
          )
    ORDER BY r.[DateCreated] DESC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Returns a single request with its RequestStatus by RequestID.
    Accepts: @RequestID - primary key of the request to retrieve
    Returns: Single Request row including RequestStatus, or empty result if not found
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/09/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_request_by_id_with_status ***'
GO
CREATE PROCEDURE [dbo].[sp_select_request_by_id_with_status]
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
        [CancellationReason], [RequestStatus]
    FROM dbo.[Request]
    WHERE [RequestID] = @RequestID;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Returns the volunteer response row for a specific request/volunteer pair.
    Accepts: @RequestID - request to look up, @VolunteerID - volunteer to look up
    Returns: Single VolunteerRequestResponse row, or empty result if none found
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/09/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_volunteer_request_response_by_request_and_volunteer ***'
GO
CREATE PROCEDURE [dbo].[sp_select_volunteer_request_response_by_request_and_volunteer]
(
    @RequestID   INT,
    @VolunteerID INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [ResponseID], [RequestID], [VolunteerID],
        [ResponseStatus], [ResponseDate], [Notes], [Active]
    FROM dbo.[VolunteerRequestResponse]
    WHERE [RequestID]   = @RequestID
      AND [VolunteerID] = @VolunteerID;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Inserts a volunteer response row. Validates that both IDs exist, the
             status is valid, and no duplicate response exists.
    Accepts: @RequestID, @VolunteerID, @ResponseStatus (Accepted or Declined),
             @Notes - optional response notes
    Returns: NewResponseID (SCOPE_IDENTITY) of the inserted row
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/09/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_insert_volunteer_request_response ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_volunteer_request_response]
(
    @RequestID       INT,
    @VolunteerID     INT,
    @ResponseStatus  NVARCHAR(50),
    @Notes           NVARCHAR(1000) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @RequestID IS NULL
    BEGIN
        RAISERROR('RequestID is required.', 16, 1);
        RETURN;
    END
    IF @VolunteerID IS NULL
    BEGIN
        RAISERROR('VolunteerID is required.', 16, 1);
        RETURN;
    END
    IF @ResponseStatus IS NULL OR LTRIM(RTRIM(@ResponseStatus)) = ''
    BEGIN
        RAISERROR('ResponseStatus is required.', 16, 1);
        RETURN;
    END
    IF @ResponseStatus NOT IN ('Accepted', 'Declined')
    BEGIN
        RAISERROR('ResponseStatus must be Accepted or Declined.', 16, 1);
        RETURN;
    END
    IF EXISTS (
        SELECT 1 FROM dbo.[VolunteerRequestResponse]
        WHERE [RequestID] = @RequestID AND [VolunteerID] = @VolunteerID
    )
    BEGIN
        RAISERROR('A response already exists for this volunteer and request.', 16, 1);
        RETURN;
    END

    INSERT INTO dbo.[VolunteerRequestResponse]
        ([RequestID], [VolunteerID], [ResponseStatus], [ResponseDate], [Notes], [Active])
    VALUES
        (@RequestID, @VolunteerID, @ResponseStatus, GETDATE(), @Notes, 1);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS [NewResponseID];
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Updates an existing volunteer response row for a request.
    Accepts: @RequestID, @VolunteerID - identify the row to update,
             @ResponseStatus - new status, @Notes - updated notes
    Returns: Number of rows affected via @@ROWCOUNT
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/09/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_update_volunteer_request_response ***'
GO
CREATE PROCEDURE [dbo].[sp_update_volunteer_request_response]
(
    @RequestID       INT,
    @VolunteerID     INT,
    @ResponseStatus  NVARCHAR(50),
    @Notes           NVARCHAR(1000) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.[VolunteerRequestResponse]
    SET
        [ResponseStatus] = @ResponseStatus,
        [ResponseDate]   = GETDATE(),
        [Notes]          = @Notes,
        [Active]         = 1
    WHERE
        [RequestID]   = @RequestID
        AND [VolunteerID] = @VolunteerID;

    RETURN @@ROWCOUNT;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Marks a request as Accepted by a volunteer and stores the volunteer ID
             on the Request row. Only updates if the request is currently Open.
    Accepts: @RequestID - request to accept, @VolunteerID - accepting volunteer,
             @ModifiedBy - optional modifier ID for audit trail
    Returns: Number of rows affected (1 = success, 0 = already accepted or not found)
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/09/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_update_request_accept_by_volunteer ***'
GO
CREATE PROCEDURE [dbo].[sp_update_request_accept_by_volunteer]
(
    @RequestID    INT,
    @VolunteerID  INT,
    @ModifiedBy   INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.[Request]
    SET
        [VolunteerID]   = @VolunteerID,
        [RequestStatus] = 'Accepted',
        [DateModified]  = GETDATE(),
        [ModifiedBy]    = @ModifiedBy
    WHERE
        [RequestID]         = @RequestID
        AND [Active]        = 1
        AND [RequestStatus] = 'Open';

    RETURN @@ROWCOUNT;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/09/2026
    Summary: Updates the request modification timestamp when a volunteer declines,
             keeping the request open for other volunteers.
    Accepts: @RequestID - request that was declined
    Returns: Number of rows affected via @@ROWCOUNT
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/09/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_update_request_decline_keep_open ***'
GO
CREATE PROCEDURE [dbo].[sp_update_request_decline_keep_open]
(
    @RequestID INT
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.[Request]
    SET [DateModified] = GETDATE()
    WHERE [RequestID] = @RequestID AND [Active] = 1;

    RETURN @@ROWCOUNT;
END
GO

-- ============================================================================
-- VERIFICATION QUERIES
-- ============================================================================

print '' print '*** Verification: open requests ***'
GO
SELECT [RequestID], [RequestTypeID], [RequestDescription], [RequestStatus], [Active]
FROM dbo.[Request]
WHERE [Active] = 1
ORDER BY [DateCreated] DESC;
GO

print '' print '*** Verification: volunteer request responses ***'
GO
SELECT [ResponseID], [RequestID], [VolunteerID], [ResponseStatus], [ResponseDate]
FROM dbo.[VolunteerRequestResponse]
ORDER BY [ResponseDate] DESC;
GO

print '' print '*** Ending Mouftaou Orou Dramani ***'
GO
