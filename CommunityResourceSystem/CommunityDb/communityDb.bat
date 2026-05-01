@echo off

sqlcmd -S localhost -C -E -i communityDb.sql

REM MohmedA DB Additions: Latest 2026-03-03
sqlcmd -S localhost -C -E -i MohmedAhmed\LogIn_LogOut_db.sql
sqlcmd -S localhost -C -E -i MohmedAhmed\Events_db.sql
sqlcmd -S localhost -C -E -i MohmedAhmed\Shipment_db.sql

REM Mouftaou Orou Dramani DB Additions: My Requests / Recipient Request (CRS-SR-04 / CRS-SR-03) - Latest 2026-02-18
sqlcmd -S localhost -C -E -i MouftaouO_Database\CRS-SR-04_And_CRS-SR-03_Recipient_Request.sql

REM Edward M DB Additions: Latest 2026-02-6
sqlcmd -S localhost -C -E -i EdwardMcKeown\service_provider_db.sql
REM Edward M DB Additions: Latest 2026-02-16
sqlcmd -S localhost -C -E -i EdwardMcKeown\walk_in_period_db.sql

REM Edward M DB Additions: Latest 2026-03-20
sqlcmd -S localhost -C -E -i EdwardMcKeown\referral_select_SPs.sql
sqlcmd -S localhost -C -E -i EdwardMcKeown\role_select_all_SP.sql
sqlcmd -S localhost -C -E -i EdwardMcKeown\announcement_subscription_db.sql
sqlcmd -S localhost -C -E -i EdwardMcKeown\announcement_subscription_sample_data.sql

REM Edward M DB Additions: CRS-SYS-103 User Settings - Latest 2026-03-28
sqlcmd -S localhost -C -E -i EdwardMcKeown\user_settings_db.sql

REM Edward M DB Additions: CRS-SP-81 / CRS-SYS-104-106 Service Provider Application - Latest 2026-03-29
sqlcmd -S localhost -C -E -i EdwardMcKeown\provider_application_db.sql
REM Edward M DB Additions: CRS-SYS-110/111/112/113/116 - Latest 2026-03-29
sqlcmd -S localhost -C -E -i EdwardMcKeown\must_have_db.sql
REM Edward M DB Additions: UC-GRP-39, CRS-VT-74, and CRS-VT-75 - Latest 2026-04-05
sqlcmd -S localhost -C -E -i EdwardMcKeown\donation_request_group_patch.sql
REM Edward M DB Additions: UNION ALL across all four tables - Latest 2026-04-06
sqlcmd -S localhost -C -E -i EdwardMcKeown\sp_select_all_active_featured_items.sql

REM Hunter Jordan DB Additions: Latest 2026-01-23
sqlcmd -S localhost -C -E -i HunterJordan/create_tables.sql
sqlcmd -S localhost -C -E -i HunterJordan/add_values.sql
sqlcmd -S localhost -C -E -i HunterJordan/create_procedures.sql

REM Gabe Dillon DB Additions: Latest 2026-02-6
sqlcmd -S localhost -C -E -i GabrielDillon\GD_StoredProcedures.sql

REM Emilia Keller DB Additions: Latest 2026-02-6
sqlcmd -S localhost -C -E -i EmiliaKeller\EPK_Tables.sql
sqlcmd -S localhost -C -E -i EmiliaKeller\EPK_Sample_Data.sql
sqlcmd -S localhost -C -E -i EmiliaKeller\EPK_SP.sql

REM Edward M DB Additions: Latest 2026-03-21: needed after Emilia's Tables
sqlcmd -S localhost -C -E -i EdwardMcKeown\resource_update_db.sql

