/*
================================================================================
    Community Resource Support (CRS) System
    ALL-IN-ONE FIX SCRIPT — Run This In SSMS
================================================================================

    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Adds the three new Task table columns (TaskType, Difficulty,
             PhysicalRequirements), creates the UserTaskPreference table, and
             inserts 6 future-dated seed tasks so every page has data to show.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What Was Changed: Initial Creation — combines Task_New_Features.sql and
                      Task_New_Features_SeedData.sql into one safe script.

================================================================================
*/

print '' print '*** Using communityDb ***'
GO
USE [communityDb]
GO

/* =========================================================
   STEP 1 — ALTER TABLE Task: add 3 new columns
   Safe: IF NOT EXISTS guards prevent duplicate-column errors.
   ========================================================= */

print '' print '*** STEP 1: Adding TaskType column to Task (safe if already exists) ***'
GO
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.[Task]') AND name = 'TaskType'
)
BEGIN
    ALTER TABLE dbo.[Task]
        ADD [TaskType] NVARCHAR(100) NOT NULL DEFAULT 'General';
    PRINT 'TaskType column added.';
END
ELSE
    PRINT 'TaskType column already exists — skipped.';
GO

print '' print '*** STEP 1: Adding Difficulty column to Task (safe if already exists) ***'
GO
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.[Task]') AND name = 'Difficulty'
)
BEGIN
    ALTER TABLE dbo.[Task]
        ADD [Difficulty] NVARCHAR(50) NOT NULL DEFAULT 'Moderate';
    PRINT 'Difficulty column added.';
END
ELSE
    PRINT 'Difficulty column already exists — skipped.';
GO

print '' print '*** STEP 1: Adding PhysicalRequirements column to Task (safe if already exists) ***'
GO
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.[Task]') AND name = 'PhysicalRequirements'
)
BEGIN
    ALTER TABLE dbo.[Task]
        ADD [PhysicalRequirements] NVARCHAR(1000) NULL;
    PRINT 'PhysicalRequirements column added.';
END
ELSE
    PRINT 'PhysicalRequirements column already exists — skipped.';
GO

/* =========================================================
   STEP 2 — UserTaskPreference table
   ========================================================= */

