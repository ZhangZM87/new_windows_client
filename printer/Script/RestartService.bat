@echo off

set "serviceName=PrinterService"

sc query %serviceName% | find "RUNNING" > nul
if %errorlevel% equ 0 (
    echo The service %serviceName% is running.
) else (
    echo The service %serviceName% is not running. Starting the service...
    net start %serviceName%
    echo The service %serviceName% has been started.
)

pause
