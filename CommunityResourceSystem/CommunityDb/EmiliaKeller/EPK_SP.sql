/* 
<summary>
Creator: 			Emilia Keller
Created: 			01/28/2026     
Summary: 			Creation for EPK_SP's
Last Updated By: 	Cameron Bredberg
Last Updated: 		04/19/2026
What Was Changed: 	Updated printed messages
</summary>
*/

print'' print '*** Begin Emilia Kwllwe EPK_SP.sql'
GO

USE [communityDb]
GO 
print'' print '*** Creating Procedure sp_insert_servicelist'
GO
/* 
<summary>
Creator: 			Emilia Keller
Created: 			01/28/2026     
Summary: 			Insert a service list table to the db
Last Updated By: 	Emilia Keller
Last Updated: 		01/28/2026
What Was Changed: 	Initial Creation
</summary>
*/
CREATE PROCEDURE [dbo].[sp_insert_servicelist]
(
	@ServiceName			[nvarchar](250),
	@ServiceDescription		[nvarchar](400),
	@ListingRequirements	[nvarchar](400),
	@WebsiteLink			[nvarchar](250),
	@Email					[nvarchar](100),
	@Phone					[nvarchar](20),
	@GeneralAvailability	[nvarchar](400),
	
	@City					[nvarchar](60),
	@USState				[char](2),
	@ZipCode				[int],
	@Address				[nvarchar](100)
)
AS
	BEGIN
	DECLARE @LocationID AS INT
	DECLARE @TotalRows AS INT
	SET @TotalRows = 0
	BEGIN TRANSACTION
		IF @City IS NOT NULL AND @USState IS NOT NULL AND @ZipCode IS NOT NULL AND @Address IS NOT NULL
			BEGIN
				INSERT INTO [Location]
				([City],[USState],[ZipCode],[Address])
				VALUES
				(@City,@USState,@ZipCode,@Address)
				SET @LocationID = SCOPE_IDENTITY()
				SET @TotalRows = @@ROWCOUNT
			END
		ELSE
			BEGIN
				SET @LocationID = NULL
			END
		IF @Email IS NULL OR @Email = ''
			BEGIN
			SET @Email = NULL
			END
		IF @Phone IS NULL OR @Phone = ''
			BEGIN
			SET @Phone = NULL
			END
		INSERT INTO [ServiceList]
			([LocationID],[ServiceName],[ServiceDescription], [ListingRequirements],
			[WebsiteLink], [Email], [Phone],[GeneralAvailability])
			VALUES
			(@LocationID,@ServiceName,@ServiceDescription, @ListingRequirements,
			@WebsiteLink, @Email, @Phone, @GeneralAvailability)
			SET @TotalRows = @TotalRows + @@ROWCOUNT 
	COMMIT TRANSACTION
	--SELECT SCOPE_IDENTITY()
	RETURN @TotalRows
	END
GO



print'' print '*** Creating Procedure sp_select_servicelists_by_active'
GO

/* 
<summary>
Creator: 			Emilia Keller
Created: 			02/04/2026     
Summary: 			Select all servicelists with a certain activation to display in grid view (will default to active)
Last Updated By: 	Emilia Keller
Last Updated: 		02/04/2026
What Was Changed: 	Initial Creation
Note: perhaps return all fields?
</summary>
*/
CREATE PROCEDURE [dbo].[sp_select_servicelists_by_activation]
(
	@Active 				[bit]
)
AS
BEGIN
	SELECT [ServiceListID], [ServiceName], [WebsiteLink], [Email], [Phone]
	FROM [ServiceList]
	WHERE [Active] = @Active
	ORDER BY [ServiceName] ASC
END
GO



print'' print '*** Creating Procedure sp_set_activation_servicelist'
GO
/* 
<summary>
Creator: 			Emilia Keller
Created: 			02/04/2026     
Summary: 			Set a servicelist record to active or deactive.
Last Updated By: 	Emilia Keller
Last Updated: 		02/04/2026
What Was Changed: 	Initial Creation
</summary>
*/
CREATE PROCEDURE [dbo].[sp_set_activation_servicelist]
(
	@Active 				[bit],
	@ServiceListID			[int]
)
AS
BEGIN
	UPDATE [ServiceList]
	SET [Active] = @Active
	WHERE [ServiceListID] = @ServiceListID
	RETURN @@ROWCOUNT
END
GO


print'' print '*** Creating Procedure sp_select_servicelist_by_id'
GO

