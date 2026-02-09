# Task Manager API ☑️

A serverless RESTful API built with Azure Functions and Cosmos DB for managing tasks with automatic cleanup functionality.

![Azure Functions](https://img.shields.io/badge/Azure_Functions-0062AD?style=flat&logo=azure-functions&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_8-512BD4?style=flat&logo=dotnet&logoColor=white)
![Cosmos DB](https://img.shields.io/badge/Cosmos_DB-0078D4?style=flat&logo=microsoft-azure&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=c-sharp&logoColor=white)

## 🎯 Project Overview

This project is a cloud-native task management API demonstrating Azure serverless architecture and NoSQL database integration. Built as part of my preparation for the Microsoft Azure Developer Associate (AZ-204) certification.

## 🚀 Live Deployment

**Status:** ✅ Currently deployed and running on Azure

**Live API Endpoint:** `https://taskmanager-aaron.azurewebsites.net/api/gettasks`

### Azure Resources
- **Function App:** `taskmanager-aaron`
- **Cosmos DB:** `cosmos-taskmanager-aaron` (serverless, free tier)
- **Storage Account:** `sttaskmanageraaron`
- **Resource Group:** `rg-task-manager`
- **Region:** East US 2
- **Monthly Cost:** $0 (using Cosmos DB free tier)

### Available Endpoints
- `GET /api/gettasks` - Retrieve all tasks
- `POST /api/createtask` - Create a new task
- `DELETE /api/tasks/{id}` - Delete a task by ID
- Timer Trigger - Automatic daily cleanup of completed tasks (runs at midnight UTC)

### Test the API
```bash
# Get all tasks
curl https://taskmanager-aaron.azurewebsites.net/api/gettasks

# Create a task (POST)
curl -X POST https://taskmanager-aaron.azurewebsites.net/api/createtask \
  -H "Content-Type: application/json" \
  -d '{"title":"Test Task","description":"Testing API","dueDate":"2026-02-15"}'

# Delete a task
curl -X DELETE https://taskmanager-aaron.azurewebsites.net/api/tasks/{taskId}
```

## ✨ Features

- **CRUD Operations**: Create, read, and delete tasks via HTTP endpoints
- **Automatic Cleanup**: Timer-triggered function removes completed tasks daily at midnight (UTC)
- **Serverless Architecture**: Pay-per-execution model with automatic scaling
- **NoSQL Database**: Cosmos DB integration for flexible data storage
- **Azure AD Authentication**: Configured identity provider (optional enforcement)
- **Dependency Injection**: Service-based architecture following best practices

## 🗺️ Architecture

```
┌─────────────────┐
│   HTTP Client   │
└────────┬────────┘
         │
         ▼
┌─────────────────────────┐
│   Azure Functions API   │
│  ┌──────────────────┐   │
│  │   GetTasks       │   │
│  │   CreateTasks    │   │
│  │   DeleteTask     │   │
│  │   CleanupTasks   │◄──── Timer Trigger (Daily)
│  └────────┬─────────┘   │
└───────────┼─────────────┘
            │
            ▼
  ┌──────────────────┐
  │   Cosmos DB      │
  │  (Serverless)    │
  └──────────────────┘
```

## 🛠️ Technology Stack

- **Runtime**: .NET 8 (Isolated Worker Process)
- **Cloud Platform**: Microsoft Azure
- **Compute**: Azure Functions (Consumption Plan)
- **Database**: Azure Cosmos DB (Serverless, Free Tier)
- **Authentication**: Azure AD / Microsoft Entra ID
- **Language**: C# 12
- **Deployment**: Azure CLI / Azure Functions Core Tools

## 📡 API Endpoints

### Get All Tasks
```http
GET /api/gettasks
```

**Response:**
```json
[
  {
    "id": "task-123",
    "title": "Complete project documentation",
    "isCompleted": false,
    "createdAt": "2026-02-09T10:30:00Z"
  }
]
```

### Create Task
```http
POST /api/createtask
Content-Type: application/json

{
  "title": "New task description",
  "isCompleted": false
}
```

**Response:** `201 Created` with task object

### Delete Task
```http
DELETE /api/tasks/{id}
```

**Response:** `204 No Content`

### Cleanup Completed Tasks
Automated timer trigger - runs daily at midnight UTC. Removes all tasks where `isCompleted = true`.

## 🎓 AZ-204 Concepts Demonstrated

This project demonstrates key competencies from the AZ-204 certification exam:

- ✅ **Develop Azure compute solutions**: Implementing Azure Functions with HTTP and Timer triggers
- ✅ **Develop for Azure storage**: Integrating with Cosmos DB NoSQL database
- ✅ **Implement Azure security**: Configuring Azure AD authentication and managed identities
- ✅ **Monitor and optimize**: Understanding serverless consumption plans and cost optimization
- ✅ **Connect to Azure services**: Using Azure SDK and dependency injection patterns

## 🚀 Deployment

### Prerequisites
- Azure CLI installed
- Azure Functions Core Tools
- .NET 8 SDK
- Active Azure subscription

### Deploy to Azure

1. **Login to Azure**
   ```bash
   az login
   az account set --subscription "YOUR_SUBSCRIPTION_ID"
   ```

2. **Create Azure Resources**
   ```bash
   # Create resource group
   az group create --name rg-task-manager --location eastus2

   # Create Cosmos DB account (serverless)
   az cosmosdb create \
     --name cosmos-taskmanager-aaron \
     --resource-group rg-task-manager \
     --locations regionName=eastus2 \
     --capabilities EnableServerless

   # Create Cosmos DB database and container
   az cosmosdb sql database create \
     --account-name cosmos-taskmanager-aaron \
     --resource-group rg-task-manager \
     --name TaskDatabase
   
   az cosmosdb sql container create \
     --account-name cosmos-taskmanager-aaron \
     --resource-group rg-task-manager \
     --database-name TaskDatabase \
     --name Tasks \
     --partition-key-path "/id"
   ```

3. **Deploy Function App**
   ```bash
   func azure functionapp publish taskmanager-aaron
   ```

4. **Configure Connection String**
   - Get Cosmos DB connection string from Azure Portal
   - Add to Function App Configuration as `CosmosDBConnection`

### Local Development

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/taskmanager-api.git
   cd taskmanager-api
   ```

2. **Configure local settings**
   Create `local.settings.json`:
   ```json
   {
     "IsEncrypted": false,
     "Values": {
       "AzureWebJobsStorage": "UseDevelopmentStorage=true",
       "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
       "CosmosDBConnection": "YOUR_COSMOS_DB_CONNECTION_STRING"
     }
   }
   ```

3. **Run locally**
   ```bash
   func start
   ```

## 📂 Project Structure

```
TaskManagerAPI/
├── Models/
│   └── TaskItem.cs           # Task data model
├── Services/
│   └── CosmosDbService.cs    # Database operations
├── GetTasks.cs               # HTTP GET endpoint
├── CreateTasks.cs            # HTTP POST endpoint
├── DeleteTask.cs             # HTTP DELETE endpoint
├── CleanupCompletedTasks.cs  # Timer trigger function
├── host.json                 # Function host configuration
├── local.settings.json       # Local development settings (not deployed)
└── TaskManagerAPI.csproj     # Project dependencies
```

## 💰 Cost Optimization

- **Azure Functions**: Free tier includes 1M executions/month
- **Cosmos DB**: Serverless mode with free tier (1000 RU/s, 25 GB storage)
- **Estimated Monthly Cost:** $0 for low to moderate traffic

## 🔒 Security Considerations

- Azure AD authentication configured (can be enforced via app settings)
- HTTPS enforced on all endpoints
- Cosmos DB connection string stored in Azure Key Vault (recommended for production)
- Managed identity support for enhanced security

## 📚 What I Learned

- Implementing serverless architecture with Azure Functions
- Working with NoSQL databases using Cosmos DB SDK
- Configuring Azure AD authentication and dealing with tenant restrictions
- Using dependency injection in isolated worker process model
- Deploying and troubleshooting Azure resources via CLI and Portal
- Managing application configuration across environments
- Cost optimization strategies for serverless applications

## 🔮 Future Enhancements

- [ ] Add update task functionality (PATCH endpoint)
- [ ] Implement pagination for task listings
- [ ] Add filtering and sorting capabilities
- [ ] Create a React frontend hosted on Azure Static Web Apps
- [ ] Add Application Insights for monitoring and analytics
- [ ] Implement automated CI/CD pipeline with GitHub Actions
- [ ] Add unit and integration tests

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

## 👤 Author

**Aaron**
- Pursuing Microsoft Azure Developer Associate (AZ-204) certification
- University of South Florida - Azure for Students subscription

---

⭐ If you found this project helpful for your own AZ-204 preparation, please give it a star!
