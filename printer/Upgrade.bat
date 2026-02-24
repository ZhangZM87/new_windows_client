Net Stop PrinterService
rmdir /s /q  "%2"
mkdir  "%2"
move /Y  "%1" "%2"
icacls "%2" /grant "Everyone":(OI)(CI)F
Net Start PrinterService
sc config PrinterService start= auto