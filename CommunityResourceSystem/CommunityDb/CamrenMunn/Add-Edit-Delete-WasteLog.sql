

USE [communityDb]

PRINT "" PRINT "*** Using Camren Munn"


/*
<Summary>
Creator: Camren Munn
Created: 2/5/2026
Summary: Create table statements for all feature required tables 
Last Updated By: Camren Munn
Last Updated: 2/5/2026
What Was Changed: Initial Creation
*/
/*
PRINT "creating item location type table"
GO
	CREATE TABLE [dbo].[ItemLocationType](
	[ItemLocationTypeID]	[NVARCHAR](100)		NOT NULL,
	[Description]			[NVARCHAR](500)		NOT NULL,
	CONSTRAINT [pk_item_location_type_id] PRIMARY KEY([ItemLocationTypeID] ASC)
	)
GO

PRINT "creating item location table"
GO
	CREATE TABLE [dbo].[ItemLocation](
	[ItemLocationID]		[INT]	IDENTITY(10000, 1)	NOT NULL,
	[ItemLocationTypeID]	[NVARCHAR](100)	NOT NULL,
	[IsFull]				[BIT]			NOT NULL DEFAULT 0,
	[StorageSize]			[DECIMAL](9, 2)	NOT NULL,
	[MaxWeight]				[DECIMAL](9, 2)	NOT NULL,
	[Active]				[BIT]			NOT NULL DEFAULT 1,
	CONSTRAINT [pk_item_location_id] PRIMARY KEY([ItemLocationID] ASC),
	CONSTRAINT [fk_item_location_type_id] FOREIGN KEY ([ItemLocationTypeID]) REFERENCES [ItemLocationType] ([ItemLocationTypeID])
	)
GO

PRINT "creating item type table"
GO
	CREATE TABLE [dbo].[ItemType](
	[ItemTypeID]		[NVARCHAR](150)		NOT NULL,
	[Description]		[NVARCHAR](500)		NOT NULL,
	[Requirements]		[NVARCHAR](500)		NOT NULL,
	CONSTRAINT [pk_item_type_id] PRIMARY KEY([ItemTypeID] ASC)
	)
GO

PRINT "creating item table"
GO
	CREATE TABLE [dbo].[Item](
	[ItemID]			[NVARCHAR](100)		NOT NULL,
	[ItemLocationID]	[INT]				NOT NULL,
	[Weight]			[DECIMAL](9, 2)		NOT NULL,
	[Fragile]			[BIT]				NOT NULL DEFAULT 0,
	[ItemTypeID]		[NVARCHAR](150)		NOT NULL,
	[AvgValue]			[DECIMAL](9, 2)		NOT NULL,
	[QtyOnHand]			[INT]				NOT NULL,
	[QtyReserved]		[INT]				NOT NULL,
	[ItemImage]			[VARBINARY](MAX)	NULL,
	CONSTRAINT [pk_item_id] PRIMARY KEY([ItemID] ASC),
	CONSTRAINT [fk_item_location_id] FOREIGN KEY ([ItemLocationID]) REFERENCES [ItemLocation] ([ItemLocationID]),
	CONSTRAINT [fk_item_type_id] FOREIGN KEY ([ItemTypeID]) REFERENCES [ItemType] ([ItemTypeID])
)
GO*/

PRINT "" PRINT "*** creating waste logs table"
GO
	CREATE TABLE [dbo].[ItemWasteLogs](
		[WasteLogID]	[INT]	IDENTITY(1000, 1)		NOT NULL,
		[ItemID]		[NVARCHAR](100)	NOT NULL,
		[ItemCount]		[INT]			NOT NULL,
		[WasteReason]	[NVARCHAR](250)	NOT NULL,
		[DateRemoved]	[DATETIME]		NOT NULL DEFAULT SYSDATETIME(),
		[Active]		[BIT]			NOT NULL DEFAULT 1,
	
	CONSTRAINT [pk_waste_log_id] PRIMARY KEY([WasteLogID] ASC),
	CONSTRAINT [fk_item_id] FOREIGN KEY ([ItemID]) REFERENCES [Item] ([ItemID])
	)
GO

    /*
    <Summary>
    Creator: Camren Munn
    Created: 1/23/2026
    Summary: Stored Procedure for adding an entry to the item waste log.
             Also decrements QtyOnHand on the Item table by the wasted count.
             Validates that the item exists and has sufficient quantity before proceeding.
    Last Updated By: Camren Munn
    Last Updated: 4/30/2026
    What Was Changed: Added QtyOnHand decrement and quantity validation
    */

