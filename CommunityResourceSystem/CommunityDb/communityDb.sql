print '' print '*** dropping the database communityDb'
GO
IF EXISTS(SELECT 1 FROM master.dbo.sysdatabases WHERE name = 'communityDb')
BEGIN
	DROP DATABASE [communityDb]
END
GO

print '' print '*** creating the database communityDb'
GO
CREATE DATABASE [communityDb]
GO

print '' print '*** using communityDb'
GO
USE [communityDb]
GO