@echo off
echo Loads three sample sites (Orbit 3D, Kinetic, Glass) into the webstudio database.
echo Run install_database.bat first, and open the app once so it upgrades the database.
mysql -u root -p webstudio < "%~dp0sample_showcase.sql"
pause
