USE [communityDB]

/*-------Tables--------*/


/*
<Summary>
Creator:			Gabriel Dillon
Created:			01/26/2026
Summary:			Creation for Zip Table
Last Updated By:	Gabriel Dillon
Last Updated:		1/26/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating Zip Table ***'
GO
CREATE TABLE [dbo].[Zip]
(
	[ZipCode]			[nvarchar](15)			NOT NULL,
	[City]				[nvarchar](15)			NOT NULL,
	[StateAbbreviation] [nvarchar](2)			NOT NULL
	CONSTRAINT [pk_Zip] PRIMARY KEY ([ZipCode])
)
GO


/*
<Summary>
Creator:			Gabriel Dillon
Created:			01/23/2026
Summary:			Insert Sample Data into the Zip Table
Last Updated By:	Gabriel Dillon
Last Updated:		1/23/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** inserting sample Zip records'
GO 
INSERT INTO [dbo].[Zip]
	([ZipCode], [City], [StateAbbreviation])
	VALUES 
		('12345', 'Denver', 'CO'),
		('23456', 'Nashville', 'TN'),
		('34567', 'Phoenix', 'AZ'),
		('45678', 'Seattle', 'WA'),
		('56789', 'Austin', 'TX'),
		('67890', 'Columbus', 'OH'),
		('78901', 'Boston', 'MA'),
		('89012', 'Portland', 'OR')
GO





/* FEATURE #01 PROCEDURE */

/*
<Summary>
Creator:			Gabriel Dillon
Created:			01/23/2026
Summary:			Procedure for getting all users
Last Updated By:	Gabriel Dillon
Last Updated:		1/23/2026	
What Was Changed:	Initial Creation
<Summary>
*/
GO
print '' print '*** create procedure sp_select_users'
GO
CREATE PROCEDURE [dbo].[sp_select_users]
AS
	BEGIN
		SELECT [UserID], [Email], [GivenName], [FamilyName], [PhoneNumber], 
		[ZipCode], [IsActive], [DateTimeout], [CreatedAt], [MessagesStatus]
		FROM [User]
	END
GO


/* FEATURE #02 PROCEDURE */
/*
<Summary>
Creator:	Gabriel Dillon		
Created:	1/26/2026		
Summary:	Procedure for getting a single user by ID	
Last Updated By:	Gabriel Dillon
Last Updated:		1/26/2026	
What Was Changed:	Initial Creation
<Summary>
*/
GO
print '' print '*** create procedure sp_select_user'
GO
CREATE PROCEDURE [dbo].[sp_select_user]
	(
		@UserID		[nvarchar](50)
	)
AS
	BEGIN
		SELECT [UserID], [Email],[GivenName], [FamilyName], [PhoneNumber], 
		[ZipCode], [IsActive], [DateTimeout], [CreatedAt], [MessagesStatus]
		FROM [User]
		WHERE [UserID] = @UserID
	END
GO




/* FEATURE #03 PROCEDURE */
/*
<Summary>
Creator:	Gabriel Dillon	
Created:	02/12/2025		
Summary:	Update a role for an existing user		
Last Updated By:	Gabriel Dillon
Last Updated:		02/12/2025
What Was Changed:	Initial Creation
<Summary>
*/
GO
print '' print '*** create procedure sp_update_role_of_user'
GO
CREATE PROCEDURE [dbo].[sp_update_role_of_user]
	(
		@UserID			[nvarchar](50),
		@Old_RoleID		[nvarchar](50),
		@New_RoleID		[nvarchar](50)
	)
AS
	BEGIN
		UPDATE [UserRole]
		SET [RoleID] = @New_RoleID
		WHERE [UserID] = @UserID
		AND [RoleID] = @Old_RoleID
		RETURN @@ROWCOUNT
	END
GO


DROP PROCEDURE IF EXISTS [dbo].[sp_select_roles]
GO
print '' print '*** create procedure sp_select_roles'
GO
CREATE PROCEDURE [dbo].[sp_select_roles]
AS
	BEGIN
		SELECT [RoleID]
		FROM [Role]
	END
GO




/* FEATURE #04 PROCEDURE */
/*
<Summary>
Creator:	Gabriel Dillon			
Created:	02/14/2026		
Summary:	Add a new role assignment to a user		
Last Updated By:	Gabriel Dillon
Last Updated:		02/24/2026	
What Was Changed:	Initial Creation
<Summary>
*/
GO
print '' print '*** create procedure sp_add_userRole_assignment'
GO
CREATE PROCEDURE [dbo].[sp_add_userRole_assignment]
	(
		@UserID		[nvarchar](50),
		@RoleID		[nvarchar](50)
	)
