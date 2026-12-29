@echo off
echo Loads the sample D'S Closet shop into the webstudio database.
echo Run install_database.bat first, and open the app once so it upgrades the database.
mysql -u root -p webstudio < "%~dp0sample_dscloset.sql"
pause
