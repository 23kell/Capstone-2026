/*
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Creates stored procedures to handle donation requests
Last Updated By: Cameron Bredberg
Last Updated: 04/23/2026
What Was Changed: Added head summary
</summary>
*/

print '' print '*** using communityDb'
GO
USE [communityDb]
GO

SET QUOTED_IDENTIFIER ON
GO
SET ANSI_NULLS ON
GO

print '' print '*** Beginning Cooper Wilson '
GO

/*
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Selects all of a users donation requests that are active
Last Updated By: Cooper Wilson
Last Updated: 03/05/2026
What Was Changed: Initial Creation
</summary>
*/
print '' print '*** create procedure sp_select_users_donation_requests ***'
GO
CREATE PROCEDURE [dbo].[sp_select_user_donation_requests]
	(
		@UserID			[NVARCHAR](50)
	)
AS
	BEGIN
		SELECT 
			[DonationRequestID]
			, [UserID]
			, [StreetAddress]
			, [City]
			, [State]
			, [ZipCode]
			, [StatusID]
			, [PickupDeliveryDetailsID]
			, [RequestDate]
			, [IsActive]
		FROM	[DonationRequest]
		WHERE	[UserID] = @UserID
		AND		[IsActive] = 1 
		ORDER BY [RequestDate] DESC
	END
GO

/*
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Selects all info of a PickupDeliveryDetail
Last Updated By: Cooper Wilson
Last Updated: 03/05/2026
What Was Changed: Initial Creation
</summary>
*/
print '' print '*** create procedure sp_select_donationrequests_pickupdeliverydetail ***'
GO
CREATE PROCEDURE [dbo].[sp_select_donationrequests_pickupdeliverydetail]
	(
		@PickupDeliveryDetailID			[INT]
	)
AS
	BEGIN
		SELECT 
			[PickupDeliveryDetailID]
			, [UserID]
			, [StatusID]
			, [StreetAddress]
			, [City]
			, [State]
			, [ZipCode]
			, [SpecialInstruction]
		FROM	[PickupDeliveryDetail]
		WHERE	[PickupDeliveryDetailID] = @PickupDeliveryDetailID
	END
GO


/*
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Selects all the donation request lines for a donation request
Last Updated By: Cooper Wilson
Last Updated: 03/05/2026
What Was Changed: Initial Creation
</summary>
*/
print '' print '*** create procedure sp_select_donation_request_lines ***'
GO
CREATE PROCEDURE [dbo].[sp_select_donation_request_lines]
	(
		@DonationRequestID			[INT]
	)
AS
	BEGIN
		SELECT
			[DonationRequestLineID]
			, [ItemID]
			, [Quantity]
			, [Perishable]
			, [StatusID]
		FROM [DonationRequestLine]
		WHERE [DonationRequestID] = @DonationRequestID
	END
GO


/*
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Selects a donation request based on its id
Last Updated By: Cooper Wilson
Last Updated: 03/05/2026
What Was Changed: Initial Creation
</summary>
*/
print '' print '*** create procedure sp_select_donation_request_by_donation_request_id ***'
GO
CREATE PROCEDURE [dbo].[sp_select_donation_request_by_donationrequestid]
	(
		@DonationRequestID			[INT]
	)
AS
	BEGIN
		SELECT 
			[DonationRequestID]
			, [UserID]
			, [StreetAddress]
			, [City]
			, [State]
			, [ZipCode]
			, [StatusID]
			, [PickupDeliveryDetailsID]
			, [RequestDate]
			, [IsActive]
		FROM	[DonationRequest]
		WHERE	[DonationRequestID] = @DonationRequestID
	END
GO


/*
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Deactivates a donation request
Last Updated By: Cooper Wilson
Last Updated: 03/05/2026
What Was Changed: Initial Creation
</summary>
*/
print '' print '*** create procedure sp_deactivate_donation_request_by_id ***'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_donation_request_by_id]
	(
		@DonationRequestID			[INT]
	)
AS
	BEGIN
		UPDATE [DonationRequest]
		SET [IsActive] = 0
		WHERE [DonationRequestID] = @DonationRequestID
		RETURN @@ROWCOUNT;
	END
GO


/*
<summary>
Creator: Cooper Wilson
Created: 03/26/2026
Summary: Updates a donation request
Last Updated By: Cooper Wilson
Last Updated: 03/26/2026
What Was Changed: Initial Creation
</summary>
*/
print '' print '*** create procedure sp_update_donation_request'
GO
CREATE PROCEDURE [dbo].[sp_update_donation_request]
(
	@DonationRequestID         [INT]          
	, @NewStreetAddress             [NVARCHAR](150)
	, @NewCity                      [NVARCHAR](100)
	, @NewState                     [NVARCHAR](50) 
	, @NewZipCode                   [NVARCHAR](10) 
	, @NewStatusID                  [NVARCHAR](50) 
    , @NewRequestDate               [DATE]         
	
	, @OldStreetAddress             [NVARCHAR](150)
	, @OldCity                      [NVARCHAR](100)
	, @OldState                     [NVARCHAR](50) 
	, @OldZipCode                   [NVARCHAR](10) 
	, @OldStatusID                  [NVARCHAR](50) 
    , @OldRequestDate               [DATE]         
)
AS
	BEGIN
		UPDATE [DonationRequest]
		SET 
			[StreetAddress] = @NewStreetAddress
			, [City] = @NewCity
			, [State] = @NewState
			, [ZipCode] = @NewZipCode
			, [StatusID] = @NewStatusID
			, [RequestDate] = @NewRequestDate
		WHERE [DonationRequestID] = @DonationRequestID
			AND [StreetAddress] = @OldStreetAddress
			AND [City] = @OldCity
			AND [State] = @OldState
			AND [ZipCode] = @OldZipCode
			AND [StatusID] = @OldStatusID
			AND [RequestDate] = @OldRequestDate
		RETURN @@ROWCOUNT
	END