PRINT '' PRINT '*** creating sp_add_waste_log'
GO
CREATE PROCEDURE [dbo].[sp_add_waste_log](
    @ItemID         [NVARCHAR](150),
    @ItemCount      [INT],
    @WasteReason    [NVARCHAR](250)
)
AS
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM [dbo].[Item]
        WHERE [ItemID] = @ItemID
        AND [QtyOnHand] >= @ItemCount
    )
    BEGIN
        RAISERROR('Item not found or insufficient quantity on hand.', 16, 1)
        RETURN
    END

    BEGIN TRANSACTION
        INSERT INTO [dbo].[ItemWasteLogs] (ItemID, ItemCount, WasteReason)
            VALUES (@ItemID, @ItemCount, @WasteReason)

        UPDATE [dbo].[Item]
            SET [QtyOnHand] = [QtyOnHand] - @ItemCount
            WHERE [ItemID] = @ItemID
    COMMIT TRANSACTION
END
GO


 /*
    <Summary>
    Creator: Camren Munn
    Created: 1/29/2026
    Summary: Deactivates a waste log entry and restores the wasted item count
             back to QtyOnHand on the Item table, effectively undoing the waste.
             Wrapped in a transaction so both changes succeed or fail together.
    Last Updated By: Camren Munn
    Last Updated: 4/30/2026
    What Was Changed: Added QtyOnHand restoration and transaction wrapping
    */


PRINT '' PRINT '*** creating sp_deactivate_waste_log'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_waste_log](
    @WasteLogID     [INT]
)
AS
BEGIN
    DECLARE @ItemID     NVARCHAR(100)
    DECLARE @ItemCount  INT

    SELECT @ItemID = ItemID, @ItemCount = ItemCount
    FROM [dbo].[ItemWasteLogs]
    WHERE [WasteLogID] = @WasteLogID

    BEGIN TRANSACTION
        UPDATE [dbo].[ItemWasteLogs]
            SET [Active] = 0
            WHERE [WasteLogID] = @WasteLogID

        UPDATE [dbo].[Item]
            SET [QtyOnHand] = [QtyOnHand] + @ItemCount
            WHERE [ItemID] = @ItemID
    COMMIT TRANSACTION

    RETURN @@ROWCOUNT
END
GO

    /*
    <Summary>
    Creator: Camren Munn
    Created: 1/29/2026
    Summary: Edits an existing waste log entry and adjusts the Item QtyOnHand
             by the difference between the old and new item counts. If the new
             count is higher, more items are deducted. If lower, items are
             restored. Validates sufficient quantity exists before applying an
             increase. Wrapped in a transaction so both changes succeed or fail
             together.
    Last Updated By: Camren Munn
    Last Updated: 5/1/2026
    What Was Changed: Changed UPDATE WHERE clause to match on WasteLogID only
                      instead of WasteLogID + OldItemCount + OldWasteReason to
                      prevent false no-match failures from whitespace or encoding
                      differences between stored and submitted values
    */


   PRINT '' PRINT '*** creating sp_edit_waste_log'
GO
CREATE PROCEDURE [dbo].[sp_edit_waste_log](
    @WasteLogID         [INT],
    @OldItemCount       [INT],
    @OldWasteReason     [NVARCHAR](250),
    @NewItemCount       [INT],
    @NewWasteReason     [NVARCHAR](250)
)
AS
BEGIN

    DECLARE @ItemID     NVARCHAR(100)
    DECLARE @Difference INT

    SELECT @ItemID = ItemID
    FROM [dbo].[ItemWasteLogs]
    WHERE [WasteLogID] = @WasteLogID

    SET @Difference = @NewItemCount - @OldItemCount

    IF @Difference > 0
    BEGIN
        IF NOT EXISTS (
            SELECT 1 FROM [dbo].[Item]
            WHERE [ItemID] = @ItemID
            AND [QtyOnHand] >= @Difference
        )
        BEGIN
            RAISERROR('Insufficient quantity on hand to increase waste count.', 16, 1)
            RETURN
        END
    END

    BEGIN TRANSACTION
        UPDATE [dbo].[ItemWasteLogs]
            SET [ItemCount]   = @NewItemCount,
                [WasteReason] = @NewWasteReason
            WHERE [WasteLogID] = @WasteLogID
			
			        DECLARE @RowsUpdated INT = @@ROWCOUNT

        UPDATE [dbo].[Item]
            SET [QtyOnHand] = [QtyOnHand] - @Difference
            WHERE [ItemID] = @ItemID
    COMMIT TRANSACTION
	    RETURN @RowsUpdated
END
GO


/*                                                                
<Summary>                                                         
Creator: Camren Munn
Created: 2/12/2026
Summary: A select procedure to procure all active wastelogs for a datagrid.
Last Updated By: Camren Munn
Last Updated: 2/12/2026
What Was Changed: Initial Creation
*/

