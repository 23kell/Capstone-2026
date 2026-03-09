print '' print '***Starting Celestes create_update_referral_record.sql'
GO
USE [communityDb]
GO

/*
<Summary>
Creator:			Celeste Brammer
Created:			2/27/2026
Summary:			Creates table representing a Referral
Last Updated By:	Celeste Brammer
Last Updated:		2/27/2026
What Was Changed:	Initial creation
<Summary>
*/
print '' print '*** Creating Referral table'
GO
CREATE TABLE [dbo].[Referral](
	[ReferralID]				[int]IDENTITY(1,1)	NOT NULL,
	[UserID]					[nvarchar](50)		NOT NULL,
	[ProviderID]				[nvarchar](50)		NOT NULL,
	[Title]						[nvarchar](200)		NOT NULL,
	[Description]				[nvarchar](1000)		NOT NULL DEFAULT '',
	[Status]					[nvarchar](15)		NOT NULL DEFAULT 'Submitted',
	[Priority]					[nvarchar](15)		NOT NULL DEFAULT 'Normal',
	[ReferredGivenName]			[nvarchar](100)		NOT NULL,
	[ReferredFamilyName]		[nvarchar](100)		NOT NULL,
	[ReferredEmail]				[nvarchar](255)		NOT NULL DEFAULT '',
	[ReferredPhone]				[nvarchar](20)		NOT NULL DEFAULT '',
	[PreferredContactMethod]	[nvarchar](10)		NOT NULL DEFAULT '',
	[Considerations]			[nvarchar](1000)	NOT NULL DEFAULT '',
	[IsVeteran]					[bit]				NOT NULL DEFAULT 0,
	[HasDisability]				[bit]				NOT NULL DEFAULT 0,
	[IsSenior]					[bit]				NOT NULL DEFAULT 0,
	CONSTRAINT [pk_referralId] PRIMARY KEY ([ReferralID]),
	CONSTRAINT [fk_referral_userId]	FOREIGN KEY ([UserID])
		REFERENCES [dbo].[User](UserID),
	CONSTRAINT [fk_referral_providerId] FOREIGN KEY ([ProviderID])
		REFERENCES [dbo].[ServiceProvider](ProviderID)
)
GO

/*
<Summary>
Creator:			Celeste Brammer
Created:			3/4/2026
Summary:			Logic for adding a referral to the db
Last Updated By:	Celeste Brammer
Last Updated:		3/4/2026
What Was Changed:	Initial creation
<Summary>
*/
print '' print '***Creating sp_insert_referral'
GO

CREATE PROCEDURE [sp_insert_referral]
	(
		@UserID	[nvarchar](50),
		@ProviderID	[nvarchar](50),
		@Title	[nvarchar](200),
		@Description	[nvarchar](1000),
		@Priority	[nvarchar](15),
		@ReferredGivenName	[nvarchar](100),
		@ReferredFamilyName	[nvarchar](100),
		@ReferredEmail	[nvarchar](255),
		@ReferredPhone	[nvarchar](20),
		@PreferredContactMethod	[nvarchar](10),
		@Considerations	[nvarchar](1000),
		@IsVeteran	[bit],
		@HasDisability	[bit],
		@IsSenior	[bit]
	)
AS
		BEGIN
			INSERT INTO [Referral]
				(
					[UserID],
					[ProviderID],
					[Title],
					[Description],
					[Priority],
					[ReferredGivenName],
					[ReferredFamilyName],
					[ReferredEmail],
					[ReferredPhone],
					[PreferredContactMethod],
					[Considerations],
					[IsVeteran],
					[HasDisability],
					[IsSenior]
				)
				OUTPUT INSERTED.ReferralID
			VALUES
				(
					@UserID,
					@ProviderID,
					@Title,
					@Description,
					@Priority,
					@ReferredGivenName,
					@ReferredFamilyName,
					@ReferredEmail,
					@ReferredPhone,
					@PreferredContactMethod,
					@Considerations,
					@IsVeteran,
					@HasDisability,
					@IsSenior
				)
		END
GO

/*
<Summary>
Creator:			Celeste Brammer
Created:			3/4/2026
Summary:			Logic for updating a referral in the db
Last Updated By:	Celeste Brammer
Last Updated:		3/4/2026
What Was Changed:	Initial creation
<Summary>
*/
print '' print '***Creating sp_update_referral'
GO

CREATE PROCEDURE [sp_update_referral]
	(
		@ReferralID	[int],
		@UserID	[nvarchar](50),
		@ProviderID	[nvarchar](50),
		@Title	[nvarchar](200),
		@Description	[nvarchar](1000),
		@Priority	[nvarchar](15),
		@ReferredGivenName	[nvarchar](100),
		@ReferredFamilyName	[nvarchar](100),
		@ReferredEmail	[nvarchar](255),
		@ReferredPhone	[nvarchar](20),
		@PreferredContactMethod	[nvarchar](10),
		@Considerations	[nvarchar](1000),
		@IsVeteran	[bit],
		@HasDisability	[bit],
		@IsSenior	[bit]
	)
AS
		BEGIN
			UPDATE [Referral]
			SET
				[UserID] = @UserID,
				[ProviderID] = @ProviderID,
				[Title] = @Title,
				[Description] = @Description,
				[Priority] = @Priority,
				[ReferredGivenName] = @ReferredGivenName,
				[ReferredFamilyName] = @ReferredFamilyName,
				[ReferredEmail] = @ReferredEmail,
				[ReferredPhone] = @ReferredPhone,
				[PreferredContactMethod] = @PreferredContactMethod,
				[Considerations] = @Considerations,
				[IsVeteran] = @IsVeteran,
				[HasDisability] = @HasDisability,
				[IsSenior] = @IsSenior
		
			WHERE [ReferralID] = @ReferralID
			RETURN @@ROWCOUNT
		END
GO

print '' print '*** End of create_update_referral_record.sql'
GO