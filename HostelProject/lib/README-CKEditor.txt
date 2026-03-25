If build still cannot find CKEditor.NET.dll after NuGet restore:

1. Copy CKEditor.NET.dll from your NuGet cache or from the package folder:
   packages\CkeditorForASP.NET.3.6.4\lib\net40\   or   lib\net35\   or   lib\
2. Place it here as:  lib\CKEditor.NET.dll

The project file picks up HostelProject\lib\CKEditor.NET.dll automatically when present.
