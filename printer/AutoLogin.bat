@echo off
REM 使用环境变量获取当前登录的用户名
set "USERNAME=%username%"

REM 设置注册表项以启用自动登录
reg add "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon" /v "AutoAdminLogon" /t REG_SZ /d "1" /f
reg add "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon" /v "DefaultUserName" /t REG_SZ /d "%USERNAME%" /f
reg add "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon" /v "DefaultPassword" /t REG_SZ /d "" /f

echo 自动登录已设置成功。请重启计算机以生效。
REM 移除 pause 命令

REM 自动关闭窗口
exit
