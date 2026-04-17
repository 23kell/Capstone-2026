/*
<Summary>
Creator:			Ryan VandenBerg
Created:			04/10/2026
Summary:			Creation of AppointmentSlot table
Last Updated By:	Ryan VandenBerg
Last Updated:		04/10/2026
What Was Changed:	Initial Creation
<Summary>
*/

use [communityDb]

print '' print 'Beginning Ryan VandenBerg'
print '' print '*** Creating AppointmentSlot table ***'
GO
CREATE TABLE [dbo].[AppointmentSlot]
(
	[BookingID]				[nvarchar](50)		DEFAULT	(NEWID())	NOT NULL,
	[AppointmentSlotID]		[int]				NOT NULL,
	[UserID]				[nvarchar](50)		NOT NULL,
	[Status]				[nvarchar](50)		DEFAULT 'Confirmed'	NOT NULL,
	[BookedAt]				[datetime]			DEFAULT GETDATE()	NOT NULL,
	[CancelledAt]			[datetime]			DEFAULT NULL		NULL,
	[Notes]					[text]				NULL,
	[CancelReason]			[nvarchar](500)		NULL,
	[CreatedAt]				[datetime]			DEFAULT GETDATE()	NOT NULL,
	[UpdatedAt]				[datetime]			DEFAULT GETDATE()	NULL,
	CONSTRAINT [pk_bookingid] PRIMARY KEY ([BookingID] ASC),
	CONSTRAINT [fk_appointmentslotid] FOREIGN KEY ([AppointmentSlotID])
		REFERENCES [dbo].[AppointmentService]([AppointmentSlotID]),
	CONSTRAINT [fk_appointmentslot_userid] FOREIGN KEY ([UserID])
		REFERENCES [dbo].[User]([UserID])
)
GO

print '' print '*** Inserting AppointmentSlot sample data ***'
GO
INSERT INTO [dbo].[AppointmentSlot] (
	[BookingID], [AppointmentSlotID], [UserID], [BookedAt], [CreatedAt]
) VALUES
	(
		'A1A1A1A1-A1A1-A1A1-A1A1-A1A1A1A1A1A1', 
		1, 
		'11111111-1111-1111-1111-111111111111', 
		'2026-04-10 09:00:00', 
		GETDATE()
	),
	(
		'B2B2B2B2-B2B2-B2B2-B2B2-B2B2B2B2B2B2', 
		2, 
		'11111111-1111-1111-1111-111111111111', 
		'2026-04-10 10:30:00', 
		GETDATE()
	),
	(
		'C3C3C3C3-C3C3-C3C3-C3C3-C3C3C3C3C3C3', 
		3, 
		'11111111-1111-1111-1111-111111111111', 
		'2026-04-11 14:00:00', 
		GETDATE()
	)
GO
print '' print 'Ending Ryan VandenBerg'