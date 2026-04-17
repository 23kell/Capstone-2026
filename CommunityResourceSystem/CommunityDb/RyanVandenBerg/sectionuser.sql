/*
<Summary>
Creator:			Ryan VandenBerg
Created:			04/13/2026
Summary:			Creation of SectionUser table
Last Updated By:	Ryan VandenBerg
Last Updated:		04/13/2026
What Was Changed:	Initial Creation
<Summary>
*/

use [communityDb]

print '' print 'Beginning Ryan VandenBerg'
/*
<Summary>
Creator:			Ryan VandenBerg
Created:			04/13/2026
Summary:			Selects all from the SectionUser table
Last Updated By:	Ryan VandenBerg
Last Updated:		04/13/2026
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating procedure sp_select_all_sectionusers ***'
GO
CREATE PROCEDURE [dbo].[sp_select_all_sectionusers]
AS
	BEGIN
		SELECT [SectionID], [UserID], [LetterGrade], [CreatedAt], [UpdatedAt], [Active]
		FROM [SectionUser]
	END
GO

/*
<Summary>
Creator:			Ryan VandenBerg
Created:			04/13/2026
Summary:			Selects a specific user from the SectionUser table based on UserID
Last Updated By:	Ryan VandenBerg
Last Updated:		04/13/2026
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating procedure sp_select_sectionuser_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_sectionuser_by_id]
(
	@SectionID	nvarchar(50),
	@UserID		nvarchar(50)
)
AS
	BEGIN
		SELECT	[SectionID], [UserID], [LetterGrade], [CreatedAt], [UpdatedAt], [Active]
		FROM	[SectionUser]
		WHERE	[UserID] = @UserID
		AND		[SectionID] = @SectionID
	END
GO

/*
<Summary>
Creator:			Ryan VandenBerg
Created:			04/13/2026
Summary:			Selects all users from the SectionUser table based on their grade
Last Updated By:	Ryan VandenBerg
Last Updated:		04/13/2026
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating procedure sp_select_sectionusers_by_grade ***'
GO
CREATE PROCEDURE [dbo].[sp_select_sectionusers_by_grade]
(
	@LetterGrade	char
)
AS
	BEGIN
		SELECT	[SectionID], [UserID], [LetterGrade], [CreatedAt], [UpdatedAt], [Active]
		FROM	[SectionUser]
		WHERE	[LetterGrade] = @LetterGrade
	END
GO

/*
<Summary>
Creator:			Ryan VandenBerg
Created:			04/13/2026
Summary:			Selects all users from the SectionUser table based on the active status
Last Updated By:	Ryan VandenBerg
Last Updated:		04/13/2026
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating procedure sp_select_sectionusers_by_active ***'
GO
CREATE PROCEDURE [dbo].[sp_select_sectionusers_by_active]
(
	@Active		bit
)
AS
	BEGIN
		SELECT	[SectionID], [UserID], [LetterGrade], [CreatedAt], [UpdatedAt], [Active]
		FROM	[SectionUser]
		WHERE	[Active] = @Active
	END
GO