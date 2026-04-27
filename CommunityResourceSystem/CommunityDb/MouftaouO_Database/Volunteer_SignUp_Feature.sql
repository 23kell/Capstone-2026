/*
================================================================================
    Community Resource Support (CRS) System
    Volunteer Sign Up Feature - Complete Database Script
================================================================================

    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Creates Task, VolunteerTask, and RequestSignUp tables plus stored
             procedures for volunteer sign-up operations. Assumes the shared
             Volunteer table already exists.

    User Stories Covered:
        CRS-VT-01:  View Volunteer Tasks
        CRS-VT-02:  Sign Up for a Task
        CRS-VT-03:  View Sign-Up Status

    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed:
        - Reordered sections: table creation, sample data, stored procedures
        - Updated all task SELECT procedures to return all 15 columns so the
          C# TaskAccessor.MapOpportunity() ordinal map is satisfied
        - Updated seed Task rows to use future dates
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
    Created: 03/04/2026
    Summary: Stores volunteer task opportunities available for sign-up. Includes
             TaskType, Difficulty, and PhysicalRequirements columns needed by
             the new volunteer task features.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/04/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating Task table ***'
GO
CREATE TABLE [dbo].[Task]
(
    [TaskID]            [int]               IDENTITY(100000,1)  NOT NULL,
    [GroupID]           [int]                                   NOT NULL,
    [TaskDescription]   [nvarchar](1000)                        NOT NULL,
    [Address]           [nvarchar](500)                         NOT NULL,
    [Phone]             [nvarchar](11)                          NULL,
    [Email]             [nvarchar](100)                         NULL,
    [PostedDate]        [datetime]          DEFAULT GETDATE()   NOT NULL,
    [TaskDate]          [datetime]                              NULL,
    [ExpectationBefore] [nvarchar](1000)                        NULL,
    [ExpectationDuring] [nvarchar](1000)                        NULL,
    [ExpectationAfter]  [nvarchar](1000)                        NULL,
    [TaskStatus]            [nvarchar](50)                          NOT NULL,
    [TaskType]              [nvarchar](100)     DEFAULT 'General'   NOT NULL,
    [Difficulty]            [nvarchar](50)      DEFAULT 'Moderate'  NOT NULL,
    [PhysicalRequirements]  [nvarchar](1000)                        NULL,

    CONSTRAINT [pk_taskid]
        PRIMARY KEY ([TaskID] ASC),
    CONSTRAINT [fk_task_groupid]
        FOREIGN KEY ([GroupID]) REFERENCES [dbo].[Group]([GroupID])
)
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Links a user to a specific task, tracking skill, hours, and recurrence
             information for assigned volunteer work.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/04/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating VolunteerTask table ***'
GO
CREATE TABLE [dbo].[VolunteerTask]
(
    [VolunteerTaskID]   [int]               IDENTITY(100000,1)  NOT NULL,
    [UserID]            [nvarchar](50)                          NOT NULL,
    [TaskID]            [int]                                   NOT NULL,
    [TaskName]          [nvarchar](200)                         NOT NULL,
    [TaskDescription]   [nvarchar](200)                         NOT NULL,
    [SkillRequired]     [nvarchar](200)                         NOT NULL,
    [EstimatedHours]    [decimal](4,2)                          NOT NULL,
    [IsRecurring]       [bit]               DEFAULT 0           NOT NULL,
    [CreatedDate]       [datetime]          DEFAULT GETDATE()   NOT NULL,
    [LastUpdated]       [datetime]          DEFAULT GETDATE()   NOT NULL,

    CONSTRAINT [pk_volunteertaskid]
        PRIMARY KEY ([VolunteerTaskID] ASC),
    CONSTRAINT [fk_volunteertask_userid]
        FOREIGN KEY ([UserID]) REFERENCES [dbo].[User]([UserID]) ON UPDATE CASCADE,
    CONSTRAINT [fk_volunteertask_taskid]
        FOREIGN KEY ([TaskID]) REFERENCES [dbo].[Task]([TaskID]) ON UPDATE CASCADE
)
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Records a volunteer's request to be assigned to a task. Status tracks
             the approval workflow: Pending, Approved, Cancelled.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/04/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating RequestSignUp table ***'
GO
CREATE TABLE [dbo].[RequestSignUp]
(
    [SignUpID]      [int]               IDENTITY(100000,1)  NOT NULL,
    [VolunteerID]   [int]                                   NOT NULL,
    [TaskID]        [int]                                   NOT NULL,
    [SignUpStatus]  [nvarchar](50)      DEFAULT 'Pending'   NOT NULL,
    [Active]        [bit]               DEFAULT 1           NOT NULL,
    [DateCreated]   [datetime]          DEFAULT GETDATE()   NOT NULL,
    [DateModified]  [datetime]                              NULL,
    [ApprovedBy]    [nvarchar](50)                          NULL,
    [ApprovedDate]  [datetime]                              NULL,

    CONSTRAINT [pk_requestsignup_signupid]
        PRIMARY KEY ([SignUpID] ASC),
    CONSTRAINT [uc_requestsignup_volunteer_task]
        UNIQUE ([VolunteerID], [TaskID]),
    CONSTRAINT [fk_requestsignup_volunteerid]
        FOREIGN KEY ([VolunteerID]) REFERENCES [dbo].[Volunteer]([VolunteerID]),
    CONSTRAINT [fk_requestsignup_taskid]
        FOREIGN KEY ([TaskID]) REFERENCES [dbo].[Task]([TaskID])
)
GO

-- ============================================================================
-- SAMPLE DATA INSERTION
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Seeds two Volunteer rows for testing the sign-up and request features.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Replaced dynamic INSERT-SELECT with direct INSERT VALUES
    </summary>
*/
print '' print '*** Inserting sample Volunteer records ***'
GO
INSERT INTO dbo.[Volunteer]
(
    [UserID], [GroupID], [Description], [Active], [StatusID],
    [Website], [WillingnessDescription], [RequestsCompleted],
    [RequestsInProgress], [AvgRequestTime], [SignedUp],
    [ReviewAvg], [VolunteerHourTrack], [VolunteerHours]
)
VALUES
(
    '55555555-5555-5555-5555-555555555555', 100000, 'Community volunteer profile', 1, 'InProgress',
    '', 'Open to volunteer opportunities', 0, 0, '', GETDATE(), '', 1, 0
),
(
    '66666666-6666-6666-6666-666666666666', 100000, 'Community volunteer profile', 1, 'InProgress',
    '', 'Open to volunteer opportunities', 0, 0, '', GETDATE(), '', 1, 0
);
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Seeds two Task rows with future dates. TaskType, Difficulty, and
             PhysicalRequirements default to 'General', 'Moderate', and NULL
             and are updated by Task_New_Features_SeedData.sql.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Added future dates
    </summary>
