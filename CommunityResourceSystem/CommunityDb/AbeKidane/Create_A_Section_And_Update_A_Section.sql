print '' print ' Using database communityDb '
GO
USE [communityDb]
GO
print '' print '*** Beginning Abe Kidane '
GO

/*****************************************************************/
/*
<Summary>
Creator: Abe Kidane

Created:
01/29/2026

Summary:
	The Tables for A Section

Last Updated By: Cameron Bredberg
Last Updated:
03/25/2026
What Was Changed:
	Changed UserCapacity from nvarchar to int and updated data and procedures to match
<Summary>
*/
/*****************************************************************/

print '' print '*** Creating the Section table'
GO
IF OBJECT_ID('dbo.Section', 'U') IS NULL
BEGIN
	CREATE TABLE [dbo].[Section] (
		[SectionID]				nvarchar(50)	NOT NULL	DEFAULT LOWER(CONVERT(nvarchar(50), NEWID())),
		[CourseID]				int				NOT NULL,
		[InstructorID]			nvarchar(50)	NULL,
		[LocationID]			nvarchar(50)	NULL,
		[UserCapacity]			int				NULL		DEFAULT 30,
		[IsOnlineOnly]			bit				NOT NULL	DEFAULT 0,
		[SectionStartDate]		date			NOT NULL,
		[SectionEndDate]		date			NOT NULL,

		[SundayStartTime]		time			NULL,
		[SundayEndTime]			time			NULL,
		[MondayStartTime]		time			NULL,
		[MondayEndTime]			time			NULL,
		[TuesdayStartTime]		time			NULL,
		[TuesdayEndTime]		time			NULL,
		[WednesdayStartTime]	time			NULL,
		[WednesdayEndTime]		time			NULL,
		[ThursdayStartTime]		time			NULL,
		[ThursdayEndTime]		time			NULL,
		[FridayStartTime]		time			NULL,
		[FridayEndTime]			time			NULL,
		[SaturdayStartTime]		time			NULL,
		[SaturdayEndTime]		time			NULL,

		[LastDayToDrop]			date			NOT NULL,

		[SectionSummary]		nvarchar(200)	NULL,
		[SectionDetails]		nvarchar(max)	NULL,

		-- CreatedAt Needs a trigger to make sure additional updates don't happen
		[CreatedAt]				datetime		NULL		DEFAULT GETDATE(),
		[UpdatedAt]				datetime		NULL		DEFAULT GETDATE(),
		[Active]				bit				NOT NULL	DEFAULT 1,
		
		CONSTRAINT [pk_sectionid] PRIMARY KEY([SectionID] ASC),
	CONSTRAINT [fk_course_courseid] FOREIGN KEY([CourseID])
		REFERENCES [Course]([CourseID])
	)
END
GO

print '' print '*** inserting section records'
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Section WHERE SectionID = 'Nvar-Sec1')
BEGIN
	INSERT INTO [dbo].[Section]
	(
		[SectionID],
		[CourseID],
		[InstructorID],
		[LocationID],
		[UserCapacity],
		[IsOnlineOnly],
		[SectionStartDate],
		[SectionEndDate],
		[MondayStartTime],
		[MondayEndTime],
		[WednesdayStartTime],
		[WednesdayEndTime],
		[LastDayToDrop],
		[SectionSummary],
		[SectionDetails],
		[Active]
	)
	VALUES
	(
		'Nvar-Sec1',
		100001,
		'Nvar-Inst1',
		'Nvar-Loc1',
		30,
		0,
		'2026-02-02',
		'2026-05-15',
		'09:00',
		'10:15',
		'09:00',
		'10:15',
		'2026-02-10',
		NULL,
		NULL,
		1
	)
END

