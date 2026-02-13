print '' print '*** dropping the database communityDb'
GO
IF EXISTS(SELECT 1 FROM master.dbo.sysdatabases WHERE name = 'communityDb')
BEGIN

	DROP DATABASE [communityDb]
END
GO

print '' print '*** creating the database communityDb'
GO
CREATE DATABASE [communityDb]
GO





print '' print '*** using communityDb'
GO
USE [communityDb]
GO


print '' print '*** Starting Robert Biggarts scripts'
GO
/*
<Summary>
Creator: Robert Biggart

Created:
01/26/2026

Summary:
	The Announcement Table for CRS app.

Last Updated By: Robert Biggart


Last Updated:
02/01/2026

What Was Changed:
	Added Addressees foriegn key thats assoiciated with the new Subcriber Party table.
<Summary>
*/
print '' print '*** Creating the Announcement table'
GO
CREATE TABLE [dbo].[Announcement] (
	[AnnouncementID]		[nvarchar](50)	NOT NULL			DEFAULT LOWER(CONVERT(nvarchar(50), NEWID())), 		-- Example: 6f9619ff-8b86-d011-b42d-00c04fc964ff
	[AnnouncementTitle]		[nvarchar](50)	NOT NULL,
	[AnnouncementDetails]	[text]			NOT NULL			DEFAULT '',
	[AnnouncementType]		[nvarchar](50)	NOT NULL,																-- Example: 'Cancellation', 'Reschedule', 'Location Change', etc. Empt
	[Importance]			[nvarchar](20)	NOT NULL,
	[Location]				[nvarchar](100)	NOT NULL,
	[BeginDisplayAt]		[datetime]							DEFAULT GETDATE(), 							-- Added Column
	[EndDisplayAt]			[datetime],																		-- Added Column
	[ImportantDateTime]		[datetime], 																	-- Added Column
	[Addressees]		[nvarchar](50),																		-- Added Column  6f9619ff-8b86-d011-b42d-00c04fc964ff
	[CreatedAt]				[datetime],					
	[UpdatedAt]				[datetime]							DEFAULT GETDATE(),
	[Notes]					[text],
	CONSTRAINT [pk_announcementid] PRIMARY KEY([AnnouncementID] ASC)
	-- NOT USING  SubscriberParty table FOR TIME BEING
	-- ,
	-- CONSTRAINT [fk_subscriberpartyid] FOREIGN KEY([SubscriberPartyID) REFERENCES [SubscriberParty]([SubscriberPartyID])
);
GO

print '' print '*** Inserting sample announcement records'
GO
INSERT INTO [dbo].[Announcement]
(
		[AnnouncementID],
		[AnnouncementTitle],
		[AnnouncementDetails],
		[AnnouncementType],
		[Importance],
		[Location],
		[BeginDisplayAt],
		[EndDisplayAt],
		[ImportantDateTime],
		[Addressees],
		[Notes]
) 
VALUES
(	-- Sample Announcement 01
	'6f9612fc-8b82-dd51-b42d-00c04fc924fd', -- AnnnouncementID
	'Announcement Title 1',
	'Details about the first sample announcement!',
	'Cancellation',
	'High',
	'Cedar Rapids, IA',
	'2026-02-01 10:00:00.000',
	'2026-02-03 00:00:00.000',
	'2026-02-02 00:00:00.000',
	'Bobs Class', -- Addressees
	'System Announcement Note 1'
),
(	-- Sample Announcement 02
	'6f9612fc-fb92-fd59-b42d-00c24fc924ff', -- AnnnouncementID
	'Announcement Title 2',
	'Details about the second sample announcement!',
	'Reschedule',
	'Low',
	'Chicago, IL',
	'2026-02-01 00:00:00.000',
	'2026-02-03 00:00:00.000',
	'2026-02-02 00:00:00.000',
	'Kirkwood Campus', -- Addressees
	'System Announcement Note 2'
),
(	-- Sample Announcement 03
	'cf3612fc-fb92-fd59-b42f-00c24fc924ff', -- AnnnouncementID
	'Announcement Title 3',
	'Details about the third sample announcement!',
	'Locaton Change',
	'Low',
	'Iowa City, IA',
	'2026-02-01 00:00:00.000',
	'2026-02-03 00:00:00.000',
	'2026-02-02 00:00:00.000',
	'Jims Class', -- Addressees
	'System Announcement Note 3'
);
GO

/*
<Summary>
Creator: Robert Biggart

Created:
01/26/2026

Summary:
	The general insert procedure for Announcement table records.

Last Updated By: Robert Biggart


Last Updated:
02/01/2026

What Was Changed:
	Changed SP parameters to match the columns shown in the data dictonary.
<Summary>
*/
print '' print '*** create procedure sp_insert_announcement'
GO
CREATE PROCEDURE [dbo].[sp_insert_announcement]
	(
		@AnnouncementTitle		[nvarchar](50),
		@AnnouncementDetails	[text],
		@AnnouncementType		[nvarchar](50),
		@Importance				[nvarchar](20),
		@Location				[nvarchar](100),
		@BeginDisplayAt			[datetime],
		@EndDisplayAt			[datetime],
		@ImportantDateTime		[datetime],
		@Addressees		[nvarchar](50)
	)
AS
	BEGIN
		INSERT INTO [dbo].[Announcement]
			(
				[AnnouncementTitle],
				[AnnouncementDetails],
				[AnnouncementType],
				[Importance],
				[Location],
				[BeginDisplayAt],
				[EndDisplayAt],
				[ImportantDateTime],
				[Addressees],
				[CreatedAt]
			)
		VALUES
			(
				@AnnouncementTitle,
				@AnnouncementDetails,
				@AnnouncementType,
				@Importance,
				@Location,
				@BeginDisplayAt,
				@EndDisplayAt,
				@ImportantDateTime,
				@Addressees,
				GETDATE() -- CreatedAt
			)
		RETURN SCOPE_IDENTITY()
	END
GO


/*
<Summary>
Creator: Robert Biggart

Created:
01/26/2026

Summary:
	The general update procedure for Announcement table records.

Last Updated By: Robert Biggart


Last Updated:
02/01/2026

What Was Changed:
	Changed SP parameters to match the columns shown in the data dictonary.
<Summary>
*/
print '' print '*** create procedure sp_update_announcement'
GO
CREATE PROCEDURE [dbo].[sp_update_announcement]
	(
		-- Record Search Key
		@AnnouncementID				[nvarchar](50), 
		
		-- Existing Value(s)
		@AnnouncementTitle			[nvarchar](50),
		@AnnouncementDetails		[text],
		@AnnouncementType			[nvarchar](50),
		@Importance					[nvarchar](20),
		@Location					[nvarchar](100),
		@BeginDisplayAt				[datetime],
		@EndDisplayAt				[datetime],
		@ImportantDateTime			[datetime],
		@Addressees					[nvarchar](50),
		
		
		-- New Value(s)
		@NewAnnouncementTitle		[nvarchar](50),
		@NewAnnouncementDetails		[text],
		@NewAnnouncementType		[nvarchar](50),
		@NewImportance				[nvarchar](20),
		@NewLocation				[nvarchar](100),
		@NewBeginDisplayAt			[datetime],
		@NewEndDisplayAt			[datetime],
		@NewImportantDateTime		[datetime],
		@NewAddressees				[nvarchar](50)
	)
AS
	BEGIN
		UPDATE [dbo].[Announcement]
		
		SET 	[AnnouncementTitle]	 = @NewAnnouncementTitle,
				[AnnouncementDetails] = @NewAnnouncementDetails,
				[AnnouncementType] = @NewAnnouncementType,
				[Importance] = @NewImportance,
				[Location] = @NewLocation,
				[BeginDisplayAt] = @NewBeginDisplayAt,
				[EndDisplayAt] = @NewEndDisplayAt,
				[ImportantDateTime] = @NewImportantDateTime,
				[Addressees] = @NewAddressees,
				[UpdatedAt] = GETDATE()

		WHERE 	[AnnouncementID] = @AnnouncementID
		  AND 	[AnnouncementTitle] = @AnnouncementTitle
		  AND   CAST([AnnouncementDetails] AS NVARCHAR(MAX)) = CAST(@AnnouncementDetails AS NVARCHAR(MAX))
		  AND	[AnnouncementType] = @AnnouncementType
		  AND	[Importance] = @Importance
		  AND	[Location] = @Location
		  AND (([BeginDisplayAt] = @BeginDisplayAt) 
		   OR ([BeginDisplayAt] IS NULL AND @BeginDisplayAt IS NULL))
		  AND (([EndDisplayAt] = @EndDisplayAt) 
		   OR ([EndDisplayAt] IS NULL AND @EndDisplayAt IS NULL))
		  AND (([ImportantDateTime] = @ImportantDateTime) 
		   OR ([ImportantDateTime] IS NULL AND @ImportantDateTime IS NULL))
		  AND (([Addressees] = @Addressees) 
		   OR ([Addressees] IS NULL AND @Addressees IS NULL))
		RETURN @@ROWCOUNT
	END
GO

/*
<Summary>
Creator: Robert Biggart

Created:
02/09/2026

Summary:
	The select procedure for gettng on Announcement table record by its ID.

Last Updated By: Robert Biggart


Last Updated:
02/09/2026

What Was Changed:
	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_announcement_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_announcement_by_id]
	(
		@AnnouncementID			[nvarchar](50)
	)
AS
	BEGIN
		SELECT 	[AnnouncementID],
				[AnnouncementTitle],
				[AnnouncementDetails],
				[AnnouncementType],
				[Importance],
				[Location],
				[BeginDisplayAt],
				[EndDisplayAt],
				[ImportantDateTime],
				[Addressees]
		
		FROM 	[Announcement]
		WHERE	[AnnouncementID] = @AnnouncementID
	END
GO

print '' print '*** Ending Robert Biggart scripts'
GO