print '' print ' Using database communityDb '
GO
USE [communityDb]
GO
print '' print '*** Beginning Abe Kidane '
GO


/*****************************************************************/
/*
<Summary>
Creator: Abe Kidane
Created: 02/23/2026
Summary:
	Image upload database (separate from communityDb)
What Was Changed:
	Strict script: no ALTER, no DROP, no CREATE OR ALTER
</Summary>
*/
/*****************************************************************/

print '' print '*** Creating the UploadedImage table'
GO
IF OBJECT_ID('dbo.UploadedImage', 'U') IS NULL
BEGIN
	CREATE TABLE dbo.UploadedImage
	(
		[ImageID]			nvarchar(50)	NOT NULL	DEFAULT LOWER(CONVERT(nvarchar(50), NEWID())),

		-- Which thing does this image belong to? (no FK across DBs)
		[OwnerType]			nvarchar(50)	NOT NULL,  -- e.g., 'Section', 'User', 'Course'
		[OwnerID]			nvarchar(50)	NOT NULL,  -- e.g., SectionID from communityDb

		[FileName]			nvarchar(255)	NOT NULL,
		[ContentType]		nvarchar(100)	NOT NULL,  -- e.g., image/png
		[FileSizeBytes]		int				NOT NULL,
		[ImageData]			varbinary(max)	NOT NULL,

		-- Optional integrity fields (nice for dedupe / validation)
		[Sha256Hex]			nvarchar(64)	NULL,

		[CreatedByUserID]	nvarchar(50)	NULL,
		[CreatedAt]			datetime		NOT NULL	DEFAULT GETDATE(),
		[UpdatedAt]			datetime		NOT NULL	DEFAULT GETDATE(),
		[Active]			bit				NOT NULL	DEFAULT 1,

		CONSTRAINT [pk_uploadedimage] PRIMARY KEY ([ImageID] ASC)
	)
END
GO

print '' print '*** Creating trigger tr_uploadedimage_set_updatedata'
GO
IF OBJECT_ID('dbo.tr_uploadedimage_set_updatedat', 'TR') IS NULL
BEGIN
	EXEC(N'
	CREATE TRIGGER dbo.tr_uploadedimage_set_updatedat
	ON dbo.UploadedImage
	AFTER UPDATE
	AS
	BEGIN
		SET NOCOUNT ON;

		UPDATE img
		SET img.UpdatedAt = GETDATE()
		FROM dbo.UploadedImage img
		INNER JOIN inserted i ON img.ImageID = i.ImageID;
	END
	')
END
GO

/**************************** IMAGE STORED PROCEDURES ****************************/

print '' print '*** create procedure sp_insert_uploaded_image '
GO
IF OBJECT_ID(N'dbo.sp_insert_uploaded_image', N'P') IS NULL
BEGIN
	EXEC(N'
	CREATE PROCEDURE dbo.sp_insert_uploaded_image
	(
		@ImageID			nvarchar(50),
		@OwnerType			nvarchar(50),
		@OwnerID			nvarchar(50),
		@FileName			nvarchar(255),
		@ContentType		nvarchar(100),
		@FileSizeBytes		int,
		@ImageData			varbinary(max),
		@Sha256Hex			nvarchar(64) = NULL,
		@CreatedByUserID	nvarchar(50) = NULL,
		@Active				bit
	)
	AS
	BEGIN
		SET NOCOUNT ON;

		INSERT INTO dbo.UploadedImage
		(
			ImageID, OwnerType, OwnerID,
			FileName, ContentType, FileSizeBytes, ImageData,
			Sha256Hex, CreatedByUserID, Active
		)
		VALUES
		(
			@ImageID, @OwnerType, @OwnerID,
			@FileName, @ContentType, @FileSizeBytes, @ImageData,
			@Sha256Hex, @CreatedByUserID, @Active
		);

		RETURN @@ROWCOUNT;
	END
	')
END
GO

print '' print '*** create procedure sp_select_images_by_owner '
GO
IF OBJECT_ID(N'dbo.sp_select_images_by_owner', N'P') IS NULL
BEGIN
	EXEC(N'
	CREATE PROCEDURE dbo.sp_select_images_by_owner
	(
		@OwnerType nvarchar(50),
		@OwnerID   nvarchar(50),
		@ActiveOnly bit = 1
	)
	AS
	BEGIN
		SET NOCOUNT ON;

		SELECT
			ImageID, OwnerType, OwnerID,
			FileName, ContentType, FileSizeBytes,
			Sha256Hex, CreatedByUserID, CreatedAt, UpdatedAt, Active
		FROM dbo.UploadedImage
		WHERE
			OwnerType = @OwnerType
			AND OwnerID = @OwnerID
			AND (@ActiveOnly = 0 OR Active = 1)
		ORDER BY CreatedAt DESC;
	END
	')
END
GO

print '' print '*** create procedure sp_select_image_data_by_id '
GO
IF OBJECT_ID(N'dbo.sp_select_image_data_by_id', N'P') IS NULL
BEGIN
	EXEC(N'
	CREATE PROCEDURE dbo.sp_select_image_data_by_id
	(
		@ImageID nvarchar(50)
	)
	AS
	BEGIN
		SET NOCOUNT ON;

		SELECT
			ImageID, OwnerType, OwnerID,
			FileName, ContentType, FileSizeBytes,
			ImageData, Sha256Hex,
			CreatedByUserID, CreatedAt, UpdatedAt, Active
		FROM dbo.UploadedImage
		WHERE ImageID = @ImageID AND Active = 1;
	END
	')
END
GO

print '' print '*** create procedure sp_deactivate_image_by_id '
GO
IF OBJECT_ID(N'dbo.sp_deactivate_image_by_id', N'P') IS NULL
BEGIN
	EXEC(N'
	CREATE PROCEDURE dbo.sp_deactivate_image_by_id
	(
		@ImageID nvarchar(50)
	)
	AS
	BEGIN
		SET NOCOUNT ON;

		UPDATE dbo.UploadedImage
		SET Active = 0
		WHERE ImageID = @ImageID;

		RETURN @@ROWCOUNT;
	END
	')
END
GO

print '' print '*** create procedure sp_deactivate_active_user_image_by_user_id '
GO
IF OBJECT_ID(N'dbo.sp_deactivate_active_user_image_by_user_id', N'P') IS NULL
BEGIN
	EXEC(N'
	CREATE PROCEDURE dbo.sp_deactivate_active_user_image_by_user_id
	(
		@OwnerType nvarchar(50),
		@OwnerID   nvarchar(50)
	)
	AS
	BEGIN
		SET NOCOUNT ON;

		UPDATE dbo.UploadedImage
		SET Active = 0
		WHERE OwnerType = @OwnerType
		  AND OwnerID = @OwnerID
		  AND Active = 1;

		RETURN @@ROWCOUNT;
	END
	')
END
GO

print '' print '*** Ending Abe Kidane - Images'
GO