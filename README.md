# Food Ordering Platform - Backend API

Production-ready ASP.NET Core Web API backend for a multi-vendor food ordering platform. Built with clean architecture principles, featuring role-based access control, JWT authentication, and comprehensive REST endpoints.

## Overview

This backend system supports three main user roles:

- **Customers**: Browse restaurants, view menus, place orders, track delivery
- **Restaurant Owners**: Manage restaurants, control menus, process orders
- **Admins**: Manage users, approve restaurants, oversee system operations

## Technology Stack

- **Framework**: ASP.NET Core 9.0
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: ASP.NET Core Identity + JWT
- **Validation**: FluentValidation
- **Mapping**: AutoMapper
- **Documentation**: Swagger/OpenAPI

## Project Structure

```
src/
├── API/                          # API layer - Controllers & Middleware
│   ├── Controllers/              # REST endpoints
│   └── Middleware/               # Custom middleware (error handling)
├── Application/                  # Application layer - Business logic
│   ├── DTOs/                    # Request/Response models
│   ├── Services/                # Business logic services
│   ├── Validators/              # FluentValidation rules
│   └── Mappings/                # AutoMapper profiles
├── Domain/                       # Domain layer - Core entities
│   ├── Entities/                # Domain models
│   ├── Enums/                   # Enumerations
│   └── Interfaces/              # Repository interfaces
└── Infrastructure/               # Infrastructure layer - Data access
    ├── Data/                    # DbContext
    └── Repositories/            # Repository implementations
```

## Prerequisites

- .NET 9.0 SDK or later
- SQL Server 2019 or later (local or remote instance)
- Visual Studio 2022 or Visual Studio Code

## Installation & Setup

### 1. Clone the Repository

```bash
git clone https://github.com/yourusername/food-ordering-platform.git
cd agentCS
```

### 2. Configure SQL Server Connection

Edit `appsettings.json` and update the connection string:

**For Local SQL Server with Windows Authentication:**

```json
"DefaultConnection": "Server=localhost;Database=FoodOrderingPlatform;Trusted_Connection=True;TrustServerCertificate=True;"
```

**For SQL Server with User/Password:**

```json
"DefaultConnection": "Server=YOUR_SERVER;Database=FoodOrderingPlatform;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;"
```

**For Azure SQL Database:**

```json
"DefaultConnection": "Server=tcp:YOUR_SERVER.database.windows.net,1433;Initial Catalog=FoodOrderingPlatform;Persist Security Info=False;User ID=YOUR_USERNAME;Password=YOUR_PASSWORD;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
```

### 3. Update JWT Secret

**Important**: Change the JWT secret in both `appsettings.json` and `appsettings.Development.json`:

```json
"Jwt": {
  "Key": "YourActualSecureKeyThatIsAtLeast32CharactersLongChangeThisInProduction!!!"
}
```

### 4. Apply Database Migrations

Run the Entity Framework Core migrations to create the database schema and seed initial data:

```bash
dotnet ef database update
```

This command will:

