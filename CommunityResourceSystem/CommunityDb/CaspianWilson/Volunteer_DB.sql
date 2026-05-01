/*
<Summary>
Creator:			Caspian Wilson
Created:			1/29/2026
Summary:			Stored Procedures and Creating the Receiving Record Table.
Last Updated by:	Caspian Wilson, Antigravity
Last Updated:		04/22/2026
Last Change:		Added Volunteer Request system procedures and restored ReceivingRecord table.

Last Updated By:	Edward McKeown
Last Updated:		04/30/2026
What Was Changed:	Moved the "*** inserting sample volunteer data NOT" print
					statement inside the /* ... */ comment block that disables
					the four sample EXEC sp_insert_volunteer calls (the print
					was outside the comment and was producing misleading
					"NOT"-suffixed log noise on every database build);
					relocated the "*** End of Volunteer section" print from
					above sp_select_all_statuses to the actual end of the
					file so the build log no longer reports the section
					ending before the final procedure is created. No
					procedure logic, parameter signatures, or x:Name-equivalent
					identifiers were modified.
</Summary>
*/
print '' print '*** CASPIAN WILSON'
print '' print '*** Volunteer Extras section'
print '' print '*** Using database communityDb ***'
GO
USE [communityDb]
GO



/*
<Summary>
Creator: Caspian Wilson
Created: 02/27/2026
Summary: Stored Procedure to insert a volunteer
Last Updated By: Caspian Wilson
Last Updated: 02/27/2026 
What Was Changed: Initial Creation
<Summary>
*/

print '' print '*** create procedure sp_insert_volunteer'
GO
CREATE PROCEDURE [dbo].[sp_insert_volunteer]
	(		
			@UserID 					[nvarchar](50),
			@GroupID 					[int],
			@Description 				[nvarchar](500),
			@Active 					[bit],
			@StatusID					[nvarchar](50),
			@Website 					[nvarchar](400),
			@WillingnessDescription 	[nvarchar](500),
			@RequestsCompleted 			[int],
			@RequestsInProgress			[int],
			@AvgRequestTime 			[nvarchar](50),
			@SignedUp 					[datetime],
			@ReviewAvg 					[nvarchar](100),
			@VolunteerHourTrack 		[bit],
			@VolunteerHours				[int]
	)
AS
	BEGIN
		INSERT INTO [dbo].[Volunteer]
			(			
			[UserID], 					
			[GroupID], 					
			[Description], 				
			[Active], 					
			[StatusID],					
			[Website], 					
			[WillingnessDescription], 	
			[RequestsCompleted], 		
			[RequestsInProgress],		
			[AvgRequestTime], 			
			[SignedUp], 				
			[ReviewAvg], 				
			[VolunteerHourTrack], 		
			[VolunteerHours]			
			)
		VALUES
			(
			@UserID 				,
			@GroupID 				,
			@Description 			,
			@Active 				,
			@StatusID				,
			@Website 				,
			@WillingnessDescription ,
			@RequestsCompleted 		,
			@RequestsInProgress		,
			@AvgRequestTime 		,
			@SignedUp 				,
			@ReviewAvg 				,
			@VolunteerHourTrack 	,
			@VolunteerHours			
			)
		SELECT SCOPE_IDENTITY()
	END
GO

/*
<Summary>
Creator: Caspian Wilson
Created: 02/27/2026
Summary: Stored Procedure to select a volunteer by ID
Last Updated By: Caspian Wilson
Last Updated: 02/27/2026 
What Was Changed: Initial Creation
<Summary>
*/

print '' print '*** create procedure sp_select_volunteer_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_volunteer_by_id]
	(
		@VolunteerID [int]
	)
AS
	BEGIN
		SELECT 	[VolunteerID], [UserID], [GroupID], [Description], [Active], [StatusID],
				[Website], [WillingnessDescription], [RequestsCompleted], [RequestsInProgress],
				[AvgRequestTime], [SignedUp], [ReviewAvg], [VolunteerHourTrack], [VolunteerHours]
		FROM [Volunteer]
		WHERE [VolunteerID] = @VolunteerID
	END
GO

print '' print '*** create procedure sp_select_all_volunteers'
GO
CREATE PROCEDURE [dbo].[sp_select_all_volunteers]
AS
	BEGIN
		SELECT 	[VolunteerID], [UserID], [GroupID], [Description], [Active], [StatusID],
				[Website], [WillingnessDescription], [RequestsCompleted], [RequestsInProgress],
				[AvgRequestTime], [SignedUp], [ReviewAvg], [VolunteerHourTrack], [VolunteerHours]
		FROM 	[Volunteer]
	END
GO

