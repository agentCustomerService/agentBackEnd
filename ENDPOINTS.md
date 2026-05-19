# API Endpoints Summary

This document provides a complete reference of all API endpoints available in the Food Ordering Platform backend.

## Base URL

```
https://localhost:5001/api
```

## Authentication

All protected endpoints require a JWT token in the `Authorization` header:

```
Authorization: Bearer <your_jwt_token>
```

---

## 1. Authentication Endpoints (`/api/auth`)

| Method   | Endpoint    | Description                   | Auth Required | Roles  |
| -------- | ----------- | ----------------------------- | ------------- | ------ |
| **POST** | `/register` | Register a new user           | ❌ No         | Public |
| **POST** | `/login`    | Login with email and password | ❌ No         | Public |

### Request/Response Examples

**Register:**

```http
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

**Login:**

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePass@123"
}

Response (200 OK):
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

---

## 2. Restaurant Endpoints (`/api/restaurants`)

| Method    | Endpoint                | Description                           | Auth Required | Roles                        |
| --------- | ----------------------- | ------------------------------------- | ------------- | ---------------------------- |
| **GET**   | `/`                     | Get all approved restaurants          | ❌ No         | Public                       |
| **GET**   | `/{id}`                 | Get restaurant details by ID          | ❌ No         | Public                       |
| **POST**  | `/`                     | Create a new restaurant               | ✅ Yes        | RestaurantOwner              |
| **PUT**   | `/{id}`                 | Update restaurant details             | ✅ Yes        | RestaurantOwner (owner only) |
| **PATCH** | `/{id}/approve`         | Approve or reject restaurant          | ✅ Yes        | Admin                        |
| **GET**   | `/owner/my-restaurants` | Get restaurants owned by current user | ✅ Yes        | RestaurantOwner              |

### Request/Response Examples

**Get All Restaurants:**

```http
GET /api/restaurants

Response (200 OK):
{
  "success": true,
  "message": "Restaurants retrieved successfully",
  "data": [
    {
      "id": 1,
      "name": "Pizza Palace",
      "description": "Authentic Italian pizzeria",
      "address": "123 Main Street, Downtown",
      "phoneNumber": "5550100",
      "isApproved": true,
      "ownerId": "owner-id"
    }
  ]
}
```

**Create Restaurant:**

```http
POST /api/restaurants
Authorization: Bearer <token>
Content-Type: application/json

{
  "name": "Pizza Palace",
  "description": "Authentic Italian pizzeria",
  "address": "123 Main Street, Downtown",
  "phoneNumber": "5550100"
}

Response (201 Created):
{
  "success": true,
  "message": "Restaurant created successfully",
  "data": {
    "id": 1,
    "name": "Pizza Palace",
    ...
  }
}
```

**Update Restaurant:**

```http
PUT /api/restaurants/{id}
Authorization: Bearer <token>
Content-Type: application/json

{
  "name": "Pizza Palace Updated",
  "description": "Updated description",
  "address": "456 New Street",
  "phoneNumber": "5550101"
}
```

**Approve Restaurant:**

```http
PATCH /api/restaurants/{id}/approve
Authorization: Bearer <token>
Content-Type: application/json

{
  "isApproved": true
}
```

**Get My Restaurants:**

```http
GET /api/restaurants/owner/my-restaurants
Authorization: Bearer <token>

Response (200 OK):
{
  "success": true,
  "message": "Your restaurants retrieved successfully",
  "data": [...]
}
```

---

## 3. Menu Items Endpoints (`/api/menuitems`)

| Method     | Endpoint                               | Description                               | Auth Required | Roles                        |
| ---------- | -------------------------------------- | ----------------------------------------- | ------------- | ---------------------------- |
| **GET**    | `/restaurant/{restaurantId}`           | Get all menu items for a restaurant       | ❌ No         | Public                       |
| **GET**    | `/restaurant/{restaurantId}/available` | Get available menu items for a restaurant | ❌ No         | Public                       |
| **GET**    | `/{id}`                                | Get menu item details by ID               | ❌ No         | Public                       |
| **POST**   | `/restaurant/{restaurantId}`           | Create menu item                          | ✅ Yes        | RestaurantOwner (owner only) |
| **PUT**    | `/{id}`                                | Update menu item                          | ✅ Yes        | RestaurantOwner (owner only) |
| **DELETE** | `/{id}`                                | Delete menu item                          | ✅ Yes        | RestaurantOwner (owner only) |
| **PATCH**  | `/{id}/availability`                   | Update menu item availability             | ✅ Yes        | RestaurantOwner (owner only) |

### Request/Response Examples

**Get Menu Items by Restaurant:**

```http
GET /api/menuitems/restaurant/1

