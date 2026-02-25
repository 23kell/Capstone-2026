@echo off

sqlcmd -S localhost -C -E -i communityDb.sql

REM MohmedA DB Additions: Latest 2026-01-28
sqlcmd -S localhost -E -i MohmedAhmed\CRS-SYS-05_LogIn_And_CRS-SYS-06_LogOut.sql

REM Mouftaou Orou Dramani DB Additions: Latest 2026-02-18
sqlcmd -S localhost -E -i MouftaouO_Database\CRS-SR-04_And_CRS-SR-03_Recipient_Request.sql

REM Edward M DB Additions: Latest 2026-02-6
sqlcmd -S localhost -E -i EdwardMcKeown\service_provider_db.sql

REM Gabe Dillon DB Additions: Latest 2026-02-6
sqlcmd -S localhost -E -i GabrielDillon\GD_StoredProcedures.sql

REM Emilia Keller DB Additions: Latest 2026-02-6
sqlcmd -S localhost -E -i EmiliaKeller\EPK_Tables.sql
sqlcmd -S localhost -E -i EmiliaKeller\EPK_Sample_Data.sql
sqlcmd -S localhost -E -i EmiliaKeller\EPK_SP.sql

REM Yahya Halim DB Additions: Latest 2026-02-6
sqlcmd -S localhost -E -i YahyaHalim\Donation.sql
sqlcmd -S localhost -E -i YahyaHalim\RestrictedUser.sql
sqlcmd -S localhost -E -i YahyaHalim\DeactivateDonation.sql
sqlcmd -S localhost -E -i YahyaHalim\AddBannedRole.sql

REM Lawson DB Additions: Latest 2026-02-08
sqlcmd -S localhost -E -i LawsonB_Database\LawsonTableBuildFiles.sql
sqlcmd -S localhost -E -i LawsonB_Database\LawsonStoredProceduresBuildFile.sql

REM Cameron Bredberg DB Additions: Latest 2026-02-12
sqlcmd -S localhost -E -i CameronBredberg\course.sql

REM Robert DB Additions: Latest 2026-02-13
sqlcmd -S localhost -E -i RobertBiggart\RBAnnouncementsCommunityDB.sql

REM Hunter Jordan DB Additions: Latest 2026-01-23
sqlcmd -S localhost -E -i HunterJ_Database/create_tables.sql
sqlcmd -S localhost -E -i HunterJ_Database/add_values.sql
sqlcmd -S localhost -E -i HunterJ_Database/create_procedures.sql

REM Celeste B DB Additions: Latest 2026-02-06
sqlcmd -S localhost -E -i CelesteB_Database\create_account_db.sql

REM Blake Blong DB Additions: Latest 2026-02-05
sqlcmd -S localhost -C -E -i BlakeB_Database\vehicles.sql

REM Celeste B DB Additions: Latest 2026-02-11
sqlcmd -S localhost -E -i CelesteB_Database\edit_account_db.sql

REM Ryan VandenBerg DB Additions: Latest 2026-02-11
sqlcmd -S localhost -E -i RyanVandenBerg\sponsor.sql

REM Cooper Wilson DB Additions: Latest 2026-02-13
sqlcmd -S localhost -E -i CooperWilson\userSP.sql
sqlcmd -S localhost -E -i CooperWilson\meetingSP.sql


echo .
echo if no error messages appear, the bd was created 
echo but you should still check for yourself
pause

