-- Add Category column to ReceivingRecord table and update stored procedures
-- Creator: Yahya Halim
-- Created: 03/14/2026
-- Summary: Migration script to add Category column to ReceivingRecord table and update stored procedures

USE [communityDb]
GO


GO



CREATE PROCEDURE [dbo].[sp_select_all_receivingrecords]
AS
BEGIN
    SELECT  [ReceivingRecordID],
            [PerishableBatchID], 
            [ItemID], 
            [DonorID], 
            [ReceivingUserID], 
            [DateReceived], 
            [Notes], 
            [Unit],
            [Category]
    FROM    [ReceivingRecord]
END
GO



CREATE PROCEDURE [dbo].[sp_select_receivingrecord_by_id]
(
    @id [int]
)
AS
BEGIN
    SELECT  [ReceivingRecordID],
            [PerishableBatchID], 
            [ItemID], 
            [DonorID], 
            [ReceivingUserID], 
            [DateReceived], 
            [Notes], 
            [Unit],
            [Category]
    FROM    [ReceivingRecord]
    WHERE   [ReceivingRecordID] = @id
END
GO



CREATE PROCEDURE [dbo].[sp_insert_receivingrecord]
(
    @PerishableBatchID [int],
    @ItemID [nvarchar](100),
    @DonorID [nvarchar](50),
    @ReceivingUserID [nvarchar](50),
    @DateReceived [date],
    @Notes [nvarchar](500),
    @Unit [nvarchar](50),
    @Category [nvarchar](50) = NULL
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



CREATE PROCEDURE [dbo].[sp_update_receivingrecord]
(
    @id [int],
    @PerishableBatchID [int],
    @ItemID [nvarchar](100),
    @DonorID [nvarchar](50),
    @ReceivingUserID [nvarchar](50),
    @DateReceived [date],
    @Notes [nvarchar](500),
    @Unit [nvarchar](50),
    @Category [nvarchar](50) = NULL
)
AS
BEGIN
    UPDATE [dbo].[ReceivingRecord]		
    SET     [PerishableBatchID] = @PerishableBatchID,	
            [ItemID] = @ItemID,				
            [DonorID] = @DonorID,			
            [ReceivingUserID] = @ReceivingUserID,	
            [DateReceived] = @DateReceived,		
            [Notes] = @Notes,				
            [Unit] = @Unit,
            [Category] = @Category
    WHERE   [ReceivingRecordID] = @id
    RETURN @@ROWCOUNT
END
GO

PRINT 'ReceivingRecord table and stored procedures updated successfully'
GO