Response (200 OK):
{
  "success": true,
  "message": "Menu items retrieved successfully",
  "data": [
    {
      "id": 1,
      "name": "Margherita Pizza",
      "description": "Classic tomato and mozzarella",
      "price": 12.99,
      "category": "Food",
      "isAvailable": true,
      "restaurantId": 1
    }
  ]
}
```

**Get Available Menu Items:**

```http
GET /api/menuitems/restaurant/1/available

Response (200 OK):
{
  "success": true,
  "message": "Available menu items retrieved successfully",
  "data": [...]
}
```

**Create Menu Item:**

```http
POST /api/menuitems/restaurant/1
Authorization: Bearer <token>
Content-Type: application/json

{
  "name": "Margherita Pizza",
  "description": "Classic tomato and mozzarella",
  "price": 12.99,
  "category": "Food"  // "Food" or "Drink"
}

Response (201 Created):
{
  "success": true,
  "message": "Menu item created successfully",
  "data": {
    "id": 1,
    "name": "Margherita Pizza",
    ...
  }
}
```

**Update Menu Item:**

```http
PUT /api/menuitems/{id}
Authorization: Bearer <token>
Content-Type: application/json

{
  "name": "Margherita Pizza",
  "description": "Updated description",
  "price": 13.99,
  "category": "Food"
}
```

**Delete Menu Item:**

```http
DELETE /api/menuitems/{id}
Authorization: Bearer <token>
```

**Update Menu Item Availability:**

```http
PATCH /api/menuitems/{id}/availability
Authorization: Bearer <token>
Content-Type: application/json

{
  "isAvailable": false
}
```

---

## 4. Order Endpoints (`/api/orders`)

| Method   | Endpoint                     | Description                                    | Auth Required | Roles                            |
| -------- | ---------------------------- | ---------------------------------------------- | ------------- | -------------------------------- |
| **GET**  | `/`                          | Get orders (customers see own, admins see all) | ✅ Yes        | Customer, Admin                  |
| **GET**  | `/{id}`                      | Get order details by ID                        | ✅ Yes        | Customer, RestaurantOwner, Admin |
| **POST** | `/`                          | Place a new order                              | ✅ Yes        | Customer                         |
| **GET**  | `/restaurant/{restaurantId}` | Get orders for a restaurant                    | ✅ Yes        | RestaurantOwner (owner only)     |
| **PUT**  | `/{id}/status`               | Update order status                            | ✅ Yes        | RestaurantOwner, Admin           |
| **PUT**  | `/{id}/cancel`               | Cancel order (pending/accepted only)           | ✅ Yes        | Customer                         |

### Request/Response Examples

**Get Orders:**

```http
GET /api/orders
Authorization: Bearer <token>

Response (200 OK):
{
  "success": true,
  "message": "Orders retrieved successfully",
  "data": [
    {
      "id": 1,
      "restaurantId": 1,
      "customerId": "customer-id",
      "status": 1,  // 1=Pending, 2=Accepted, 3=Preparing, etc.
      "totalAmount": 25.98,
      "notes": "Extra cheese",
      "createdAt": "2024-01-15T10:30:00Z",
      "items": [...]
    }
  ]
}
```

**Get Order by ID:**

```http
GET /api/orders/{id}
Authorization: Bearer <token>

Response (200 OK):
{
  "success": true,
  "message": "Order retrieved successfully",
  "data": {
    "id": 1,
    "restaurantId": 1,
    "customerId": "customer-id",
    "status": 1,
    "totalAmount": 25.98,
    "notes": "Extra cheese",
    "createdAt": "2024-01-15T10:30:00Z",
    "items": [
      {
        "id": 1,
        "menuItemId": 1,
        "quantity": 2,
        "price": 12.99
      }
    ]
  }
}
```

**Place Order:**

```http
POST /api/orders
Authorization: Bearer <token>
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