REM Yahya Halim DB Additions: Latest 2026-02-6
sqlcmd -S localhost -C -E -i YahyaHalim\Donation.sql
sqlcmd -S localhost -C -E -i YahyaHalim\RestrictedUser.sql
sqlcmd -S localhost -C -E -i YahyaHalim\NotificationCenter.sql
sqlcmd -S localhost -C -E -i YahyaHalim\UpdateDonationHandoffType.sql
sqlcmd -S localhost -C -E -i YahyaHalim\PauseRescheduleDonation.sql
sqlcmd -S localhost -C -E -i YahyaHalim\DonationReceipt.sql
sqlcmd -S localhost -C -E -i YahyaHalim\ViewRequestStatus.sql
sqlcmd -S localhost -C -E -i YahyaHalim\DonationDrive.sql
sqlcmd -S localhost -C -E -i YahyaHalim\DonationRequirements.sql
sqlcmd -S localhost -C -E -i YahyaHalim\AdminDonationDeactivation.sql
sqlcmd -S localhost -C -E -i YahyaHalim\CheckInDonation.sql
sqlcmd -S localhost -C -E -i YahyaHalim\DonationDropOffTime.sql
REM Yahya Halim DB Additions (patch scripts - REMOVED 2026-04-26):
REM TagDonations.sql had broken syntax (trailing commas) and conflicted with Caspian's
REM Receiving_Record_DB.sql which now defines Category in the table directly.
REM FixCheckInColumns.sql is no longer needed - DonationCheckIn columns are now in
REM CheckInDonation.sql, TempLog.DonationCheckInID is in Hunter's create_tables.sql,
REM and Item.UpdatedAt is in Hunter's create_tables.sql.

REM Lawson DB Additions: Latest 2026-02-08
sqlcmd -S localhost -C -E -i LawsonBrandenburg\LawsonTableBuildFiles.sql
sqlcmd -S localhost -C -E -i LawsonBrandenburg\LawsonStoredProceduresBuildFile.sql

REM Cameron Bredberg DB Additions: Latest 2026-02-26
sqlcmd -S localhost -C -E -i CameronBredberg\course.sql

REM Robert DB Additions: Latest 2026-02-13
sqlcmd -S localhost -C -E -i RobertBiggart\RBAnnouncementsCommunityDB.sql

REM Celeste B DB Additions: Latest 2026-02-06
sqlcmd -S localhost -C -E -i CelesteBrammer\create_account_db.sql

REM Blake Blong DB Additions: Latest 2026-02-05
sqlcmd -S localhost -C -E -i BlakeBlong\vehicles.sql
sqlcmd -S localhost -C -E -i BlakeBlong\posts.sql
sqlcmd -S localhost -C -E -i BlakeBlong\post-category.sql

REM Celeste B DB Additions: Latest 2026-02-11
sqlcmd -S localhost -C -E -i CelesteBrammer\edit_account_db.sql

REM Nicole Shireman DB Additions: Latest 2026-02-20
sqlcmd -S localhost -C -E -i NicoleShireman\acceptableDonationItems.sql

REM Ryan VandenBerg DB Additions: Latest 2026-02-11
sqlcmd -S localhost -C -E -i RyanVandenBerg\sponsor.sql
REM RyanVandenBerg\appointmentslot.sql -- COMMENTED OUT: Ryan's schema uses BookingID NVARCHAR(50) GUID
REM which conflicts with Mouftaou Orou Dramani's Appointment_feature.sql (BookingID INT IDENTITY).
REM Mouftaou has taken over the appointment scheduling feature.

REM Mouftaou Orou Dramani DB Additions: Schedule Appointment / My Appointments (SR-UC-21/22/23) - Latest 2026-04-23
sqlcmd -S localhost -C -E -i MouftaouO_Database\Appointment_feature.sql

REM Cooper Wilson DB Additions: Latest 2026-02-13
sqlcmd -S localhost -C -E -i CooperWilson\user_SP.sql
sqlcmd -S localhost -C -E -i CooperWilson\meetingSP.sql
REM Cooper Wilson DB Additions: Latest 2026-04-16 (UC-EPK-02)
sqlcmd -S localhost -C -E -i CooperWilson\donation_request_SP.sql

REM Luke Hackman DB Additions: Latest 2026-02-18
sqlcmd -S localhost -C -E -i LukeH_Database\password_reset_token.sql

REM Mouftaou Orou Dramani DB Additions: Admin Reset User Password - Latest 2026-04-23
REM sqlcmd -S localhost -C -E -i MouftaouO_Database\Admin_Reset_User_Password.sql

