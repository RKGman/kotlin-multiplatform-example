# CI/CD Integration Guide

This guide shows how to integrate the Postman collection tests into your CI/CD pipeline.

## 📋 Table of Contents

- [GitHub Actions](#github-actions)
- [Azure DevOps](#azure-devops)
- [Local Automation](#local-automation)
- [Docker Integration](#docker-integration)

## 🚀 GitHub Actions

### Basic Workflow

Create `.github/workflows/api-tests.yml`:

```yaml
name: API Tests

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main, develop ]

jobs:
  api-tests:
    runs-on: ubuntu-latest

    steps:
    - name: Checkout code
      uses: actions/checkout@v3

    - name: Setup .NET 8.0
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '8.0.x'

    - name: Restore dependencies
      run: dotnet restore
      working-directory: ./src

    - name: Build
      run: dotnet build --no-restore
      working-directory: ./src

    - name: Setup SQL Server
      uses: potatoqualitee/mssqlsuite@v1.7
      with:
        install: sqlengine, sqlclient

    - name: Apply migrations
      run: |
        dotnet tool install --global dotnet-ef
        dotnet ef database update --project ./src/BakersMate.Data --startup-project ./src/BakersMate.Api

    - name: Start Azure Functions
      run: |
        cd src/BakersMate.Api
        func start &
        sleep 30 # Wait for API to start
      env:
        ConnectionStrings__DefaultConnection: "Server=localhost;Database=BakersMateDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True"

    - name: Setup Node.js
      uses: actions/setup-node@v3
      with:
        node-version: '18'

    - name: Install Newman
      run: npm install -g newman newman-reporter-html newman-reporter-htmlextra

    - name: Run Postman Tests
      run: |
        cd src/BakersMate.Api/Postman
        chmod +x run-tests.sh
        ./run-tests.sh Local "cli,htmlextra"

    - name: Upload Test Results
      if: always()
      uses: actions/upload-artifact@v3
      with:
        name: postman-test-results
        path: src/BakersMate.Api/Postman/test-results/

    - name: Publish Test Report
      if: always()
      uses: EnricoMi/publish-unit-test-result-action@v2
      with:
        files: src/BakersMate.Api/Postman/test-results/*.xml
```

### With Test Results Publishing

```yaml
    - name: Run Postman Tests with JUnit
      run: |
        cd src/BakersMate.Api/Postman
        newman run BakersMate-API.postman_collection.json \
          -e BakersMate-Local.postman_environment.json \
          --reporters cli,junit \
          --reporter-junit-export test-results/junit-report.xml

    - name: Publish Test Results
      uses: dorny/test-reporter@v1
      if: always()
      with:
        name: API Tests
        path: src/BakersMate.Api/Postman/test-results/*.xml
        reporter: java-junit
```

## 🔵 Azure DevOps

### Pipeline YAML

Create `azure-pipelines.yml`:

```yaml
trigger:
  branches:
    include:
    - main
    - develop

pool:
  vmImage: 'ubuntu-latest'

variables:
  buildConfiguration: 'Release'

stages:
- stage: Build
  jobs:
  - job: BuildAPI
    steps:
    - task: UseDotNet@2
      displayName: 'Install .NET 8.0'
      inputs:
        version: '8.0.x'

    - task: DotNetCoreCLI@2
      displayName: 'Restore packages'
      inputs:
        command: 'restore'
        projects: 'src/**/*.csproj'

    - task: DotNetCoreCLI@2
      displayName: 'Build solution'
      inputs:
        command: 'build'
        projects: 'src/**/*.csproj'
        arguments: '--configuration $(buildConfiguration)'

- stage: Test
  dependsOn: Build
  jobs:
  - job: APITests
    steps:
    - task: NodeTool@0
      displayName: 'Install Node.js'
      inputs:
        versionSpec: '18.x'

    - script: npm install -g newman newman-reporter-htmlextra
      displayName: 'Install Newman'

    - task: AzureCLI@2
      displayName: 'Start Azure Functions'
      inputs:
        azureSubscription: 'YourAzureSubscription'
        scriptType: 'bash'
        scriptLocation: 'inlineScript'
        inlineScript: |
          cd src/BakersMate.Api
          func start &
          sleep 30

    - script: |
        cd src/BakersMate.Api/Postman
        chmod +x run-tests.sh
        ./run-tests.sh Local "cli,htmlextra,junit"
      displayName: 'Run Postman Tests'

    - task: PublishTestResults@2
      displayName: 'Publish Test Results'
      condition: always()
      inputs:
        testResultsFormat: 'JUnit'
        testResultsFiles: '**/test-results/*.xml'
        mergeTestResults: true
        testRunTitle: 'API Tests'

    - task: PublishBuildArtifacts@1
      displayName: 'Publish Test Report'
      condition: always()
      inputs:
        pathToPublish: 'src/BakersMate.Api/Postman/test-results'
        artifactName: 'postman-test-results'
```

## 💻 Local Automation

### PowerShell (Windows)

```powershell
# Run-Tests.ps1
param(
    [switch]$StartAPI = $false,
    [string]$Environment = "Local"
)

# Start API if requested
if ($StartAPI) {
    Write-Host "Starting Azure Functions..." -ForegroundColor Yellow
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd src\BakersMate.Api; func start"
    Start-Sleep -Seconds 10
}

# Run tests
cd src\BakersMate.Api\Postman
.\run-tests.ps1 -Environment $Environment

# Usage:
# .\Run-Tests.ps1 -StartAPI -Environment Local
```

### Bash (Linux/macOS)

```bash
#!/bin/bash
# run-all-tests.sh

START_API=false
ENVIRONMENT="Local"

# Parse arguments
while [[ $# -gt 0 ]]; do
    case $1 in
        --start-api)
            START_API=true
            shift
            ;;
        --environment)
            ENVIRONMENT="$2"
            shift 2
            ;;
        *)
            shift
            ;;
    esac
done

# Start API if requested
if [ "$START_API" = true ]; then
    echo "Starting Azure Functions..."
    cd src/BakersMate.Api
    func start &
    API_PID=$!
    sleep 10
    cd ../../
fi

# Run tests
cd src/BakersMate.Api/Postman
./run-tests.sh "$ENVIRONMENT"

EXIT_CODE=$?

# Stop API if we started it
if [ "$START_API" = true ]; then
    echo "Stopping Azure Functions..."
    kill $API_PID
fi

exit $EXIT_CODE

# Usage:
# ./run-all-tests.sh --start-api --environment Local
```

## 🐳 Docker Integration

### Dockerfile for Testing

Create `Dockerfile.test`:

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Install Node.js and Newman
RUN curl -fsSL https://deb.nodesource.com/setup_18.x | bash -
RUN apt-get install -y nodejs
RUN npm install -g newman newman-reporter-htmlextra

# Copy project files
WORKDIR /app
COPY . .

# Restore and build
RUN dotnet restore
RUN dotnet build

# Setup database
RUN dotnet tool install --global dotnet-ef
ENV PATH="$PATH:/root/.dotnet/tools"
RUN dotnet ef database update --project src/BakersMate.Data --startup-project src/BakersMate.Api

# Start API and run tests
CMD cd src/BakersMate.Api && func start & \
    sleep 30 && \
    cd Postman && \
    ./run-tests.sh Local
```

### Docker Compose for Testing

Create `docker-compose.test.yml`:

```yaml
version: '3.8'

services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      ACCEPT_EULA: Y
      SA_PASSWORD: YourStrong@Passw0rd
      MSSQL_PID: Developer
    ports:
      - "1433:1433"
    healthcheck:
      test: /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -Q "SELECT 1"
      interval: 10s
      timeout: 3s
      retries: 10

  api:
    build:
      context: .
      dockerfile: Dockerfile
    environment:
      ConnectionStrings__DefaultConnection: "Server=sqlserver;Database=BakersMateDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True"
    ports:
      - "7071:7071"
    depends_on:
      sqlserver:
        condition: service_healthy

  newman:
    image: postman/newman:alpine
    command:
      run /etc/postman/BakersMate-API.postman_collection.json
      -e /etc/postman/BakersMate-Local.postman_environment.json
      --reporters cli,htmlextra
      --reporter-htmlextra-export /etc/postman/test-results/report.html
    volumes:
      - ./src/BakersMate.Api/Postman:/etc/postman
    depends_on:
      - api
```

Run with:
```bash
docker-compose -f docker-compose.test.yml up --abort-on-container-exit
```

## 📊 Test Reporting

### Newman HTML Extra Reporter

Install enhanced reporter:
```bash
npm install -g newman-reporter-htmlextra
```

Use in tests:
```bash
newman run BakersMate-API.postman_collection.json \
  -e BakersMate-Local.postman_environment.json \
  --reporters cli,htmlextra \
  --reporter-htmlextra-export test-results/report.html \
  --reporter-htmlextra-darkTheme
```

### JUnit XML for CI/CD

```bash
newman run BakersMate-API.postman_collection.json \
  -e BakersMate-Local.postman_environment.json \
  --reporters junit \
  --reporter-junit-export test-results/junit-report.xml
```

### Slack Integration

```bash
newman run BakersMate-API.postman_collection.json \
  -e BakersMate-Local.postman_environment.json \
  --reporters cli,slack \
  --reporter-slack-webhookurl https://hooks.slack.com/services/YOUR/WEBHOOK/URL
```

## 🔧 Environment Variables in CI/CD

### GitHub Actions Secrets

```yaml
env:
  ConnectionStrings__DefaultConnection: ${{ secrets.DB_CONNECTION_STRING }}
  Jwt__Secret: ${{ secrets.JWT_SECRET }}
  Jwt__Issuer: ${{ secrets.JWT_ISSUER }}
  Jwt__Audience: ${{ secrets.JWT_AUDIENCE }}
```

### Azure DevOps Variables

```yaml
variables:
- group: BakersMate-Settings
- name: ConnectionString
  value: $(DbConnectionString)
```

## 📈 Monitoring and Alerts

### GitHub Actions - Send Email on Failure

```yaml
    - name: Send failure notification
      if: failure()
      uses: dawidd6/action-send-mail@v3
      with:
        server_address: smtp.gmail.com
        server_port: 465
        username: ${{ secrets.EMAIL_USERNAME }}
        password: ${{ secrets.EMAIL_PASSWORD }}
        subject: API Tests Failed - ${{ github.repository }}
        body: The API tests have failed. Check the workflow run for details.
        to: dev-team@example.com
```

### Slack Notifications

```yaml
    - name: Slack Notification
      if: always()
      uses: 8398a7/action-slack@v3
      with:
        status: ${{ job.status }}
        text: 'API Tests: ${{ job.status }}'
        webhook_url: ${{ secrets.SLACK_WEBHOOK }}
```

## 🎯 Best Practices

1. **Run tests on every PR** - Catch issues early
2. **Use environment variables** - Never hardcode credentials
3. **Generate reports** - Keep historical test results
4. **Set up notifications** - Alert team on failures
5. **Version your collection** - Track changes over time
6. **Parameterize tests** - Use environments for flexibility
7. **Clean up test data** - Don't pollute production DB
8. **Monitor performance** - Track response times
9. **Run in parallel** - Speed up test execution
10. **Document failures** - Make troubleshooting easier

## 📝 Example: Complete GitHub Action

```yaml
name: Complete API Test Suite

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]
  schedule:
    - cron: '0 2 * * *' # Run nightly at 2 AM

jobs:
  test:
    runs-on: ubuntu-latest

    services:
      sqlserver:
        image: mcr.microsoft.com/mssql/server:2022-latest
        env:
          ACCEPT_EULA: Y
          SA_PASSWORD: YourStrong@Passw0rd
        ports:
          - 1433:1433
        options: >-
          --health-cmd "/opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd -Q 'SELECT 1'"
          --health-interval 10s
          --health-timeout 3s
          --health-retries 10

    steps:
    - uses: actions/checkout@v3

    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '8.0.x'

    - name: Build and Test
      run: |
        dotnet restore
        dotnet build
        dotnet ef database update --project src/BakersMate.Data --startup-project src/BakersMate.Api
      env:
        ConnectionStrings__DefaultConnection: "Server=localhost;Database=BakersMateDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True"

    - name: Start API
      run: |
        cd src/BakersMate.Api
        func start &
        sleep 30
      env:
        ConnectionStrings__DefaultConnection: "Server=localhost;Database=BakersMateDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True"

    - name: Setup Node
      uses: actions/setup-node@v3
      with:
        node-version: '18'

    - name: Install Newman
      run: npm install -g newman newman-reporter-htmlextra

    - name: Run API Tests
      run: |
        cd src/BakersMate.Api/Postman
        chmod +x run-tests.sh
        ./run-tests.sh Local "cli,htmlextra,junit"

    - name: Publish Test Results
      uses: dorny/test-reporter@v1
      if: always()
      with:
        name: API Tests
        path: src/BakersMate.Api/Postman/test-results/*.xml
        reporter: java-junit

    - name: Upload HTML Report
      if: always()
      uses: actions/upload-artifact@v3
      with:
        name: test-report
        path: src/BakersMate.Api/Postman/test-results/*.html

    - name: Comment PR
      if: github.event_name == 'pull_request' && always()
      uses: actions/github-script@v6
      with:
        script: |
          const fs = require('fs');
          const report = fs.readFileSync('src/BakersMate.Api/Postman/test-results/junit-report.xml', 'utf8');
          github.rest.issues.createComment({
            issue_number: context.issue.number,
            owner: context.repo.owner,
            repo: context.repo.repo,
            body: '✅ API tests completed. Check the Actions tab for detailed results.'
          });
```

---

**Need help?** Check the [README.md](README.md) for more information.
