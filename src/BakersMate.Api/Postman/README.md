# BakersMate API - Postman Collection

This directory contains Postman collections and environments for testing the BakersMate API.

## 📦 Files

- **BakersMate-API.postman_collection.json** - Main API collection with all endpoints
- **BakersMate-Local.postman_environment.json** - Local development environment
- **BakersMate-Azure.postman_environment.json** - Azure production environment
- **README.md** - This file

## 🚀 Quick Start

### 1. Import into Postman

1. Open Postman
2. Click **Import** button (top left)
3. Drag and drop all `.json` files from this directory
4. Or click **Upload Files** and select all files

### 2. Select Environment

1. Click the environment dropdown (top right)
2. Select **BakersMate - Local Development**
3. Make sure the API is running locally (`func start` in BakersMate.Api)

### 3. Test the API

1. Open the **Authentication** folder
2. Click **Register User** request
3. Click **Send**
4. The JWT token will be automatically saved to the environment

## 📋 Collection Structure

```
BakersMate API/
├── Authentication/
│   ├── Register User (auto-generated email)
│   └── Register User (manual email)
└── Health Check/
    └── API Health
```

## 🔧 Environment Variables

### Local Development Environment

| Variable | Description | Default Value |
|----------|-------------|---------------|
| `base_url` | API base URL | `http://localhost:7071` |
| `test_password` | Test password for registration | `BakingRocks123!` |
| `auth_token` | JWT token (auto-populated) | - |
| `user_id` | User ID (auto-populated) | - |
| `user_email` | User email (auto-populated) | - |
| `random_email` | Random email for testing (auto-generated) | - |

### Azure Production Environment

Same variables, but `base_url` points to your Azure Function App:
```
https://your-function-app-name.azurewebsites.net
```

**Important:** Update the `base_url` in the Azure environment after deploying to Azure.

## 📝 Using the Collection

### Register User (Auto-Generated Email)

This request automatically generates a random email for each test:

**Features:**
- Generates unique email: `testbaker{timestamp}@example.com`
- Uses the `test_password` from environment
- Automatically saves JWT token on success
- Runs validation tests

**Tests Included:**
- ✅ Status code is 201
- ✅ Response has success flag
- ✅ Response contains JWT token
- ✅ Response contains user ID
- ✅ Response contains email
- ✅ Token saved to environment variables

### Register User (Manual Email)

Use this when you want to test with a specific email:

**Usage:**
1. Edit the request body
2. Change the email to your desired value
3. Send the request

**Example:**
```json
{
  "email": "mybakery@example.com",
  "password": "BakingRocks123!"
}
```

## 🧪 Testing Scenarios

### Test 1: Successful Registration

1. Use **Register User** (auto-generated email)
2. Expected: 201 Created
3. Token automatically saved

### Test 2: Duplicate Email

1. Use **Register User (Manual Email)**
2. Send twice with same email
3. Expected: First succeeds (201), second fails (400)

### Test 3: Weak Password

1. Edit request body
2. Change password to: `"weak"`
3. Expected: 400 Bad Request with validation errors

### Test 4: Invalid Email Format

1. Edit request body
2. Change email to: `"not-an-email"`
3. Expected: 400 Bad Request with validation error

## 📊 Example Responses

### Successful Registration (201)

```json
{
  "success": true,
  "message": "User registered successfully",
  "data": {
    "userId": "550e8400-e29b-41d4-a716-446655440000",
    "email": "testbaker1702749600000@example.com",
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "message": "Registration successful"
  },
  "errors": []
}
```

### Validation Error (400)

```json
{
  "success": false,
  "message": "Validation failed",
  "data": null,
  "errors": [
    "Password must be at least 8 characters long",
    "Password must contain at least one uppercase letter"
  ]
}
```

### Duplicate Email Error (400)

```json
{
  "success": false,
  "message": "Email address is already registered",
  "data": null,
  "errors": [
    "An account with this email already exists"
  ]
}
```

## 🔐 Authentication

The collection is configured to use Bearer Token authentication:

```
Authorization: Bearer {{auth_token}}
```

After successful registration or login, the token is automatically:
1. Extracted from the response
2. Saved to the `auth_token` environment variable
3. Used in subsequent authenticated requests