IF NOT EXISTS (SELECT 1 FROM dbo.Section WHERE SectionID = 'Nvar-Sec2')
BEGIN
	INSERT INTO [dbo].[Section]
	(
		[SectionID],
		[CourseID],
		[InstructorID],
		[LocationID],
		[UserCapacity],
		[IsOnlineOnly],
		[SectionStartDate],
		[SectionEndDate],
		[MondayStartTime],
		[MondayEndTime],
		[WednesdayStartTime],
		[WednesdayEndTime],
		[LastDayToDrop],
		[SectionSummary],
		[SectionDetails],
		[Active]
	)
	VALUES
	(
		'Nvar-Sec2',
		100002,
		NULL,
		'Nvar-Loc2',
		25,
		1,
		'2026-03-01',
		'2026-06-01',
		NULL,
		NULL,
		NULL,
		NULL,
		'2026-03-10',
		NULL,
		NULL,
		1
	)
END
GO

/**************************** SECTION STORED PROCEDURES ****************************/

/*
<Summary>
Creator: Abe Kidane

Created:
01/29/2026

Summary:
	The Section Insert procedure.

Last Updated By: Abe Kidane

Last Updated:
02/20/2026

What Was Changed:
	Changed to use no alter.
<Summary>
*/

print '' print '*** create procedure sp_insert_section'
GO
IF OBJECT_ID(N'dbo.sp_insert_section', N'P') IS NULL
BEGIN
	EXEC(N'CREATE PROCEDURE dbo.sp_insert_section AS BEGIN SET NOCOUNT ON; END');
