/*
<Summary>
Creator: Yahya Halim
Created: 03/05/2026
Summary: SQL stored procedures for the View Request Status feature (UC-VRS-01).
         Provides supporting queries to view detailed status of donation requests.
Last Updated By: Yahya Halim
Last Updated: 03/05/2026
What Was Changed: Initial Creation
<Summary>
*/

PRINT '' PRINT '*** using database communityDb ***'
GO
USE [communityDb]
GO

PRINT '' PRINT '*** creating sp_select_donation_request_by_id ***'
GO

CREATE PROCEDURE [dbo].[sp_select_donation_request_by_id]
(
    @DonationRequestID INT
)
AS
BEGIN
    SELECT
        [DonationRequestID],
        [UserID],
        [StatusID],
        [PickupDeliveryDetailsID],
        [RequestDate]
    FROM [dbo].[DonationRequest]
    WHERE [DonationRequestID] = @DonationRequestID
END
GO
