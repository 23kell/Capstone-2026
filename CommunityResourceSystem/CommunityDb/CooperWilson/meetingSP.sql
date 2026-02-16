print '' print '*** using communityDb'
GO
USE [communityDb]
GO
print '' print ' Beginning Cooper Wilson '
GO


/*
<Summary>
Creator: Cooper Wilson
Created: 02/06/2026
Summary: SP for selecting all active or inactive Meetings
Last Updated By: 
Last Updated: 
<Summary>
 */
print '' print '*** creating procedure sp_select_meetings_by_active'
GO
CREATE PROCEDURE [dbo].[sp_select_meetings_by_active]
(
	@Active		[bit]
)
AS
	BEGIN
		SELECT 
		[MeetingID],
		[MeetingName],
		[MeetingType],
		[MeetingDescription],
		[MeetingAddress],
		[MeetingFrequency],
		[StartTime],
		[EndTime],
		[MeetingDay],
		[MaxCapacity],
		[CreatedAt],
		[UpdatedAt],
		[Limitation],
		[Active],
		[MeetingSponsorID],
		[Notes]				
		FROM [Meeting]
		WHERE [Active] = @Active
	END
GO


print '' print '*** creating procedure sp_update_meeting'
GO
CREATE PROCEDURE [dbo].[sp_update_meeting]
(
	@MeetingID				[int],
	@NewMeetingName			[nvarchar](50),
	@NewMeetingType			[nvarchar](50),
	@NewMeetingDescription	[nvarchar](100),
	@NewMeetingAddress		[nvarchar](255),
	@NewMeetingFrequency	[nvarchar](50),
	@NewStartTime			[time],
	@NewEndTime				[time],
	@NewMeetingDay			[nvarchar](20),
	@NewMaxCapacity			[int],
	@NewUpdatedAt			[datetime],
	@NewLimitation			[nvarchar](50),
	@NewActive				[bit],
	@NewSponsorID			[int],
	@NewNotes				[nvarchar](255),
	
	@OldMeetingName			[nvarchar](50),
	@OldMeetingType			[nvarchar](50),
	@OldMeetingDescription	[nvarchar](100),
	@OldMeetingAddress		[nvarchar](255),
	@OldMeetingFrequency	[nvarchar](50),
	@OldStartTime			[time],   
	@OldEndTime				[time],   
	@OldMeetingDay			[nvarchar](20),
	@OldMaxCapacity			[int],    
	@OldCreatedAt			[datetime],
	@OldUpdatedAt			[datetime],
	@OldLimitation			[nvarchar](50),
	@OldActive				[bit],    
	@OldSponsorID			[int],    
	@OldNotes				[nvarchar](255)
)
AS
	BEGIN
		UPDATE 
			[Meeting]
		SET
			[MeetingName] = @NewMeetingName,
			[MeetingType] = @NewMeetingType,
			[MeetingDescription] = @NewMeetingDescription,
			[MeetingAddress] = @NewMeetingAddress,
			[MeetingFrequency] = @NewMeetingFrequency,
			[StartTime]	 = @NewStartTime,
			[EndTime]	 = @NewEndTime,
			[MeetingDay] = @NewMeetingDay,
			[MaxCapacity] = @NewMaxCapacity,
			[UpdatedAt]	 = @NewUpdatedAt,
			[Limitation] = @NewLimitation,
			[Active]	 = @NewActive,
			[MeetingSponsorID]	 = @NewSponsorID,
			[Notes]		 = @NewNotes
		FROM [Meeting]
		WHERE [MeetingID] = @MeetingID
		AND [MeetingName] = @OldMeetingName
		AND [MeetingType] = @OldMeetingType
		AND [MeetingDescription] = @OldMeetingDescription
		AND [MeetingAddress] = @OldMeetingAddress
		AND [MeetingFrequency] = @OldMeetingFrequency
		AND [StartTime]	 = @OldStartTime
		AND [EndTime]	 = @OldEndTime
		AND [MeetingDay] = @OldMeetingDay
		AND [MaxCapacity] = @OldMaxCapacity
		AND [CreatedAt]	 = @OldCreatedAt
		AND [UpdatedAt]	 = @OldUpdatedAt
		AND [Limitation] = @OldLimitation
		AND [Active]	 = @OldActive
		AND [MeetingSponsorID]	 = @OldSponsorID
		AND [Notes]		 = @OldNotes
	END
GO


print '' print ' Ending Cooper Wilson '
GO