@echo off
echo Loads the Solene Residences sample (Real Estate template) into the webstudio database.
echo Run install_database.bat first, and open the app once so it upgrades the database.
mysql -u root -p webstudio < "%~dp0sample_realestate.sql"
pause
