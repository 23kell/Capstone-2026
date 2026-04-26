print '' print 'Starting Hunter Jordan'
print '' print '*** using communityDb ***'
GO
USE [communityDb]
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-23
Summary:			Creation for ItemLocationType Table
Last Updated By:	Hunter Jordan
Last Updated:		2026-01-23
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating ItemLocationType Table ***'
GO
CREATE TABLE [dbo].[ItemLocationType]
(
	[ItemLocationTypeID]		[nvarchar](150)	NOT NULL,
	[Description]				[nvarchar](500)	NULL,
	
	CONSTRAINT [pk_itemlocationtype_itemlocationtypeid] PRIMARY KEY ([ItemLocationTypeID] ASC)
)
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-23
Summary:			Creation for ItemLocation Table
Last Updated By:	Hunter Jordan
Last Updated:		2026-01-23
What Was Changed:	Added active field
<Summary>
*/
print '' print '*** creating ItemLocation Table ***'
GO
CREATE TABLE [dbo].[ItemLocation]
(
	[ItemLocationID]			[int]			NOT NULL	IDENTITY(10000,1),
	[ItemLocationTypeID]		[nvarchar](150)	NOT NULL,
	[IsFull]					[bit]			NOT NULL	DEFAULT 0,
	[StorageSize]				[decimal](9,2)	NOT NULL,
	[MaxWeight]					[decimal](9,2)	NOT NULL,
	[Active]					[bit]			NOT NULL	DEFAULT 1,
	
	CONSTRAINT [pk_itemlocation_itemlocationid] PRIMARY KEY ([ItemLocationID] ASC),
	CONSTRAINT [fk_itemlocation_itemlocationtypeid] FOREIGN KEY ([ItemLocationTypeID]) REFERENCES [ItemLocationType]([ItemLocationTypeID])
)
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-23
Summary:			Creation for PerishableLocationType Table
Last Updated By:	Hunter Jordan
Last Updated:		2026-01-23
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating PerishableLocationType Table ***'
GO
CREATE TABLE [dbo].[PerishableLocationType]
(
	[PerishableLocationTypeID]	[nvarchar](100)	NOT NULL,
	[Description]				[nvarchar](500)	NULL,
	
	CONSTRAINT [pk_perishablelocationtype_perishablelocationtypeid] PRIMARY KEY ([PerishableLocationTypeID] ASC)
)
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-01-23
Summary:			Creation for PerishableLocation Table
Last Updated By:	Hunter Jordan
Last Updated:		2026-01-23
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating PerishableLocation Table ***'
GO
CREATE TABLE [dbo].[PerishableLocation]
(
	[PerishableLocationID]		[int]			NOT NULL	IDENTITY(10000,1),
	[PerishableLocationTypeID]	[nvarchar](100)	NOT NULL,
	[IsFull]					[bit]			NOT NULL	DEFAULT 0,
	[MaxWeight]					[decimal](9,2)	NOT NULL,
	[StorageSize]				[decimal](9,2)	NOT NULL,
	[Active]					[bit]			NOT NULL	DEFAULT 1,
	
	CONSTRAINT [pk_perishablelocation_perishablelocationid] PRIMARY KEY ([PerishableLocationID] ASC),
	CONSTRAINT [fk_perishablelocation_perishablelocationtypeid] FOREIGN KEY ([PerishableLocationTypeID]) REFERENCES [PerishableLocationType]([PerishableLocationTypeID])
)
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-06
Summary:			Creation for ItemType Table
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-06
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating ItemType Table ***'
GO
CREATE TABLE [dbo].[ItemType]
(
	[ItemTypeID]				[nvarchar](150)	NOT NULL,
	[Description]				[nvarchar](500)	NULL,
	[Requirements]				[nvarchar](500)	NULL,
	[Active]					[bit]			NOT NULL	DEFAULT 1,
	
	CONSTRAINT [pk_itemtype_itemtypeid] PRIMARY KEY ([ItemTypeID] ASC)
)
GO