*/
print '' print '*** Inserting sample Task records ***'
GO
INSERT INTO dbo.[Task]
(
    [GroupID], [TaskDescription], [Address], [Phone], [Email], [TaskDate],
    [ExpectationBefore], [ExpectationDuring], [ExpectationAfter], [TaskStatus]
)
VALUES
(
    100000,
    'Help organize and distribute food boxes for families in need.',
    '1234 Main St, Cedar Rapids, IA 52401', '3195550101', 'maria@crfoodpantry.org',
    DATEADD(DAY, 7, GETDATE()),
    'Arrive 15 minutes early and check in with the coordinator.',
    'Assist with sorting and distribution of food packages.',
    'Help clean the station and report completed work.',
    'Active'
),
(
    100001,
    'Support intake and greeting for community legal clinic visitors.',
    '789 Court Ave, Cedar Rapids, IA 52402', '3195550202', 'john@legalcenter.org',
    DATEADD(DAY, 14, GETDATE()),
    'Review the visitor list and front desk instructions.',
    'Greet visitors and guide them to the waiting area.',
    'Return visitor materials and update the coordinator.',
    'Active'
);
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Seeds VolunteerTask rows linking users to the seeded tasks.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/04/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Inserting sample VolunteerTask records ***'
GO
INSERT INTO dbo.[VolunteerTask]
    ([UserID], [TaskID], [TaskName], [TaskDescription], [SkillRequired], [EstimatedHours], [IsRecurring])
VALUES
    ('55555555-5555-5555-5555-555555555555', 100000, 'Food Distribution Support',
     'Assist food pantry staff with preparing and distributing supplies.', 'Organization', 2.50, 0),
    ('66666666-6666-6666-6666-666666666666', 100001, 'Front Desk Volunteer',
     'Assist with front desk support and welcoming visitors.', 'Communication', 3.00, 0);
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Seeds two RequestSignUp rows — one Pending and one Approved.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/04/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Inserting sample RequestSignUp records ***'
GO
INSERT INTO dbo.[RequestSignUp] ([VolunteerID], [TaskID], [SignUpStatus], [Active], [ApprovedBy], [ApprovedDate])
VALUES
    (100001, 100000, 'Pending',  1, NULL,                                      NULL),
    (100002, 100001, 'Approved', 1, '66666666-6666-6666-6666-666666666666', GETDATE());
