call "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\Common7\Tools\VsDevCmd.bat" 
del /S /F /Q build\*
rmdir /s /q build
mkdir build

del /S /F /Q Cosmos-MIDI\bin\x64\Release\*
rmdir /s /q Cosmos-MIDI\bin\x64\Release

MSBuild.exe Cosmos.sln /t:Cosmos-MIDI /p:Configuration=Release /p:Platform=x64
del /S Cosmos-MIDI\bin\x64\Release\lib\*.xml 
del /S Cosmos-MIDI\bin\x64\Release\lib\*.pdb
MSBuild.exe Cosmos.sln /t:CosmosInstaller /p:Configuration=Release /p:Platform=x64

powershell -c Compress-Archive -Path Cosmos-MIDI\bin\x64\Release\* -CompressionLevel Optimal -Force -DestinationPath build\CosmosPortable.zip
copy CosmosInstaller\bin\Release\CosmosInstaller.exe build\CosmosInstaller.exe

pause