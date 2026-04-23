/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			01/26/2026
Summary:			System Log In and Log Out 
Last Updated By:	Cameron Bredberg
Last Updated:		04/23/2026
What Was Changed:	Added summaries to all tables and stored procedures
<Summary>
*/

print '' print '*** Using database communityDb '
GO
USE [communityDb]
GO

print '' print '*** Beginning Mohmed Ahmed Log In and Log Out '
GO



/* ############################ CREATING TABLES ############################# */
/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			01/26/2026
Summary:			Creating user table
<Summary>
*/
print '' print '*** creating User Table ***'
GO
CREATE TABLE [dbo].[User](
	[UserID]			[nvarchar]	(50)	DEFAULT	(NEWID())	NOT NULL,
	[Email]				[nvarchar]	(255)	NOT NULL,
	[PasswordHash]		[nvarchar]	(100)	NOT NULL DEFAULT
'5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8',--password
	[GivenName]			[nvarchar]	(100)	NOT NULL,
	[FamilyName]		[nvarchar]	(100)	NOT NULL,
	[PhoneNumber]		[nvarchar]	(20),
	[ZipCode]			[nvarchar]	(15)	NOT NULL,
	[StreetAddress]		[nvarchar]	(100),
	[IsActive]			[bit]				NOT NULL DEFAULT 1,
	[DateTimeout]		[datetime]			NOT NULL DEFAULT GETDATE(),
	[CreatedAt]			[datetime]			NOT NULL DEFAULT GETDATE(),
	[MessagesStatus]	[bit]				NOT NULL DEFAULT 1,
	CONSTRAINT [pk_userid] PRIMARY KEY ([UserID] ASC),
	CONSTRAINT [ak_user_email] UNIQUE ([Email] ASC)
)
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			01/26/2026
Summary:			Creating role table
<Summary>
*/
print '' print '*** creating Role Table ***'
GO
CREATE TABLE [dbo].[Role](
	[RoleID]		[nvarchar](50)	NOT NULL DEFAULT 'Unassigned',
	[RoleDescription]	[nvarchar](250)	NOT NULL DEFAULT '',
	[IsAdmin]			[bit]		NOT NULL DEFAULT 0,
	[Active]			[bit]		NOT NULL DEFAULT 1,
	CONSTRAINT [pk_roleid] PRIMARY KEY ([RoleID] ASC)
)
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			01/26/2026
Summary:			Creating UserRole join table
<Summary>
*/
print '' print '*** creating UserRole Table ***'
GO
CREATE TABLE [dbo].[UserRole](
	[RoleID]		[nvarchar](50)		NOT NULL,
	[UserID]		[nvarchar](50)		NOT NULL,
	CONSTRAINT [pk_userroleid] PRIMARY KEY ([UserID], [RoleID]),
	CONSTRAINT [fk_userrole_roleid] FOREIGN KEY ([RoleID])
		REFERENCES [Role]([RoleID]),
	CONSTRAINT [fk_userrole_userid] FOREIGN KEY ([UserID])
		REFERENCES [User]([UserID])
)
GO


/* ############################# INSERTING DATA ############################# */

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			01/26/2026
Summary:			insert sample  records to the user table
<Summary>
*/
print '' print '*** inserting sample User records ***'
GO
INSERT INTO [dbo].[User]
    ([UserID], [Email], 
	[GivenName], [FamilyName], [PhoneNumber], [ZipCode], [StreetAddress])
