print '' print '*** using communityDb'
GO
USE [communityDb]
GO
print '' print '*** Beginning Cooper Wilson '
GO

/*
<summary>
Creator: Cooper Wilson
Created: 03/05/2026
Summary: Selects all of a users donation requests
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