REM Camren Munn DB Additions: Latest 2026-02-20
sqlcmd -S localhost -C -E -i CamrenMunn\Add-Edit-Delete-WasteLog.sql
sqlcmd -S localhost -C -E -i CamrenMunn\Add-Edit-Delete-ShipToInfo.sql

REM Asle Hagen DB Additions: Latest 2026-02-20
sqlcmd -S localhost -C -E -i AsleHagen\ViewInventory.sql

REM Caspian Wilson DB Additions: Latest 2026-02-12
sqlcmd -S localhost -C -E -i CaspianWilson\Perishable_Batch_DB.sql
sqlcmd -S localhost -C -E -i CaspianWilson\Receiving_Record_DB.sql
sqlcmd -S localhost -C -E -i CaspianWilson\Volunteer_DB.sql

REM Yahya Halim DB Additions (REMOVED 2026-04-26):
REM Add_Category_To_ReceivingRecord.sql duplicated 4 procs already created by Caspian's
REM Receiving_Record_DB.sql with Category column. No longer needed.

REM Abe Kidane DB Additions: Latest 2026-02-16
sqlcmd -S localhost -C -E -i AbeKidane\Create_A_Section_And_Update_A_Section.sql
sqlcmd -S localhost -C -E -i AbeKidane\Notices.sql
sqlcmd -S localhost -C -E -i AbeKidane\Image_Uploading.sql

REM Ryan VandenBerg DB Additions: Latest 2026-04-13
sqlcmd -S localhost -C -E -i RyanVandenBerg\sectionuser.sql

REM Cooper Wilson DB Additions: Latest 2026-04-16
sqlcmd -S localhost -C -E -i CooperWilson\section_user_record.sql

REM Celeste Brammer DB Additions: Latest 2026-02-16
sqlcmd -S localhost -C -E -i CelesteBrammer\view_accepted_donations.sql

REM Ethan Thompson DB Additions: Latest 2026-02-26
sqlcmd -S localhost -C -E -i EthanThompson\UC-GRP-39.sql

REM Celeste Brammer DB Additions: Latest 2026-02-16
sqlcmd -S localhost -C -E -i CelesteBrammer\create_update_referral_record.sql

REM Celeste Brammer DB Additions: Latest 2026-02-13
sqlcmd -S localhost -C -E -i CelesteBrammer\view_and_retract_from_accepted_requests.sql

REM Mouftaou Orou Dramani DB Additions: Volunteer Sign-Up Feature (CRS-VT) - Latest 2026-04-22
sqlcmd -S localhost -C -E -i MouftaouO_Database\Volunteer_SignUp_Feature.sql

REM Mouftaou Orou Dramani DB Additions: Volunteer Request Decision (CRS-VT) - Latest 2026-04-22
sqlcmd -S localhost -C -E -i MouftaouO_Database\Volunteer_Request_Decision.sql

REM Mouftaou Orou Dramani DB Additions: View Upcoming Tasks / Filter By Type / Task Requirements (CRS-VT-81/23/24/86) - Latest 2026-04-23
sqlcmd -S localhost -C -E -i MouftaouO_Database\Task_New_Features.sql

REM Mouftaou Orou Dramani DB Additions: Task New Features Seed Data - Latest 2026-04-23
sqlcmd -S localhost -C -E -i MouftaouO_Database\Task_New_Features_SeedData.sql

REM Cameron Bredberg DB Additions: Latest 2026-03-22
sqlcmd -S localhost -C -E -i CameronBredberg\insert_section_records.sql

REM Celeste Brammer DB Additions: Latest 2026-04-08
sqlcmd -S localhost -C -E -i CelesteBrammer\view_and_deactivate_section.sql

REM Edward M DB Additions: CRS-SYS-103 User Settings - Latest 2026-04-19
sqlcmd -S localhost -C -E -i EdwardMcKeown\service_referral_case_db.sql

echo .
echo if no error messages appear, the db was created
echo but you should still check for yourself
pause
