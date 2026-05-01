/*
<Summary>
Creator:			Caspian Wilson
Created:			1/29/2026
Summary:			Stored Procedures and Creating the Receiving Record Table.
Last Updated by:	Caspian Wilson
Last Updated:		1/29/2026
Last Change:		Date of Creation
Last Updated By:	Edward McKeown
Last Updated:		04/30/2026
What Was Changed:	Moved the "*** create procedure sp_delete_receivingrecord NOT ***"
					print statement inside the comment block that disables
					the hard-delete procedure (the print was outside the comment and
					was producing a misleading "NOT"-suffixed log line on every
					database build, suggesting a procedure was being created when it
					was intentionally skipped — sp_delete_restore_receivingrecord
					replaces it as a soft-delete by toggling Active);
					replaced placeholder/joke sample data and test data values
					(Notes columns containing humorous text, plus non-real Unit
					values like 'funny', 'e', 'urp') with realistic descriptions
					and proper unit-of-measurement values matching the schema's
					default of 'Each' so these rows render appropriately in
					inventory list views during the May 1 industry presentation;
					converted ambiguous mm-dd-yy date literals ('12-10-25',
					'09-02-24', '08-09-21', etc.) to ISO yyyy-mm-dd format so
					date parsing is deterministic regardless of server DATEFORMAT
					setting; added an explicit @Category argument value to the
					sp_update_receivingrecord test EXEC (was passing only 8 of 9
					positional arguments, causing the 9th @Category parameter to
					default to NULL and silently null out the Category on the
					updated row); the (0 rows affected) on the
					sp_delete_restore_receivingrecord test was already addressed
					in a prior pass by replacing the hardcoded ReceivingRecordID
					of 8 with a dynamic SELECT MAX lookup. No procedure logic,
					parameter signatures, table definitions, or FK constraints
					were modified.
</Summary>
*/
print '' print '*** CASPIAN WILSON'
print '' print '*** Receiving Record section'
print '' print '*** Using database communityDb ***'
GO
USE [communityDb]
GO

/*
<Summary>
Creator: Caspian Wilson
Created: 02/27/2026
Summary: creating the receiving record table.
Last Updated By: Caspian Wilson
Last Updated: 02/27/2026 
What Was Changed: Added Category column
<Summary>
*/

print '' print '*** creating the Receiving Record table'
GO
CREATE TABLE [dbo].[ReceivingRecord] (
	[ReceivingRecordID]		[int] 		 	IDENTITY (1,1)	NOT NULL,
	[PerishableBatchID]		[int] 							NULL,
	[ItemID]				[nvarchar](100)					NULL,
	[DonorID]				[nvarchar](50)					NOT NULL,
	[ReceivingUserID]		[nvarchar](50)					NOT NULL,
	[DateReceived]			[date]							NOT NULL DEFAULT GETDATE(),
	[Notes]					[nvarchar](500)					NULL,
	[Unit]					[nvarchar](50)					NOT NULL DEFAULT 'Each',
	[Active]				[bit]							NOT NULL DEFAULT 1,
	[Category]				[nvarchar](50)					NULL,
	CONSTRAINT [pk_ReceivingRecordID] PRIMARY KEY([ReceivingRecordID] ASC), 
	CONSTRAINT [ak_ReceivingRecordID] UNIQUE([ReceivingRecordID] ASC), 
	CONSTRAINT [fk_PerishableBatchID] FOREIGN KEY([PerishableBatchID]) REFERENCES [PerishableBatch]([PerishableBatchID]), 
	CONSTRAINT [fk_ItemID] FOREIGN KEY([ItemID]) REFERENCES [Item]([ItemID]), 
	CONSTRAINT [fk_DonorID] FOREIGN KEY([DonorID]) REFERENCES [User]([UserID]), 
	CONSTRAINT [fk_ReceivingUserID] FOREIGN KEY([ReceivingUserID]) REFERENCES [User]([UserID])
)
GO

