@echo off

sqlcmd -S localhost -E -i communityDb.sql

pause

REM Hunter Jordan DB Additions: Latest 2026-01-23


REM Hunter MohmedA DB Additions: Latest 2026-01-28
sqlcmd -S localhost -E -i MohmedA_Database\CRS-SYS-05_LogIn_And_CRS-SYS-06_LogOut.sql

REM Hunter Edward M DB Additions: Latest 2026-02-6
sqlcmd -S localhost -E -i EdwardM_Database\service_provider_db.sql

echo .
echo if no error messages appear, the bd was created 
echo but you should still check for yourself
pause