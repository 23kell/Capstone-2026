-- Add Banned role to fix FOREIGN KEY constraint error
USE [communityDb]
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Role] WHERE [RoleID] = 'Banned')
BEGIN
    INSERT INTO [dbo].[Role] ([RoleID], [RoleDescription], [IsAdmin])
    VALUES ('Banned', 'Banned User', 0)
    PRINT 'Banned role added successfully'
END
ELSE
BEGIN
    PRINT 'Banned role already exists'
END
GO
