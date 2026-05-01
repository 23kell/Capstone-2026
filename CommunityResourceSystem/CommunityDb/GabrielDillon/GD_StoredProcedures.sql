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

/*
<Summary>
Creator:			Gabriel Dillon
Created:			03/06/2026
Summary:			Create Dependency Group Table
Last Updated By:	Gabriel Dillon
Last Updated:		03/06/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating DependencyGroup Table ***'
GO
CREATE TABLE [dbo].[DependencyGroup]
(
	[DependencyGroupID]		[nvarchar](50)			NOT NULL,
	[DependencyDescription]	[nvarchar](500)			NOT NULL,
	[Active] 				[bit]					NOT NULL DEFAULT 1,
	CONSTRAINT [pk_dependencyGroupID] PRIMARY KEY ([DependencyGroupID])
)
GO


/*
<Summary>
Creator:			Gabriel Dillon
Created:			03/06/2026
Summary:			Create User Claim Table
Last Updated By:	Gabriel Dillon
Last Updated:		03/06/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating UserClaim Table ***'
GO
CREATE TABLE [dbo].[UserClaim]
(
	[UserID]			[nvarchar](50)		NOT NULL,
	[DependencyGroupID] [nvarchar](50)		NOT NULL,
	CONSTRAINT [pk_userclaimID] PRIMARY KEY ([UserID], [DependencyGroupID]),
	CONSTRAINT [fk_userrclaim_userid] FOREIGN KEY ([UserID])
		REFERENCES [User]([UserID]),
	CONSTRAINT [fk_userclaim_dependencygroup] FOREIGN KEY ([DependencyGroupID])
		REFERENCES [DependencyGroup]([DependencyGroupID])
)
GO


/*
<Summary>
Creator:			Gabriel Dillon
Created:			03/06/2026
Summary:			Insert sample data into Dependency Group Table
Last Updated By:	Gabriel Dillon
Last Updated:		03/06/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** inserting sample DependencyGroup records'
GO 
INSERT INTO [dbo].[DependencyGroup]
	([DependencyGroupID], [DependencyDescription])
	VALUES 
		('Veteran','Description for Veterans'),
		('Homeless','Description for Homeless'),
		('Economic Hardship','Description for Economic Hardship'),
		('Disabled','Description for Disabled'),
		('Immigrant','Description for Immigrant'),
		('Mental Health Assistance','Description for Mental Health Assistance'),
		('Substance Abuse Assistance','Description for Substance Abuse Assistance'),
		('Elderly', 'Description for Elderly'),
		('Criminal Justice-Involved', 'Description for Criminal Justice-Involve'),
		('Unemployed', 'Description for Unemployed')
GO

/*
<Summary>
Creator:			Gabriel Dillon
Created:			03/06/2026
Summary:			Insert sample data into User Claim Table
Last Updated By:	Gabriel Dillon
Last Updated:		03/06/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** inserting sample UserClaim records'
GO 
INSERT INTO [dbo].[UserClaim]
	([UserID], [DependencyGroupID])
	VALUES
		 ('22222222-2222-2222-2222-222222222222', 'Veteran'),          -- Emily
		 ('33333333-3333-3333-3333-333333333333', 'Homeless'),      -- Michael
		 ('44444444-4444-4444-4444-444444444444', 'Economic Hardship'), -- Sarah
		 ('55555555-5555-5555-5555-555555555555', 'Disabled'),    -- David
		 ('66666666-6666-6666-6666-666666666666', 'Immigrant'),		 -- Laura
		 ('66666666-6666-6666-6666-666666666666', 'Mental Health Assistance'), -- Laura
		 ('66666666-6666-6666-6666-666666666666', 'Substance Abuse Assistance'), -- Laura
		 ('66666666-6666-6666-6666-666666666666', 'Elderly') -- Laura

GO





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

/*
<Summary>
Creator:	Gabriel Dillon
Created:	02/15/2026
Summary:	Gets a list of all the system roles
Last Updated By: Gabriel Dillon	
Last Updated:	02/15/2026	
What Was Changed:	Initial Creation
<Summary>
*/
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


