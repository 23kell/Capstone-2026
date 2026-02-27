print '' print '***Starting Celestes view_accepted_donations.sql'
GO
USE [communityDb]
GO

/*
<Summary>
Creator:			Celeste Brammer
Created:			2/18/2026
Summary:			Returns all items (accepted donations) with a
					QOH > 0
Last Updated By:	Celeste Brammer
Last Updated:		2/18/2026
What Was Changed:	Initial creation
<Summary>
*/
/*print '' print '*** creating sp_select_all_accepted_donations'
GO
CREATE PROCEDURE [sp_select_all_accepted_donations]
AS
		BEGIN
			SELECT
				[ItemID],
				[ItemLocationID],
				[Weight],
				[Fragile],
				[ItemTypeID],
				[AvgValue],
				[QtyOnHand],
				[QtyReserved],
				[ItemImage]
			FROM [Item]
			WHERE [QtyOnHand] > 0
		END
GO
was made before Asle's was pushed*/

/*
<Summary>
Creator:			Celeste Brammer
Created:			2/25/2026
Summary:			Returns all ItemTypeIDs in the database
Last Updated By:	Celeste Brammer
Last Updated:		2/25/2026
What Was Changed:	Initial creation
<Summary>
*/
print '' print '*** creating sp_select_item_type_names'
GO
CREATE PROCEDURE [sp_select_item_type_names]
AS
	BEGIN
		SELECT [ItemTypeID]
		FROM [ItemType]
	END
GO

print '' print '***Ending Celestes view_accepted_donations.sql'
GO