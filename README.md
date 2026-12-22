# Angular + ASP.NET Core (JWT) + SQL Server LocalDB

## Run
Backend (http://localhost:5080, Swagger at /swagger):
    cd backend/CustomerApi
    dotnet ef database update      # creates CustomerDb on (localdb)\MSSQLLocalDB
    dotnet run --urls http://localhost:5080

Frontend (http://localhost:4200):
    cd frontend/customer-app
    npm install
    npm start

Register an account on the login page, then add customers.

## Flow
Form -> client validation -> component -> CustomerService (HttpClient POST + JWT interceptor)
-> CustomersController [Authorize] -> model validation (400) -> CustomerService (business rules, 409 on duplicate)
-> CustomerRepository -> EF Core -> SQL Server -> 201 Created -> Angular subscribe updates UI.

## Config
Defaults live in code (Program.cs, Options/JwtOptions.cs). Override with environment variables:
ConnectionStrings__DefaultConnection, Jwt__Key, Jwt__Issuer, Jwt__Audience, Jwt__ExpiryMinutes.
The default JWT key is DEVELOPMENT ONLY - change it for any real deployment.
