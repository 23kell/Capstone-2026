print '' print '*** using communityDb'
GO
USE [communityDb]
GO

print '' print '*** creating table PostCategory'
GO
CREATE TABLE [dbo].[PostCategory] (
    [CategoryID]        [int] IDENTITY(100000, 1)   NOT NULL,
    [CategoryName]      [nvarchar](50)              NOT NULL,
    
    CONSTRAINT [pk_CategoryID] PRIMARY KEY([CategoryID] ASC),
    CONSTRAINT [ak_CategoryName] UNIQUE([CategoryName])
)
GO

print '' print '*** inserting values into PostCategory'
GO
INSERT INTO [dbo].[PostCategory] ([CategoryName])
VALUES
    (N'Food Drives'),
    (N'Donation Events'),
    (N'Community Gatherings'),
    (N'Volunteer Opportunities'),
    (N'Health & Wellness'),
    (N'Youth Programs'),
    (N'Senior Services'),
    (N'Education & Workshops'),
    (N'Emergency Assistance'),
    (N'Housing Resources'),
    (N'Job & Career Services'),
    (N'General Discussion')
GO

print '' print '*** creating procedure sp_select_all_post_categories'
GO
CREATE PROCEDURE [dbo].[sp_select_all_post_categories]
AS
BEGIN
    SELECT [CategoryID], [CategoryName]
    FROM [dbo].[PostCategory]
    ORDER BY [CategoryName]
END
GO
	
	
