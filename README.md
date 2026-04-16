# Gr8Food Management System

## Project Overview

Gr8Food Management System is a C# Windows Forms desktop application created for a university IOOP assignment.  
The system supports four roles:

- System Admin
- Manager
- Chef
- Customer

The application implements login with automatic role routing, menu management, food ordering, wallet deduction and refund, feedback management, and reporting features.

## Features By Role

### System Admin
- Add, update, and remove users
- View all users and profiles
- View sales report
- Filter sales report by month, year, category, and chef
- Update own profile

### Manager
- View customer feedback
- Respond to feedback
- View wallet top-up and usage report
- Filter wallet report by customer, month, and year
- Update own profile

### Chef
- Add, edit, and delete menu items
- Update menu prices
- Mark items as available or unavailable
- View customer orders
- Update order status to Pending, In Progress, or Completed
- Update own profile

### Customer
- Browse available menu items
- Add items to cart and place an order
- View order status
- Cancel orders that are not completed
- Top up wallet balance
- Send feedback after the order is completed
- Update own profile

## Technologies Used

- C#
- Windows Forms (WinForms)
- .NET 7
- Microsoft SQL Server / SQL Server LocalDB
- ADO.NET with parameterized queries
- Visual Studio solution structure

## Solution Structure

- `Gr8FoodManagementSystem.sln`
- `Gr8FoodManagementSystem/`
- `Gr8FoodManagementSystem/Models`
- `Gr8FoodManagementSystem/Data`
- `Gr8FoodManagementSystem/Services`
- `Gr8FoodManagementSystem/Forms`
- `Gr8FoodManagementSystem/Utilities`
- `Gr8FoodManagementSystem/Reports`
- `Gr8FoodManagementSystem/Database`
- `Verification/Gr8FoodVerifier`
- `Submission/`
- `.vscode/`

## Database Setup

The application uses SQL scripts stored in the `Database` folder:

- `01_CreateDatabase.sql`
- `02_CreateTables.sql`
- `03_SeedData.sql`

On startup, the application automatically tries to:

1. connect to SQL Server
2. create the database if it does not exist
3. create tables
4. insert seed/sample data

### Default SQL Server Detection

The application checks these server names automatically:

- `(LocalDB)\MSSQLLocalDB`
- `lpc:.\SQLEXPRESS`
- `lpc:localhost\SQLEXPRESS`
- `.\SQLEXPRESS`
- `(local)\SQLEXPRESS`
- `localhost\SQLEXPRESS`

### If Your SQL Server Instance Is Different

You can override the server name in either of these ways:

1. Set environment variable:

```powershell
$env:GR8FOOD_SQL_SERVER=".\SQLEXPRESS"
```

You can also override the full connection string if needed:

```powershell
$env:GR8FOOD_SQL_CONNECTION_STRING="Data Source=.\SQLEXPRESS;Initial Catalog={0};Integrated Security=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=10;"
```

2. Create file:

`Gr8FoodManagementSystem\Database\server.override.txt`

Example content:

```text
.\SQLEXPRESS
```

The same file can also contain a full connection string template:

```text
Data Source=.\SQLEXPRESS;Initial Catalog={0};Integrated Security=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=10;
```

An example file is included:

- `Database/server.override.example.txt`

## How To Open The Project In Visual Studio

1. Open **Visual Studio 2022** or newer.
2. Choose **Open a project or solution**.
3. Open:

`Gr8FoodManagementSystem.sln`

Full path in this workspace:

`C:\Users\User\Documents\Playground\Gr8FoodManagementSystem\Gr8FoodManagementSystem.sln`

4. Restore NuGet packages if Visual Studio asks.
5. Set `Gr8FoodManagementSystem` as the startup project.
6. Press `F5` or click **Start**.

## How To Open The Project In VS Code

1. Open the folder:

`C:\Users\User\Documents\Playground\Gr8FoodManagementSystem`

2. Install the **C#** extension by Microsoft.
3. Open a new terminal in VS Code.
4. Build:

```powershell
dotnet build Gr8FoodManagementSystem.sln
```

5. Run:

```powershell
dotnet run --project .\Gr8FoodManagementSystem\Gr8FoodManagementSystem.csproj
```

6. Optional:
   use `.vscode/tasks.json` and `.vscode/launch.json` already included in the repository.

## How To Run From Command Line

From the solution folder:

```powershell
dotnet build Gr8FoodManagementSystem.sln
dotnet run --project .\Gr8FoodManagementSystem\Gr8FoodManagementSystem.csproj
```

## Sample Login Credentials

- admin / admin123
- manager / manager123
- chef / chef123
- customer / customer123

## Seed Data Included

- All 4 main user accounts
- All 5 food categories
- Sample menu items in every category
- Customer wallet balance with test funds
- Sample orders
- Sample wallet transactions
- Sample customer feedback

## Validation Implemented

- Empty login and password
- Empty required user fields
- Negative or invalid price values
- Negative wallet top-up values
- Insufficient wallet balance during ordering
- Duplicate order cancellation prevention
- Feedback only after completed orders
- Safe deletion checks for linked records

## Build Status

The WinForms solution builds successfully with:

```powershell
dotnet build Gr8FoodManagementSystem.sln
```

## Optional Verification Runner

The repository also includes a small verification console project:

- `Verification/Gr8FoodVerifier`

It is intended for service-level verification of login, CRUD, wallet, order, feedback, and report flows when a reachable SQL Server / LocalDB instance is available in the environment.

Run it with:

```powershell
dotnet run --project .\Verification\Gr8FoodVerifier\Gr8FoodVerifier.csproj
```

## Assignment Report Files

The repository now also includes documentation deliverables for the assignment:

- `Submission/Gr8Food_Assignment_Report.md`
- `Submission/Workload_Matrix_Template.md`
- `Submission/Submission_Checklist.md`

These files are intended to help prepare the final Moodle submission based on the assignment PDF requirements.
