print '' print '***Starting Celestes view_and_deactivate_section.sql'
GO
USE [communityDb]
GO

/*
<Summary>
Creator:			Celeste Brammer
Created:			4/8/2026
Summary:			Selects the section details based on the SectionID
Last Updated By:	Celeste Brammer
Last Updated:		4/8/2026
What Was Changed:	Initial creation
<Summary>
*/
print '' print '*** Creating sp_select_section_by_id'
GO
CREATE PROCEDURE [sp_select_section_by_id]
	(
		@SectionID	[nvarchar](50)
	)
AS
	BEGIN
		SELECT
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
			[CreatedAt],
			[UpdatedAt],
			[Active]
		FROM [Section]
		WHERE @SectionID = [SectionID]
	END
GO

/*
<Summary>
Creator:			Celeste Brammer
Created:			4/8/2026
Summary:			Sets a section's Active field to 0
Last Updated By:	Celeste Brammer
Last Updated:		4/8/2026
What Was Changed:	Initial creation
<Summary>
*/
print '' print '*** Creating sp_deactivate_section_by_id'
GO
CREATE PROCEDURE [sp_deactivate_section_by_id]
	(
		@SectionID	[nvarchar](50)
	)
AS
	BEGIN
		UPDATE [Section]
		SET [Active] = 0
		WHERE [SectionID] = @SectionID
		RETURN @@ROWCOUNT
	END
GO
print '' print '***End of Celestes view_and_deactivate_section.sql'
GO