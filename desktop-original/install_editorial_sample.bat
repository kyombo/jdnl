@echo off
echo Loads the Halden Ops sample (Editorial template, mixed colours) into the webstudio database.
echo Run install_database.bat first, and open the app once so it upgrades the database.
mysql -u root -p webstudio < "%~dp0sample_editorial.sql"
pause
