print '' print '*** using communityDb'
GO
USE [communityDb]
GO

print '' print 'dropping sp_insert_meeting if it exists'
GO
DROP PROCEDURE IF EXISTS [dbo].[sp_insert_meeting]
GO

print '' print 'Dropping sp_select_all_meetingtypes if it exists'
GO
DROP PROCEDURE IF EXISTS [dbo].[sp_select_all_meetingtypes]
GO

print '' print 'Dropping sp_select_a_meeting_by_id if it exists'
GO
DROP PROCEDURE IF EXISTS [dbo].[sp_select_a_meeting_by_id]
GO

print '' print 'Dropping sp_deactivate_meeting_by_id if it exists'
GO
DROP PROCEDURE IF EXISTS [dbo].[sp_deactivate_meeting_by_id]
GO


/*
<Summary>
Creator: Lawson Brandenburg

Created:
1/25/2026

Summary:
	The stored procedure used to insert all non-default data into the Meeting table.

Last Updated By: Lawson Brandenburg

Last Updated:
1/29/2026

What Was Changed: Added missing fields of Limitation and MeetingCapacity to stored procedure.

<Summary>
 */
print '' print '*** Making sp_insert_meeting'
GO
CREATE PROCEDURE [dbo].[sp_insert_meeting](
@MeetingName			[NVARCHAR](50),
@MeetingType 			[NVARCHAR](50),
@MeetingDescription		[NVARCHAR](255),
@MeetingAddress 		[NVARCHAR](255),
@MeetingFrequency 		[NVARCHAR](50),
@StartTime 				[TIME],
@EndTime 				[TIME],
@MeetingCapacity		[INT],
@MeetingDay 			[NVARCHAR](20),
@Limitation				[NVARCHAR](50),
@SponsorID 				[INT],
@Notes					[NVARCHAR](255)
)
AS
BEGIN
	INSERT INTO [dbo].[Meeting]
	([MeetingName],[MeetingType], [MeetingDescription],[MeetingAddress], [MeetingFrequency], [StartTime], [EndTime], [MeetingDay], [MaxCapacity], [Limitation], [MeetingSponsorID], [Notes])
	VALUES (@MeetingName,@MeetingType, @MeetingDescription, @MeetingAddress, @MeetingFrequency, @StartTime, @EndTime, @MeetingDay, @MeetingCapacity, @Limitation, @SponsorID, @Notes)
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
2/6/2026

Summary:
	The stored procedure for grabbing all meeting types that currently exist.

Last Updated By: Lawson Brandenburg

Last Updated:
2/6/2026

<Summary>
 */
print '' print '*** making sp_select_all_meetingtypes'
GO
CREATE PROCEDURE [dbo].[sp_select_all_meetingtypes] 
AS 
BEGIN
	SELECT [MeetingType]
	FROM [MeetingType]
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
2/8/2026

Summary:
	The stored procedure for getting a specific meeting by its ID.

Last Updated By: Lawson Brandenburg

Last Updated:
2/8/2026

<Summary>
 */
print '' print '*** making sp_select_a_meeting_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_a_meeting_by_id] (
	@MeetingID	[int]
)
AS 
BEGIN
	SELECT [MeetingID], [MeetingName], [MeetingDescription],[MeetingAddress], [MeetingFrequency], [StartTime], [EndTime], [MeetingDay], [MaxCapacity], [Limitation], [MeetingSponsorID], [Notes], [MeetingType]
	FROM [Meeting]
	WHERE [MeetingID] = @MeetingID
END
GO

/*
<Summary>
Creator: Lawson Brandenburg

Created:
2/9/2026

Summary:
	The stored procedure for deactivating a specific meeting by its ID.

Last Updated By: Lawson Brandenburg

Last Updated:
2/9/2026

<Summary>
 */
print '' print '*** making sp_deactivate_meeting_by_id'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_meeting_by_id] (
	@MeetingID	[int]
)
AS 
BEGIN
	UPDATE [dbo].[Meeting]
	SET [Active] = 0
	WHERE @MeetingID = [MeetingID]
END
GO