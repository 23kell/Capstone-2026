USE [communityDb]
print '' print ' Beginning Cooper Wilson '
GO

/*
<summary>
Creator: Cooper Wilson
Created: 04/17/2026
Summary: Table for storing section user records.
		 These are whats stored when a user finishes a section.
Last Updated By: Cooper Wilson
Last Updated: 04/17/2026
What Was Changed: Initial Creation
</summary>
*/
print '' print '*** creating SectionUserRecord table ***'
GO
CREATE TABLE [dbo].[SectionUserRecord]
(
	[SectionID]			[nvarchar](50)	NOT NULL,
	[UserID]			[nvarchar](50)	NOT NULL,
	[LetterGrade]		[char]			NOT NULL,
	[FinishedOn]		[date]			NOT NULL DEFAULT GETDATE(),
	[Result]			[nvarchar](10) 	NOT NULL
	CONSTRAINT [fk_sectionuserrecord_sectionid] FOREIGN KEY ([SectionID])
		REFERENCES [dbo].[Section] ([SectionID]),
	CONSTRAINT [fk_sectionuserrecord_userid] FOREIGN KEY ([UserID])
		REFERENCES [dbo].[User] ([UserID])
);
GO


/*
<summary>
Creator: Cooper Wilson
Created: 04/17/2026
Summary: SP for inserting a new section user record
Last Updated By: Cooper Wilson
Last Updated: 04/17/2026
What Was Changed: Initial Creation
</summary>
*/
print '' print '*** create procedure sp_insert_section_user_record ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_section_user_record ]
	(
		@SectionID			[nvarchar](50)
		, @UserID			[nvarchar](50)
		, @LetterGrade		[char]			
		, @FinishedOn		[date]
		, @Result			[nvarchar](10)
	)
AS
	BEGIN
		INSERT INTO [SectionUserRecord]
		(
			[SectionID]		
			, [UserID]		
			, [LetterGrade]
			, [FinishedOn]
			, [Result]		
		)
		VALUES
		(
			@SectionID		
			, @UserID		
			, @LetterGrade	
			, @FinishedOn
			, @Result		
		)
	END
GO

/*
<summary>
Creator: Cooper Wilson
Created: 04/17/2026
Summary: SP for selecting all section user records
Last Updated By: Cooper Wilson
Last Updated: 04/17/2026
What Was Changed: Initial Creation
</summary>
*/
print '' print '*** create procedure sp_select_all_section_user_records ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_section_user_records]
AS
	BEGIN
		SELECT 
			[SectionID]		
			, [UserID]		
			, [LetterGrade]
			, [FinishedOn]	
			, [Result]		
		FROM [SectionUserRecord]
	END
GO

/*
<summary>
Creator: Cooper Wilson
Created: 04/17/2026
Summary: Changes all of a users section records where
		 they are banned to withdrew.
Last Updated By: Cooper Wilson
Last Updated: 04/17/2026
What Was Changed: Initial Creation
</summary>
*/
print '' print '*** create procedure sp_unban_section_user_record ***'
GO
CREATE PROCEDURE [dbo].[sp_unban_section_user_record]
	(
		@UserID				[NVARCHAR](50)
	)
AS
	BEGIN
		UPDATE [SectionUserRecord]
		SET [Result] = "Withdrew"
		WHERE [UserID] = @UserID
		AND [Result] = "Banned"
		RETURN @@ROWCOUNT;
	END
GO

/*
<summary>
Creator: Cooper Wilson
Created: 04/17/2026
Summary: SP for deactivating a section user
Last Updated By: Cooper Wilson
Last Updated: 04/17/2026
What Was Changed: Initial Creation
</summary>
*/
print '' print '*** create procedure sp_deactivate_section_user ***'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_section_user]
	(
		@SectionID			[NVARCHAR](50),
		@UserID				[NVARCHAR](50),
		@CreatedAt			[datetime]
	)
AS
	BEGIN
		UPDATE [SectionUser]
		SET [Active] = 0
		WHERE [SectionID] = @SectionID
		AND [UserID] = @UserID
		AND CAST([CreatedAt] AS DATETIME2(0)) = CAST(@CreatedAt AS DATETIME2(0))
		RETURN @@ROWCOUNT;
	END
GO


print '' print ' Ending Cooper Wilson '
GO