GO


/*
<summary>
Creator: Cooper Wilson
Created: 03/26/2026
Summary: Deletes a donation request line
Last Updated By: Cooper Wilson
Last Updated: 03/26/2026
What Was Changed: Initial Creation
</summary>
*/
print '' print '*** create procedure sp_delete_donation_request_line'
GO
CREATE PROCEDURE [dbo].[sp_delete_donation_request_line]
(
	@DonationRequestLineID [INT]
)
AS
	BEGIN
		DELETE FROM [DonationRequestLine]
		WHERE [DonationRequestLineID] = @DonationRequestLineID
		RETURN @@ROWCOUNT
	END
GO


/*
<summary>
Creator: Cooper Wilson
Created: 03/26/2026
Summary: Updates a pickup delivery detail
Last Updated By: Cooper Wilson
Last Updated: 03/26/2026
What Was Changed: Initial Creation
</summary>
*/
print '' print '*** create procedure sp_update_pickup_delivery_detail'
GO
CREATE PROCEDURE [dbo].[sp_update_pickup_delivery_detail]
(
	@PickupDeliveryDetailID [INT]
	, @NewStatusID          [NVARCHAR](50)         
	, @NewStreetAddress     [NVARCHAR](150)        
	, @NewCity              [NVARCHAR](100)        
	, @NewState             [NVARCHAR](50)         
    , @NewZipCode           [NVARCHAR](10)         
	
	, @OldStatusID          [NVARCHAR](50)         
	, @OldStreetAddress     [NVARCHAR](150)        
	, @OldCity              [NVARCHAR](100)        
	, @OldState             [NVARCHAR](50)         
    , @OldZipCode           [NVARCHAR](10)         
)
AS
	BEGIN
		UPDATE [PickupDeliveryDetail]
		SET 
			[StatusID] = @NewStatusID
			, [StreetAddress] = @NewStreetAddress
			, [City] = @NewCity
			, [State] = @NewState
			, [ZipCode] = @NewZipCode
		WHERE [PickupDeliveryDetailID] = @PickupDeliveryDetailID
			AND [StatusID] = @OldStatusID
			AND [StreetAddress] = @OldStreetAddress
			AND [City] = @OldCity
			AND [State] = @OldState
			AND [ZipCode] = @OldZipCode
		RETURN @@ROWCOUNT
	END
GO


/*
<summary>
Creator: Yahya Halim
Created: 04/16/2026
Summary: Gets all active donation requests that have expired based on days parameter
Last Updated By: Yahya Halim
Last Updated: 04/16/2026
What Was Changed: Initial Creation - UC-EPK-02
</summary>
*/
print '' print '*** create procedure sp_select_expired_donation_requests ***'
GO
CREATE PROCEDURE [dbo].[sp_select_expired_donation_requests]
	(
		@DaysThreshold			[INT] = 30
	)
AS
	BEGIN
		SELECT 
			[DonationRequest].[DonationRequestID],
			[DonationRequest].[UserID],
			[User].[Email],
			[User].[GivenName],
			[User].[FamilyName],
			[DonationRequest].[StreetAddress],
			[DonationRequest].[City],
			[DonationRequest].[State],
			[DonationRequest].[ZipCode],
			[DonationRequest].[StatusID],
			[DonationRequest].[PickupDeliveryDetailsID],
			[DonationRequest].[RequestDate],
			[DonationRequest].[IsActive],
			STUFF((
				SELECT ', ' + [DonationRequestLine].[ItemID] + ' (Qty: ' + CAST([DonationRequestLine].[Quantity] AS NVARCHAR(10)) + ')'
				FROM [DonationRequestLine]
				WHERE [DonationRequestLine].[DonationRequestID] = [DonationRequest].[DonationRequestID]
				FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS ItemsSummary
		FROM [DonationRequest]
		INNER JOIN [User] ON [DonationRequest].[UserID] = [User].[UserID]
		WHERE [DonationRequest].[IsActive] = 1
			AND [DonationRequest].[StatusID] = 'Pending'
			AND DATEDIFF(DAY, [DonationRequest].[RequestDate], GETDATE()) > @DaysThreshold
		ORDER BY [DonationRequest].[RequestDate] ASC
	END
GO

/*
<summary>
Creator: Yahya Halim
Created: 04/16/2026
Summary: Updates a donation request status to Expired
Last Updated By: Yahya Halim
Last Updated: 04/16/2026
What Was Changed: Initial Creation - UC-EPK-02
</summary>
*/
print '' print '*** create procedure sp_update_donation_request_to_expired ***'
GO
CREATE PROCEDURE [dbo].[sp_update_donation_request_to_expired]
	(
		@DonationRequestID			[INT]
	)
AS
	BEGIN
		UPDATE [DonationRequest]
		SET [StatusID] = 'Expired'
		WHERE [DonationRequestID] = @DonationRequestID
			AND [IsActive] = 1
			AND [StatusID] = 'Pending'
		RETURN @@ROWCOUNT;
	END
GO
