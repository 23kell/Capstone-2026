print '' print '*** using communityDb'
GO
USE [communityDb]
GO

/*
<Summary>
Creator:            Luke Hackman
Created:            02/19/2026
Summary:            Password Reset via Email Code
Last Updated By:
Last Updated:
What Was Changed:   Initial Creation
<Summary>
*/

/* ############################ CREATING TABLES ############################# */

print '' print '*** creating UserOTPCode Table ***'
GO
CREATE TABLE [dbo].[UserOTPCode](
    [OTPCodeID]     [int]           NOT NULL IDENTITY(1,1),
    [UserID]        [nvarchar](50)  NOT NULL,
    [OTPCode]       [nvarchar](6)   NOT NULL,
    [CreatedAt]     [datetime]      NOT NULL DEFAULT GETDATE(),
    [ExpiresAt]     [datetime]      NOT NULL DEFAULT DATEADD(MINUTE, 10, GETDATE()),
    [IsUsed]        [bit]           NOT NULL DEFAULT 0,
    CONSTRAINT [pk_otpcodeid] PRIMARY KEY ([OTPCodeID] ASC),
    CONSTRAINT [fk_userotp_userid] FOREIGN KEY ([UserID])
        REFERENCES [User]([UserID])
)
GO

/* ####################### CREATING STORED PROCEDURES ####################### */

print '' print '*** create procedure sp_insert_user_otp ***'
GO
CREATE PROCEDURE [dbo].[sp_insert_user_otp]
    (
        @Email      [nvarchar](255),
        @OTPCode    [nvarchar](6)
    )
AS
    BEGIN
        DECLARE @UserID [nvarchar](50)

        SELECT @UserID = [UserID]
        FROM [dbo].[User]
        WHERE [Email] = @Email
            AND [IsActive] = 1

        IF @UserID IS NULL
            RETURN

        UPDATE [dbo].[UserOTPCode]
        SET    [IsUsed] = 1
        WHERE  [UserID] = @UserID
            AND [IsUsed] = 0

        INSERT INTO [dbo].[UserOTPCode]
            ([UserID], [OTPCode])
        VALUES
            (@UserID, @OTPCode)
    END
GO

print '' print '*** create procedure sp_select_otp_by_email ***'
GO
CREATE PROCEDURE [dbo].[sp_select_otp_by_email]
    (
        @Email [nvarchar](255)
    )
AS
    BEGIN
        SELECT  [UserOTPCode].[OTPCodeID],
                [UserOTPCode].[OTPCode],
                [UserOTPCode].[ExpiresAt],
                [UserOTPCode].[IsUsed]
        FROM    [dbo].[UserOTPCode]
                JOIN [dbo].[User]
                    ON [User].[UserID] = [UserOTPCode].[UserID]
        WHERE   [User].[Email] = @Email
            AND [UserOTPCode].[IsUsed] = 0
            AND [UserOTPCode].[ExpiresAt] > GETDATE()
    END
GO

print '' print '*** create procedure sp_set_otp_used ***'
GO
CREATE PROCEDURE [dbo].[sp_set_otp_used]
    (
        @OTPCodeID [int]
    )
AS
    BEGIN
        UPDATE [dbo].[UserOTPCode]
        SET    [IsUsed] = 1
        WHERE  [OTPCodeID] = @OTPCodeID
    END
GO

-- SEPERATE RESET PASSWORD VIA EMAIL
print '' print '*** create procedure sp_reset_user_password_via_email ***'
GO
CREATE PROCEDURE [dbo].[sp_reset_user_password_via_email]
    (
        @UserID          [nvarchar](50),
        @NewPasswordHash [nvarchar](100)
    )
AS
    BEGIN
        UPDATE [dbo].[User]
        SET    [PasswordHash] = @NewPasswordHash
        WHERE  [UserID] = @UserID
            AND [IsActive] = 1
    END
GO

/* ####################### INSERTING ACTIVE EMAIL FOR TESTING ####################### */

INSERT INTO [dbo].[User]
    ([UserID], [Email],
    [GivenName], [FamilyName], [PhoneNumber], [ZipCode], [StreetAddress])
VALUES
    ('77777777-7777-7777-7777-777777777777', 'qkJ5T1z5D9@gmail.com',
    'OTP', 'Sender', '5155551007', '50309', '101 Main St')
GO

INSERT INTO [dbo].[UserRole] ([UserID], [RoleID])
VALUES ('77777777-7777-7777-7777-777777777777', 'Volunteer')
GO


