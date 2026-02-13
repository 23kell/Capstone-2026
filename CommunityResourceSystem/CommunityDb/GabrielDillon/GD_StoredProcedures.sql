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
Created:			01/23/2026
Summary:			Creation for User Table
Last Updated By:	Gabriel Dillon
Last Updated:		1/23/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** creating UserAccount Table ***'
GO
CREATE TABLE [dbo].[UserAccount]
(
	[UserId]		[nvarchar](50)			NOT NULL,
	[Email]			[nvarchar](255)			NOT NULL,
	[PasswordHash]	[nvarchar](100)			NOT NULL DEFAULT '9c9064c59f1ffa2e174ee754d2979be80dd30db552ec03e7e327e9b1a4bd594e',
	[GivenName]		[nvarchar](100)			NOT NULL,
	[FamilyName]	[nvarchar](100)			NOT NULL,
	[PhoneNumber]	[nvarchar](20)			    NULL,
	[ZipCode]		[nvarchar](15)			NOT NULL,
	[IsActive]		[bit]					NOT NULL ,
	[DateTimeout]	[datetime]				    NULL,
	[CreatedAt]		[datetime]				NOT NULL DEFAULT GETDATE(),
	[MessagesStatus] [bit]					NOT NULL DEFAULT 1,
	CONSTRAINT [pk_UserAccount_UserId] PRIMARY KEY([UserId] ASC),
	CONSTRAINT [fk_ZipCode] FOREIGN KEY ([ZipCode]) REFERENCES [dbo].[Zip]([ZipCode])
)
GO





/*
<Summary>
Creator:			Gabriel Dillon
Created:			01/23/2026
Summary:			Insert Sample Data into the User Table
Last Updated By:	Gabriel Dillon
Last Updated:		1/23/2026	
What Was Changed:	Initial Creation
<Summary>
*/
print '' print '*** inserting sample UserAccount records'
GO 
INSERT INTO [dbo].[UserAccount]
	([UserID], [Email], [GivenName], [FamilyName], [PhoneNumber], [ZipCode], [IsActive], [DateTimeout])
	VALUES 
		('0', 'testUser1@gmail.com', 'testName1', 'userTest1', '111-222-3333', '12345', 1, GETDATE()),
		('1', 'testUser1@gmail.com', 'testName2', 'userTest1', '222-333-4444', '23456', 1, GETDATE()),
		('2', 'testUser1@gmail.com', 'testName3', 'userTest1', '333-444-5555', '34567', 1, GETDATE()),
		('3', 'testUser1@gmail.com', 'testName4', 'userTest1', '444-555-6666', '45678', 1, GETDATE()),
		('4', 'testUser1@gmail.com', 'testName5', 'userTest1', '555-666-7777', '56789', 1, GETDATE()),
		('5', 'testUser1@gmail.com', 'testName6', 'userTest1', '777-888-9999', '67890', 1, GETDATE()),
		('6', 'testUser1@gmail.com', 'testName7', 'userTest1', '888-999-0000', '78901', 1, GETDATE())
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
DROP PROCEDURE IF EXISTS [dbo].[sp_select_users]
GO
print '' print '*** create procedure sp_select_users'
GO
CREATE PROCEDURE [dbo].[sp_select_users]
AS
	BEGIN
		SELECT [UserID], [Email], [GivenName], [FamilyName], [PhoneNumber], 
		[ZipCode], [IsActive], [DateTimeout], [CreatedAt], [MessagesStatus]
		FROM [UserAccount]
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

DROP PROCEDURE IF EXISTS [dbo].[sp_select_user]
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
		FROM [UserAccount]
		WHERE [UserID] = @UserID
	END
GO




/* FEATURE #03 PROCEDURE */
/*
<Summary>
Creator:			
Created:			
Summary:			
Last Updated By:	
Last Updated:			
What Was Changed:	
<Summary>
*/

/*
GO
print '' print '*** create procedure ___'
GO
CREATE PROCEDURE [dbo].[___]
	(
	
	)
AS
	BEGIN
	
	END
GO
*/





/* FEATURE #04 PROCEDURE */
/*
<Summary>
Creator:			
Created:			
Summary:			
Last Updated By:	
Last Updated:			
What Was Changed:	
<Summary>
*/

