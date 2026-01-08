# BakersMate API - Postman Collection Documentation

Welcome to the BakersMate API Postman collection! This directory contains everything you need to test and validate the API endpoints.

## 📚 Documentation Index

### 🚀 Getting Started
1. **[Quick Reference](QUICK_REFERENCE.md)** - 30-second setup guide
2. **[README](README.md)** - Complete documentation

### 📦 Collection Files
- `BakersMate-API.postman_collection.json` - Main API collection
- `BakersMate-Local.postman_environment.json` - Local development environment
- `BakersMate-Azure.postman_environment.json` - Azure production environment

### 🛠️ Automation Scripts
- `run-tests.ps1` - PowerShell test runner (Windows)
- `run-tests.sh` - Bash test runner (Linux/macOS)

### 📖 Additional Guides
- **[CI/CD Integration](CICD_INTEGRATION.md)** - GitHub Actions, Azure DevOps, Docker

## ⚡ Quick Start

### 1. Import to Postman (2 minutes)

```
1. Open Postman
2. Click Import
3. Drag all .json files from this folder
4. Select environment: "BakersMate - Local Development"
```

### 2. Start the API

```bash
cd ../  # Navigate to BakersMate.Api directory
func start
```

### 3. Test Registration

```
1. Open: Authentication → Register User
2. Click: Send
3. ✅ Token saved automatically!
```

## 📊 Current API Coverage

### ✅ Implemented (Milestone 1)
- **POST /api/auth/register** - User registration

### 🚧 Coming Soon (Milestone 2)
- POST /api/auth/login - User login
- POST /api/auth/logout - User logout
- POST /api/auth/forgot-password - Password reset request
- POST /api/auth/reset-password - Password reset
- GET /api/users/profile - Get user profile
- PUT /api/users/profile - Update user profile

### 📋 Planned (Milestone 3)
- Order management endpoints
- Order search and filtering
- Order status tracking

### 📈 Future (Milestone 4+)
- Task management
- Schedule generation
- Dashboard APIs

## 🎯 What's Included

### Automated Tests ✅
- Status code validation
- Response structure validation
- JWT token validation
- Automatic token storage
- Error handling verification

### Request Examples ✅
- Successful registration
- Duplicate email error
- Weak password validation
- Invalid email format
- All error scenarios

### Documentation ✅
- Endpoint descriptions
- Request/response formats
- Password requirements
- Error messages
- Usage examples

### Scripts ✅
- Pre-request scripts (email generation)
- Test scripts (validations)
- Token management
- Environment variable handling

## 🔧 Using the Collection

### Manual Testing
```
1. Select request
2. Review request body
3. Click Send
4. Check response
```

### Automated Testing (Newman)

**PowerShell (Windows):**
```powershell
cd src/BakersMate.Api/Postman
.\run-tests.ps1 -Environment Local
```

**Bash (Linux/macOS):**
```bash
cd src/BakersMate.Api/Postman
chmod +x run-tests.sh
./run-tests.sh Local
```

**Direct Newman:**
```bash
newman run BakersMate-API.postman_collection.json \
  -e BakersMate-Local.postman_environment.json
```

## 📈 Test Results

Tests automatically verify:
- ✅ HTTP status codes
- ✅ Response structure
- ✅ Required fields present
- ✅ Data types correct
- ✅ Token format valid
- ✅ Error messages clear

## 🌍 Environments

### Local Development
- Base URL: `http://localhost:7071`
- Database: LocalDB
- JWT Secret: Development key

### Azure Production
- Base URL: `https://your-app.azurewebsites.net`
- Database: Azure SQL
- JWT Secret: Production key (from Key Vault)

**Switch environments:** Top-right dropdown in Postman

## 🔐 Authentication

The collection handles authentication automatically:

1. **Register/Login** → Receives JWT token
2. **Token saved** → To environment variable `auth_token`
3. **Subsequent requests** → Use `Authorization: Bearer {{auth_token}}`

No manual token management needed! 🎉

## 📝 Request Variables

All requests use environment variables:

