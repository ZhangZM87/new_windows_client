%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\installutil.exe PrinterService.exe
Net Start PrinterService
sc config PrinterService start= auto