## 🎯 Pre-Request Scripts

The collection includes automatic setup:

### Register User Request
```javascript
// Generates random email
const timestamp = Date.now();
const randomEmail = `testbaker${timestamp}@example.com`;
pm.environment.set("random_email", randomEmail);
```

## ✅ Test Scripts

### Automatic Token Storage
```javascript
if (pm.response.code === 201) {
    var jsonData = pm.response.json();
    pm.environment.set("auth_token", jsonData.data.token);
    pm.environment.set("user_id", jsonData.data.userId);
    pm.environment.set("user_email", jsonData.data.email);
}
```

## 🔄 Running All Tests

### Using Collection Runner

1. Click **Collections** in sidebar
2. Right-click **BakersMate API**
3. Select **Run collection**
4. Select environment
5. Click **Run BakersMate API**

### Using Newman (CLI)

Install Newman:
```bash
npm install -g newman
```

Run tests:
```bash
newman run BakersMate-API.postman_collection.json \
  -e BakersMate-Local.postman_environment.json
```

## 📈 Future Endpoints

As the API evolves, new endpoints will be added to this collection:

### Milestone 2 (Coming Soon)
- [ ] POST /api/auth/login
- [ ] POST /api/auth/logout
- [ ] POST /api/auth/forgot-password
- [ ] POST /api/auth/reset-password
- [ ] GET /api/users/profile
- [ ] PUT /api/users/profile

### Milestone 3 (Planned)
- [ ] POST /api/orders
- [ ] GET /api/orders
- [ ] GET /api/orders/{id}
- [ ] PUT /api/orders/{id}
- [ ] DELETE /api/orders/{id}

### Milestone 4 (Planned)
- [ ] GET /api/tasks/today
- [ ] PUT /api/tasks/{id}/complete

## 🛠️ Customization

### Adding Your Own Tests

Edit the **Tests** tab in any request:

```javascript
pm.test("Your test name", function () {
    var jsonData = pm.response.json();
    pm.expect(jsonData.success).to.eql(true);
});
```

### Adding Environment Variables

1. Click environment dropdown (top right)
2. Click the eye icon
3. Click **Edit**
4. Add new variables

### Changing Base URL

For different ports or hosts:

1. Edit environment
2. Change `base_url` value
3. Examples:
   - `http://localhost:7072` (different port)
   - `http://192.168.1.100:7071` (network testing)
   - `https://bakersmate-api.azurewebsites.net` (Azure)

## 📖 Documentation

Each request includes:
- **Description** - What the endpoint does
- **Request Body** - Example payload
- **Response Examples** - Success and error scenarios
- **Tests** - Automated validation

Click any request to view its documentation in Postman.

## 🐛 Troubleshooting

### Issue: Connection Refused

**Solution:**
1. Make sure Azure Functions is running: `func start`
2. Check the port number (default: 7071)
3. Update `base_url` in environment if needed

### Issue: Token Not Saved

**Solution:**
1. Check the **Tests** tab for script errors
2. Ensure response status is 201
3. Manually check the environment variables

### Issue: 500 Internal Server Error

**Solution:**
1. Check Azure Functions console for errors
2. Verify database connection string
3. Check Application Insights logs

### Issue: Request Timeout

**Solution:**
1. Increase timeout in Postman settings
2. Check if database is accessible
3. Verify network connectivity

## 📚 Resources

- [Postman Documentation](https://learning.postman.com/)
- [Newman CLI](https://github.com/postmanlabs/newman)
- [Writing Tests in Postman](https://learning.postman.com/docs/writing-scripts/test-scripts/)
- [Environment Variables](https://learning.postman.com/docs/sending-requests/variables/)

## 📞 Support

For issues with:
- **API endpoints**: Check the main project README
- **Postman collection**: Create an issue or contact the development team
- **Azure deployment**: See Azure Functions documentation

## 📝 Changelog

### Version 1.0.0 (2024-12-16)
- ✅ Initial collection created
- ✅ User registration endpoint
- ✅ Automatic token management
- ✅ Local and Azure environments
- ✅ Comprehensive tests and documentation
- ✅ Example responses included

---

**Collection Version:** 1.0.0
**Last Updated:** December 16, 2024
**Status:** ✅ Ready for use