| Variable | Usage |
|----------|-------|
| `{{base_url}}` | API endpoint |
| `{{auth_token}}` | JWT token |
| `{{random_email}}` | Auto-generated email |
| `{{test_password}}` | Default test password |
| `{{user_id}}` | Current user ID |
| `{{user_email}}` | Current user email |

## 🧪 Testing Scenarios

### Scenario 1: Happy Path ✅
```
Register → Login → Get Profile → Update Profile
```

### Scenario 2: Validation Errors ❌
```
Invalid email → Weak password → Missing fields
```

### Scenario 3: Authentication Flow 🔐
```
Register → Token saved → Authenticated request
```

### Scenario 4: Error Handling ⚠️
```
Duplicate email → 400 error → Clear error message
```

## 🎨 Collection Features

### Pre-Request Scripts
- Generate random test data
- Set up environment variables
- Calculate timestamps
- Prepare authentication

### Test Scripts
- Validate responses
- Store tokens
- Chain requests
- Generate reports

### Response Examples
- Success scenarios
- Error scenarios
- Edge cases
- Common issues

## 💡 Pro Tips

1. **Use Collection Runner** for regression testing
2. **Save responses** as examples for documentation
3. **Export collection** regularly for backup
4. **Use variables** instead of hardcoding values
5. **Write descriptive tests** for better reports
6. **Group requests** by feature/milestone
7. **Add documentation** to each request
8. **Share environments** with your team
9. **Version control** the collection files
10. **Integrate with CI/CD** for automation

## 🆘 Troubleshooting

### Issue: Connection Refused
**Fix:** Start the API with `func start`

### Issue: 500 Server Error
**Fix:** Check API logs in console

### Issue: Token Not Saved
**Fix:** Check Tests tab for script errors

### Issue: Wrong Environment
**Fix:** Select correct environment (top-right)

### Issue: Test Failures
**Fix:** Verify API is running and accessible

## 📦 Installation Requirements

### Postman Desktop
- Download: https://www.postman.com/downloads/
- Version: 10.0 or higher

### Newman (Optional - for CLI)
```bash
npm install -g newman newman-reporter-html
```

### Azure Functions Core Tools
```bash
npm install -g azure-functions-core-tools@4
```

## 🔄 Version History

### v1.0.0 (2024-12-16)
- ✅ Initial collection created
- ✅ Registration endpoint added
- ✅ Automatic token management
- ✅ Comprehensive tests
- ✅ Local and Azure environments
- ✅ Documentation complete
- ✅ Automation scripts included

## 🚀 Next Steps

1. **Import the collection** into Postman
2. **Review the [Quick Reference](QUICK_REFERENCE.md)** for common tasks
3. **Test the registration endpoint** to verify setup
4. **Explore automation** with Newman
5. **Integrate into CI/CD** using the guide

## 📞 Support

### Documentation
- [README.md](README.md) - Full documentation
- [QUICK_REFERENCE.md](QUICK_REFERENCE.md) - Quick guide
- [CICD_INTEGRATION.md](CICD_INTEGRATION.md) - Automation guide

### Resources
- Main project README: `../../../README.md`
- API Documentation: `../../../IMPLEMENTATION_SUMMARY.md`
- Requirements: `../../../Documents/`

### Issues
- Check console logs for errors
- Verify environment variables
- Review test script errors
- Check API status

## 🎓 Learning Resources

- [Postman Learning Center](https://learning.postman.com/)
- [Newman Documentation](https://github.com/postmanlabs/newman)
- [Azure Functions Docs](https://docs.microsoft.com/azure/azure-functions/)
- [JWT.io](https://jwt.io/) - JWT token decoder

---

## 📊 Quick Stats

- **Total Requests:** 3
- **Total Tests:** 15+
- **Environments:** 2
- **Documentation Pages:** 5
- **Automation Scripts:** 2

---

**Ready to start?** Follow the [Quick Reference](QUICK_REFERENCE.md) guide!

**Need details?** Read the complete [README](README.md).

**Setting up CI/CD?** Check the [CI/CD Integration](CICD_INTEGRATION.md) guide.

---

**Last Updated:** December 16, 2024
**Version:** 1.0.0
**Status:** ✅ Production Ready