/* 
<summary>
Creator: 			Emilia Keller
Created: 			02/04/2026     
Summary: 			Select all of a single servicelists info to display in a detailed view.
Last Updated By: 	Emilia Keller
Last Updated: 		02/04/2026
What Was Changed: 	Initial Creation
Note: what happens when Locationid is null?
</summary>
*/
CREATE PROCEDURE [dbo].[sp_select_servicelist_by_id]
(
	@ServiceListID			[int]
)
AS
BEGIN
	IF (SELECT [LocationID] 
			FROM [ServiceList] 
			WHERE [ServiceListID] = @ServiceListID) IS NOT NULL
		BEGIN
			SELECT [ServiceListID], [ServiceName],[ServiceDescription], [ListingRequirements],
			[WebsiteLink], [Email], [Phone],[GeneralAvailability], [City], [USState], [ZipCode], [Address]
			FROM [ServiceList]
			JOIN [Location] ON [ServiceList].[LocationID] = [Location].[LocationID]
			WHERE [ServiceListID] = @ServiceListID
		END
	ELSE
		BEGIN
			SELECT [ServiceListID], [ServiceName],[ServiceDescription], [ListingRequirements],
			[WebsiteLink], [Email], [Phone],[GeneralAvailability]
			FROM [ServiceList]
			WHERE [ServiceListID] = @ServiceListID
		END
END
GO

print'' print '*** Creating Procedure sp_update_servicelist'
GO
/* 
<summary>
Creator: 			Emilia Keller
Created: 			02/07/2026     
Summary:			Update a Service Lists info.
Last Updated By: 	Emilia Keller
Last Updated: 		02/07/2026
What Was Changed: 	Initial Creation
</summary>
*/

CREATE PROCEDURE [dbo].[sp_update_servicelist]
(
	@ServiceListID			[int],
	@ServiceName			[nvarchar](250),
	@ServiceDescription		[nvarchar](400),
	@ListingRequirements	[nvarchar](400),
	@WebsiteLink			[nvarchar](250),
	@Email					[nvarchar](100),
	@Phone					[nvarchar](20),
	@GeneralAvailability	[nvarchar](400),
	
	@City					[nvarchar](60),
	@USState				[char](2),
	@ZipCode				[int],
	@Address				[nvarchar](100)
)
AS
BEGIN
	DECLARE @LocationID AS INT
	SET @LocationID = (SELECT [LocationID] 
			FROM [ServiceList] 
			WHERE [ServiceListID] = @ServiceListID)
	BEGIN TRANSACTION
		UPDATE [ServiceList]
		SET [ServiceName] = @ServiceName,
		[ServiceDescription] = @ServiceDescription,
		[ListingRequirements] = @ListingRequirements,
		[WebsiteLink] = @WebsiteLink,
		[Email] = @Email,
		[Phone] = @Phone,
		[GeneralAvailability] = @GeneralAvailability
		WHERE [ServiceListID] = @ServiceListID
		IF (@LocationID) IS NULL AND @City IS NOT NULL AND @USState IS NOT NULL AND @ZipCode IS NOT NULL AND @Address IS NOT NULL
			BEGIN
				INSERT INTO [Location]
					([City],[USState],[ZipCode],[Address])
					VALUES
					(@City,@USState,@ZipCode,@Address)
					SET @LocationID = SCOPE_IDENTITY()
				UPDATE ServiceList
				SET LocationID = @LocationID
				WHERE [ServiceListID] = @ServiceListID
			END
		ELSE IF (@LocationID) IS NOT NULL AND @City IS NOT NULL AND @USState IS NOT NULL AND @ZipCode IS NOT NULL AND @Address IS NOT NULL
			BEGIN 
				UPDATE [Location]
				SET [City] = @City,
				[USState] = @USState,
				[ZipCode] = @ZipCode,
				[Address] = @Address
				WHERE [LocationID] = @LocationID
			END
	COMMIT TRANSACTION
	SELECT SCOPE_IDENTITY()
END
GO



print'' print '*** Creating Procedure sp_select_servicelists_by_activation_with_locations'
GO
/* 
<summary>
Creator: 			Emilia Keller
Created: 			02/20/2026     
Summary: 			Select all servicelists with locations by activation
Last Updated By: 	Emilia Keller
Last Updated: 		02/20/2026
What Was Changed: 	Initial Creation
</summary>
*/
CREATE PROCEDURE [dbo].[sp_select_servicelists_by_activation_with_locations]
(
	@Active 				[bit],
	@GetLocations			[bit]
)
AS
BEGIN
	IF @GetLocations = 1
	BEGIN
		SELECT [ServiceListID], [ServiceName],[ServiceDescription], [ListingRequirements],
		[WebsiteLink], [Email], [Phone],[GeneralAvailability], [City], [USState], [ZipCode], [Address]
		FROM [ServiceList]
		JOIN [Location] ON [ServiceList].[LocationID] = [Location].[LocationID]
		WHERE [Active] = @Active
		AND [ServiceList].[LocationID] IS NOT NULL
	END
	ELSE
	BEGIN
			SELECT [ServiceListID], [ServiceName],[ServiceDescription], [ListingRequirements],
		[WebsiteLink], [Email], [Phone],[GeneralAvailability]
			FROM [ServiceList]
			WHERE [Active] = @Active
			AND [ServiceList].[LocationID] IS NULL
	END
END
GO

print '' print '*** End Emilia Keller EPK_SP.sql'
GO