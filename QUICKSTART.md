# Quick Start Guide

## Prerequisites Verification

Before proceeding, ensure you have:

- ✅ .NET 9.0 SDK installed
- ✅ SQL Server 2019+ running locally or access to a SQL Server instance
- ✅ Project built successfully (`dotnet build` passed)

## Step-by-Step Setup

### 1. **Verify Database Connection**

The project is configured to use SQL Server. By default, it expects:

- Server: `localhost`
- Database: `FoodOrderingPlatform`
- Authentication: Windows (Trusted Connection)

**To connect to a different SQL Server:**

Edit `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=FoodOrderingPlatform;User Id=USERNAME;Password=PASSWORD;"
}
```

### 2. **Create Database & Apply Migrations**

Run Entity Framework migrations to create the database schema and seed initial data:

```powershell
cd c:\Users\DELL\Desktop\FCI4.2\network_programing\Apps\agentCS
dotnet ef database update
```

This command will:

- Create the database (if it doesn't exist)
- Create all required tables with relationships
- Seed default roles and sample data
- Create 3 test users

**Expected Output:**

```
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (1,234ms) [Parameters=[], CommandType='Text']
      CREATE DATABASE [FoodOrderingPlatform];
...
Done. To undo this action, use 'dotnet ef database update 0'.
```

### 3. **Verify Database Was Created**

Connect to SQL Server and verify the database exists:

```bash
sqlcmd -S localhost
> SELECT name FROM sys.databases WHERE name = 'FoodOrderingPlatform';
> GO
```

You should see `FoodOrderingPlatform` in the results.

### 4. **Run the Application**

Start the API:

```powershell
dotnet run
```

**Expected Output:**

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to exit.
```

### 5. **Access Swagger Documentation**

Open your browser and navigate to:

```
https://localhost:5001
```

You should see the Swagger UI with all available endpoints.

## Test the API

### Login with Test User

1. In Swagger UI, find the `/api/auth/login` endpoint
2. Click "Try it out"
3. Enter:
   ```json
   {
     "email": "customer@example.com",
     "password": "Customer@123"
   }
   ```
4. Click "Execute"
5. Copy the JWT token from the response

### Use Token in Subsequent Requests

1. Click the green "Authorize" button at the top of Swagger UI
2. In the modal, paste: `Bearer YOUR_JWT_TOKEN_HERE`
3. Click "Authorize"
4. Now you can test protected endpoints

## Troubleshooting

### Error: "Connection to SQL Server failed"

**Solution:**

- Verify SQL Server is running: `sqlcmd -S localhost -E -Q "SELECT @@VERSION"`
- Check connection string in `appsettings.json`
- For SQL Server Express, try: `Server=.\SQLEXPRESS;...`

### Error: "Unable to create migrations"

**Solution:**

- Ensure Entity Framework CLI is installed: `dotnet tool install --global dotnet-ef`
- Verify project builds: `dotnet build`

### Error: "Database migration failed"

**Solution:**

- Delete existing database: `DROP DATABASE FoodOrderingPlatform;`
- Run migrations again: `dotnet ef database update`

### Port 5001 Already in Use

**Solution:**

- Edit `Properties/launchSettings.json` and change the port
- Or kill the process: `netstat -ano | findstr :5001`

## Default Test Users

After migrations, use these credentials:

| Role            | Email                  | Password     |
| --------------- | ---------------------- | ------------ |
| Admin           | admin@foodordering.com | Admin@123    |
| RestaurantOwner | owner@pizzaplace.com   | Owner@123    |
| Customer        | customer@example.com   | Customer@123 |

## Next Steps

1. **Explore Endpoints**: Use Swagger UI to test all endpoints
2. **Create Resources**: Register new restaurants, add menu items
3. **Place Orders**: Test order placement and status updates
4. **Review Code**: Study the clean architecture implementation
5. **Deploy**: Follow production deployment guidelines in README.md

## Common Commands

```bash
# Build the project
dotnet build

# Run the application
dotnet run

# Create a new migration
dotnet ef migrations add MigrationName

# Apply migrations
dotnet ef database update

# Revert to previous migration
dotnet ef database update PreviousMigrationName

# Drop database
dotnet ef database drop --force

# Check migrations status
dotnet ef migrations list

# Seed data only (if existing database)
dotnet ef database update
```

## Environment Configuration

Development environment uses `appsettings.Development.json`:

- Database: `FoodOrderingPlatform_Dev`
- Logging Level: Information
- JWT Expiration: 24 hours

For production, create `appsettings.Production.json` with appropriate settings.

---

**Ready to start?** Run `dotnet ef database update` and then `dotnet run` to get the API running!