print '' print '*** inserting sample Receiving Records'
GO
INSERT INTO [dbo].[ReceivingRecord]
		(
		[PerishableBatchID], 
		[ItemID], 
		[DonorID], 
		[ReceivingUserID], 
		[DateReceived], 
		[Notes], 
		[Unit],
		[Category]
		)
	VALUES
		(null, 'Ball Peen Hammer', '33333333-3333-3333-3333-333333333333', '55555555-5555-5555-5555-555555555555', '2025-12-10', 'Donated from local hardware drive', 'Each', 'frozen'),
		(null, 'Ball Peen Hammer', '11111111-1111-1111-1111-111111111111', '22222222-2222-2222-2222-222222222222', '2025-12-12', 'Slight surface rust, still functional', 'Each', 'other')
GO

/*
<Summary>
Creator: Caspian Wilson
Created: 02/27/2026
Summary: Stored Procedure to insert a receiving record
Last Updated By: Caspian Wilson
Last Updated: 02/27/2026 
What Was Changed: Initial Creation
<Summary>
*/

print '' print '*** create procedure sp_insert_receivingrecord'
GO
CREATE PROCEDURE [dbo].[sp_insert_receivingrecord]
	(
		@PerishableBatchID		[int],
		@ItemID					[nvarchar](100),
		@DonorID				[nvarchar](50),
		@ReceivingUserID		[nvarchar](50),
		@DateReceived			[date],
		@Notes					[nvarchar](500),
		@Unit					[nvarchar](50),
		@Category 				[nvarchar](50) = NULL
	)
AS
	BEGIN
		INSERT INTO [dbo].[ReceivingRecord]
			(
			[PerishableBatchID], 
			[ItemID], 
			[DonorID], 
			[ReceivingUserID], 
			[DateReceived], 
			[Notes], 
			[Unit],
			[Category]
			)
		VALUES
			(
			@PerishableBatchID, 
			@ItemID, 
			@DonorID, 
			@ReceivingUserID, 
			@DateReceived, 
			@Notes, 
			@Unit,
			@Category
			)
		RETURN SCOPE_IDENTITY()
	END
GO


print '' print '*** testing procedure sp_insert_receivingrecord'
GO
EXEC sp_insert_receivingrecord null, 'Steel Pickaxe', '44444444-4444-4444-4444-444444444444', '11111111-1111-1111-1111-111111111111', '2023-11-12', 'Bulk donation - see batch notes', 'Each', null
EXEC sp_insert_receivingrecord null, 'Ball Peen Hammer','55555555-5555-5555-5555-555555555555', '44444444-4444-4444-4444-444444444444', '2024-09-02', 'Received in original packaging', 'Each', null
GO


/*
<Summary>
Creator: Caspian Wilson
Created: 02/27/2026
Summary: Stored Procedure to select a receiving record by id
Last Updated By: Caspian Wilson
Last Updated: 02/27/2026 
What Was Changed: Added Category column
<Summary>
*/

print '' print '*** create procedure sp_select_receivingrecord_by_id'
GO
CREATE PROCEDURE [dbo].[sp_select_receivingrecord_by_id]
	(
		@id			[int]
	)
AS
	BEGIN
		SELECT 	[ReceivingRecordID],
				[PerishableBatchID], 
				[ItemID], 
				[DonorID], 
				[ReceivingUserID], 
				[DateReceived], 
				[Notes], 
				[Unit],
				[Active],
				[Category]
		FROM 	[ReceivingRecord]
		WHERE	[ReceivingRecordID] = @id
	END
GO

print '' print '*** create procedure sp_select_all_receivingrecords'
GO
CREATE PROCEDURE [dbo].[sp_select_all_receivingrecords]
AS
	BEGIN
		SELECT 	[ReceivingRecordID],
				[PerishableBatchID], 
				[ItemID], 
				[DonorID], 
				[ReceivingUserID], 
				[DateReceived], 
				[Notes], 
				[Unit],
				[Active],
				[Category]
		FROM 	[ReceivingRecord]
	END
GO

/*
<Summary>
Creator: Caspian Wilson
Created: 02/27/2026
Summary: Stored Procedure to update receiving records
Last Updated By: Caspian Wilson
Last Updated: 02/27/2026 
What Was Changed: Initial Creation
<Summary>
*/

