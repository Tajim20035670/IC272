ICT272Web - How to run this on another laptop
=============================================

WHAT THIS IS
------------
An ASP.NET Core MVC website containing:
  /Home/Subject          -> Views\Home\Subject.cshtml
  /Home/StoreLocations   -> Views\Home\StoreLocations.cshtml
  /Home/Contact          -> Views\Home\Contact.cshtml
  /MyFirstPage.html      -> wwwroot\MyFirstPage.html

A .cshtml file cannot be opened directly in a browser. It must be run
by the ASP.NET Core app, which is what the steps below do.

------------------------------------------------------------
OPTION 1 - QUICKEST: just run the website (no Visual Studio)
------------------------------------------------------------
1. Install the .NET 10 SDK (free, ~200 MB):
      https://dot.net/download
   Or in a terminal:
      winget install Microsoft.DotNet.SDK.10

2. Unzip this folder somewhere simple, e.g. C:\ICT272Web
   (avoid OneDrive-synced folders if you can).

3. Double-click  Run-Website.cmd
   A black console window opens and your browser opens automatically.

4. Pages to visit (the port number is whatever the console prints,
   e.g. http://localhost:5256):
      http://localhost:5256/Home/Subject
      http://localhost:5256/Home/StoreLocations
      http://localhost:5256/Home/Contact
      http://localhost:5256/MyFirstPage.html

5. Stop the website: press Ctrl+C in the console window.

If the browser warns about HTTPS, click "Advanced" -> "Continue",
or run once:   dotnet dev-certs https --trust

------------------------------------------------------------
OPTION 2 - EXACT SAME SETUP AS THE OTHER LAPTOP (Visual Studio)
------------------------------------------------------------
1. Install Visual Studio Community 2026 (free):
      https://visualstudio.microsoft.com/downloads/

2. In the Visual Studio Installer, tick this workload:
      [x] ASP.NET and web development
   Then click Install.

3. Unzip this folder, e.g. C:\ICT272Web

4. Double-click  ICT272Web.sln
   (If the laptop has Visual Studio 2022 instead of 2026, use the
   ICT272Web.sln file - it is the older, compatible format.)

5. Press F5 (or Ctrl+F5 for no debugger).
   Visual Studio builds the project and opens the browser.

6. Same URLs as Option 1, but the port comes from
   ICT272Web\Properties\launchSettings.json (usually 7262 / 5256).

To stop: Shift+F5, or the red square Stop button.

------------------------------------------------------------
FILES IN THIS PACKAGE
------------------------------------------------------------
  ICT272Web.sln            Visual Studio solution (classic format)
  ICT272Web.slnx           Visual Studio 2026 solution (newer format)
  Run-Website.cmd          Double-click launcher, no Visual Studio needed
  README.txt               This file
  ICT272Web\               The project
     Controllers\HomeController.cs   <- Subject/StoreLocations/Contact actions
     Views\Home\                     <- Subject, StoreLocations, Contact pages
     wwwroot\MyFirstPage.html        <- static HTML page
     Properties\launchSettings.json  <- ports and settings

  bin\ and obj\ are build output and were intentionally left out.
  They are recreated automatically the first time you build/run.

------------------------------------------------------------
TROUBLESHOOTING
------------------------------------------------------------
"dotnet is not recognized"
    The .NET SDK is not installed, or you must restart the PC after
    installing it. Install from https://dot.net/download

"Could not load file or assembly ... net10.0"
    Your SDK is older than the project. Either install the .NET 10 SDK,
    or edit ICT272Web\ICT272Web.csproj and change
        <TargetFramework>net10.0</TargetFramework>
    to
        <TargetFramework>net8.0</TargetFramework>
    (requires the .NET 8 SDK).

Page shows 404
    Make sure the file name matches the action exactly, e.g.
    Views\Home\Subject.cshtml for /Home/Subject

Port already in use
    Stop any previous run first (Ctrl+C / Shift+F5), or change the
    "applicationUrl" numbers in Properties\launchSettings.json.
