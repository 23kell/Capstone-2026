USE [communityDB]


print '' print ' Beginning Gabriel Dillon '
GO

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
DROP PROCEDURE IF EXISTS [dbo].[sp_select_users]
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
		FROM [User]
		WHERE [UserID] = @UserID
	END
GO


print '' print ' Ending Gabriel Dillon '
GO