/*
<summary>
Creator: Hunter Jordan
Created: 2026-02-06
Summary: Creation for Item Table
Last Updated By: Edward McKeown
Last Updated: 04/26/2026
What Was Changed: Added [CreatedAt] and [UpdatedAt] audit columns required by Yahya's sp_add_checkin_to_inventory 
and sp_complete_donation_checkin procedures in the donation check-in flow.
</summary>
*/
print '' print '*** creating Item Table ***'
GO
CREATE TABLE [dbo].[Item]
(
	[ItemID]					[nvarchar](100)	NOT NULL,
	[ItemLocationID]			[int]			NULL	DEFAULT NULL,
	[Weight]					[decimal](9,2)	NULL	DEFAULT 0,
	[Fragile]					[bit]			NULL	DEFAULT 0,
	[ItemTypeID]				[nvarchar](150)	NOT NULL,
	[AvgValue]					[decimal](9,2)	NULL,
	[QtyOnHand]					[int]			NOT NULL,
	[QtyReserved]				[int]			NULL,
	[ItemImage]					[varbinary](max)NULL,
	[Active]					[bit]			NOT NULL	DEFAULT 1,
	[CreatedAt]					[datetime]		NOT NULL	DEFAULT GETDATE(),
	[UpdatedAt]					[datetime]		NOT NULL	DEFAULT GETDATE(),
	CONSTRAINT [pk_item_itemid] PRIMARY KEY ([ItemID] ASC),
	CONSTRAINT [fk_item_itemtypeid] FOREIGN KEY ([ItemTypeID]) REFERENCES [ItemType]([ItemTypeID]),
	CONSTRAINT [fk_item_itemlocationid] FOREIGN KEY ([ItemLocationID]) REFERENCES [ItemLocation]([ItemLocationID])
)
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-09
Summary:			Creation for PerishableItemType
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-09
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating PerishableItemType Table ***'
GO
CREATE TABLE [dbo].[PerishableItemType]
(
	[PerishableItemTypeID]		[nvarchar](100)	NOT NULL,
	[Description]				[nvarchar](500)	NULL,
	[CorrectTemperature]		[decimal](9,2)	NOT NULL,
	[PerishableItemTypeImage]	[varbinary](max)NULL,
	[NutritionLabelImage]		[varbinary](max)NULL,

	CONSTRAINT [pk_perishableitemtype_perishableitemtypeid] PRIMARY KEY ([PerishableItemTypeID] ASC)
)
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-09
Summary:			Creation for PerishableBatch
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-09
What Was Changed:	Initial Creation
</Summary>
*/
print '' print '*** creating PerishableBatch Table ***'
GO
CREATE TABLE [dbo].[PerishableBatch]
(
	[PerishableBatchID]			[int]			NOT NULL	IDENTITY(10000,1),
	[PerishableItemTypeID]		[nvarchar](100)	NOT NULL,
	[PerishableLocationID]		[int]			NOT NULL,
	[ItemCount]					[int]			NOT NULL,
	[Description]				[nvarchar](100)	NOT NULL	DEFAULT 'Enter Desc',
	[ExpirationDate]			[datetime]		NOT NULL,
	[DateObtained]				[datetime]		NOT NULL	DEFAULT GETDATE(),
	[Weight]					[decimal](9,2)	NOT NULL,
	[Fragile]					[bit]			NOT NULL	DEFAULT 0,
	[Active]					[bit]			NOT NULL	DEFAULT 1,

	CONSTRAINT [pk_perishablebatch_perishablebatchid] PRIMARY KEY ([PerishableBatchID]),
	CONSTRAINT [fk_perishablebatch_perishableitemtypeid] 
		FOREIGN KEY ([PerishableItemTypeID]) REFERENCES [PerishableItemType]([PerishableItemTypeID]),
	CONSTRAINT [fk_perishablebatch_perishablelocationid] 
		FOREIGN KEY ([PerishableLocationID]) REFERENCES [PerishableLocation]([PerishableLocationID])
)
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-09
Summary:			Creation for TempLog
Last Updated By:	Edward McKeown
Last Updated:		04/26/2026
What Was Changed:	Added DonationCheckInID and changed PerishableLocationID to nullable, from Yahya's Alter Table
</Summary>
*/
print '' print '*** creating TempLog Table ***'
GO
CREATE TABLE [dbo].[TempLog]
(
	[TempLogID]					[int]			NOT NULL	IDENTITY(10000,1),
	[PerishableLocationID]		[int]			NULL,
	[UserID]					[nvarchar](50)	NOT NULL,
	[Temperature]				[decimal](9,2)	NOT NULL,
	[LoggedTime]				[datetime]		NOT NULL	DEFAULT GETDATE(),
	[CorrectTemperature]		[decimal](9,2)	NOT NULL,
	[DonationCheckInID] 		[nvarchar](50) 	NULL,

	CONSTRAINT [pk_templog_templogid] PRIMARY KEY ([TempLogID]),
	CONSTRAINT [fk_templog_perishablelocationid] 
		FOREIGN KEY ([PerishableLocationID]) REFERENCES [PerishableLocation]([PerishableLocationID]),
	CONSTRAINT [fk_templog_userid] 
		FOREIGN KEY ([UserID]) REFERENCES [User]([UserID])
	
)
GO

