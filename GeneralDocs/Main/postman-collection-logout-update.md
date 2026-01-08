# Postman Collection Update - Logout Functionality

## Summary

The BakersMate API Postman collection has been updated to **version 1.4.0** with comprehensive tests for the logout functionality (User Story 1.4).

**File Updated:** `src/BakersMate.Api/Postman/BakersMate-API.postman_collection.json`

---

## What's New

### 1. Four New Logout Test Cases

#### a) Logout - Successful ✅
- **Endpoint:** POST `/api/auth/logout`
- **Authentication:** Bearer token (uses `{{auth_token}}` variable)
- **Description:** Tests successful logout with valid JWT token
- **Tests:**
  - Verifies 200 OK status
  - Checks success flag is true
  - Validates logout message is present
  - Confirms token is blacklisted server-side

**Expected Response:**
```json
{
  "success": true,
  "message": "User logged out successfully",
  "data": {
    "message": "Logout successful"
  }
}
```

#### b) Logout - Missing Authorization Header ❌
- **Endpoint:** POST `/api/auth/logout`
- **Authentication:** None (no auth header sent)
- **Description:** Tests logout fails when Authorization header is missing
- **Tests:**
  - Verifies 401 Unauthorized status
  - Validates error message mentions missing Authorization header
  - Confirms clear error messaging

**Expected Response:**
```json
{
  "success": false,
  "message": "Authorization header missing",
  "errors": ["Authorization header is required"]
}
```

#### c) Logout - Invalid Token ❌
- **Endpoint:** POST `/api/auth/logout`
- **Authentication:** Bearer token with invalid/malformed value
- **Description:** Tests logout fails with invalid JWT token
- **Tests:**
  - Verifies 400 Bad Request status
  - Validates error message explains token is invalid
  - Confirms JWT validation is working

**Expected Response:**
```json
{
  "success": false,
  "message": "Invalid token",
  "errors": ["The provided token is not a valid JWT token"]
}
```

#### d) Logout - Already Logged Out (Idempotent) ✅
- **Endpoint:** POST `/api/auth/logout`
- **Authentication:** Bearer token (same token used previously)
- **Description:** Tests that logout is idempotent (can be called multiple times)
- **Tests:**
  - Verifies 200 OK status (not an error)
  - Confirms operation succeeds even if token already blacklisted
  - Validates idempotent behavior

**Note:** Run this test after "Logout - Successful" to verify idempotency

---

### 2. Updated "Complete Auth Flow" Workflow

Added a 4th step to the complete authentication workflow:

**Workflow Steps:**
1. Register a new user
2. Login with standard token (24h)
3. Login with Remember Me (30 days)
4. **Logout and invalidate token** ← NEW

The workflow now demonstrates the full authentication lifecycle from registration through logout.

---

### 3. Updated Documentation

#### Collection Description
- Updated version from 1.3.0 → 1.4.0
- Added logout to the feature list

#### Authentication Folder Description
Updated the description to include:
- Step 8: Logout - Invalidate JWT token
- ✅ Logout (POST /api/auth/logout) in Current Status
- ✅ Token Blacklisting (server-side session invalidation)

---

## How to Use the Updated Collection

### Option 1: Import into Postman

1. Open Postman
2. Click **Import** button
3. Select the file: `src/BakersMate.Api/Postman/BakersMate-API.postman_collection.json`
4. The collection will be imported/updated with version 1.4.0

### Option 2: Test Individual Requests

#### Test Successful Logout:
1. First, run **"Register User"** or **"Login User"** to get a valid JWT token
   - Token is automatically saved to `{{auth_token}}` environment variable
2. Run **"Logout - Successful"**
   - Uses the `{{auth_token}}` from the previous step
   - Should return 200 OK with success message
   - Token is now blacklisted in the database

#### Test Validation Cases:
1. **"Logout - Missing Authorization Header"**
   - No prerequisites, run directly
   - Should return 401 Unauthorized

2. **"Logout - Invalid Token"**
   - No prerequisites, run directly
   - Should return 400 Bad Request

3. **"Logout - Already Logged Out (Idempotent)"**
   - Run after "Logout - Successful"
   - Should return 200 OK (idempotent behavior)

### Option 3: Run Complete Auth Flow

1. Navigate to **Test Workflows → Complete Auth Flow**
2. Right-click the folder
3. Select **"Run folder"**
4. Postman will execute all 4 steps in sequence:
   - Register → Login → Login with Remember Me → Logout