/*
<Summary>
Creator:	Gabriel Dillon
Created:	02/15/2026
Summary:	Select a specific role's details
Last Updated By: Gabriel Dillon	
Last Updated:	02/15/2026	
What Was Changed:	Initial Creation
<Summary>
*/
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


/*
<Summary>
Creator:	Gabriel Dillon
Created:	02/15/2026
Summary:	Gets all of the users by role
Last Updated By: Gabriel Dillon	
Last Updated:	02/15/2026	
What Was Changed:	Initial Creation
<Summary>
*/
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



/*
<Summary>
Creator:	Gabriel Dillon
Created:	03/06/2026
Summary:	Inserts a record into the UserClaim Table
Last Updated By: Gabriel Dillon	
Last Updated:	03/06/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_insert_userclaim'
GO
CREATE PROCEDURE [dbo].[sp_insert_userclaim]
	(
		@UserID				[nvarchar](50),
		@DependencyGroupID	[nvarchar](50)
	)
AS
	BEGIN
		IF NOT EXISTS (SELECT 1 FROM [dbo].[UserClaim] WHERE [UserID] = @UserID AND [DependencyGroupID] = @DependencyGroupID)
		INSERT INTO [dbo].[UserClaim] ([UserID],[DependencyGroupID])
		VALUES (@UserID, @DependencyGroupID)
		RETURN @@ROWCOUNT
	END
GO


/*
<Summary>
Creator:	Gabriel Dillon
Created:	03/06/2026
Summary:	Updates a record in the UserClaim Table
Last Updated By: Gabriel Dillon	
Last Updated:	03/06/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_update_userclaim'
GO
CREATE PROCEDURE [dbo].[sp_update_userclaim]
	(
		@UserID					[nvarchar](50),
		@OldDependencyGroupID	[nvarchar](50),
		@NewDependencyGroupID	[nvarchar](50)
	)
AS
	BEGIN
		UPDATE [UserClaim]
		SET [DependencyGroupID] = @NewDependencyGroupID
		WHERE [UserID] = @UserID
		AND [DependencyGroupID] = @OldDependencyGroupID
		RETURN @@ROWCOUNT
	END
GO


/*
<Summary>
Creator:	Gabriel Dillon
Created:	03/06/2026
Summary:	Deletes a record from the UserClaim Table
Last Updated By: Gabriel Dillon	
Last Updated:	03/06/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_delete_userclaim'
GO
CREATE PROCEDURE [dbo].[sp_delete_userclaim]
	(
		@UserID				[nvarchar](50),
		@DependencyGroupID	[nvarchar](50)
	)
AS
	BEGIN
		IF EXISTS (SELECT 1 FROM [dbo].[UserClaim] WHERE [DependencyGroupID] = @DependencyGroupID AND [UserID] = @UserID)
		DELETE FROM [UserClaim]
		WHERE [UserID] = @UserID
		AND [DependencyGroupID] = @DependencyGroupID
		RETURN @@ROWCOUNT
	END
GO


/*
<Summary>
Creator:	Gabriel Dillon
Created:	03/06/2026
Summary:	Deactivates a Dependency Group from the DependencyGroup Table
Last Updated By: Gabriel Dillon	
Last Updated:	03/06/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_deactivate_dependency_group'
GO
CREATE PROCEDURE [dbo].[sp_deactivate_dependency_group]
	(
		@DependencyGroupID 	[nvarchar](50)
	)
AS
	BEGIN
		IF EXISTS(SELECT 1 FROM [dbo].[DependencyGroup] WHERE [DependencyGroupID] = @DependencyGroupID)
		UPDATE [dbo].[DependencyGroup]
		SET [Active] = 0
		WHERE [DependencyGroupID] = @DependencyGroupID
		RETURN @@ROWCOUNT
	END
GO


/*
<Summary>
Creator:	Gabriel Dillon
Created:	03/06/2026
Summary:	Reactivates a Dependency Group from the DependencyGroup Table
Last Updated By: Gabriel Dillon	
Last Updated:	03/06/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_reactivate_dependency_group'
GO
CREATE PROCEDURE [dbo].[sp_reactivate_dependency_group]
	(
		@DependencyGroupID 	[nvarchar](50)
	)
AS
	BEGIN
		IF EXISTS(SELECT 1 FROM [dbo].[DependencyGroup] WHERE [DependencyGroupID] = @DependencyGroupID)
		UPDATE [dbo].[DependencyGroup]
		SET [Active] = 1
		WHERE [DependencyGroupID] = @DependencyGroupID
		RETURN @@ROWCOUNT
	END
GO


/*
<Summary>
Creator:	Gabriel Dillon
Created:	03/06/2026
Summary:	Gets a list of all of the made user claims
Last Updated By: Gabriel Dillon	
Last Updated:	03/06/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_userclaim_list'
GO
CREATE PROCEDURE [dbo].[sp_select_userclaim_list]
AS
	BEGIN
		SELECT [UserID], [DependencyGroupID]
		FROM [UserClaim]
	END
GO


/*
<Summary>
Creator:	Gabriel Dillon
Created:	03/06/2026
Summary:	Gets a list of all of the user claims of a single user
Last Updated By: Gabriel Dillon	
Last Updated:	03/06/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_userclaim_detail'
GO
CREATE PROCEDURE [dbo].[sp_select_userclaim_detail]
	(
		@UserID		[nvarchar](50)
	)
AS
	BEGIN
		SELECT [UserID], [DependencyGroupID]
		FROM [UserClaim]
		WHERE [UserID] = @UserID
	END
GO





/*
<Summary>
Creator:	Gabriel Dillon
Created:	03/06/2026
Summary:	Inserts UserRole Record for when an account is created
Last Updated By: Gabriel Dillon	
Last Updated:	03/06/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_insert_default_userrole'
GO
CREATE PROCEDURE [dbo].[sp_insert_default_userrole]
	(
		@UserID		[nvarchar](50)
	)
AS
	BEGIN
		IF NOT EXISTS (SELECT 1 FROM [dbo].[UserRole] WHERE [UserID] = @UserID AND [RoleID] = 'Basic')
		INSERT INTO [dbo].[UserRole] ([UserID],[RoleID])
		VALUES (@UserID, 'Basic')
		RETURN @@ROWCOUNT
	END
GO


/*
<Summary>
Creator:	Gabriel Dillon
Created:	03/06/2026
Summary:	Gets a list of all of the Dependency Groups in the system
Last Updated By: Gabriel Dillon	
Last Updated:	03/06/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_dependencygroup_list'
GO
CREATE PROCEDURE [dbo].[sp_select_dependencygroup_list]
AS
	BEGIN
		SELECT [DependencyGroupID], [DependencyDescription], [Active]
		FROM [DependencyGroup]
	END
GO


/*
<Summary>
Creator:	Gabriel Dillon
Created:	03/06/2026
Summary:	Gets a specific Dependency Group's Details
Last Updated By: Gabriel Dillon	
Last Updated:	03/06/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_dependencygroup_detail'
GO
CREATE PROCEDURE [dbo].[sp_select_dependencygroup_detail]
	(
		@DependencyGroupID		[nvarchar](50)
	)
AS
	BEGIN
		SELECT [DependencyGroupID], [DependencyDescription], [Active]
		FROM [DependencyGroup]
		WHERE [DependencyGroupID] = @DependencyGroupID
	END
GO


/*
<Summary>
Creator:	Gabriel Dillon
Created:	03/06/2026
Summary:	Gets a list of users with a specific dependency group assigned
Last Updated By: Gabriel Dillon	
Last Updated:	03/06/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** create procedure sp_select_users_by_dependencygroup'
GO
CREATE PROCEDURE [dbo].[sp_select_users_by_dependencygroup]
	(
		@DependencyGroupID		[nvarchar](50)
	)
AS
	BEGIN
		SELECT [User].[UserID], [User].[Email], [User].[GivenName], [User].[FamilyName], [User].[PhoneNumber], 
		[User].[ZipCode], [User].[StreetAddress], [User].[IsActive], [User].[DateTimeout], 
		[User].[CreatedAt], [User].[MessagesStatus]
		FROM [User]
		JOIN [UserClaim]
		ON [User].[UserID] = [UserClaim].[UserID]
		JOIN [DependencyGroup]
		ON [UserClaim].[DependencyGroupID] = [DependencyGroup].[DependencyGroupID]
		WHERE [DependencyGroup].[DependencyGroupID] = @DependencyGroupID
	END
GO


