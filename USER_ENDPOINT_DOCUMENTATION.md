# GET /api/user - Fetch Logged-in User Information

## Overview
This endpoint returns the profile information of the currently authenticated user based on their JWT access token.

---

## Endpoint Details

- **URL**: `/api/user`
- **Method**: `GET`
- **Authentication**: **Required** (JWT Bearer Token)
- **Authorization**: User must be logged in

---

## Request Headers

| Header | Value | Required |
|--------|-------|----------|
| `Authorization` | `Bearer {accessToken}` | ✅ Yes |

---

## Request Example

### Using curl
```bash
curl -X GET http://localhost:5047/api/user \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```
### Using Swagger
``` http://localhost:5047/swagger/index.html ```

### Using JavaScript (fetch)
```javascript
const accessToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...";

fetch('http://localhost:5047/api/user', {
  method: 'GET',
  headers: {
    'Authorization': `Bearer ${accessToken}`
  }
})
  .then(response => response.json())
  .then(data => console.log(data))
  .catch(error => console.error('Error:', error));
```

### Using .http file (VS Code REST Client)
```http
GET http://localhost:5047/api/user
Authorization: Bearer {{accessToken}}
```

---

## Response

### Success Response (200 OK)

**Response Body:**
```json
{
  "id": 2,
  "email": "test@example.com",
  "firstName": "John",
  "lastName": "Doe"
}
```

**Response Fields:**

| Field | Type | Description |
|-------|------|-------------|
| `id` | `integer` | Unique user identifier |
| `email` | `string` | User's email address |
| `firstName` | `string` (nullable) | User's first name |
| `lastName` | `string` (nullable) | User's last name |

---

### Error Responses

#### 401 Unauthorized - No Token Provided
**Scenario**: Request made without `Authorization` header

**Response:**
```
HTTP/1.1 401 Unauthorized
WWW-Authenticate: Bearer
```

**Response Body:** (empty)

---

#### 401 Unauthorized - Invalid Token
**Scenario**: Token is malformed, expired, or invalid

**Response:**
```json
{
  "message": "Invalid token"
}
```

---

#### 404 Not Found - User Not Found
**Scenario**: Token is valid but user no longer exists in database

**Response:**
```json
{
  "message": "User not found"
}
```

---

## How It Works

1. **Extract User ID from JWT**: The endpoint reads the `NameIdentifier` claim from the JWT token, which contains the user's ID
2. **Fetch User from Database**: Uses the ID to query the database for the user's information
3. **Return User Data**: Returns only non-sensitive information (excludes password hash and refresh tokens)

---

## Security Features

✅ **JWT Authentication Required**: Endpoint is protected with `[Authorize]` attribute  
✅ **No Sensitive Data Exposed**: Password hash and refresh tokens are excluded from response  
✅ **Token Validation**: JWT signature, expiration, issuer, and audience are validated  
✅ **User Verification**: Confirms user still exists in database before returning data  

---

## Complete Testing Flow

### Step 1: Register a User
```bash
curl -X POST http://localhost:5047/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "SecurePassword123!",
    "firstName": "John",
    "lastName": "Doe"
  }'
```

### Step 2: Login to Get Access Token
```bash
curl -X POST http://localhost:5047/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "SecurePassword123!"
  }'
```

**Response:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "PcCsm2bRPTmoz/IoZQ7/aVmPpYi/9qYEUUU50zv1xMPw..."
}
```

### Step 3: Get User Information
```bash
curl -X GET http://localhost:5047/api/user \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Response:**
```json
{
  "id": 2,
  "email": "test@example.com",
  "firstName": "John",
  "lastName": "Doe"
}
```

---

## Common Use Cases

### 1. Display User Profile
Use this endpoint to show the logged-in user's information in your application's UI.

### 2. Verify Authentication
Check if the user's token is still valid by calling this endpoint.

### 3. Get User Context
Retrieve user details for personalization or logging purposes.

---

## Implementation Details

### Controller: `UserController.cs`
```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize] // Requires JWT authentication
public class UserController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCurrentUser()
    {
        // Extract user ID from JWT claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        // Fetch and return user data
        // ...
    }
}
```

### DTO: `UserDto.cs`
```csharp
public class UserDto
{
    public int Id { get; set; }
    public string Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}
```

---

## Token Expiration

- **Access Token**: Expires in **15 minutes** (configured in `appsettings.json`)
- When the access token expires, use the `/api/auth/refresh` endpoint to get a new one

---

## Next Steps

Consider adding these related endpoints:
- `PUT /api/user` - Update user profile
- `PUT /api/user/password` - Change password
- `DELETE /api/user` - Delete account
- `GET /api/user/sessions` - View active sessions (refresh tokens)
