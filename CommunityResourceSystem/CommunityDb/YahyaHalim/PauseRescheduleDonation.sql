print 'YAHYA HALIM CODE BEGINS - PAUSE/RESCHEDULE DONATION FEATURE'
GO
USE [communityDb]
GO


/*
<Summary>
Creator: Yahya Halim

Created:
03/02/2026

Summary:
	Stored procedure for pausing and rescheduling planned donations.
	This implements UC-PRD-01: Reschedule A Planned Donation.

Last Updated By: Yahya Halim

Last Updated:
03/02/2026

What Was Changed:
	Initial creation - Added reschedule donation functionality.
<Summary>
*/
print '' print '*** create procedure sp_pause_reschedule_donation'
GO
CREATE PROCEDURE [dbo].[sp_pause_reschedule_donation]
	(
		-- Record Search Key
		@DonationID				[nvarchar](50),
		
		-- Existing Value(s)
		@CurrentDonationDate	[date],
		@CurrentStatus			[nvarchar](50),
		@CurrentNotes			[text],
		
		-- New Value(s)
		@NewDonationDate		[date],
		@NewStatus				[nvarchar](50),
		@NewNotes				[text]
	)
AS
	BEGIN
		UPDATE [dbo].[Donation]
		
		SET [DonationDate] = @NewDonationDate,
			[Status] = @NewStatus,
			[Notes] = @NewNotes,
			[UpdatedAt] = GETDATE()
			
		WHERE [DonationID] = @DonationID
		  AND [Status] = @CurrentStatus
		  AND [DonationDate] = @CurrentDonationDate
		  AND (CAST([Notes] AS NVARCHAR(MAX)) = CAST(@CurrentNotes AS NVARCHAR(MAX)) 
		   OR ([Notes] IS NULL AND @CurrentNotes IS NULL))
		  AND [Active] = 1
		   
		SELECT @@ROWCOUNT AS RowsAffected
	END
GO


print '' print '*** Inserting sample donation records for pause/reschedule testing'
GO
INSERT INTO [dbo].[Donation] 
(
    [DonationID],
    [UserID],
    [Email],
    [DonationDescription],
    [DonationDate],
    [ProviderID],
    [Status],
    [HandoffType],
    [Notes]
)
VALUES
(	
    '3001', 
    '11111111-1111-1111-1111-111111111111', 
    'john.s@communityresource.com',
    'Food Bank Donation - Canned Goods',
    DATEADD(day, 7, GETDATE()),
    '47474747-4747-4747-4747-474747474747', 
    'Pending',
    'Drop-off',
    'Initial donation record'
),
(	
    '3002', 
    '11111111-1111-1111-1111-111111111111', 
    'john.s@communityresource.com',
    'Winter Clothing Drive',
    DATEADD(day, 14, GETDATE()),
    '47474747-4747-4747-4747-474747474747', 
    'Approved',
    'Pick-up',
    'Scheduled for pickup'
),
(	
    '3003', 
    '22222222-2222-2222-2222-222222222222', 
    'emily.j@communityresource.com',
    'School Supplies Donation',
    DATEADD(day, 21, GETDATE()),
    '56565656-5656-5656-5656-565656565656', 
    'Pending',
    'Drop-off',
    'Backpacks and notebooks'
),
(	
    '3004', 
    '33333333-3333-3333-3333-333333333333', 
    'michael.b@communityresource.com',
    'Pet Food Donation',
    DATEADD(day, 5, GETDATE()),
    '35353535-3535-3535-3535-353535353535', 
    'Approved',
    'Drop-off',
    'Dog and cat food'
),
(	
    '3005', 
    '44444444-4444-4444-4444-444444444444', 
    'sarah.w@communityresource.com',
    'Baby Supplies Donation',
    DATEADD(day, 10, GETDATE()),
    '47474747-4747-4747-4747-474747474747', 
    'Pending',
    'Pick-up',
    'Diapers and formula'
),
(	
    '3006', 
    '11111111-1111-1111-1111-111111111111', 
    'john.s@communityresource.com',
    'Furniture Donation',
    DATEADD(day, -5, GETDATE()), -- Past date - should not be reschedulable
    '47474747-4747-4747-4747-474747474747', 
    'Completed',
    'Pick-up',
    'Already completed'
),
(	
    '3007', 
    '22222222-2222-2222-2222-222222222222', 
    'emily.j@communityresource.com',
    'Book Donation',
    DATEADD(day, 30, GETDATE()),
    '56565656-5656-5656-5656-565656565656', 
    'Paused',
    'Drop-off',
    'Currently paused by user'
);
GO

print '' print '*** Sample data inserted successfully'
GO