@echo off

sqlcmd -S localhost -C -E -i communityDb.sql

pause

REM Hunter Jordan DB Additions: Latest 2026-01-23


REM Hunter MohmedA DB Additions: Latest 2026-01-28
sqlcmd -S localhost -C -E -i MohmedA_Database\CRS-SYS-05_LogIn_And_CRS-SYS-06_LogOut.sql

REM Blake Blong DB Additions: Latest 2026-02-05
sqlcmd -S localhost -C -E -i BlakeB_Database\vehicles.sql

echo .
echo if no error messages appear, the bd was created 
echo but you should still check for yourself
pause