GO

-- ============================================================================
-- STORED PROCEDURES
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Returns all active tasks ordered by task date. Returns all 15 columns
             to match TaskAccessor.MapOpportunity().
    Returns: ResultSet of 15-column active Task rows ordered by TaskDate ascending
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/24/2026
    What was changed: Added TaskType, Difficulty, PhysicalRequirements to SELECT
    </summary>
*/
print '' print '*** Creating sp_select_all_active_tasks ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_active_tasks]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [TaskID], [GroupID], [TaskDescription], [Address],
        [Phone], [Email], [PostedDate], [TaskDate],
        [ExpectationBefore], [ExpectationDuring], [ExpectationAfter],
        [TaskStatus], [TaskType], [Difficulty], [PhysicalRequirements]
    FROM dbo.[Task]
    WHERE [TaskStatus] = 'Active'
    ORDER BY [TaskDate] ASC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Returns all active tasks on a given calendar date. Returns 15 columns
             to match TaskAccessor.MapOpportunity().
    Accepts: @TaskDate - the date to filter tasks by
    Returns: ResultSet of 15-column Task rows for the given date
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Added TaskType, Difficulty, PhysicalRequirements to SELECT
    </summary>
*/
print '' print '*** Creating sp_select_tasks_by_date ***'
GO
CREATE PROCEDURE [dbo].[sp_select_tasks_by_date]
(
    @TaskDate DATETIME
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [TaskID], [GroupID], [TaskDescription], [Address],
        [Phone], [Email], [PostedDate], [TaskDate],
        [ExpectationBefore], [ExpectationDuring], [ExpectationAfter],
        [TaskStatus], [TaskType], [Difficulty], [PhysicalRequirements]
    FROM dbo.[Task]
    WHERE CAST([TaskDate] AS DATE) = CAST(@TaskDate AS DATE)
    ORDER BY [TaskDate] ASC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Returns all active tasks at a given time of day. Returns 15 columns
             to match TaskAccessor.MapOpportunity().
    Accepts: @TaskTime - the time of day to filter tasks by
    Returns: ResultSet of 15-column Task rows matching the given time
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Added TaskType, Difficulty, PhysicalRequirements to SELECT
    </summary>
*/
print '' print '*** Creating sp_select_tasks_by_time ***'
GO
CREATE PROCEDURE [dbo].[sp_select_tasks_by_time]
(
    @TaskTime DATETIME
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [TaskID], [GroupID], [TaskDescription], [Address],
        [Phone], [Email], [PostedDate], [TaskDate],
        [ExpectationBefore], [ExpectationDuring], [ExpectationAfter],
        [TaskStatus], [TaskType], [Difficulty], [PhysicalRequirements]
    FROM dbo.[Task]
    WHERE CAST([TaskDate] AS TIME) = CAST(@TaskTime AS TIME)
    ORDER BY [TaskDate] ASC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Returns all tasks with a given status. Returns 15 columns to match
             TaskAccessor.MapOpportunity().
    Accepts: @TaskStatus - status value to filter by (e.g., 'Active', 'Inactive')
    Returns: ResultSet of 15-column Task rows for the given status
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Added TaskType, Difficulty, PhysicalRequirements to SELECT
    </summary>
*/
print '' print '*** Creating sp_select_task_by_status ***'
GO
CREATE PROCEDURE [dbo].[sp_select_task_by_status]
(
    @TaskStatus NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [TaskID], [GroupID], [TaskDescription], [Address],
        [Phone], [Email], [PostedDate], [TaskDate],
        [ExpectationBefore], [ExpectationDuring], [ExpectationAfter],
        [TaskStatus], [TaskType], [Difficulty], [PhysicalRequirements]
    FROM dbo.[Task]
    WHERE [TaskStatus] = @TaskStatus
    ORDER BY [TaskDate] ASC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Inserts a new service request record linked to a user and volunteer.
             Validates all required fields before inserting.
    Accepts: @UserID, @RequestTypeID, @RequestDescription, @StartDateTime,
             @StartAddress, @EndDateTime, @EndAddress, @CreatedBy,
             @VolunteerID (optional, defaults to 100000)
    Returns: NewRequestID (SCOPE_IDENTITY) of the inserted row
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/04/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_insert_request ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_request]
(
    @UserID              NVARCHAR(50),
    @VolunteerID         INT = 100000,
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

    IF @UserID IS NULL OR LTRIM(RTRIM(@UserID)) = ''
    BEGIN
        RAISERROR('UserID is required.', 16, 1);
        RETURN;
    END
    IF @RequestTypeID IS NULL OR LTRIM(RTRIM(@RequestTypeID)) = ''
    BEGIN
        RAISERROR('RequestTypeID is required.', 16, 1);
        RETURN;
    END
    IF @RequestDescription IS NULL OR LTRIM(RTRIM(@RequestDescription)) = ''
    BEGIN
        RAISERROR('RequestDescription is required.', 16, 1);
        RETURN;
    END
    IF @StartDateTime IS NULL
    BEGIN
        RAISERROR('StartDateTime is required.', 16, 1);
        RETURN;
    END
    IF @StartAddress IS NULL OR LTRIM(RTRIM(@StartAddress)) = ''
    BEGIN
        RAISERROR('StartAddress is required.', 16, 1);
        RETURN;
    END
    IF @EndDateTime IS NULL
    BEGIN
        RAISERROR('EndDateTime is required.', 16, 1);
        RETURN;
    END
    IF @EndAddress IS NULL OR LTRIM(RTRIM(@EndAddress)) = ''
    BEGIN
        RAISERROR('EndAddress is required.', 16, 1);
        RETURN;
    END
    IF @CreatedBy IS NULL
    BEGIN
        RAISERROR('CreatedBy is required.', 16, 1);
        RETURN;
    END

    INSERT INTO dbo.[Request]
    (
        [UserID], [VolunteerID], [RequestTypeID], [RequestDescription],
        [StartDateTime], [StartAddress], [EndDateTime], [EndAddress],
        [Active], [CreatedBy]
    )
    VALUES
    (
        @UserID, @VolunteerID, @RequestTypeID, @RequestDescription,
        @StartDateTime, @StartAddress, @EndDateTime, @EndAddress,
        1, @CreatedBy
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS [NewRequestID];
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Records a volunteer's sign-up for a task. Validates that both the
             volunteer and task exist and that no active sign-up for this pair
             already exists.
    Accepts: @VolunteerID - volunteer signing up, @TaskID - task to sign up for
    Returns: NewSignUpID (SCOPE_IDENTITY) of the inserted row
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/04/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_insert_request_sign_up ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_request_sign_up]
(
    @VolunteerID INT,
    @TaskID      INT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @VolunteerID IS NULL
    BEGIN
        RAISERROR('VolunteerID is required.', 16, 1);
        RETURN;
    END
    IF @TaskID IS NULL
    BEGIN
        RAISERROR('TaskID is required.', 16, 1);
        RETURN;
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.[Volunteer] WHERE [VolunteerID] = @VolunteerID)
    BEGIN
        RAISERROR('VolunteerID does not exist in Volunteer table.', 16, 1);
        RETURN;
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.[Task] WHERE [TaskID] = @TaskID)
    BEGIN
        RAISERROR('TaskID does not exist in Task table.', 16, 1);
        RETURN;
    END
    IF EXISTS (
        SELECT 1 FROM dbo.[RequestSignUp]
        WHERE [VolunteerID] = @VolunteerID AND [TaskID] = @TaskID AND [Active] = 1
    )
    BEGIN
        RAISERROR('Volunteer is already signed up for this task.', 16, 1);
        RETURN;
    END

    INSERT INTO dbo.[RequestSignUp] ([VolunteerID], [TaskID], [SignUpStatus], [Active])
    VALUES (@VolunteerID, @TaskID, 'Pending', 1);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS [NewSignUpID];
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Updates the status and approval information on an active sign-up.
    Accepts: @VolunteerID, @TaskID - identify the sign-up row, @SignUpStatus - new
             status value, @ApprovedBy - optional approver UserID
    Returns: Number of rows affected (1 = success, 0 = not found or inactive)
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/04/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_update_request_sign_up ***'
GO
CREATE PROCEDURE [dbo].[sp_update_request_sign_up]
(
    @VolunteerID   INT,
    @TaskID        INT,
    @SignUpStatus  NVARCHAR(50),
    @ApprovedBy    NVARCHAR(50) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.[RequestSignUp]
    SET
        [SignUpStatus] = @SignUpStatus,
        [ApprovedBy]   = @ApprovedBy,
        [ApprovedDate] = CASE WHEN @SignUpStatus = 'Approved' THEN GETDATE() ELSE [ApprovedDate] END,
        [DateModified] = GETDATE()
    WHERE
        [VolunteerID] = @VolunteerID
        AND [TaskID]  = @TaskID
        AND [Active]  = 1;

    RETURN @@ROWCOUNT;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Soft-deletes a sign-up by setting Active = 0 and status to Cancelled.
    Accepts: @VolunteerID, @TaskID - identify the sign-up row to cancel
    Returns: Number of rows affected (1 = success, 0 = not found or already inactive)
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/04/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_delete_request_sign_up ***'
GO
CREATE PROCEDURE [dbo].[sp_delete_request_sign_up]
(
    @VolunteerID INT,
    @TaskID      INT
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.[RequestSignUp]
    SET
        [Active]       = 0,
        [SignUpStatus] = 'Cancelled',
        [DateModified] = GETDATE()
    WHERE
        [VolunteerID] = @VolunteerID
        AND [TaskID]  = @TaskID
        AND [Active]  = 1;

    RETURN @@ROWCOUNT;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Returns all active sign-up records for a given task.
    Accepts: @TaskID - task whose sign-ups to retrieve
    Returns: ResultSet of active RequestSignUp rows for the task
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/04/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_volunteer_sign_up_by_task ***'
GO
CREATE PROCEDURE [dbo].[sp_select_volunteer_sign_up_by_task]
(
    @TaskID INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [SignUpID], [VolunteerID], [TaskID], [SignUpStatus],
        [Active], [DateCreated], [DateModified], [ApprovedBy], [ApprovedDate]
    FROM dbo.[RequestSignUp]
    WHERE [TaskID] = @TaskID
      AND [Active] = 1
    ORDER BY [DateCreated] DESC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Returns all active sign-up records for a given volunteer.
    Accepts: @VolunteerID - volunteer whose sign-ups to retrieve
    Returns: ResultSet of active RequestSignUp rows for the volunteer
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/04/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_request_sign_up_by_volunteer ***'
GO
CREATE PROCEDURE [dbo].[sp_select_request_sign_up_by_volunteer]
(
    @VolunteerID INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [SignUpID], [VolunteerID], [TaskID], [SignUpStatus],
        [Active], [DateCreated], [DateModified], [ApprovedBy], [ApprovedDate]
    FROM dbo.[RequestSignUp]
    WHERE [VolunteerID] = @VolunteerID
      AND [Active]      = 1
    ORDER BY [DateCreated] DESC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Returns the sign-up record for a specific volunteer/task pair.
    Accepts: @VolunteerID, @TaskID - identify the sign-up row
    Returns: Single RequestSignUp row, or empty result if not found
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/04/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_request_sign_up_by_volunteer_and_task ***'
GO
CREATE PROCEDURE [dbo].[sp_select_request_sign_up_by_volunteer_and_task]
(
    @VolunteerID INT,
    @TaskID      INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [SignUpID], [VolunteerID], [TaskID], [SignUpStatus],
        [Active], [DateCreated], [DateModified], [ApprovedBy], [ApprovedDate]
    FROM dbo.[RequestSignUp]
    WHERE [VolunteerID] = @VolunteerID
      AND [TaskID]      = @TaskID;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 03/04/2026
    Summary: Returns 1 if the volunteer already has an active sign-up on the same
             date as the requested task, 0 otherwise.
    Accepts: @VolunteerID - volunteer to check, @TaskID - task being requested
    Returns: BIT flag (1 = scheduling conflict exists, 0 = no conflict)
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 03/04/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_check_volunteer_task_conflict ***'
GO
CREATE PROCEDURE [dbo].[sp_check_volunteer_task_conflict]
(
    @VolunteerID INT,
    @TaskID      INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NewTaskDate DATETIME;
    SELECT @NewTaskDate = [TaskDate] FROM dbo.[Task] WHERE [TaskID] = @TaskID;

    IF @NewTaskDate IS NULL
    BEGIN
        SELECT CAST(0 AS BIT);
        RETURN;
    END

    IF EXISTS (
        SELECT 1
        FROM dbo.[RequestSignUp] rs
        INNER JOIN dbo.[Task] t ON rs.[TaskID] = t.[TaskID]
        WHERE rs.[VolunteerID]   = @VolunteerID
          AND rs.[Active]        = 1
          AND rs.[SignUpStatus] IN ('Pending', 'Approved')
          AND t.[TaskDate]       = @NewTaskDate
          AND rs.[TaskID]       <> @TaskID
    )
    BEGIN
        SELECT CAST(1 AS BIT);
    END
    ELSE
    BEGIN
        SELECT CAST(0 AS BIT);
    END
END
GO

print '' print '*** Ending Mouftaou Orou Dramani ***'
GO
