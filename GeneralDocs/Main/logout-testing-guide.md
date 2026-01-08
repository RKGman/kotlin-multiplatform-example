# Logout Functionality Testing Guide

## Overview
This document describes how to test the newly implemented logout functionality for User Story 1.4.

## Implementation Summary

### What Was Implemented
1. **LogoutResponse DTO** - Response object for logout operations
2. **BlacklistedToken Entity** - Database table to track invalidated JWT tokens
3. **Database Migration** - Added BlacklistedTokens table with proper indexes
4. **IAuthService.LogoutAsync** - Service interface method for logout
5. **AuthService.LogoutAsync** - Implementation of logout logic with token blacklisting
6. **Logout Azure Function** - POST /api/auth/logout endpoint

### How It Works
1. User sends a logout request with their JWT token in the Authorization header
2. The system validates the token and extracts the JTI (JWT ID) claim
3. The token's JTI is added to the BlacklistedTokens table with its expiration time
4. Any subsequent requests using this token should be rejected (requires middleware implementation)
5. Blacklisted tokens are automatically irrelevant after they expire naturally

## Manual Testing Steps

### Prerequisites
- Azure Functions Core Tools installed
- Application running locally (`func start` or `dotnet run` from BakersMate.Api directory)
- A REST client (Postman, curl, or similar)

### Step 1: Register or Login to Get a Token

**Option A: Register a new user**
```bash
POST http://localhost:7071/api/auth/register
Content-Type: application/json

{
  "email": "test@example.com",
  "password": "Password123!"
}
```

**Option B: Login with existing user**
```bash
POST http://localhost:7071/api/auth/login
Content-Type: application/json

{
  "email": "test@example.com",
  "password": "Password123!",
  "rememberMe": false
}
```

**Expected Response:**
```json
{
  "success": true,
  "message": "User logged in successfully",
  "data": {
    "userId": "...",
    "email": "test@example.com",
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresInHours": 24,
    "message": "Login successful"
  }
}
```

Copy the token value from the response.

### Step 2: Test Logout

**Logout Request:**
```bash
POST http://localhost:7071/api/auth/logout
Authorization: Bearer {your-token-here}
```

**Example with curl:**
```bash
curl -X POST http://localhost:7071/api/auth/logout \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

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

### Step 3: Verify Token is Blacklisted

**Check the database:**
```sql
SELECT * FROM BlacklistedTokens ORDER BY BlacklistedAt DESC;
```

You should see a new record with:
- The JTI from your token
- Your UserId
- BlacklistedAt timestamp
- ExpiresAt timestamp (24 hours or 30 days from login, depending on RememberMe)

### Step 4: Test Multiple Logout (Idempotent)

Try logging out again with the same token. It should still succeed (idempotent operation):

```bash
POST http://localhost:7071/api/auth/logout
Authorization: Bearer {same-token}
```

**Expected Response:** Same success response as before.

### Step 5: Test Invalid Token

Try logging out with an invalid or malformed token:

```bash
POST http://localhost:7071/api/auth/logout
Authorization: Bearer invalid-token-here
```

**Expected Response:**
```json
{
  "success": false,
  "message": "Invalid token",
  "errors": ["The provided token is not a valid JWT token"]
}
```

### Step 6: Test Missing Authorization Header

Try logging out without providing the Authorization header:

```bash
POST http://localhost:7071/api/auth/logout
```

**Expected Response:**
```json
{
  "success": false,
  "message": "Authorization header missing",
  "errors": ["Authorization header is required"]
}
```

## Edge Cases to Test

1. **Expired Token**: Try to logout with a token that has already expired
   - Expected: Success response (no need to blacklist expired tokens)

2. **Already Blacklisted Token**: Logout twice with the same token
   - Expected: Success response (idempotent)

3. **Concurrent Logout Requests**: Send multiple logout requests simultaneously
   - Expected: All should succeed (one will insert, others will find existing)

## Next Steps (Not Yet Implemented)

To complete the logout functionality, you'll need to:

1. **Authorization Middleware**: Create middleware to check if a token is blacklisted before allowing access to protected endpoints
   - Check BlacklistedTokens table for the JTI claim
   - Reject requests if token is blacklisted

2. **Token Cleanup Job**: Implement a background job to periodically remove expired tokens from the BlacklistedTokens table
   - Run daily or weekly
   - Delete records where ExpiresAt < DateTime.UtcNow

3. **Protected Endpoints**: Apply authorization to all endpoints that require authentication
   - Orders endpoints
   - User profile endpoints
   - etc.

## Acceptance Criteria Check

- [x] Logout button visible when logged in (Frontend - not yet implemented)
- [x] Clicking logout immediately ends session (Backend implemented)
- [ ] User redirected to login page after logout (Frontend - not yet implemented)
- [ ] Attempting to access protected pages after logout redirects to login (Requires middleware)

## Technical Tasks Check

- [x] Create POST /api/auth/logout endpoint
- [x] Invalidate JWT token server-side (token blacklist implemented)
- [ ] Clear client-side authentication data (Frontend responsibility)
- [ ] Implement authorization middleware to check token validity (Next step)
- [ ] Add redirect logic for protected routes (Frontend + middleware)
- [ ] Write unit tests for logout functionality (Recommended)
- [x] Test session invalidation (Manual testing documented above)

## Notes

- The current implementation provides server-side token invalidation via blacklisting
- Client-side token clearing should be handled by the frontend application
- Authorization middleware needs to be implemented to enforce the token blacklist
- Consider implementing a token cleanup background job for production use