/*
<Summary>
Creator:			Hunter Jordan
Created:			2026-02-16
Summary:			Creation for AppointmentService
Last Updated By:	Hunter Jordan
Last Updated:		2026-02-25
What Was Changed:	Added Location, Audit, and Booking fields
					Removed BookingMethods
</Summary>
*/
print '' print '*** creating AppointmentService Table ***'
GO
CREATE TABLE [dbo].[AppointmentService]
(
	[AppointmentSlotID]			[int]				NOT NULL	IDENTITY(1,1),
	[ProviderID]				[nvarchar](50)		NOT NULL,
	[ServiceName]				[nvarchar](100)		NOT NULL,
	[ServiceDescription]		[nvarchar](2000)	NOT NULL,
	[SlotDate]					[date]				NOT NULL,
	[SlotTime]					[time]				NOT NULL,
	[DurationMinutes]			[int]				NOT NULL,
	[ServiceType]				[nvarchar](100)		NOT NULL,
	[Capacity]					[int]				NOT NULL,
	[BookedCount]				[int]				NOT NULL,
	[Status]					[nvarchar](50)		NOT NULL	DEFAULT 'Available',
	[StreetAddress]				[nvarchar](500)		NOT NULL,
	[City]						[nvarchar](100)		NOT NULL,
	[State]						[nvarchar](50)		NOT NULL,
	[ZipCode]					[nvarchar](15)		NOT NULL,
	[Phone]						[nvarchar](15)		NULL,
	[Email]						[nvarchar](250)		NULL,
	[Website]					[nvarchar](250)		NULL,
	[ServiceSpecialties]		[nvarchar](2000)	NOT NULL,
	[Requirements]				[nvarchar](2000)	NOT NULL,
	[BeforeInstructions]		[nvarchar](2000)	NOT NULL,
	[DuringInstructions]		[nvarchar](2000)	NOT NULL,
	[AfterInstructions]			[nvarchar](2000)	NOT NULL,
	[OnlineBooking]				[bit]				NOT NULL	DEFAULT 0,
	[PhoneCheckIn]				[bit]				NOT NULL	DEFAULT 0,
	[OnlineQueueSystem]			[bit]				NOT NULL	DEFAULT 0,
	[AdvanceNotice]				[nvarchar](500)		NOT NULL,
	[SpecialRequirements]		[nvarchar](2000)	NULL,
	[DeactivationReason]		[nvarchar](100)		NULL,
	[DeactivationNotes]			[nvarchar](2000)	NULL,
	[DeactivationTiming]		[nvarchar](50)		NULL,
	[ModificationReason]		[nvarchar](2000)	NULL,
	[Active]					[bit]				NOT NULL	DEFAULT 1,
	[CreatedAt]					[datetime]			NOT NULL	DEFAULT GETDATE(),
	[UpdatedAt]					[datetime]			NOT NULL	DEFAULT GETDATE(),
	[DeactivatedAt]				[datetime]			NULL,

	CONSTRAINT [pk_appointmentservice_appointmentslotid] PRIMARY KEY ([AppointmentSlotID]),
	CONSTRAINT [fk_appointmentservice_userid] FOREIGN KEY ([ProviderID]) 
		REFERENCES [ServiceProvider]([ProviderID]) ON UPDATE CASCADE
)
GO