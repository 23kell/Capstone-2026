/*
<Summary>
Creator: Yahya Halim
Created: 2026-03-08
Summary: Redefine ReceivingRecord SPs to include Category column for tagging donations.
Last Updated By: Yahya Halim
Last Updated: 2026-03-08
What Was Changed: Initial Creation
</Summary>
*/

USE [communityDb]
GO



print '' print '*** Updating procedure sp_insert_receivingrecord'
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
		@Category				[nvarchar](50) = NULL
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
		SELECT SCOPE_IDENTITY(),
	END
GO

print '' print '*** Updating procedure sp_update_receivingrecord'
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
		@Category				[nvarchar](50) = NULL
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
				[Category]			= @Category,
		WHERE 	[ReceivingRecordID] = @id
		SELECT @@ROWCOUNT
	END
GO

print '' print '*** Updating procedure sp_select_receivingrecord_by_id'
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
				[Category]
		FROM 	[ReceivingRecord]
		WHERE	[ReceivingRecordID] = @id
	END
GO

print '' print '*** Updating procedure sp_select_all_receivingrecords'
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
				[Category]
		FROM 	[ReceivingRecord]
	END
GO

print '' print '*** End of tagging donation SQL scripts'
GO
