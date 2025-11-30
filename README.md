Superjet MVC (.NET 8) - Run-ready scaffold

How to run:
1. Install .NET 8 SDK.
2. From this project folder:
   dotnet restore
   dotnet tool install --global dotnet-ef --version 8.0.0
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   dotnet run

The app will be available at https://localhost:5001 (or the URL shown in the console).
Notes:
- Uses 'BusRoute' model to avoid conflict with ASP.NET Route type.
- This scaffold includes simple Razor Views for basic CRUD. Extend validation, authentication and styling as needed.