- Create the database (if it doesn't exist)
- Apply all migrations
- Seed default roles (Admin, Customer, RestaurantOwner)
- Create sample users and test data

### 5. Run the Application

```bash
dotnet run
```

The API will start on `https://localhost:5001`

## Default Test Users

After running migrations, use these credentials to test the API:

### Admin User

- **Email**: admin@foodordering.com
- **Password**: Admin@123

### Restaurant Owner User

- **Email**: owner@pizzaplace.com
- **Password**: Owner@123

### Customer User

- **Email**: customer@example.com
- **Password**: Customer@123

## API Documentation

### Swagger UI

Access the interactive API documentation at:

```
https://localhost:5001
```

### Base URL

```
https://localhost:5001/api
```

## Authentication

### Getting a JWT Token

1. Register a new user:

```bash
POST /api/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePass@123",
  "firstName": "John",
  "lastName": "Doe",
  "role": 1  // 1=Customer, 2=RestaurantOwner, 3=Admin
}
```

2. Login to get JWT token:

```bash
POST /api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePass@123"
}
```

Response:

```json
{
  "success": true,
  "message": "Login successful",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "user": {
      "id": "user-id",
      "email": "user@example.com",
      "firstName": "John",
      "lastName": "Doe",
      "roles": ["Customer"]
    }
  }
}
```

3. Use token in subsequent requests:

```bash
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## API Endpoints Overview

### Authentication (`/api/auth`)

- `POST /register` - Register new user (public)
- `POST /login` - Login user (public)

### Restaurants (`/api/restaurants`)

- `GET /` - List approved restaurants (public)
- `GET /{id}` - Get restaurant details (public)
- `POST /` - Create restaurant (RestaurantOwner)
- `PUT /{id}` - Update restaurant (Owner)
- `PATCH /{id}/approve` - Approve restaurant (Admin)
- `GET /owner/my-restaurants` - Get owner's restaurants (RestaurantOwner)

### Menu Items (`/api/menuitems`)

- `GET /restaurant/{restaurantId}` - Get restaurant menu (public)
- `GET /restaurant/{restaurantId}/available` - Get available items (public)
- `GET /{id}` - Get menu item details (public)
- `POST /restaurant/{restaurantId}` - Add menu item (RestaurantOwner)
- `PUT /{id}` - Update menu item (RestaurantOwner)
- `DELETE /{id}` - Delete menu item (RestaurantOwner)
- `PATCH /{id}/availability` - Update availability (RestaurantOwner)

### Orders (`/api/orders`)

- `GET /` - Get orders (Customer sees own, Admin sees all)
- `GET /{id}` - Get order details
- `POST /` - Place order (Customer)
- `GET /restaurant/{restaurantId}` - Get restaurant orders (RestaurantOwner)
- `PUT /{id}/status` - Update order status (RestaurantOwner/Admin)
- `PUT /{id}/cancel` - Cancel order (Customer)

### Admin Users (`/api/admin/users`)

- `GET /` - List all users (Admin)
- `GET /{id}` - Get user details (Admin)
- `PATCH /{id}/deactivate` - Deactivate user (Admin)
- `PATCH /{id}/reactivate` - Reactivate user (Admin)

## Example API Calls

### Create a Restaurant (as RestaurantOwner)

```bash
POST https://localhost:5001/api/restaurants
Authorization: Bearer YOUR_TOKEN
Content-Type: application/json

{
  "name": "Pizza Palace",
  "description": "Authentic Italian pizzeria",
  "address": "123 Main Street, Downtown",
  "phoneNumber": "5550100"
}
```

### Place an Order (as Customer)

```bash
POST https://localhost:5001/api/orders
Authorization: Bearer YOUR_TOKEN
Content-Type: application/json

{
  "restaurantId": 1,
  "items": [
    {
      "menuItemId": 1,
      "quantity": 2
    },
    {
      "menuItemId": 3,
      "quantity": 1
    }
  ],
  "notes": "Extra cheese, please"
}
```

### Update Order Status (as RestaurantOwner)

```bash
PUT https://localhost:5001/api/orders/1/status
Authorization: Bearer YOUR_TOKEN
Content-Type: application/json

{
  "newStatus": 2  // 1=Pending, 2=Accepted, 3=Preparing, etc.
}
```

## Database Schema

### Key Entities

- **User**: Extended IdentityUser with FirstName, LastName, IsActive
- **Restaurant**: Owned by RestaurantOwner, requires Admin approval
- **MenuItem**: Belongs to Restaurant (Food/Drink category)
- **Order**: Created by Customer, linked to Restaurant and MenuItems
- **OrderItem**: Line items in an Order with Quantity and pricing
- **Payment**: Payment records (currently placeholder for MVP)

### Relationships

```
User (1) ──→ (many) Restaurant (as Owner)
User (1) ──→ (many) Order (as Customer)
Restaurant (1) ──→ (many) MenuItem
Restaurant (1) ──→ (many) Order
Order (1) ──→ (many) OrderItem
MenuItem (1) ──→ (many) OrderItem
Order (1) ──→ (1) Payment
```

## Validation Rules

All input is validated using FluentValidation:

### Passwords

- Minimum 8 characters
- At least 1 uppercase letter
- At least 1 lowercase letter
- At least 1 digit
- At least 1 special character

### Menu Items

- Name required, max 255 characters
- Price must be > 0
- Category must be Food or Drink

### Orders

- At least 1 item required
- Each item quantity 1-100
- Restaurant must be approved

## Order Status Flow

```
Pending → Accepted → Preparing → Ready → OutForDelivery → Delivered
  ↓
  Cancelled (can cancel from Pending or Accepted only)
```

## Error Handling

All errors return a standardized response:

```json
{
  "success": false,
  "message": "Error description",
  "errors": ["Detailed error 1", "Detailed error 2"]
}
```

### Common Status Codes

- `200 OK` - Request successful
- `201 Created` - Resource created
- `400 Bad Request` - Invalid input or validation error
- `401 Unauthorized` - Missing or invalid authentication
- `403 Forbidden` - Insufficient permissions
- `404 Not Found` - Resource not found
- `500 Internal Server Error` - Server error

## Development Workflow

### Adding a New Endpoint

1. **Create DTO** in `src/Application/DTOs/`
2. **Create Validator** in `src/Application/Validators/`
3. **Create Service Method** in `src/Application/Services/`
4. **Add Controller Action** in `src/API/Controllers/`
5. **Test in Swagger** and verify authorization

### Running Tests

```bash
# Build the project
dotnet build

# Run the application
dotnet run
```

### Database Migrations

Create a new migration:

```bash
dotnet ef migrations add MigrationName
```

Apply migrations:

```bash
dotnet ef database update
```

Revert to previous migration:

```bash
dotnet ef database update PreviousMigrationName
```

## Deployment

### Publish for Production

```bash
dotnet publish -c Release -o ./publish
```

### Docker Support

A Dockerfile is included for containerization:

```bash
docker build -t food-ordering-api:latest .
docker run -p 5001:80 -e "ConnectionStrings:DefaultConnection=..." food-ordering-api:latest
```

## Environment Variables

For deployment, set these environment variables:

```
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection=Your_SQL_Server_Connection_String
Jwt__Key=Your_JWT_Secret_Key_Here
Jwt__Issuer=FoodOrderingPlatform
Jwt__Audience=FoodOrderingPlatformUsers
```

## Troubleshooting

### Database Connection Issues

- Verify SQL Server is running: `sqlcmd -S localhost`
- Check connection string in `appsettings.json`
- Ensure SQL Server instance name is correct

### Migration Errors

```bash
# Remove last migration (if not applied)
dotnet ef migrations remove

# Recreate migrations
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### JWT Token Issues

- Verify JWT key is at least 32 characters
- Check token expiration hasn't passed
- Ensure token is in `Authorization: Bearer` header format

### Port Already in Use

```bash
# Change port in launchSettings.json
# Or kill the process using port 5001
```

## Performance Considerations

- Repositories use eager loading (`Include()`) for related entities
- Order queries include OrderItems automatically
- Consider pagination for large lists in future versions
- Database indexes recommended on foreign keys and commonly searched fields

## Security Best Practices

1. **Never commit secrets** to version control
2. **Use environment variables** for sensitive configuration
3. **Enable HTTPS** in production
4. **Rotate JWT key** periodically
5. **Validate all user input** (already done with FluentValidation)
6. **Use strong passwords** (8+ characters with mixed case, digits, symbols)
7. **Implement rate limiting** for production (future enhancement)
8. **Log authentication failures** for security monitoring

## Future Enhancements

- [ ] Payment processing integration (Stripe/PayPal)
- [ ] Email notifications for order updates
- [ ] SMS notifications
- [ ] Delivery tracking with location
- [ ] Restaurant ratings and reviews
- [ ] Discount codes and promotions
- [ ] Real-time order notifications (SignalR)
- [ ] Pagination for all list endpoints
- [ ] Advanced filtering and search
- [ ] Order analytics and reporting
- [ ] Rate limiting and throttling
- [ ] API versioning

## Support & Documentation

- **Swagger/OpenAPI**: Available at `https://localhost:5001` when running
- **Issue Tracking**: GitHub Issues
- **API Documentation**: See Swagger UI for endpoint documentation and try-it-out

## License

[Specify your license here]

## Contributors

Built with ❤️ for the food delivery industry.

---

**For questions or issues**, please create an issue on GitHub or contact the development team.