END
GO
EXEC(N'
ALTER PROCEDURE [dbo].[sp_insert_section]
(
	@SectionID				nvarchar(50),
	@CourseID				int,
	@InstructorID			nvarchar(50) = NULL,
	@LocationID				nvarchar(50) = NULL,
	@UserCapacity			int,
	@IsOnlineOnly			bit,
	@SectionStartDate		date,
	@SectionEndDate			date,
	@SundayStartTime		time = NULL,
	@SundayEndTime			time = NULL,
	@MondayStartTime		time = NULL,
	@MondayEndTime			time = NULL,
	@TuesdayStartTime		time = NULL,
	@TuesdayEndTime			time = NULL,
	@WednesdayStartTime		time = NULL,
	@WednesdayEndTime		time = NULL,
	@ThursdayStartTime		time = NULL,
	@ThursdayEndTime		time = NULL,
	@FridayStartTime		time = NULL,
	@FridayEndTime			time = NULL,
	@SaturdayStartTime		time = NULL,
	@SaturdayEndTime		time = NULL,
	@LastDayToDrop			date,
	@SectionSummary			nvarchar(200) = NULL,
	@SectionDetails			nvarchar(max) = NULL,
	@Active					bit
)
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO [dbo].[Section]
	(
		[SectionID],
		[CourseID],
		[InstructorID],
		[LocationID],
		[UserCapacity],
		[IsOnlineOnly],
		[SectionStartDate],
		[SectionEndDate],
		[SundayStartTime],
		[SundayEndTime],
		[MondayStartTime],
		[MondayEndTime],
		[TuesdayStartTime],
		[TuesdayEndTime],
		[WednesdayStartTime],
		[WednesdayEndTime],
		[ThursdayStartTime],
		[ThursdayEndTime],
		[FridayStartTime],
		[FridayEndTime],
		[SaturdayStartTime],
		[SaturdayEndTime],
		[LastDayToDrop],
		[SectionSummary],
		[SectionDetails],
		[Active]
	)
	VALUES
	(
		@SectionID,
		@CourseID,
		@InstructorID,
		@LocationID,
		@UserCapacity,
		@IsOnlineOnly,
		@SectionStartDate,
		@SectionEndDate,
		@SundayStartTime,
		@SundayEndTime,
		@MondayStartTime,
		@MondayEndTime,
		@TuesdayStartTime,
		@TuesdayEndTime,
		@WednesdayStartTime,
		@WednesdayEndTime,
		@ThursdayStartTime,
		@ThursdayEndTime,
		@FridayStartTime,
		@FridayEndTime,
		@SaturdayStartTime,
		@SaturdayEndTime,
		@LastDayToDrop,
		@SectionSummary,
		@SectionDetails,
		@Active
	);

	RETURN @@ROWCOUNT;
END
');
GO

print '' print '*** create procedure sp_select_sections'
GO
IF OBJECT_ID(N'dbo.sp_select_sections', N'P') IS NULL
BEGIN
	EXEC(N'CREATE PROCEDURE dbo.sp_select_sections AS BEGIN SET NOCOUNT ON; END');
END
GO
EXEC(N'
ALTER PROCEDURE [dbo].[sp_select_sections]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		[SectionID],
		[CourseID],
		[SectionSummary],
		[SectionDetails],
		[UserCapacity],
		[IsOnlineOnly],
		[SectionStartDate],
		[SectionEndDate],
		[LastDayToDrop],
		[Active]
	FROM [dbo].[Section]
	WHERE [Active] = 1
	ORDER BY [SectionStartDate] DESC;
END
');
GO

print '' print '*** create procedure sp_update_section_by_id'
GO
IF OBJECT_ID(N'dbo.sp_update_section_by_id', N'P') IS NULL
BEGIN
	EXEC(N'CREATE PROCEDURE dbo.sp_update_section_by_id AS BEGIN SET NOCOUNT ON; END');
END
GO
EXEC(N'
ALTER PROCEDURE [dbo].[sp_update_section_by_id]
(
	@SectionID				nvarchar(50),
	@CourseID				int,
	@InstructorID			nvarchar(50) = NULL,
	@LocationID				nvarchar(50) = NULL,
	@UserCapacity			int,
	@IsOnlineOnly			bit,
	@SectionStartDate		date,
	@SectionEndDate			date,
	@SundayStartTime		time = NULL,
	@SundayEndTime			time = NULL,
	@MondayStartTime		time = NULL,
	@MondayEndTime			time = NULL,
	@TuesdayStartTime		time = NULL,
	@TuesdayEndTime			time = NULL,
	@WednesdayStartTime		time = NULL,
	@WednesdayEndTime		time = NULL,
	@ThursdayStartTime		time = NULL,
	@ThursdayEndTime		time = NULL,
	@FridayStartTime		time = NULL,
	@FridayEndTime			time = NULL,
	@SaturdayStartTime		time = NULL,
	@SaturdayEndTime		time = NULL,
	@LastDayToDrop			date,
	@SectionSummary			nvarchar(200) = NULL,
	@SectionDetails			nvarchar(max) = NULL,
	@Active					bit
)
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE [dbo].[Section]
	SET
		[CourseID] = @CourseID,
		[InstructorID] = @InstructorID,
		[LocationID] = @LocationID,
		[UserCapacity] = @UserCapacity,
		[IsOnlineOnly] = @IsOnlineOnly,
		[SectionStartDate] = @SectionStartDate,
		[SectionEndDate] = @SectionEndDate,
		[SundayStartTime] = @SundayStartTime,
		[SundayEndTime] = @SundayEndTime,
		[MondayStartTime] = @MondayStartTime,
		[MondayEndTime] = @MondayEndTime,
		[TuesdayStartTime] = @TuesdayStartTime,
		[TuesdayEndTime] = @TuesdayEndTime,
		[WednesdayStartTime] = @WednesdayStartTime,
		[WednesdayEndTime] = @WednesdayEndTime,
		[ThursdayStartTime] = @ThursdayStartTime,
		[ThursdayEndTime] = @ThursdayEndTime,
		[FridayStartTime] = @FridayStartTime,
		[FridayEndTime] = @FridayEndTime,
		[SaturdayStartTime] = @SaturdayStartTime,
		[SaturdayEndTime] = @SaturdayEndTime,
		[LastDayToDrop] = @LastDayToDrop,
		[SectionSummary] = @SectionSummary,
		[SectionDetails] = @SectionDetails,
		[Active] = @Active,
		[UpdatedAt] = GETDATE()
	WHERE
		[SectionID] = @SectionID;

	RETURN @@ROWCOUNT;
END
');
GO

/*****************************************************************/
/*
<Summary>
Creator: Abe Kidane

Created:
01/29/2026

Summary:
	The SectionUser Table

Last Updated By: Abe Kidane

Last Updated:
02/20/2026

What Was Changed:
	got rid of all ALTER.
<Summary>
*/
/*****************************************************************/

print '' print '*** Creating the SectionUser table'
GO
IF OBJECT_ID('dbo.SectionUser', 'U') IS NULL
BEGIN
	CREATE TABLE [dbo].[SectionUser] (
		[SectionID]		nvarchar(50)	NOT NULL,
		[UserID]		nvarchar(50)	NOT NULL,
		[LetterGrade]	char(2)			NULL,
		-- CreatedAt Needs a trigger to make sure additional updates don't happen
		[CreatedAt]		datetime		NULL	DEFAULT GETDATE(),
		[UpdatedAt]		datetime		NULL	DEFAULT GETDATE(),
		[Active]		bit				NOT NULL	DEFAULT 1,
		CONSTRAINT [pk_sectionuser] PRIMARY KEY([SectionID] ASC, [UserID] ASC)
	)
END
GO

print '' print '*** inserting sectionuser records'
GO
IF NOT EXISTS (
	SELECT 1
	FROM dbo.SectionUser
	WHERE SectionID = 'Nvar-Sec1'
	  AND UserID = 'Nvar-User1'
)
BEGIN
	INSERT INTO [dbo].[SectionUser]
	(
		[SectionID],
		[UserID],
		[LetterGrade],
		[Active]
	)
	VALUES
	(
		'Nvar-Sec1',
		'Nvar-User1',
		NULL,
		1
	)
END

IF NOT EXISTS (
	SELECT 1
	FROM dbo.SectionUser
	WHERE SectionID = 'Nvar-Sec1'
	  AND UserID = 'Nvar-User2'
)
BEGIN
	INSERT INTO [dbo].[SectionUser]
	(
		[SectionID],
		[UserID],
		[LetterGrade],
		[Active]
	)
	VALUES
	(
		'Nvar-Sec1',
		'Nvar-User2',
		'A',
		1
	)
END
GO

/**************************** SECTIONUSER STORED PROCEDURES ****************************/

print '' print '*** create procedure sp_insert_sectionuser'
GO
IF OBJECT_ID(N'dbo.sp_insert_sectionuser', N'P') IS NULL
BEGIN
	EXEC(N'CREATE PROCEDURE dbo.sp_insert_sectionuser AS BEGIN SET NOCOUNT ON; END');
END
GO
EXEC(N'
ALTER PROCEDURE [dbo].[sp_insert_sectionuser]
(
	@SectionID		nvarchar(50),
	@UserID			nvarchar(50),
	@LetterGrade	char(2) = NULL,
	@Active			bit
)
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO [dbo].[SectionUser]
	(
		[SectionID],
		[UserID],
		[LetterGrade],
		[Active]
	)
	VALUES
	(
		@SectionID,
		@UserID,
		@LetterGrade,
		@Active
	);

	RETURN @@ROWCOUNT;
END
');
GO

print '' print '*** create procedure sp_update_sectionuser_by_id'
GO
IF OBJECT_ID(N'dbo.sp_update_sectionuser_by_id', N'P') IS NULL
BEGIN
	EXEC(N'CREATE PROCEDURE dbo.sp_update_sectionuser_by_id AS BEGIN SET NOCOUNT ON; END');
END
GO
EXEC(N'
ALTER PROCEDURE [dbo].[sp_update_sectionuser_by_id]
(
	@SectionID		nvarchar(50),
	@UserID			nvarchar(50),
	@LetterGrade	char(2) = NULL,
	@Active			bit
)
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE [dbo].[SectionUser]
	SET
		[LetterGrade] = @LetterGrade,
		[Active] = @Active,
		[UpdatedAt] = GETDATE()
	WHERE
		[SectionID] = @SectionID
		AND [UserID] = @UserID;

	RETURN @@ROWCOUNT;
END
');
GO

print '' print ' Ending Abe Kidane '
GO