5. View test results in the Postman Runner

---

## Environment Variables

The logout tests use these Postman environment variables:

| Variable | Description | Set By |
|----------|-------------|--------|
| `{{base_url}}` | API base URL (e.g., http://localhost:7071) | Manual setup |
| `{{auth_token}}` | Current JWT token | Auto-set by login/register |
| `{{workflow_token_3}}` | Token from workflow step 3 | Auto-set by workflow |

Make sure you have a Postman environment configured with the `base_url` variable pointing to your running API instance.

---

## Test Coverage

The logout tests cover:

✅ **Happy Path:**
- Successful logout with valid token
- Idempotent logout (logout twice)

✅ **Validation:**
- Missing Authorization header
- Invalid/malformed JWT token

✅ **Security:**
- Token blacklisting on server-side
- Cannot reuse blacklisted tokens (requires middleware - see notes below)

---

## Database Verification

After running the logout tests, you can verify tokens are blacklisted:

```sql
-- View all blacklisted tokens
SELECT
    Id,
    TokenJti,
    UserId,
    BlacklistedAt,
    ExpiresAt
FROM BlacklistedTokens
ORDER BY BlacklistedAt DESC;

-- Count blacklisted tokens
SELECT COUNT(*) as TotalBlacklistedTokens
FROM BlacklistedTokens;

-- View tokens that are still valid (not yet expired)
SELECT *
FROM BlacklistedTokens
WHERE ExpiresAt > GETUTCDATE();
```

---

## Next Steps (Not Yet in Collection)

To fully test the logout flow, you'll need:

1. **Authorization Middleware** (not yet implemented)
   - Add middleware to check if tokens are blacklisted
   - Reject requests with blacklisted tokens
   - Add test: "Protected Endpoint with Blacklisted Token"

2. **Token Cleanup Tests** (optional)
   - Test background job to clean expired tokens
   - Verify old tokens are removed from database

3. **Protected Endpoint Tests**
   - Once orders endpoints are implemented
   - Test accessing orders with blacklisted token
   - Should return 401 Unauthorized

---

## Testing Notes

### Before Testing:
1. Ensure Azure Functions are running:
   ```bash
   cd src/BakersMate.Api
   func start
   # or
   dotnet run
   ```

2. Ensure database is migrated:
   ```bash
   cd src/BakersMate.Data
   dotnet ef database update --startup-project ../BakersMate.Api
   ```

3. Import the correct Postman environment:
   - Local: `BakersMate-Local.postman_environment.json`
   - Azure: `BakersMate-Azure.postman_environment.json`

### Test Execution Order:
For best results, run tests in this order:
1. Register User (generates new token)
2. Logout - Successful (blacklists token)
3. Logout - Already Logged Out (tests idempotency)
4. Logout - Missing Authorization Header (validation)
5. Logout - Invalid Token (validation)

### Troubleshooting:

**"Authorization header missing" error:**
- Check that the request has Bearer authentication enabled
- Verify `{{auth_token}}` variable is set in your environment

**"Invalid token" error:**
- Ensure you've logged in recently and have a valid token
- Check that the token hasn't expired
- Run "Login User" to get a fresh token

**"Connection refused" error:**
- Verify Azure Functions are running on http://localhost:7071
- Check the `{{base_url}}` environment variable

---

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.4.0 | 2024-12-20 | Added logout functionality tests |
| 1.3.0 | 2024-12-16 | Added password reset tests |
| 1.2.0 | - | Added account lockout tests |
| 1.1.0 | - | Added login with Remember Me |
| 1.0.0 | - | Initial collection with register/login |

---

## Summary of Changes

**Files Modified:**
- ✅ `BakersMate-API.postman_collection.json` (v1.3.0 → v1.4.0)

**New Requests Added:**
- ✅ Logout - Successful
- ✅ Logout - Missing Authorization Header
- ✅ Logout - Invalid Token
- ✅ Logout - Already Logged Out (Idempotent)

**Updated Workflows:**
- ✅ Complete Auth Flow (added logout step)

**Updated Documentation:**
- ✅ Collection info (version 1.4.0)
- ✅ Authentication folder description
- ✅ Collection variables (version 1.4.0)

All logout tests include comprehensive assertions and console logging for easy debugging and verification.
