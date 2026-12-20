# Cloud FinOps Cost Optimiser

A console-based, database-backed application for tracking cloud costs by team, setting monthly budgets, raising alerts when spending crosses a threshold, and managing savings recommendations. Built as the final capstone project for the Hexaware foundational training.

## Project Description

Cloud bills grow faster than business value because costs are not attributed to teams and idle resources keep running. This application helps a FinOps Analyst and Team Owners to:

- Register cloud accounts, teams, resources, and tags, and tag resources (FR1).
- Record daily cost and average utilisation per resource (FR2).
- Allocate costs to teams through resource tags, with untagged resources grouped as *Unallocated* (FR3).
- Define monthly team budgets and raise an alert once spending reaches 80% of the budget (FR4).
- Create savings recommendations for low-utilisation resources and track them through Open, Accepted, Applied and Rejected (FR5).
- View the reports: month-to-date cost per team (R1), the ten most expensive resources (R2), and savings identified versus realised (R3).

## Tech Stack

| Layer | Technology |
|---|---|
| Language | C# 13 on .NET 10 |
| Application type | Console application |
| Database | Microsoft SQL Server (T-SQL) |
| Database connectivity | ADO.NET with Microsoft.Data.SqlClient |
| Configuration | appsettings.json with Microsoft.Extensions.Configuration |
| Unit testing | NUnit 4 |
| Mocking | Moq 4 |
| Code coverage | Coverlet |


## Project Structure

```
Cloud_FinOps_Cost_Optimiser/
├── CloudFinOpsCostOptimiser.sln
├── README.md
├── Database/
│   ├── Cloud_sql.sql
├── CloudFinOpsCostOptimiserApp/
│   ├── CloudFinOpsCostOptimiserApp.csproj
│   ├── appsettings.json
│   ├── Program.cs
│   ├── Util/
│   │   ├── PropertyUtil.cs
│   │   └── DBConnection.cs
│   ├── Entity/
│   │   ├── CloudAccount.cs
│   │   ├── Team.cs
│   │   ├── Tag.cs
│   │   ├── Resource.cs
│   │   ├── DailyCostRecord.cs
│   │   ├── Budget.cs
│   │   ├── Alert.cs
│   │   ├── Recommendation.cs
│   │   ├── BudgetAlertEventArgs.cs
│   │   └── ReportModels.cs
│   ├── Exceptions/
│   │   ├── FinOpsException.cs
│   │   ├── RecordNotFoundException.cs
│   │   ├── DuplicateEntityException.cs
│   │   ├── DuplicateCostRecordException.cs
│   │   ├── BudgetNotDefinedException.cs
│   │   └── InvalidRecommendationStateException.cs
│   ├── Dao/
│   │   ├── DatabaseContext.cs
│   │   ├── ICloudAccountDao.cs / CloudAccountDao.cs
│   │   ├── ITeamDao.cs / TeamDao.cs
│   │   ├── IResourceDao.cs / ResourceDao.cs
│   │   ├── ICostDao.cs / CostDao.cs
│   │   ├── IBudgetDao.cs / BudgetDao.cs
│   │   ├── IRecommendationDao.cs / RecommendationDao.cs
│   │   └── IReportDao.cs / ReportDao.cs
│   ├── Services/
│   │   ├── ICloudAccountService.cs / CloudAccountService.cs
│   │   ├── ITeamService.cs / TeamService.cs
│   │   ├── IResourceService.cs / ResourceService.cs
│   │   ├── IBudgetService.cs / BudgetService.cs
│   │   ├── ICostService.cs / CostService.cs
│   │   ├── IRecommendationService.cs / RecommendationService.cs
│   │   └── IReportService.cs / ReportService.cs
│   └── Main/
│       └── MainModule.cs
└── CloudFinOpsCostOptimiserApp.Tests/
    ├── CloudFinOpsCostOptimiserApp.Tests.csproj
    ├── TestData.cs
    ├── CostTestContext.cs
    ├── EntityRuleTests.cs
    ├── ExceptionTests.cs
    ├── CloudAccountServiceTests.cs
    ├── TeamServiceTests.cs
    ├── ResourceServiceTests.cs
    ├── BudgetServiceTests.cs
    ├── CostServiceTests.cs
    ├── RecommendationServiceTests.cs
    ├── ReportServiceTests.cs
    └── RequiredTestCases.cs
```

## Project Setup

### Prerequisites

- Windows, macOS or Linux
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (check with `dotnet --list-sdks`)
- SQL Server (2019 or later), LocalDB, or SQL Server Express
- SQL Server Management Studio (SSMS) or Azure Data Studio
- Visual Studio 2022 / VS Code (optional)

### 1. Create the database

Open SSMS, connect to your SQL Server instance, and run the scripts in the `Cloud_sql.sql` file.

### 2. Configure the connection string

Edit `CloudFinOpsCostOptimiserApp/appsettings.json` and set your server name and credentials:

```json
{
  "ConnectionStrings": {
    "FinOpsDb": "Server=localhost;Database=FinOpsDb;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;"
  }
}
```
### 3. Restore the packages

```
cd CloudFinOpsCostOptimiser
dotnet restore
```

## How to Run the Application

```
cd CloudFinOpsCostOptimiserApp
dotnet run
```

The main menu appears:

| Option | Action |
|---|---|
| 1 to 5 | Setup: register account, team, resource, tag, and tag a resource |
| 6 to 8 | Costs and budgets: add a cost record, define a budget, view budget status |
| 9 to 13 | Recommendations: raise, accept, reject, apply, and list |
| 14 to 16 | Reports R1, R2, R3 |
| 17 to 18 | View master data and budget alerts |
| 0 | Exit |


## How to Run the Tests

The test project uses NUnit and Moq. No test connects to a database.

```
cd CloudFinOpsCostOptimiserApp.Tests
dotnet test
```


### Generate the coverage report

```
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"TestResults/coverage.cobertura.xml" -targetdir:"TestResults/CoverageReport" -reporttypes:Html
```

Open `TestResults/CoverageReport/index.html` in a browser.

## Project Photos

### Main menu

![Main menu](Screenshots/Main_menu.png)

### Adding a cost record

![Cost_record](Screenshots/Cost_record.png)

### Budget alert (event output)

![Budget Alert](Screenshots/Budget_alert.png)

### Over-budget status

![Over Budget](Screenshots/Over_budget.png)

### R1 report

![Report_1](Screenshots/R1.png)

### R2 report

![Report_2](Screenshots/R2.png)

### R3 report

![Report_3](Screenshots/R3.png)

## Coverage Report (Coverlet)

![Test_Report](Screenshots/Test_Report.png)


