@echo off
echo Loads the Vela Armon and Iron Stag Motors sample sites into the webstudio database.
echo Run install_database.bat first, and open the app once so it upgrades the database.
mysql -u root -p webstudio < "%~dp0sample_cinematic.sql"
pause