print '' print '*** create procedure sp_update_receivingrecord'
GO
CREATE PROCEDURE [dbo].[sp_update_receivingrecord]
	(
		@id						[int],
		@PerishableBatchID		[int],
		@ItemID					[nvarchar](100),
		@DonorID				[nvarchar](50),
		@ReceivingUserID		[nvarchar](50),
		@DateReceived			[Date],
		@Notes					[nvarchar](500),
		@Unit					[nvarchar](50),
		@Category 				[nvarchar](50) = NULL
	)
AS
	BEGIN
		UPDATE [dbo].[ReceivingRecord]		
		SET		[PerishableBatchID]	= @PerishableBatchID,	
				[ItemID]			= @ItemID,				
				[DonorID]			= @DonorID,			
				[ReceivingUserID]	= @ReceivingUserID,	
				[DateReceived]		= @DateReceived,		
				[Notes]				= @Notes,				
				[Unit]				= @Unit,
				[Category]			= @Category
		WHERE 	[ReceivingRecordID] = @id
		RETURN @@ROWCOUNT
	END
GO

print '' print '*** testing procedure sp_update_receivingrecord_by_id'
GO


EXEC sp_update_receivingrecord 1, 10001, 'Ball Peen Hammer', '55555555-5555-5555-5555-555555555555', '44444444-4444-4444-4444-444444444444', '2021-08-09', 'Updated record - returned to inventory', 'Each', 'frozen'
GO

/*
<Summary>
Creator: Caspian Wilson
Created: 02/27/2026
Summary: Stored Procedure to delete receiving records
Last Updated By: Caspian Wilson
Last Updated: 02/27/2026 
What Was Changed: Initial Creation
<Summary>
*/
/*
print '' print '*** create procedure sp_delete_receivingrecord NOT ***'
GO
CREATE PROCEDURE [dbo].[sp_delete_receivingrecord]
    @id int
AS
BEGIN
    DELETE FROM [dbo].[ReceivingRecord]
    WHERE [ReceivingRecordID] = @id
    RETURN @@ROWCOUNT
END
GO
*/

/*
<Summary>
Creator: Caspian Wilson
Created: 02/27/2026
Summary: Stored Procedure to delete receiving records
Last Updated By: Caspian Wilson
Last Updated: 02/27/2026 
What Was Changed: Initial Creation
<Summary>
*/

print '' print '*** create procedure sp_delete_restore_receivingrecord ***'
GO
CREATE PROCEDURE [dbo].[sp_delete_restore_receivingrecord]
	(
		@Id						[int],
		@Active					[bit]
	)
AS
	BEGIN
		UPDATE [dbo].[ReceivingRecord]		
		SET		[Active]			= @Active
		WHERE 	[ReceivingRecordID] = @Id
		RETURN @@ROWCOUNT
	END
GO

print '' print '*** setting up procedure sp_delete_restore_receivingrecord'
GO
EXEC sp_insert_receivingrecord null, 'Ball Peen Hammer','55555555-5555-5555-5555-555555555555', '44444444-4444-4444-4444-444444444444', '2024-09-02', 'Duplicate record flagged for soft-delete test', 'Each'
GO

print '' print '*** testing procedure sp_delete_restore_receivingrecord'
GO
DECLARE @TestID int = (SELECT MAX(ReceivingRecordID) FROM ReceivingRecord);
EXEC sp_delete_restore_receivingrecord @TestID, 0;
GO



/*
<Summary>
Creator: Caspian Wilson
Created: 02/27/2026
Summary: Stored Procedure to get all item IDs
Last Updated By: Caspian Wilson
Last Updated: 02/27/2026 
What Was Changed: Initial Creation
<Summary>
*/

print '' print '*** create procedure sp_select_all_item_ids'
GO
CREATE PROCEDURE [dbo].[sp_select_all_item_ids]
AS
	BEGIN
		SELECT 		[ItemID]
		FROM 		[Item]
		ORDER BY 	[ItemID]
	END
GO


print '' print '*** End of Receiving Record section'
GO