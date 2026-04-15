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
04/07/2026

What Was Changed:
	Changes UserCapacity to int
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

		[Monday]				bit				NOT NULL	DEFAULT 0,
		[Tuesday]				bit				NOT NULL	DEFAULT 0,
		[Wednesday]				bit				NOT NULL	DEFAULT 0,
		[Thursday]				bit				NOT NULL	DEFAULT 0,
		[Friday]				bit				NOT NULL	DEFAULT 0,

		[LastDayToDrop]			date			NULL,

		[SectionSummary]		nvarchar(200)	NULL,
		[SectionDetails]		nvarchar(max)	NULL,

		[CreatedAt]				datetime		NULL		DEFAULT GETDATE(),
		[UpdatedAt]				datetime		NULL		DEFAULT GETDATE(),
		[Active]				bit				NOT NULL	DEFAULT 1,

		CONSTRAINT [pk_sectionid] PRIMARY KEY([SectionID] ASC),

		CONSTRAINT [fk_section_courseid]
			FOREIGN KEY ([CourseID])
			REFERENCES [dbo].[Course]([CourseID])
	)
END
GO

print '' print '*** inserting section records'
GO

DECLARE @CourseId1 int = NULL;
DECLARE @CourseId2 int = NULL;

SELECT TOP 1 @CourseId1 = CourseID
FROM dbo.Course
ORDER BY CourseID;

SELECT TOP 1 @CourseId2 = CourseID
FROM dbo.Course
WHERE CourseID <> @CourseId1
ORDER BY CourseID;

IF @CourseId2 IS NULL
BEGIN
	SET @CourseId2 = @CourseId1;
END

IF @CourseId1 IS NULL
BEGIN
	print '*** Skipping Section seed inserts: no rows exist in dbo.Course.'
END
ELSE
BEGIN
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
			[Monday],
			[Tuesday],
			[Wednesday],
			[Thursday],
			[Friday],
			[LastDayToDrop],
			[SectionSummary],
			[SectionDetails],
			[Active]
		)
		VALUES
		(
			'Nvar-Sec1',
			@CourseId1,
			'Nvar-Inst1',
			'Nvar-Loc1',
			30,
			0,
			'2026-02-02',
			'2026-05-15',
			1,
			0,
			1,
			0,
			0,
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
			[Monday],
			[Tuesday],
			[Wednesday],
			[Thursday],
			[Friday],
			[LastDayToDrop],
			[SectionSummary],
			[SectionDetails],
			[Active]
		)
		VALUES
		(
			'Nvar-Sec2',
			@CourseId2,
			NULL,
			'Nvar-Loc2',
			25,
			1,
			'2026-03-01',
			'2026-06-01',
			0,
			0,
			0,
			0,
			1,
			NULL,
			NULL,
			NULL,
			1
		)
	END
END
GO

/**************************** SECTION STORED PROCEDURES ****************************/