Response (201 Created):
{
  "success": true,
  "message": "Order placed successfully",
  "data": {
    "id": 1,
    "restaurantId": 1,
    ...
  }
}
```

**Get Restaurant Orders:**

```http
GET /api/orders/restaurant/1
Authorization: Bearer <token>

Response (200 OK):
{
  "success": true,
  "message": "Restaurant orders retrieved successfully",
  "data": [...]
}
```

**Update Order Status:**

```http
PUT /api/orders/{id}/status
Authorization: Bearer <token>
Content-Type: application/json

{
  "newStatus": 2  // 1=Pending, 2=Accepted, 3=Preparing, 4=Ready, 5=OutForDelivery, 6=Delivered
}

Response (200 OK):
{
  "success": true,
  "message": "Order status updated successfully"
}
```

**Cancel Order:**

```http
PUT /api/orders/{id}/cancel
Authorization: Bearer <token>

Response (200 OK):
{
  "success": true,
  "message": "Order cancelled successfully"
}
```

### Order Status Reference

- **1** - Pending
- **2** - Accepted
- **3** - Preparing
- **4** - Ready
- **5** - OutForDelivery
- **6** - Delivered
- **7** - Cancelled

---

## 5. Payment Endpoints (`/api/payments`)

| Method   | Endpoint           | Description               | Auth Required | Roles           |
| -------- | ------------------ | ------------------------- | ------------- | --------------- |
| **GET**  | `/order/{orderId}` | Get payment by order ID   | ✅ Yes        | Customer, Admin |
| **GET**  | `/{id}`            | Get payment by ID         | ✅ Yes        | Customer, Admin |
| **POST** | `/{orderId}/pay`   | Process payment for order | ✅ Yes        | Customer        |

### Request/Response Examples

**Get Payment by Order:**

```http
GET /api/payments/order/1
Authorization: Bearer <token>

Response (200 OK):
{
  "success": true,
  "message": "Payment retrieved successfully",
  "data": {
    "id": 1,
    "orderId": 1,
    "amount": 25.98,
    "status": "Completed",
    "paymentMethod": "Credit Card",
    "transactionId": "txn_123456",
    "createdAt": "2024-01-15T10:35:00Z"
  }
}
```

**Get Payment by ID:**

```http
GET /api/payments/{id}
Authorization: Bearer <token>

Response (200 OK):
{
  "success": true,
  "message": "Payment retrieved successfully",
  "data": {...}
}
```

**Process Payment:**

```http
POST /api/payments/{orderId}/pay
Authorization: Bearer <token>

Response (200 OK):
{
  "success": true,
  "message": "Payment processed successfully",
  "data": {
    "id": 1,
    "orderId": 1,
    "amount": 25.98,
    "status": "Completed",
    ...
  }
}
```

---

## 6. Admin Payment Endpoints (`/api/admin/payments`)

All endpoints require Admin role authorization.

| Method   | Endpoint                      | Description              | Auth Required | Roles |
| -------- | ----------------------------- | ------------------------ | ------------- | ----- |
| **GET**  | `/`                           | Get all payments         | ✅ Yes        | Admin |
| **POST** | `/{paymentId}/refund`         | Full refund a payment    | ✅ Yes        | Admin |
| **POST** | `/{paymentId}/partial-refund` | Partial refund a payment | ✅ Yes        | Admin |

### Request/Response Examples

**Get All Payments:**

```http
GET /api/admin/payments
Authorization: Bearer <token>

Response (200 OK):
{
  "success": true,
  "message": "Payments retrieved successfully",
  "data": [...]
}
```

**Full Refund Payment:**

```http
POST /api/admin/payments/{paymentId}/refund
Authorization: Bearer <token>
Content-Type: application/json

{
  "reason": "Customer requested refund"
}

Response (200 OK):
{
  "success": true,
  "message": "Refund processed successfully",
  "data": {
    "id": 1,
    "orderId": 1,
    "amount": 25.98,
    "status": "Refunded",
    ...
  }
}
```

**Partial Refund Payment:**

```http
POST /api/admin/payments/{paymentId}/partial-refund
Authorization: Bearer <token>
Content-Type: application/json

