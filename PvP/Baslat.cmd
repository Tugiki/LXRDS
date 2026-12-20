@echo off
cd /d "%~dp0"
echo LXRDS - Yerel ag testi
echo Bilgisayarin Wi-Fi IPv4 adresini secin.
ipconfig | findstr /i "IPv4"
set /p LXRDS_IP=IPv4 (bos birakilirsa 127.0.0.1): 
powershell -NoProfile -Command "$ip=$env:LXRDS_IP; if (!$ip){$ip='127.0.0.1'}; if($ip -notmatch '^(127\.0\.0\.1|10\.\d+\.\d+\.\d+|192\.168\.\d+\.\d+|172\.(1[6-9]|2\d|3[01])\.\d+\.\d+)$'){throw 'Yerel IPv4 gerekli'}; $url='http://'+$ip+':5080'; Write-Host ('Ayarlar > '+$url); dotnet Lxrds.dll --urls $url"
pause
