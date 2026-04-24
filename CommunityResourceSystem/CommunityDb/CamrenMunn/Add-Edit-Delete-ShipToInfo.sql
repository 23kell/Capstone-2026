
USE [communityDb]

PRINT "" PRINT "*** Using Camren Munn"



/*                                                                
<Summary>                                                         
Creator: Camren Munn
Created: 3/5/2026
Summary: A create table procedure for the ShipTo table.
Last Updated By: Camren Munn
Last Updated: 3/5/2026
What Was Changed: Initial Creation
*/

PRINT "" PRINT "*** creating ShipTo table"
GO
    CREATE TABLE [dbo].[ShipTo](
        [ShipToID]          [INT]           NOT NULL    IDENTITY(100000, 1),
        [UserID]            [NVARCHAR](50)  NOT NULL,
        [StreetAddress]     [NVARCHAR](250) NOT NULL,
        [City]              [NVARCHAR](100) NOT NULL,
        [State]             [NVARCHAR](100) NOT NULL,
        [Zip]               [NVARCHAR](15)  NOT NULL,
        [Country]           [NVARCHAR](100) NOT NULL    DEFAULT 'United States',
        [Notes]             [NVARCHAR](250) NULL,
        [Active]            [BIT]           NOT NULL    DEFAULT 1,

        CONSTRAINT [pk_ShipTo_ID]    PRIMARY KEY([ShipToID] ASC),
        CONSTRAINT [fk_ShipTo_UserID]      FOREIGN KEY([UserID])
            REFERENCES [dbo].[User]([UserID])
    )
GO

/*                                                                
<Summary>                                                         
Creator: Camren Munn
Created: 3/5/2026
Summary: A create procedure for ship to information logs.
Last Updated By: Camren Munn
Last Updated: 3/5/2026
What Was Changed: Initial Creation
*/

PRINT "" PRINT "*** creating sp_add_ship_to_log"
GO
    CREATE PROCEDURE    [dbo].[sp_add_ship_to_log](
        @UserID             [NVARCHAR](50),
        @StreetAddress      [NVARCHAR](250),
        @City               [NVARCHAR](100),
        @State              [NVARCHAR](100),
        @Zip                [NVARCHAR](15),
        @Notes              [NVARCHAR](250)
        )
    AS
        BEGIN
            INSERT INTO [dbo].[ShipTo]([UserID], [StreetAddress], [City], [State], [Zip], [Notes])
                VALUES(@UserID, @StreetAddress, @City, @State, @Zip, @Notes)
        END
GO

/*                                                                
<Summary>                                                         
Creator: Camren Munn
Created: 3/5/2026
Summary: An Update/Deactivate procedure for ship to logs.
Last Updated By: Camren Munn
Last Updated: 3/5/2026
What Was Changed: Initial Creation
*/

PRINT "" PRINT "*** creating sp_deactivate_ship_to_log"
GO
    CREATE PROCEDURE    [dbo].[sp_deactivate_ship_to_log](
        @ShipToID           [INT]
    )
    AS
        BEGIN
            UPDATE [dbo].[ShipTo]
                SET [Active] = 0
                WHERE [ShipToID] = @ShipToID

                RETURN @@ROWCOUNT
        END
GO

/*                                                                
<Summary>                                                         
Creator: Camren Munn
Created: 3/11/2026
Summary: A select procedure to get all active ship to logs for the purpose of filling out a datagrid of all active logs.
Last Updated By: Camren Munn
Last Updated: 3/11/2026
What Was Changed: Initial Creation
*/

PRINT "" PRINT "*** creating sp_select_all_active_ship_to_logs"
GO
	CREATE PROCEDURE 	[dbo].[sp_select_all_active_ship_to_logs](
	@UserID			[NVARCHAR](50)
	)
	AS
		BEGIN
			SELECT [ShipToID], [UserID], [StreetAddress], [City], [State], [Zip], [Notes], [Active]
			FROM [dbo].[ShipTo]
			WHERE [Active] = 1
			AND [UserID] = @UserID;
		END
GO

/*                                                                
<Summary>                                                         
Creator: Camren Munn
Created: 3/22/2026
Summary: An update method to change the address, city, state, zip, or notes of a Ship to log.
Last Updated By: Camren Munn
Last Updated: 3/22/2026
What Was Changed: Initial Creation
*/

PRINT "" PRINT "*** creating sp_update_ship_to_log"
GO
	CREATE PROCEDURE 	[dbo].[sp_update_ship_to_log](
	@OldStreetAddress		[NVARCHAR](250),
	@OldCity				[NVARCHAR](100),
	@OldState				[NVARCHAR](100),
	@OldZip					[NVARCHAR](15),
	@OldNotes				[NVARCHAR](250),
	
	@NewStreetAddress		[NVARCHAR](250),
	@NewCity                [NVARCHAR](100),
	@NewState               [NVARCHAR](100),
	@NewZip                 [NVARCHAR](15),
	@NewNotes               [NVARCHAR](250)
	)
	AS
		BEGIN
			UPDATE [dbo].[ShipTo]
				SET	[StreetAddress] = @NewStreetAddress,
					[City] = @NewCity,
					[State] = @NewState,
					[Zip] = @NewZip,
					[Notes] = @NewNotes
				WHERE [StreetAddress] = @OldStreetAddress
				AND [City] = @OldCity
				AND [State] = @OldState
				AND [Zip] = @OldZip
				AND [Notes] = @OldNotes
				RETURN @@ROWCOUNT
		END
GO

/*                                                                
<Summary>                                                         
Creator: Camren Munn
Created: 4/23/2026
Summary: inserts a new templog into a perishable location
Last Updated By: Camren Munn
Last Updated: 4/23/2026
What Was Changed: Initial Creation
*/

CREATE PROCEDURE sp_insert_perishable_location_temp_log
    @PerishableLocationID   INT,
    @UserID                 NVARCHAR(50),
    @Temperature            DECIMAL(9,2),
    @CorrectTemperature     DECIMAL(9,2)
AS
BEGIN
    INSERT INTO TempLog (PerishableLocationID, UserID, Temperature, CorrectTemperature)
    VALUES (@PerishableLocationID, @UserID, @Temperature, @CorrectTemperature)
END