{
  "refundAmount": 10.00,
  "reason": "Partial refund for damaged items"
}

Response (200 OK):
{
  "success": true,
  "message": "Partial refund processed successfully",
  "data": {...}
}
```

---

## 7. Admin User Endpoints (`/api/admin/users`)

All endpoints require Admin role authorization.

| Method    | Endpoint           | Description             | Auth Required | Roles |
| --------- | ------------------ | ----------------------- | ------------- | ----- |
| **GET**   | `/`                | Get all users           | ✅ Yes        | Admin |
| **GET**   | `/{id}`            | Get user by ID          | ✅ Yes        | Admin |
| **PATCH** | `/{id}/deactivate` | Deactivate user account | ✅ Yes        | Admin |
| **PATCH** | `/{id}/reactivate` | Reactivate user account | ✅ Yes        | Admin |

### Request/Response Examples

**Get All Users:**

```http
GET /api/admin/users
Authorization: Bearer <token>

Response (200 OK):
{
  "success": true,
  "message": "Users retrieved successfully",
  "data": [
    {
      "id": "user-id",
      "email": "user@example.com",
      "firstName": "John",
      "lastName": "Doe",
      "roles": ["Customer"],
      "isActive": true,
      "createdAt": "2024-01-10T08:00:00Z"
    }
  ]
}
```

**Get User by ID:**

```http
GET /api/admin/users/{id}
Authorization: Bearer <token>

Response (200 OK):
{
  "success": true,
  "message": "User retrieved successfully",
  "data": {...}
}
```

**Deactivate User:**

```http
PATCH /api/admin/users/{id}/deactivate
Authorization: Bearer <token>

Response (200 OK):
{
  "success": true,
  "message": "User deactivated successfully"
}
```

**Reactivate User:**

```http
PATCH /api/admin/users/{id}/reactivate
Authorization: Bearer <token>

Response (200 OK):
{
  "success": true,
  "message": "User reactivated successfully"
}
```

---

## Error Response Format

All error responses follow this standard format:

```json
{
  "success": false,
  "message": "Error description",
  "errors": ["Detailed error 1", "Detailed error 2"]
}
```

### Common HTTP Status Codes

| Status Code | Description                                               |
| ----------- | --------------------------------------------------------- |
| **200**     | OK - Request successful                                   |
| **201**     | Created - Resource successfully created                   |
| **400**     | Bad Request - Invalid input or validation error           |
| **401**     | Unauthorized - Missing or invalid JWT token               |
| **403**     | Forbidden - Insufficient permissions for requested action |
| **404**     | Not Found - Resource not found                            |
| **500**     | Internal Server Error - Server-side error                 |

---

## Authentication & Authorization

### User Roles

- **Customer** (1) - Can browse restaurants, place orders, make payments
- **RestaurantOwner** (2) - Can manage restaurants and menus, process orders
- **Admin** (3) - Can manage all users, approve restaurants, handle refunds

### Getting Started

1. Register a new user: `POST /api/auth/register`
2. Login: `POST /api/auth/login` (returns JWT token)
3. Use token in `Authorization: Bearer <token>` header for protected endpoints

### Test Accounts

- **Admin**: admin@foodordering.com / Admin@123
- **Restaurant Owner**: owner@pizzaplace.com / Owner@123
- **Customer**: customer@example.com / Customer@123

---

## Rate Limiting & Performance

Currently no rate limiting is implemented. Consider implementing rate limiting for production deployments to prevent API abuse.

---

## Future Enhancements

- [ ] Pagination for list endpoints
- [ ] Advanced filtering and search
- [ ] Rate limiting and throttling
- [ ] API versioning (v1, v2, etc.)
- [ ] WebSocket support for real-time notifications
- [ ] Comprehensive audit logging

---

## Documentation & Tools

- **Swagger/OpenAPI**: Available at `https://localhost:5001` (when running locally)
- **HTTP File**: Use `agentCS.http` for testing endpoints in VS Code or other HTTP clients

---

**Last Updated**: January 2024
**API Version**: 1.0
**Framework**: ASP.NET Core 9.0
