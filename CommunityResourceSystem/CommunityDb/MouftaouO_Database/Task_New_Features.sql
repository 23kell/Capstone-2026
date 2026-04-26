/*
================================================================================
    Community Resource Support (CRS) System
    Task New Features - Complete Database Script
================================================================================

    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Extends the Task table with TaskType, Difficulty, and
             PhysicalRequirements columns needed by four new volunteer task
             features. Creates the UserTaskPreference table for storing preferred
             task types per user. Recreates the three existing task stored
             procedures to include the new columns and adds new stored procedures
             for upcoming, type, location, and preference queries.

    User Stories Covered:
        CRS-VT-81:  View Upcoming Tasks
        CRS-VT-23:  Filter Tasks By Type
        CRS-VT-24:  View Task Requirements
        CRS-VT-86:  Set Preferred Types of Tasks

    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed:        
			Added Accepts/Returns to SP doc blocks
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
-- ALTER TABLE Task — ADD NEW COLUMNS
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Adds TaskType, Difficulty, and PhysicalRequirements to the Task table.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Adding TaskType column to Task ***'
GO
ALTER TABLE dbo.[Task]
    ADD [TaskType] NVARCHAR(100) NOT NULL DEFAULT 'General';
GO

print '' print '*** Adding Difficulty column to Task ***'
GO
ALTER TABLE dbo.[Task]
    ADD [Difficulty] NVARCHAR(50) NOT NULL DEFAULT 'Moderate';
GO

print '' print '*** Adding PhysicalRequirements column to Task ***'
GO
ALTER TABLE dbo.[Task]
    ADD [PhysicalRequirements] NVARCHAR(1000) NULL;
GO

-- ============================================================================
-- TABLE CREATION
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Stores a user's preferred task types. The replace strategy in
             UserTaskPreferenceManager deletes all rows for the user then
             re-inserts the current selection.
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating UserTaskPreference table ***'
GO
CREATE TABLE [dbo].[UserTaskPreference]
(
    [UserID]    [nvarchar](50)                      NOT NULL,
    [TaskType]  [nvarchar](100)                     NOT NULL,
    [CreatedAt] [datetime]      DEFAULT GETDATE()   NOT NULL,

    CONSTRAINT [pk_usertaskpreference] PRIMARY KEY ([UserID], [TaskType]),
    CONSTRAINT [fk_usertaskpreference_userid]
        FOREIGN KEY ([UserID]) REFERENCES [dbo].[User]([UserID])
)
GO

-- ============================================================================
-- RECREATE EXISTING TASK PROCEDURES WITH NEW COLUMNS
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Returns all active tasks ordered by date. Includes the three new
             requirement columns so the 15-column ordinal map in
             TaskAccessor.MapOpportunity() is satisfied.
    Returns: ResultSet of 15-column active Task rows ordered by TaskDate ascending
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Recreating sp_select_all_active_tasks with new columns ***'
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_select_all_active_tasks]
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
    Created: 04/23/2026
    Summary: Returns all active tasks on a given calendar date. Includes 15 columns
             to match TaskAccessor.MapOpportunity().
    Accepts: @TaskDate - the calendar date to filter by
    Returns: ResultSet of 15-column Task rows for the given date
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Recreating sp_select_tasks_by_time with new columns ***'
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_select_tasks_by_time]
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

print '' print '*** Recreating sp_select_tasks_by_date with new columns ***'
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_select_tasks_by_date]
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
    Created: 04/23/2026
    Summary: Returns all tasks with a given status. Includes 15 columns to match
             TaskAccessor.MapOpportunity().
    Accepts: @TaskStatus - the status value to filter by (e.g., 'Active', 'Inactive')
    Returns: ResultSet of 15-column Task rows for the given status
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Recreating sp_select_task_by_status with new columns ***'
GO
CREATE OR ALTER PROCEDURE [dbo].[sp_select_task_by_status]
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

-- ============================================================================
-- STORED PROCEDURES
-- ============================================================================

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Returns all active tasks with a TaskDate on or after today, ordered
             ascending. Powers the CRS-VT-81 upcoming tasks view.
    Returns: ResultSet of 15-column upcoming active Task rows ordered by TaskDate
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_upcoming_active_tasks ***'
GO
CREATE PROCEDURE [dbo].[sp_select_upcoming_active_tasks]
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

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Returns all active tasks matching an exact TaskType. Powers the
             CRS-VT-23 filter by type feature.
    Accepts: @TaskType - exact task type value to filter by
    Returns: ResultSet of 15-column active Task rows for the given type
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_tasks_by_type ***'
GO
CREATE PROCEDURE [dbo].[sp_select_tasks_by_type]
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

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Returns all active tasks whose Address contains the given location
             keyword. Powers location filter in CRS-VT-81.
    Accepts: @Location - keyword to search for within the task Address field
    Returns: ResultSet of 15-column active Task rows whose address matches
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_tasks_by_location ***'
GO
CREATE PROCEDURE [dbo].[sp_select_tasks_by_location]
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
      AND [Address]   LIKE '%' + @Location + '%'
    ORDER BY [TaskDate] ASC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Returns the distinct set of TaskType values that exist on active tasks.
             Used to populate the type filter dropdown.
    Returns: ResultSet of distinct TaskType strings ordered alphabetically
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_all_task_types ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_task_types]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DISTINCT [TaskType]
    FROM dbo.[Task]
    WHERE [TaskStatus] = 'Active'
    ORDER BY [TaskType] ASC;
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Inserts a single task type preference for a user. No-ops silently if
             the preference already exists.
    Accepts: @UserID - user saving the preference, @TaskType - task type to save
    Returns: Success flag (1 = inserted, 0 = already existed)
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_insert_user_task_preference ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_user_task_preference]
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

        SELECT CAST(1 AS BIT) AS [Success];
    END
    ELSE
    BEGIN
        SELECT CAST(0 AS BIT) AS [Success];
    END
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Deletes a single task type preference for a user.
    Accepts: @UserID - user whose preference to delete, @TaskType - type to remove
    Returns: Success flag derived from @@ROWCOUNT (1 = deleted, 0 = not found)
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_delete_user_task_preference ***'
GO
CREATE PROCEDURE [dbo].[sp_delete_user_task_preference]
(
    @UserID   NVARCHAR(50),
    @TaskType NVARCHAR(100)
)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.[UserTaskPreference]
    WHERE [UserID]   = @UserID
      AND [TaskType] = @TaskType;

    SELECT CAST(@@ROWCOUNT AS BIT) AS [Success];
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Deletes all task type preferences for a user. Called by
             UserTaskPreferenceManager before re-inserting the new set.
    Accepts: @UserID - user whose preferences to clear
    Returns: RowsDeleted count
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_delete_all_user_task_preferences ***'
GO
CREATE PROCEDURE [dbo].[sp_delete_all_user_task_preferences]
(
    @UserID NVARCHAR(50)
)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.[UserTaskPreference]
    WHERE [UserID] = @UserID;

    SELECT @@ROWCOUNT AS [RowsDeleted];
END
GO

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Returns all task type preferences saved for a user, ordered
             alphabetically.
    Accepts: @UserID - user whose preferences to retrieve
    Returns: ResultSet of UserTaskPreference rows for the given user
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_user_task_preferences ***'
GO
CREATE PROCEDURE [dbo].[sp_select_user_task_preferences]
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

/*
    <summary>
    Creator: Mouftaou Orou Dramani
    Created: 04/23/2026
    Summary: Returns upcoming active tasks whose TaskType matches one of the user's
             saved preferences. Powers CRS-VT-86.
    Accepts: @UserID - user whose preferences drive the task filter
    Returns: ResultSet of 15-column upcoming active Task rows matching user preferences
    Last Updated By: Mouftaou Orou Dramani
    Last Updated: 04/23/2026
    What was changed: Initial Creation
    </summary>
*/
print '' print '*** Creating sp_select_tasks_by_user_preferences ***'
GO
CREATE PROCEDURE [dbo].[sp_select_tasks_by_user_preferences]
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

print '' print '*** Ending Mouftaou Orou Dramani ***'
GO
