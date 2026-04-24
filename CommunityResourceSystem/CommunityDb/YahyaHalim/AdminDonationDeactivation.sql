print 'YAHYA HALIM ADMIN DONATION DEACTIVATION CODE BEGINS'
GO
print '' print '*** Using communityDb'
GO
USE [communityDb]
GO

print '' print '*** Starting Yahya Halim Admin Donation Deactivation scripts'
GO

-- Simplified table (removed redundant fields, kept only essentials)
print '' print '*** Creating the DonationDeactivationRequest table'
GO
CREATE TABLE [dbo].[DonationDeactivationRequest] (
    [DeactivationRequestID] [nvarchar](50) NOT NULL,
    [DonationID] [nvarchar](50) NOT NULL,
    [UserID] [nvarchar](50) NOT NULL,
    [RequestReason] [nvarchar](1000) NULL,
    [RequestDate] [datetime] NOT NULL DEFAULT GETDATE(),
    [Status] [nvarchar](50) NOT NULL DEFAULT 'Pending',
    [AdminID] [nvarchar](50) NULL,
    [ProcessedDate] [datetime] NULL,
    [AdminNotes] [nvarchar](1000) NULL,
    CONSTRAINT [pk_donationdeactivationrequestid] PRIMARY KEY ([DeactivationRequestID] ASC),
    CONSTRAINT [fk_donationdeactivationrequest_donationid] FOREIGN KEY ([DonationID])
        REFERENCES [dbo].[Donation]([DonationID]),
    CONSTRAINT [fk_donationdeactivationrequest_userid] FOREIGN KEY ([UserID])
        REFERENCES [dbo].[User]([UserID]),
    CONSTRAINT [fk_donationdeactivationrequest_adminid] FOREIGN KEY ([AdminID])
        REFERENCES [dbo].[User]([UserID])
);
GO

-- Simple request procedure - no validation, just insert
print '' print '*** create procedure sp_request_donation_deactivation'
GO
CREATE PROCEDURE [dbo].[sp_request_donation_deactivation]
    @DeactivationRequestID [nvarchar](50),
    @DonationID [nvarchar](50),
    @UserID [nvarchar](50),
    @RequestReason [nvarchar](1000)
AS
    INSERT INTO [dbo].[DonationDeactivationRequest] 
    ([DeactivationRequestID], [DonationID], [UserID], [RequestReason], [RequestDate], [Status])
    VALUES (@DeactivationRequestID, @DonationID, @UserID, @RequestReason, GETDATE(), 'Pending')
    
    SELECT 1 AS Result
GO

-- Simple admin approval - direct update
print '' print '*** create procedure sp_admin_approve_donation_deactivation'
GO
CREATE PROCEDURE [dbo].[sp_admin_approve_donation_deactivation]
    @DeactivationRequestID [nvarchar](50),
    @AdminID [nvarchar](50),
    @AdminNotes [nvarchar](1000)
AS
    -- Deactivate donation
    UPDATE [dbo].[Donation]
    SET [Active] = 0
    WHERE [DonationID] = (
        SELECT [DonationID] FROM [dbo].[DonationDeactivationRequest] 
        WHERE [DeactivationRequestID] = @DeactivationRequestID
    )
    
    -- Update request status
    UPDATE [dbo].[DonationDeactivationRequest]
    SET [Status] = 'Approved', [AdminID] = @AdminID, [ProcessedDate] = GETDATE(), [AdminNotes] = @AdminNotes
    WHERE [DeactivationRequestID] = @DeactivationRequestID
    
    SELECT 1 AS Result
GO

-- Simple admin rejection
print '' print '*** create procedure sp_admin_reject_donation_deactivation'
GO
CREATE PROCEDURE [dbo].[sp_admin_reject_donation_deactivation]
    @DeactivationRequestID [nvarchar](50),
    @AdminID [nvarchar](50),
    @AdminNotes [nvarchar](1000)
AS
    UPDATE [dbo].[DonationDeactivationRequest]
    SET [Status] = 'Rejected', [AdminID] = @AdminID, [ProcessedDate] = GETDATE(), [AdminNotes] = @AdminNotes
    WHERE [DeactivationRequestID] = @DeactivationRequestID
    
    SELECT 1 AS Result
GO

-- Simple select pending requests
print '' print '*** create procedure sp_select_pending_deactivation_requests'
GO
CREATE PROCEDURE [dbo].[sp_select_pending_deactivation_requests]
AS
    SELECT * FROM [dbo].[DonationDeactivationRequest] WHERE [Status] = 'Pending' ORDER BY [RequestDate]
GO

-- Simple user request history
print '' print '*** create procedure sp_select_user_deactivation_requests'
GO
CREATE PROCEDURE [dbo].[sp_select_user_deactivation_requests]
    @UserID [nvarchar](50)
AS
    SELECT * FROM [dbo].[DonationDeactivationRequest] WHERE [UserID] = @UserID ORDER BY [RequestDate] DESC
GO

print '' print '*** create procedure sp_select_all_deactivation_requests'
GO
CREATE PROCEDURE [dbo].[sp_select_all_deactivation_requests]
AS
    SELECT * FROM [dbo].[DonationDeactivationRequest] ORDER BY [RequestDate] DESC
GO

print '' print '*** Inserting sample records'
GO
INSERT INTO [dbo].[DonationDeactivationRequest] 
([DeactivationRequestID], [DonationID], [UserID], [RequestReason], [RequestDate], [Status])
VALUES
('DR-001', '1001', '11111111-1111-1111-1111-111111111111', 'No longer able to fulfill', DATEADD(day, -2, GETDATE()), 'Pending'),
('DR-002', '1002', '11111111-1111-1111-1111-111111111111', 'Moving out of state', DATEADD(day, -1, GETDATE()), 'Approved'),
('DR-003', '1003', '22222222-2222-2222-2222-222222222222', 'Financial constraints', DATEADD(day, -3, GETDATE()), 'Rejected')
GO

print '' print '*** Ending Yahya Halim Admin Donation Deactivation scripts'
GO