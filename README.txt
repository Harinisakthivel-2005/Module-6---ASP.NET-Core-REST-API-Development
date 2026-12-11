STUDENT DIRECTORY API  (.NET 10, ASP.NET Core Web API)

Visual Studio (2026, or 2022 17.x with .NET 10 SDK installed):
  1. Unzip the folder.
  2. Double-click StudentDirectoryApi.sln (or the .csproj).
  3. Press F5 (or the green "http" button). Swagger opens at http://localhost:5123/swagger
     (Swagger page needs internet, it loads from a CDN.)

Command line:
  cd StudentDirectoryApi
  dotnet run

Endpoints:
  GET    /api/students
  GET    /api/students/{id}
  POST   /api/students
  DELETE /api/students/{id}

Data is stored in memory and resets when the app restarts.