print '' print '*** create procedure sp_update_volunteer'
GO
CREATE PROCEDURE [dbo].[sp_update_volunteer]
	(		
			@VolunteerID				[int],
			@UserID 					[nvarchar](50),
			@GroupID 					[int],
			@Description 				[nvarchar](500),
			@Active 					[bit],
			@StatusID					[nvarchar](50),
			@Website 					[nvarchar](400),
			@WillingnessDescription 	[nvarchar](500),
			@RequestsCompleted 			[int],
			@RequestsInProgress			[int],
			@AvgRequestTime 			[nvarchar](50),
			@SignedUp 					[datetime],
			@ReviewAvg 					[nvarchar](100),
			@VolunteerHourTrack 		[bit],
			@VolunteerHours				[int]
	)
AS
	BEGIN
		UPDATE [dbo].[Volunteer]
		SET 
			[UserID] = @UserID, 					
			[GroupID] = @GroupID, 					
			[Description] = @Description, 				
			[Active] = @Active, 					
			[StatusID] = @StatusID,					
			[Website] = @Website, 					
			[WillingnessDescription] = @WillingnessDescription, 	
			[RequestsCompleted] = @RequestsCompleted, 		
			[RequestsInProgress] = @RequestsInProgress,		
			[AvgRequestTime] = @AvgRequestTime, 			
			[SignedUp] = @SignedUp, 				
			[ReviewAvg] = @ReviewAvg, 				
			[VolunteerHourTrack] = @VolunteerHourTrack, 		
			[VolunteerHours] = @VolunteerHours
		WHERE [VolunteerID] = @VolunteerID
		RETURN @@ROWCOUNT
	END
GO

print '' print '*** create procedure sp_update_volunteer_status'
GO
CREATE PROCEDURE [dbo].[sp_update_volunteer_status]
	(
		@VolunteerID [int],
		@StatusID [nvarchar](50)
	)
AS
	BEGIN
		UPDATE [dbo].[Volunteer]
		SET [StatusID] = @StatusID
		WHERE [VolunteerID] = @VolunteerID
		RETURN @@ROWCOUNT
	END
GO

print '' print '*** create procedure sp_deactivate_volunteer'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_volunteer]
	(
		@VolunteerID [int]
	)
AS
	BEGIN
		UPDATE [dbo].[Volunteer]
		SET [Active] = 0
		WHERE [VolunteerID] = @VolunteerID
		RETURN @@ROWCOUNT
	END
GO

print '' print '*** create procedure sp_activate_volunteer'
GO
CREATE PROCEDURE [dbo].[sp_activate_volunteer]
	(
		@VolunteerID [int]
	)
AS
	BEGIN
		UPDATE [dbo].[Volunteer]
		SET [Active] = 1
		WHERE [VolunteerID] = @VolunteerID
		RETURN @@ROWCOUNT
	END
GO

/*
print '' print '*** inserting sample volunteer data NOT'
GO

EXEC sp_insert_volunteer @UserID = 'admin@community.org', @GroupID = 1, @Description = 'System Admin', @Active = 1, @StatusID = 'Accepted', @Website = 'https://admin.org', @WillingnessDescription = 'Anything', @RequestsCompleted = 10, @RequestsInProgress = 0, @AvgRequestTime = '2h', @SignedUp = '2026-01-01', @ReviewAvg = '5.0', @VolunteerHourTrack = 1, @VolunteerHours = 100
GO
EXEC sp_insert_volunteer @UserID = 'coordinator@community.org', @GroupID = 1, @Description = 'Volunteer Coordinator', @Active = 1, @StatusID = 'Accepted', @Website = 'https://coord.org', @WillingnessDescription = 'Coordinating', @RequestsCompleted = 5, @RequestsInProgress = 1, @AvgRequestTime = '1h', @SignedUp = '2026-02-01', @ReviewAvg = '4.8', @VolunteerHourTrack = 1, @VolunteerHours = 50
GO
EXEC sp_insert_volunteer @UserID = 'volunteer1@community.org', @GroupID = 2, @Description = 'General Volunteer', @Active = 1, @StatusID = 'Pending', @Website = NULL, @WillingnessDescription = 'Manual Labor', @RequestsCompleted = 0, @RequestsInProgress = 0, @AvgRequestTime = '0', @SignedUp = '2026-04-20', @ReviewAvg = '0', @VolunteerHourTrack = 1, @VolunteerHours = 0
GO
EXEC sp_insert_volunteer @UserID = 'volunteer2@community.org', @GroupID = 2, @Description = 'Deactivated Volunteer', @Active = 0, @StatusID = 'Denied', @Website = NULL, @WillingnessDescription = 'None', @RequestsCompleted = 0, @RequestsInProgress = 0, @AvgRequestTime = '0', @SignedUp = '2026-03-15', @ReviewAvg = '0', @VolunteerHourTrack = 0, @VolunteerHours = 0
GO
*/

print '' print '*** create procedure sp_select_all_statuses'
GO
CREATE PROCEDURE [dbo].[sp_select_all_statuses]
AS
	BEGIN
		SELECT [StatusID], [Description]
		FROM [Status]
	END
GO

print '' print '*** End of Volunteer section'
GO

print '' print '*** End of CASPIAN WILSON Data Entries'
GO