VALUES
    ('11111111-1111-1111-1111-111111111111', 'John.S@CommunityResource.com', 
	'John', 'Smith', '5155551001', '50309', '101 Main St'),
    ('22222222-2222-2222-2222-222222222222', 'Emily.J@CommunityResource.com', 
	'Emily', 'Johnson', '3195551002', '52401', '202 Oak Ave'),
    ('33333333-3333-3333-3333-333333333333', 'Michael.B@CommunityResource.com', 
	'Michael', 'Brown', '3195551003', '52240', '303 College St'),
    ('44444444-4444-4444-4444-444444444444', 'Sarah.W@CommunityResource.com', 
	'Sarah', 'Wilson', '5635551004', '52801', '404 River Rd'),
    ('55555555-5555-5555-5555-555555555555', 'David.M@CommunityResource.com', 
	'David', 'Miller', '7125551005', '51101', '505 Prairie Ln'),
    ('66666666-6666-6666-6666-666666666666', 'Laura.A@CommunityResource.com', 
	'Laura', 'Anderson', '5155551006', '50010', '606 University Blvd');
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			01/26/2026
Summary:			insert sample  records to the role table
<Summary>
*/
print '' print '*** inserting sample Role records ***'
GO
INSERT INTO [dbo].[Role]
([RoleID], [RoleDescription], [IsAdmin])
VALUES
('Admin', 'System Administrator', 1),
('Staff', 'Community Resource Staff', 0),
('Volunteer', 'Community Volunteer', 0),
('Shipping Clerk', 'Shipping Clerk', 0),
('Manager', 'Resource Manager', 0),
('Guest', 'Guest User', 0),
('Banned', 'Banned User', 0),
('Coordinator', 'Resource Coordinator', 0),
('Basic', 'Normal User', 0);
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			01/26/2026
Summary:			insert sample  records to the UserRole table
<Summary>
*/
print '' print '*** inserting sample UserRole records ***'
GO
INSERT INTO [dbo].[UserRole] ([UserID], [RoleID])
VALUES
    ('11111111-1111-1111-1111-111111111111', 'Admin'),          -- John
    ('22222222-2222-2222-2222-222222222222', 'Guest'),          -- Emily
    ('33333333-3333-3333-3333-333333333333', 'Volunteer'),      -- Michael
    ('44444444-4444-4444-4444-444444444444', 'Shipping Clerk'), -- Sarah
    ('55555555-5555-5555-5555-555555555555', 'Coordinator'),    -- David
    ('66666666-6666-6666-6666-666666666666', 'Manager');        -- Laura
GO

/* ####################### CREATING STORED PROCEDURES ####################### */

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			01/26/2026
Summary:			creates procedure to validate a user's email login with their password
<Summary>
*/
print '' print '*** create procedure sp_validate_user_login ***'
GO
CREATE PROCEDURE [dbo].[sp_validate_user_login]
	(
		@Email			[nvarchar](255),
		@PasswordHash	[nvarchar](100)
	)
AS
	BEGIN
		SELECT COUNT([UserID])
		FROM	[User]
		WHERE	[Email] = @Email
			AND	[PasswordHash] = @PasswordHash
			AND [IsActive] = 1
	END
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			01/26/2026
Summary:			creates procedure to return a user's information using their email
<Summary>
*/
print '' print '*** create procedure sp_select_user_by_email ***'
GO
CREATE PROCEDURE [dbo].[sp_select_user_by_email]
	(
		@Email			[nvarchar](255)
	)
AS
	BEGIN
		SELECT
			[UserID],
			[Email],
			[GivenName],
			[FamilyName],
			[PhoneNumber],
			[ZipCode],
			[StreetAddress],
			[IsActive],
			[DateTimeout],
			[CreatedAt],
			[MessagesStatus]
		FROM	[User]
		WHERE	[Email] = @Email
	END
GO

/*
<Summary>
Creator: 			Mohmed Ahmed
Created:			01/26/2026
Summary:			creates procedure to get all of a user's roles using their email
<Summary>
*/
print '' print '*** create procedure sp_select_roles_by_email ***'
GO
CREATE PROCEDURE [dbo].[sp_select_roles_by_email]
	(
		@Email			[nvarchar](255)
	)
AS
	BEGIN
		SELECT [UserRole].[RoleID]
		FROM	[dbo].[UserRole]
			JOIN [User]
				ON [User].[UserID] = [UserRole].[UserID]
		WHERE	[User].[Email] = @Email
	END
GO

print '' print '*** Ending Mohmed Ahmed Log In and Log Out '
GO