AS
	BEGIN
		IF NOT EXISTS (SELECT 1 FROM [dbo].[UserRole] WHERE [RoleID] = @RoleID AND [UserID] = @UserID)
		INSERT INTO [dbo].[UserRole] ([RoleID],[UserID])
		VALUES (@RoleID, @UserID)
		RETURN @@ROWCOUNT
	END
GO






/* FEATURE #05 PROCEDURE */
/*
<Summary>
Creator:	Gabriel Dillon		
Created:	02/14/2026		
Summary:	Remove a role assignment from a user in the userRole table.	
Last Updated By: Gabriel Dillon	
Last Updated:	 02/14/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_delete_role_assignment'
GO
CREATE PROCEDURE [dbo].[sp_delete_userRole_assignment]
	(
		@UserID		[nvarchar](50),
		@RoleID		[nvarchar](50)
	)
AS
	BEGIN
		IF EXISTS (SELECT 1 FROM [dbo].[UserRole] WHERE [RoleID] = @RoleID AND [UserID] = @UserID)
		DELETE FROM [UserRole]
		WHERE [UserID] = @UserID
		AND [RoleID] = @RoleID
		RETURN @@ROWCOUNT
	END
GO






/* FEATURE #06 PROCEDURE */
/*
<Summary>
Creator:	Gabriel Dillon		
Created:	02/14/2026		
Summary:	Add a new role to the role table	
Last Updated By:	Gabriel Dillon	
Last Updated:		02/14/2026	
What Was Changed:	Initial Creation
<Summary>
*/
GO
print '' print '*** create procedure sp_add_new_system_role'
GO
CREATE PROCEDURE [dbo].[sp_add_new_system_role]
	(
		@RoleID				[nvarchar](50),
		@RoleDescription 	[nvarchar](250),
		@IsAdmin			[bit]
	)
AS
	BEGIN
		IF NOT EXISTS(SELECT 1 FROM [dbo].[Role] WHERE [RoleID] = @RoleID)
		INSERT INTO [Role] ([RoleID], [RoleDescription], [IsAdmin])
		VALUES (@RoleID, @RoleDescription, @IsAdmin)
	END
GO





/* FEATURE #07 PROCEDURE */
/*
<Summary>
Creator:	Gabriel Dillon		
Created:	02/14/2026		
Summary:	Deactivate a system role from the system		
Last Updated By:	Gabriel Dillon
Last Updated:		02/14/2026
What Was Changed:	Initical Creation
<Summary>
*/
GO
print '' print '*** create procedure sp_deactivate_system_role'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_system_role]
	(
		@RoleID		[nvarchar](50)
	)
AS
	BEGIN
		IF EXISTS(SELECT 1 FROM [dbo].[Role] WHERE [RoleID] = @RoleID)
		UPDATE [dbo].[Role]
		SET [Active] = 0
		WHERE [RoleID] = @RoleID
		RETURN @@ROWCOUNT
	END
GO





/* FEATURE #08 PROCEDURE */
/*
<Summary>
Creator:	Gabriel Dillon
Created:	02/15/2026
Summary:	Reactivates a role that is currently deactivated
Last Updated By: Gabriel Dillon	
Last Updated:	02/15/2026	
What Was Changed:	Initial Creation
<Summary>
*/

GO
print '' print '*** create procedure sp_reactivate_system_role'
GO
CREATE PROCEDURE [dbo].[sp_reactivate_system_role]
	(
		@RoleID		[nvarchar](50)
	)
AS
	BEGIN
		IF EXISTS(SELECT 1 FROM [dbo].[Role] WHERE [RoleID] = @RoleID)
		UPDATE [dbo].[Role]
		SET [Active] = 1
		WHERE [RoleID] = @RoleID
		RETURN @@ROWCOUNT
	END
GO

GO
print '' print '*** create procedure sp_select_role_details'
GO
CREATE PROCEDURE [dbo].[sp_select_role_details]
	(
		@RoleID		[nvarchar](50)
	)
AS
	BEGIN
		SELECT [RoleID], [RoleDescription], [IsAdmin], [Active]
		FROM [Role]
		WHERE [RoleID] = @RoleID
	END
GO


print '' print '*** create procedure sp_select_users_by_role'
GO
CREATE PROCEDURE [dbo].[sp_select_users_by_role]
	(
		@RoleID		[nvarchar](50)
	)
AS
	BEGIN
		SELECT [User].[UserID], [User].[Email], [User].[GivenName], [User].[FamilyName], [User].[PhoneNumber], 
		[User].[ZipCode], [User].[StreetAddress], [User].[IsActive], [User].[DateTimeout], 
		[User].[CreatedAt], [User].[MessagesStatus]
		FROM [User]
		JOIN [UserRole]
		ON [User].[UserID] = [UserRole].[UserID]
		JOIN [Role]
		ON [UserRole].[RoleID] = [Role].[RoleID]
		WHERE [Role].[RoleID] = @RoleID
	END
GO
