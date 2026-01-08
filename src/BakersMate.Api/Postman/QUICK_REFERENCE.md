# BakersMate API - Postman Quick Reference

## 🚀 Quick Setup (30 seconds)

1. **Import Files**
   - Open Postman → Click **Import**
   - Drag all `.json` files from this folder
   - ✅ Collection and environments imported

2. **Select Environment**
   - Top right dropdown → Select **BakersMate - Local Development**

3. **Start API**
   ```bash
   cd src/BakersMate.Api
   func start
   ```

4. **Test Registration**
   - Open **Authentication → Register User**
   - Click **Send**
   - ✅ User created, token saved automatically

## 📋 Current Endpoints

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/register` | Register new user | No |

## 🔑 Environment Variables

| Variable | Purpose | Auto-Set? |
|----------|---------|-----------|
| `base_url` | API URL (http://localhost:7071) | ❌ Manual |
| `test_password` | Default test password | ❌ Manual |
| `auth_token` | JWT token for auth | ✅ Auto |
| `user_id` | Current user ID | ✅ Auto |
| `user_email` | Current user email | ✅ Auto |
| `random_email` | Generated test email | ✅ Auto |

## 🧪 Common Test Scenarios

### ✅ Test 1: Register New User
```
Request: Authentication → Register User
Expected: 201 Created
Result: Token automatically saved
```

### ⚠️ Test 2: Duplicate Email
```
Request: Authentication → Register User (Manual Email)
Send twice with same email
Expected: 400 Bad Request (second attempt)
```

### ❌ Test 3: Weak Password
```
Body: { "email": "test@example.com", "password": "weak" }
Expected: 400 Bad Request + validation errors
```

### ❌ Test 4: Invalid Email
```
Body: { "email": "not-an-email", "password": "Valid123!" }
Expected: 400 Bad Request + format error
```

## 🔐 Password Requirements

✅ **Valid Password:**
- Minimum 8 characters
- At least one uppercase letter (A-Z)
- At least one lowercase letter (a-z)
- At least one number (0-9)
- At least one special character (!@#$%^&*)

**Example:** `BakingRocks123!`

## 📊 Response Format

### Success (201 Created)
```json
{
  "success": true,
  "message": "User registered successfully",
  "data": {
    "userId": "...",
    "email": "...",
    "token": "...",
    "message": "Registration successful"
  },
  "errors": []
}
```

### Error (400 Bad Request)
```json
{
  "success": false,
  "message": "Validation failed",
  "data": null,
  "errors": ["Error message 1", "Error message 2"]
}
```

## 🎯 Using Variables in Requests

### In URL
```
{{base_url}}/api/auth/register
```

### In Headers
```
Authorization: Bearer {{auth_token}}
```

### In Body
```json
{
  "email": "{{random_email}}",
  "password": "{{test_password}}"
}
```

## 🔄 Collection Runner

### Run All Tests
1. Right-click collection
2. Select **Run collection**
3. Choose environment
4. Click **Run**

### Run with Newman (CLI)
```bash
newman run BakersMate-API.postman_collection.json \
  -e BakersMate-Local.postman_environment.json \
  --reporters cli,html
```

## 📝 Quick Tips

### Change Port
Edit environment → `base_url` → `http://localhost:7072`

### View Saved Token
Environment dropdown → Eye icon → See `auth_token` value

### Debug Requests
Console button (bottom left) → View all requests/responses

### Save Responses
Send request → Save Response → Create example

### Export Results
Collection Runner → Export Results → JSON/CSV

## 🔧 Keyboard Shortcuts

| Action | Shortcut |
|--------|----------|
| Send Request | `Ctrl/Cmd + Enter` |
| Save Request | `Ctrl/Cmd + S` |
| Open Console | `Ctrl/Cmd + Alt + C` |
| New Request | `Ctrl/Cmd + N` |
| Search | `Ctrl/Cmd + F` |

## 🌐 Switching Environments

### Local Development
```
Environment: BakersMate - Local Development
Base URL: http://localhost:7071
Database: LocalDB
```

### Azure Production
```
Environment: BakersMate - Azure Production
Base URL: https://your-app.azurewebsites.net
Database: Azure SQL
```

**Switch:** Top right dropdown → Select environment

## 🆘 Troubleshooting

| Issue | Solution |
|-------|----------|
| Connection refused | Start API: `func start` |
| 500 error | Check console for errors |
| Token not saved | Check Tests tab for script errors |
| Wrong port | Update `base_url` in environment |

## 📦 Import/Export

### Export Collection
Right-click collection → Export → Collection v2.1

### Share with Team
1. Export collection + environment
2. Share `.json` files
3. Team imports into their Postman

## 🎨 Organize Requests

### Create Folder
Collection → Add folder → Name it

### Move Request
Drag request to folder

### Duplicate Request
Right-click → Duplicate

## 📈 Coming Soon

### Milestone 2
- Login endpoint
- Logout endpoint
- Password reset
- Profile management

### Milestone 3
- Order CRUD operations
- Order search and filters

### Milestone 4
- Task management
- Schedule generation

## 💡 Pro Tips

1. **Use Pre-Request Scripts** to set up test data
2. **Chain Requests** by saving values in Tests
3. **Use Collection Variables** for constants
4. **Create Folders** to organize by feature
5. **Add Examples** to document expected responses
6. **Use Console** to debug requests
7. **Export Regularly** to backup your work

---

**Need more help?** See [README.md](README.md) for detailed documentation.