/*
GO
print '' print '*** create procedure ___'
GO
CREATE PROCEDURE [dbo].[___]
	(
	
	)
AS
	BEGIN
	
	END
GO
*/






/* FEATURE #05 PROCEDURE */
/*
<Summary>
Creator:			
Created:			
Summary:			
Last Updated By:	
Last Updated:			
What Was Changed:	
<Summary>
*/

/*
GO
print '' print '*** create procedure ___'
GO
CREATE PROCEDURE [dbo].[___]
	(
	
	)
AS
	BEGIN
	
	END
GO
*/





/* FEATURE #06 PROCEDURE */
/*
<Summary>
Creator:			
Created:			
Summary:			
Last Updated By:	
Last Updated:			
What Was Changed:	
<Summary>
*/

/*
GO
print '' print '*** create procedure ___'
GO
CREATE PROCEDURE [dbo].[___]
	(
	
	)
AS
	BEGIN
	
	END
GO
*/





/* FEATURE #07 PROCEDURE */
/*
<Summary>
Creator:			
Created:			
Summary:			
Last Updated By:	
Last Updated:			
What Was Changed:	
<Summary>
*/

/*
GO
print '' print '*** create procedure ___'
GO
CREATE PROCEDURE [dbo].[___]
	(
	
	)
AS
	BEGIN
	
	END
GO
*/





/* FEATURE #08 PROCEDURE */
/*
<Summary>
Creator:			
Created:			
Summary:			
Last Updated By:	
Last Updated:			
What Was Changed:	
<Summary>
*/

/*
GO
print '' print '*** create procedure ___'
GO
CREATE PROCEDURE [dbo].[___]
	(
	
	)
AS
	BEGIN
	
	END
GO
*/






/* FEATURE #09 PROCEDURE */
/*
<Summary>
Creator:			
Created:			
Summary:			
Last Updated By:	
Last Updated:			
What Was Changed:	
<Summary>
*/

/*
GO
print '' print '*** create procedure ___'
GO
CREATE PROCEDURE [dbo].[___]
	(
	
	)
AS
	BEGIN
	
	END
GO
*/





/* FEATURE #10 PROCEDURE */
/*
<Summary>
Creator:			
Created:			
Summary:			
Last Updated By:	
Last Updated:			
What Was Changed:	
<Summary>
*/

/*
GO
print '' print '*** create procedure ___'
GO
CREATE PROCEDURE [dbo].[___]
	(
	
	)
AS
	BEGIN
	
	END
GO
*/





/* FEATURE #11 PROCEDURE */
/*
<Summary>
Creator:			
Created:			
Summary:			
Last Updated By:	
Last Updated:			
What Was Changed:	
<Summary>
*/

/*
GO
print '' print '*** create procedure ___'
GO
CREATE PROCEDURE [dbo].[___]
	(
	
	)
AS
	BEGIN
	
	END
GO
*/






/* FEATURE #12 PROCEDURE */
/*
<Summary>
Creator:			
Created:			
Summary:			
Last Updated By:	
Last Updated:			
What Was Changed:	
<Summary>
*/

/*
GO
print '' print '*** create procedure ___'
GO
CREATE PROCEDURE [dbo].[___]
	(
	
	)
AS
	BEGIN
	
	END
GO
*/






/* FEATURE #13 PROCEDURE */
/*
<Summary>
Creator:			
Created:			
Summary:			
Last Updated By:	
Last Updated:			
What Was Changed:	
<Summary>
*/

/*
GO
print '' print '*** create procedure ___'
GO
CREATE PROCEDURE [dbo].[___]
	(
	
	)
AS
	BEGIN
	
	END
GO
*/






/* FEATURE #14 PROCEDURE */
/*
<Summary>
Creator:			
Created:			
Summary:			
Last Updated By:	
Last Updated:			
What Was Changed:	
<Summary>
*/

/*
GO
print '' print '*** create procedure ___'
GO
CREATE PROCEDURE [dbo].[___]
	(
	
	)
AS
	BEGIN
	
	END
GO
*/





/* FEATURE #15 PROCEDURE */
/*
<Summary>
Creator:			
Created:			
Summary:			
Last Updated By:	
Last Updated:			
What Was Changed:	
<Summary>
*/

/*
GO
print '' print '*** create procedure ___'
GO
CREATE PROCEDURE [dbo].[___]
	(
	
	)
AS
	BEGIN
	
	END
GO
*/