print '' print '*** STEP 2: Creating UserTaskPreference table (safe if already exists) ***'
GO
IF OBJECT_ID('dbo.[UserTaskPreference]', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[UserTaskPreference]
    (
        [UserID]    NVARCHAR(50)  NOT NULL,
        [TaskType]  NVARCHAR(100) NOT NULL,
        [CreatedAt] DATETIME      NOT NULL DEFAULT GETDATE(),

        CONSTRAINT [pk_usertaskpreference]
            PRIMARY KEY ([UserID], [TaskType]),

        CONSTRAINT [fk_usertaskpreference_userid]
            FOREIGN KEY ([UserID]) REFERENCES [dbo].[User]([UserID])
    );
    PRINT 'UserTaskPreference table created.';
END
ELSE
    PRINT 'UserTaskPreference table already exists — skipped.';
GO

/* =========================================================
   STEP 3 — RECREATE sp_select_all_active_tasks
   THIS IS THE PRIMARY FIX.
   Old version returned 12 columns; accessor now reads 15.
   ========================================================= */

print '' print '*** STEP 3: Recreating sp_select_all_active_tasks (15 columns — PRIMARY FIX) ***'
GO
CREATE PROCEDURE dbo.sp_select_all_active_tasks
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


/* =========================================================
   STEP 4 — RECREATE sp_select_tasks_by_date (15 columns)
   ========================================================= */

print '' print '*** STEP 4: Recreating sp_select_tasks_by_date (15 columns) ***'
GO
CREATE PROCEDURE dbo.sp_select_tasks_by_date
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

/* =========================================================
   STEP 5 — RECREATE sp_select_task_by_status (15 columns)
   ========================================================= */

print '' print '*** STEP 5: Recreating sp_select_task_by_status (15 columns) ***'
GO
CREATE PROCEDURE dbo.sp_select_task_by_status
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

/* =========================================================
   STEP 6 — CREATE sp_select_upcoming_active_tasks (NEW)
   ========================================================= */

print '' print '*** STEP 6: Creating sp_select_upcoming_active_tasks ***'
GO
CREATE PROCEDURE dbo.sp_select_upcoming_active_tasks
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
      AND [TaskDate]  >= CAST(GETDATE() AS DATE)
    ORDER BY [TaskDate] ASC;
END
GO

/* =========================================================
   STEP 7 — CREATE sp_select_tasks_by_type (NEW)
   ========================================================= */

print '' print '*** STEP 7: Creating sp_select_tasks_by_type ***'
GO
CREATE PROCEDURE dbo.sp_select_tasks_by_type
(
    @TaskType NVARCHAR(100)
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
    WHERE [TaskStatus] = 'Active'
      AND [TaskType]   = @TaskType
    ORDER BY [TaskDate] ASC;
END
GO

/* =========================================================
   STEP 8 — CREATE sp_select_tasks_by_location (NEW)
   ========================================================= */

print '' print '*** STEP 8: Creating sp_select_tasks_by_location ***'
GO
CREATE PROCEDURE dbo.sp_select_tasks_by_location
(
    @Location NVARCHAR(200)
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
    WHERE [TaskStatus] = 'Active'
      AND [Address] LIKE '%' + @Location + '%'
    ORDER BY [TaskDate] ASC;
END
GO

/* =========================================================
   STEP 9 — CREATE sp_select_all_task_types (NEW)
   ========================================================= */

print '' print '*** STEP 9: Creating sp_select_all_task_types ***'
GO
CREATE PROCEDURE dbo.sp_select_all_task_types
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DISTINCT [TaskType]
    FROM dbo.[Task]
    WHERE [TaskStatus] = 'Active'
    ORDER BY [TaskType] ASC;
END
GO

/* =========================================================
   STEP 10 — CREATE preference SPs (NEW)
   ========================================================= */

print '' print '*** STEP 10: Creating sp_insert_user_task_preference ***'
GO
CREATE PROCEDURE dbo.sp_insert_user_task_preference
(
    @UserID   NVARCHAR(50),
    @TaskType NVARCHAR(100)
)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (
        SELECT 1 FROM dbo.[UserTaskPreference]
        WHERE [UserID] = @UserID AND [TaskType] = @TaskType
    )
    BEGIN
        INSERT INTO dbo.[UserTaskPreference] ([UserID], [TaskType])
        VALUES (@UserID, @TaskType);
    END
END
GO

print '' print '*** STEP 10: Creating sp_delete_user_task_preference ***'
GO
CREATE PROCEDURE dbo.sp_delete_user_task_preference
(
    @UserID   NVARCHAR(50),
    @TaskType NVARCHAR(100)
)
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.[UserTaskPreference]
    WHERE [UserID] = @UserID AND [TaskType] = @TaskType;
END
GO

print '' print '*** STEP 10: Creating sp_delete_all_user_task_preferences ***'
GO
CREATE PROCEDURE dbo.sp_delete_all_user_task_preferences
(
    @UserID NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.[UserTaskPreference]
    WHERE [UserID] = @UserID;
END
GO

print '' print '*** STEP 10: Creating sp_select_user_task_preferences ***'
GO
CREATE PROCEDURE dbo.sp_select_user_task_preferences
(
    @UserID NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [UserID], [TaskType], [CreatedAt]
    FROM dbo.[UserTaskPreference]
    WHERE [UserID] = @UserID
    ORDER BY [TaskType] ASC;
END
GO

print '' print '*** STEP 10: Creating sp_select_tasks_by_user_preferences ***'
GO
CREATE PROCEDURE dbo.sp_select_tasks_by_user_preferences
(
    @UserID NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        t.[TaskID], t.[GroupID], t.[TaskDescription], t.[Address],
        t.[Phone], t.[Email], t.[PostedDate], t.[TaskDate],
        t.[ExpectationBefore], t.[ExpectationDuring], t.[ExpectationAfter],
        t.[TaskStatus], t.[TaskType], t.[Difficulty], t.[PhysicalRequirements]
    FROM dbo.[Task] t
    INNER JOIN dbo.[UserTaskPreference] p
        ON t.[TaskType] = p.[TaskType]
       AND p.[UserID]   = @UserID
    WHERE t.[TaskStatus] = 'Active'
      AND t.[TaskDate]  >= CAST(GETDATE() AS DATE)
    ORDER BY t.[TaskDate] ASC;
END
GO

/* =========================================================
   STEP 11 — Update existing tasks with meaningful types
   ========================================================= */

print '' print '*** STEP 11: Updating existing tasks with TaskType / Difficulty ***'
GO
UPDATE dbo.[Task]
SET [TaskType]   = 'Food Distribution',
    [Difficulty] = 'Light',
    [PhysicalRequirements] = 'Ability to lift up to 20 lbs. Standing for up to 2 hours.'
WHERE [TaskDescription] LIKE '%food boxes%'
  AND [TaskType] = 'General';

UPDATE dbo.[Task]
SET [TaskType]   = 'Administrative',
    [Difficulty] = 'Light',
    [PhysicalRequirements] = NULL
WHERE [TaskDescription] LIKE '%legal clinic%'
  AND [TaskType] = 'General';
GO

/* =========================================================
   STEP 12 — Seed 6 future-dated tasks for testing
   Each INSERT is guarded so the script is safe to re-run.
   ========================================================= */

print '' print '*** STEP 12: Inserting future-dated test tasks ***'
GO
DECLARE @GroupID INT;
SELECT TOP 1 @GroupID = [GroupID] FROM dbo.[Group] ORDER BY [GroupID];

IF NOT EXISTS (SELECT 1 FROM dbo.[Task]
               WHERE [TaskDescription] = 'Sort and pack food boxes at the community pantry.')
BEGIN
    INSERT INTO dbo.[Task]
    ([GroupID],[TaskDescription],[Address],[Phone],[Email],[TaskDate],
     [ExpectationBefore],[ExpectationDuring],[ExpectationAfter],
     [TaskStatus],[TaskType],[Difficulty],[PhysicalRequirements])
    VALUES
    (@GroupID,
     'Sort and pack food boxes at the community pantry.',
     '1234 Main St, Cedar Rapids, IA 52401',
     '3195550101','pantry@crs.org',
     DATEADD(DAY, 7,  GETDATE()),
     'Arrive 15 minutes early and sign in at the front desk.',
     'Sort donated items and pack weekly food boxes for families.',
     'Clean your station and confirm box count with coordinator.',
     'Active','Food Distribution','Light',
     'Ability to stand for 2 hours. Light lifting up to 20 lbs.');
    PRINT 'Task 1 (Food Distribution) inserted.';
END

IF NOT EXISTS (SELECT 1 FROM dbo.[Task]
               WHERE [TaskDescription] = 'Help a senior resident move furniture and boxes to a new unit.')
BEGIN
    INSERT INTO dbo.[Task]
    ([GroupID],[TaskDescription],[Address],[Phone],[Email],[TaskDate],
     [ExpectationBefore],[ExpectationDuring],[ExpectationAfter],
     [TaskStatus],[TaskType],[Difficulty],[PhysicalRequirements])
    VALUES
    (@GroupID,
     'Help a senior resident move furniture and boxes to a new unit.',
     '450 Oak Ave, Iowa City, IA 52240',
     '3195550303','housing@crs.org',
     DATEADD(DAY, 14, GETDATE()),
     'Wear closed-toe shoes and bring work gloves if possible.',
     'Carry boxes and furniture from unit 2A to unit 5C on the same floor.',
     'Reassemble furniture and confirm the resident is settled.',
     'Active','Moving Assistance','Heavy',
     'Must be able to lift 50 lbs repeatedly. No back or shoulder injuries.');
    PRINT 'Task 2 (Moving Assistance) inserted.';
END

IF NOT EXISTS (SELECT 1 FROM dbo.[Task]
               WHERE [TaskDescription] = 'Community park clean-up and graffiti removal.')
BEGIN
    INSERT INTO dbo.[Task]
    ([GroupID],[TaskDescription],[Address],[Phone],[Email],[TaskDate],
     [ExpectationBefore],[ExpectationDuring],[ExpectationAfter],
     [TaskStatus],[TaskType],[Difficulty],[PhysicalRequirements])
    VALUES
    (@GroupID,
     'Community park clean-up and graffiti removal.',
     '200 Riverside Dr, Cedar Rapids, IA 52405',
     '3195550404','parks@crs.org',
     DATEADD(DAY, 20, GETDATE()),
     'Bring water and sunscreen. Tools are provided on site.',
     'Collect litter, paint over graffiti, and replant uprooted shrubs.',
     'Return all tools and report any safety hazards to the lead.',
     'Active','Cleanup','Moderate',
     'Outdoor work. Ability to bend and kneel. Standing 3-4 hours.');
    PRINT 'Task 3 (Cleanup) inserted.';
END

IF NOT EXISTS (SELECT 1 FROM dbo.[Task]
               WHERE [TaskDescription] = 'Data entry and file organization for the community resource office.')
BEGIN
    INSERT INTO dbo.[Task]
    ([GroupID],[TaskDescription],[Address],[Phone],[Email],[TaskDate],
     [ExpectationBefore],[ExpectationDuring],[ExpectationAfter],
     [TaskStatus],[TaskType],[Difficulty],[PhysicalRequirements])
    VALUES
    (@GroupID,
     'Data entry and file organization for the community resource office.',
     '555 7th Ave, Marion, IA 52302',
     '3195550505','admin@crs.org',
     DATEADD(DAY, 10, GETDATE()),
     'Bring a valid photo ID for building access.',
     'Enter client intake forms into the digital system and alphabetize paper files.',
     'Confirm record count with the office manager before leaving.',
     'Active','Administrative','Light',
     NULL);
    PRINT 'Task 4 (Administrative) inserted.';
END

IF NOT EXISTS (SELECT 1 FROM dbo.[Task]
               WHERE [TaskDescription] = 'Lead a one-hour reading and study session for at-risk youth.')
BEGIN
    INSERT INTO dbo.[Task]
    ([GroupID],[TaskDescription],[Address],[Phone],[Email],[TaskDate],
     [ExpectationBefore],[ExpectationDuring],[ExpectationAfter],
     [TaskStatus],[TaskType],[Difficulty],[PhysicalRequirements])
    VALUES
    (@GroupID,
     'Lead a one-hour reading and study session for at-risk youth.',
     '321 Collins Rd NE, Cedar Rapids, IA 52402',
     '3195550606','youth@crs.org',
     DATEADD(DAY, 17, GETDATE()),
     'Review the reading materials emailed to you beforehand.',
     'Guide 4-6 students through a reading exercise and answer questions.',
     'Complete the session log and notify the coordinator of any concerns.',
     'Active','Youth Mentoring','Moderate',
     'No physical requirements. Background check required before first session.');
    PRINT 'Task 5 (Youth Mentoring) inserted.';
END

IF NOT EXISTS (SELECT 1 FROM dbo.[Task]
               WHERE [TaskDescription] = 'Deliver pre-packed meal bags to homebound elderly residents.')
BEGIN
    INSERT INTO dbo.[Task]
    ([GroupID],[TaskDescription],[Address],[Phone],[Email],[TaskDate],
     [ExpectationBefore],[ExpectationDuring],[ExpectationAfter],
     [TaskStatus],[TaskType],[Difficulty],[PhysicalRequirements])
    VALUES
    (@GroupID,
     'Deliver pre-packed meal bags to homebound elderly residents.',
     '100 7th St, Marion, IA 52302',
     '3195550707','meals@crs.org',
     DATEADD(DAY, 25, GETDATE()),
     'Pick up meal bags from the pantry before 9 AM.',
     'Deliver to 8-10 addresses on the assigned route. Record each delivery.',
     'Return the delivery log and any uncollected bags to the pantry.',
     'Active','Food Distribution','Moderate',
     'Must have a valid driver license and reliable vehicle.');
    PRINT 'Task 6 (Food Distribution - Delivery) inserted.';
END
GO

/* =========================================================
   VERIFICATION — These SELECTs confirm everything is set up
   ========================================================= */

print '' print '*** VERIFICATION 1: All tasks with new columns ***'
GO
SELECT TaskID, TaskStatus, TaskType, Difficulty,
       LEFT(ISNULL(PhysicalRequirements,'(none)'), 35) AS PhysReq,
       CAST(TaskDate AS DATE) AS TaskDate
FROM dbo.[Task]
ORDER BY TaskDate ASC;
GO

print '' print '*** VERIFICATION 2: Upcoming active tasks (the VolunteerTasksPage query) ***'
GO
EXEC sp_select_upcoming_active_tasks;
GO

print '' print '*** VERIFICATION 3: All task types (the SetTaskPreferencesPage query) ***'
GO
EXEC sp_select_all_task_types;
GO

print '' print '*** VERIFICATION 4: All active tasks (the VolunteerSignUpPage query) ***'
GO
EXEC sp_select_all_active_tasks;
GO

print '' print ''
print '' print '======================================================='
print '' print '*** DONE — All fixes applied successfully. ***'
print '' print '*** Now restart the WPF and/or web application.     ***'
print '' print '======================================================='
GO
