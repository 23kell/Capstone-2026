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
Created: 02/26/2026
Summary:	Notices database 
	

Last Updated By: Abe Kidane

Last Updated: 03/11/2026
What Was Changed: Added sp_select_notice_by_id to support viewing notice details and loading notices for editing while keeping strict script rules.
	
</Summary>
*/
/*****************************************************************/

print '' print '*** Creating the Notice table'
GO
IF OBJECT_ID('dbo.Notice', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.Notice
	(
		[NoticeID]			nvarchar(50)	NOT NULL	DEFAULT LOWER(CONVERT(nvarchar(50), NEWID())),
		[Title]				nvarchar(150)	NOT NULL,
		[Body]				nvarchar(max)	NOT NULL,

		-- Optional "who/where this notice belongs to" (no FK since separate DB)
		[TargetType]		nvarchar(50)	NULL,   -- e.g., 'Section', 'Course', 'System'
		[TargetID]			nvarchar(50)	NULL,   -- e.g., SectionID from communityDb

		[StartsAt]			datetime		NULL,
		[EndsAt]			datetime		NULL,

		[CreatedByUserID]	nvarchar(50)	NULL,   -- user id from main DB
		[CreatedAt]			datetime		NOT NULL	DEFAULT GETDATE(),
		[UpdatedAt]			datetime		NOT NULL	DEFAULT GETDATE(),
		[Active]			bit				NOT NULL	DEFAULT 1,

		CONSTRAINT [pk_notice] PRIMARY KEY ([NoticeID] ASC)
	)
END
GO

print '' print '*** Creating trigger tr_notice_set_updatedat'
GO
IF OBJECT_ID('dbo.tr_notice_set_updatedat', 'TR') IS NULL
BEGIN
	EXEC(N'
	CREATE TRIGGER dbo.tr_notice_set_updatedat
	ON dbo.Notice
	AFTER UPDATE
	AS
	BEGIN
		SET NOCOUNT ON;

		UPDATE n
		SET n.UpdatedAt = GETDATE()
		FROM dbo.Notice n
		INNER JOIN inserted i ON n.NoticeID = i.NoticeID;
	END
	')
END
GO

print '' print '*** inserting sample notice'
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Notice WHERE NoticeID = 'Nvar-Notice1')
BEGIN
	INSERT INTO dbo.Notice
	(
		[NoticeID], [Title], [Body], [TargetType], [TargetID],
		[StartsAt], [EndsAt], [CreatedByUserID], [Active]
	)
	VALUES
	(
		'Nvar-Notice1',
		'Welcome!',
		'This is a sample notice in the separate notices database.',
		'System',
		NULL,
		GETDATE(),
		NULL,
		'Nvar-User1',
		1
	)
END
GO

/**************************** NOTICE STORED PROCEDURES ****************************/

print '' print '*** create procedure sp_insert_notice'
GO
IF OBJECT_ID(N'dbo.sp_insert_notice', N'P') IS NULL
BEGIN
	EXEC(N'
	CREATE PROCEDURE dbo.sp_insert_notice
	(
		@NoticeID				nvarchar(50),
		@Title					nvarchar(150),
		@Body					nvarchar(max),
		@TargetType				nvarchar(50) = NULL,
		@TargetID				nvarchar(50) = NULL,
		@StartsAt				datetime = NULL,
		@EndsAt					datetime = NULL,
		@CreatedByUserID		nvarchar(50) = NULL,
		@Active					bit
	)
	AS
	BEGIN
		SET NOCOUNT ON;

		INSERT INTO dbo.Notice
		(
			NoticeID, Title, Body, TargetType, TargetID,
			StartsAt, EndsAt, CreatedByUserID, Active
		)
		VALUES
		(
			@NoticeID, @Title, @Body, @TargetType, @TargetID,
			@StartsAt, @EndsAt, @CreatedByUserID, @Active
		);

		RETURN @@ROWCOUNT;
	END
	')
END
GO

print '' print '*** create procedure sp_select_active_notices '
GO
IF OBJECT_ID(N'dbo.sp_select_active_notices', N'P') IS NULL
BEGIN
	EXEC(N'
	CREATE PROCEDURE dbo.sp_select_active_notices
	(
		@TargetType nvarchar(50) = NULL,
		@TargetID   nvarchar(50) = NULL
	)
	AS
	BEGIN
		SET NOCOUNT ON;

		SELECT
			NoticeID, Title, Body, TargetType, TargetID,
			StartsAt, EndsAt, CreatedByUserID, CreatedAt, UpdatedAt, Active
		FROM dbo.Notice
		WHERE
			Active = 1
			AND (@TargetType IS NULL OR TargetType = @TargetType)
			AND (@TargetID IS NULL OR TargetID = @TargetID)
			AND (StartsAt IS NULL OR StartsAt <= GETDATE())
			AND (EndsAt IS NULL OR EndsAt >= GETDATE())
		ORDER BY CreatedAt DESC;
	END
	')
END
GO

print '' print '*** create procedure sp_select_notice_by_id '
GO
IF OBJECT_ID(N'dbo.sp_select_notice_by_id', N'P') IS NULL
BEGIN
	EXEC(N'
	CREATE PROCEDURE dbo.sp_select_notice_by_id
	(
		@NoticeID nvarchar(50)
	)
	AS
	BEGIN
		SET NOCOUNT ON;

		SELECT
			NoticeID,
			Title,
			Body,
			TargetType,
			TargetID,
			StartsAt,
			EndsAt,
			CreatedByUserID,
			CreatedAt,
			UpdatedAt,
			Active
		FROM dbo.Notice
		WHERE NoticeID = @NoticeID;
	END
	')
END
GO

print '' print '*** create procedure sp_update_notice_by_id '
GO
IF OBJECT_ID(N'dbo.sp_update_notice_by_id', N'P') IS NULL
BEGIN
	EXEC(N'
	CREATE PROCEDURE dbo.sp_update_notice_by_id
	(
		@NoticeID				nvarchar(50),
		@Title					nvarchar(150),
		@Body					nvarchar(max),
		@TargetType				nvarchar(50) = NULL,
		@TargetID				nvarchar(50) = NULL,
		@StartsAt				datetime = NULL,
		@EndsAt					datetime = NULL,
		@Active					bit
	)
	AS
	BEGIN
		SET NOCOUNT ON;

		UPDATE dbo.Notice
		SET
			Title = @Title,
			Body = @Body,
			TargetType = @TargetType,
			TargetID = @TargetID,
			StartsAt = @StartsAt,
			EndsAt = @EndsAt,
			Active = @Active
		WHERE NoticeID = @NoticeID;

		RETURN @@ROWCOUNT;
	END
	')
END
GO

print '' print '*** create procedure sp_deactivate_notice_by_id '
GO
IF OBJECT_ID(N'dbo.sp_deactivate_notice_by_id', N'P') IS NULL
BEGIN
	EXEC(N'
	CREATE PROCEDURE dbo.sp_deactivate_notice_by_id
	(
		@NoticeID nvarchar(50)
	)
	AS
	BEGIN
		SET NOCOUNT ON;

		UPDATE dbo.Notice
		SET Active = 0
		WHERE NoticeID = @NoticeID;

		RETURN @@ROWCOUNT;
	END
	')
END
GO

print '' print '*** Ending Abe Kidane - Notices'
GO