PRINT "" PRINT "*** creating sp_select_all_wastelogs_by_active"
GO
	CREATE PROCEDURE	[dbo].[sp_select_all_wastelogs_by_active]
	AS
		BEGIN
			SELECT WasteLogID, ItemID, ItemCount, WasteReason, DateRemoved, Active
			FROM [dbo].[ItemWasteLogs]                            
			WHERE [Active] = 1;                             	
        END
GO


/*                                                                
<Summary>                                                         
Creator: Camren Munn
Created: 3/13/2026
Summary: A select procedure to procure a wastelog by its ID.
Last Updated By: Camren Munn
Last Updated: 3/13/2026
What Was Changed: Initial Creation
*/

PRINT "" PRINT "*** creating sp_select_wastelog_by_id"
GO
	CREATE PROCEDURE	[dbo].[sp_select_wastelog_by_id](
	@WasteLogID			[INT]
	)
	AS
		BEGIN
			SELECT WasteLogID, ItemID, ItemCount, WasteReason, DateRemoved, Active
			FROM [dbo].[ItemWasteLogs]                            
			WHERE [WasteLogID] = @WasteLogID;                             	
        END
GO

/*                                                                
<Summary>                                                         
Creator: Camren Munn
Created: 2/12/2026
Summary: A select procedure to procure items for a dropdown table used in the create waste log window, specifically items with a qty on hand more than 0.
Last Updated By: Camren Munn
Last Updated: 2/27/2026
What Was Changed: changed the stored procedure name sp_select_all_items as well as made the summary more clear of what this procedure's purpose is
*/

PRINT "" PRINT "*** creating sp_select_all_items_for_create_waste_log"
GO
 CREATE PROCEDURE [dbo].[sp_select_all_items_for_create_waste_log]
   AS
   BEGIN
       SELECT ItemID, ItemLocationID, Weight, Fragile, ItemTypeID, 
           AvgValue, QtyOnHand, QtyReserved
       FROM [dbo].[Item]
	   WHERE [QtyOnHand] > 0
       ORDER BY ItemID
   END
GO

/*                                                                
<Summary>                                                         
Creator: Camren Munn
Created: 2/8/2026
Summary: Sample data insertion for all tables
Last Updated By: Camren Munn
Last Updated: 2/8/2026
What Was Changed: Initial Creation
*/


PRINT "" PRINT "*** Adding sample data for the Item Location Type table"
GO
	INSERT INTO [dbo].[ItemLocationType] (ItemLocationTypeID, Description)
	VALUES
		('Crate', 'A shipping crate'),
		('Shelf', 'A high platform storage shelf')

GO

PRINT "" PRINT "*** Adding sample data for the Item Location table"
GO
	INSERT INTO [dbo].[ItemLocation] (ItemLocationTypeID, StorageSize, MaxWeight)
	VALUES
		('Pallet', '5', '45'),
		('Crate', '100' , '5000'),
		('Shelf', '20', '450')

GO

PRINT "" PRINT "*** Adding sample data for the Item Type table"
GO
	INSERT INTO [dbo].[ItemType] (ItemTypeID, Description, Requirements)
	VALUES
		('Shirts', 'Various types of shirts', 'Must not be damaged beyond reasonable quality'),
		('Pants', 'Various types of pants', 'Must not be damaged beyond reasonable quality'),
		('Outerwear', 'Various types of outerwear', 'Must not be damaged beyond reasonable quality'),
		('Shoes', 'various types of shoes', 'Must not be damaged beyond reasonable quality')

GO

PRINT "" PRINT "*** Adding sample data for the Item table"
GO
	INSERT INTO [dbo].[Item] (ItemID, ItemLocationID, Weight, Fragile, ItemTypeID, AvgValue, QtyOnHand, QtyReserved)
	VALUES
		('Sneakers', '10002', '3', '0', 'Shoes', '25', '13', '2'),
		('Snow Boots', '10000', '8', '0', 'Shoes', '35', '7', '2'),
		('Trench Coat', '10002', '4', '0', 'Outerwear', '40', '3', '1'),
		('Winter Coat', '10001', '3', '0', 'Outerwear', '35', '24', '6'),
		('Jeans', '10002', '5', '0', 'Pants', '30', '56', '21'),
		('khakis', '10002', '4', '0', 'Pants', '35', '32', '11'),
		('T-Shirt', '10002', '1', '0', 'Shirts', '10', '112', '54'),
		('TankTop', '10002', '1', '0', 'Shirts', '5', '98', '37')

GO

PRINT "" PRINT "Adding sample data for the Item Waste Logs table"
GO
	INSERT INTO [dbo].[ItemWasteLogs] (ItemID, ItemCount, WasteReason)
	VALUES
		('Sneakers', '3', 'Ruined Soles'),
		('T-Shirt', '7', 'Large holes in the shirts'),
		('Jeans', '5', 'Too many tears')

GO

PRINT "" PRINT "*** Ending Camren Munn"