print '' print '*** create procedure sp_insert_section'
GO
IF OBJECT_ID(N'dbo.sp_insert_section', N'P') IS NULL
BEGIN
	EXEC(N'
CREATE PROCEDURE [dbo].[sp_insert_section]
(
	@SectionID				nvarchar(50),
	@CourseID				int,
	@InstructorID			nvarchar(50) = NULL,
	@LocationID				nvarchar(50) = NULL,
	@UserCapacity			nvarchar(50) = NULL,
	@IsOnlineOnly			bit,
	@SectionStartDate		date,
	@SectionEndDate			date,
	@Monday				bit,
	@Tuesday				bit,
	@Wednesday				bit,
	@Thursday				bit,
	@Friday					bit,
	@LastDayToDrop			date = NULL,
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
		[Monday],
		[Tuesday],
		[Wednesday],
		[Thursday],
		[Friday],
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
		@Monday,
		@Tuesday,
		@Wednesday,
		@Thursday,
		@Friday,
		@LastDayToDrop,
		@SectionSummary,
		@SectionDetails,
		@Active
	);

	RETURN @@ROWCOUNT;
END
');
END
GO

print '' print '*** create procedure sp_select_sections'
GO
IF OBJECT_ID(N'dbo.sp_select_sections', N'P') IS NULL
BEGIN
	EXEC(N'
CREATE PROCEDURE [dbo].[sp_select_sections]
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
		[Monday],
		[Tuesday],
		[Wednesday],
		[Thursday],
		[Friday],
		[LastDayToDrop],
		[Active]
	FROM [dbo].[Section]
	WHERE [Active] = 1
	ORDER BY [SectionStartDate] DESC;
END
');
END
GO

print '' print '*** create procedure sp_update_section_by_id'
GO
IF OBJECT_ID(N'dbo.sp_update_section_by_id', N'P') IS NULL
BEGIN
	EXEC(N'
CREATE PROCEDURE [dbo].[sp_update_section_by_id]
(
	@SectionID				nvarchar(50),
	@CourseID				int,
	@InstructorID			nvarchar(50) = NULL,
	@LocationID				nvarchar(50) = NULL,
	@UserCapacity			int = null,
	@IsOnlineOnly			bit,
	@SectionStartDate		date,
	@SectionEndDate			date,
	@Monday				bit,
	@Tuesday				bit,
	@Wednesday				bit,
	@Thursday				bit,
	@Friday					bit,
	@LastDayToDrop			date = NULL,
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
		[Monday] = @Monday,
		[Tuesday] = @Tuesday,
		[Wednesday] = @Wednesday,
		[Thursday] = @Thursday,
		[Friday] = @Friday,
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
END
GO

/*****************************************************************/
/*
<Summary>
Creator: Abe Kidane

Created:
01/29/2026

Summary:
	The SectionUser Table

Last Updated By: Ryan VandenBerg

Last Updated:
04/14/2026

What Was Changed:
	Changed the SectionUser table to match the Data Dictionary, and changed the sample data to match.
<Summary>
*/
/*****************************************************************/

print '' print '*** Creating SectionUser table ***'
GO
CREATE TABLE [dbo].[SectionUser]
(
	[SectionID]			[nvarchar](50)	NOT NULL,
	[UserID]			[nvarchar](50)	NOT NULL,
	[LetterGrade]		[char]			NOT NULL,
	[CreatedAt]			[datetime]		NOT NULL,
	[UpdatedAt]			[datetime]		NOT NULL,
	[Active]			[bit]			NOT NULL	DEFAULT 1,
	CONSTRAINT [fk_sectionuser_sectionid] FOREIGN KEY ([SectionID])
		REFERENCES [dbo].[Section] ([SectionID]),
	CONSTRAINT [fk_sectionuser_userid] FOREIGN KEY ([UserID])
		REFERENCES [dbo].[User] ([UserID])
)
GO

print '' print '*** Inserting SectionUser sample data ***'
GO
INSERT INTO [dbo].[SectionUser] (
	[SectionID], [UserID], [LetterGrade], [CreatedAt], [UpdatedAt], [Active]
) VALUES
	(
		'Nvar-Sec1', 
		'11111111-1111-1111-1111-111111111111', 
		'A', 
		GETDATE(), 
		GETDATE(), 
		1
	),
	(
		'Nvar-Sec1', 
		'22222222-2222-2222-2222-222222222222', 
		'B', 
		GETDATE(), 
		GETDATE(), 
		1
	),
	(
		'Nvar-Sec2', 
		'11111111-1111-1111-1111-111111111111', 
		'C', 
		GETDATE(), 
		GETDATE(), 
		1
	),
	(
		'Nvar-Sec2', 
		'33333333-3333-3333-3333-333333333333', 
		'F', 
		GETDATE(), 
		GETDATE(), 
		0
	)
GO

/**************************** SECTIONUSER STORED PROCEDURES ****************************/

print '' print '*** create procedure sp_insert_sectionuser'
GO
IF OBJECT_ID(N'dbo.sp_insert_sectionuser', N'P') IS NULL
BEGIN
	EXEC(N'
CREATE PROCEDURE [dbo].[sp_insert_sectionuser]
(
	@SectionID		nvarchar(50),
	@UserID			nvarchar(50),
	@LetterGrade	char,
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
		[CreatedAt],
		[UpdatedAt],
		[Active]
	)
	VALUES
	(
		@SectionID,
		@UserID,
		@LetterGrade,
		GETDATE(),
		GETDATE(),	
		@Active
	);

	RETURN @@ROWCOUNT;
END
');
END
GO

print '' print '*** create procedure sp_update_sectionuser_by_id'
GO
IF OBJECT_ID(N'dbo.sp_update_sectionuser_by_id', N'P') IS NULL
BEGIN
	EXEC(N'
CREATE PROCEDURE [dbo].[sp_update_sectionuser_by_id]
(
	@SectionID		nvarchar(50),
	@UserID			nvarchar(50),
	@LetterGrade	char,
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
END
GO

print '' print ' Ending Abe Kidane '
GO