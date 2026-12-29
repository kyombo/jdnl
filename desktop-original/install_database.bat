@echo off
echo This creates the webstudio database using the MySQL command line client.
echo Enter your MySQL root password when asked.
mysql -u root -p < "%~dp0schema.sql"
echo.
echo Done. Default app login: admin / admin123
pause
